use std::path::Path;

use opendal::{Operator, services::Fs};
use url::Url;

use crate::{Result, Storage, StorageError};

const STAGING: &str = ".staging";

impl Storage {
    /// Opens a local directory and stages writes on the same filesystem.
    pub fn fs(directory: impl AsRef<Path>) -> Result<Self> {
        let directory = directory.as_ref();
        let staging = directory.join(STAGING);
        let backend = Fs::default()
            .root(directory.to_str().ok_or(StorageError::InvalidRoot)?)
            .atomic_write_dir(&staging.to_string_lossy());
        let operator = Operator::new(backend)?;
        // OpenDAL's root string can lose non-UTF-8 bytes in a symlink target.
        let root = Url::from_directory_path(directory.canonicalize()?)
            .map_err(|_| StorageError::InvalidRoot)?;
        Ok(Self::new(root, operator))
    }

    // OpenDAL follows symlinks when opening local files.
    pub(crate) async fn validate_object_path(&self, path: &str) -> Result<()> {
        if self.root().scheme() != "file" {
            return Ok(());
        }
        if Path::new(path).starts_with(STAGING) || (cfg!(windows) && path.contains(':')) {
            return Err(StorageError::InvalidPath);
        }
        let mut current = self
            .root()
            .to_file_path()
            .map_err(|_| StorageError::InvalidRoot)?;
        for segment in path.split('/') {
            current.push(segment);
            match tokio::fs::symlink_metadata(&current).await {
                Ok(metadata) if metadata.is_symlink() => return Err(StorageError::InvalidPath),
                Ok(_) => {}
                Err(error) if error.kind() == std::io::ErrorKind::NotFound => break,
                Err(error) => return Err(error.into()),
            }
        }
        Ok(())
    }
}
