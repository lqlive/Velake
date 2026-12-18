use std::path::Path;

use opendal::{Operator, services::Fs};
use url::Url;

use crate::{Result, Storage, StorageError};

impl Storage {
    /// Opens a local directory and stages writes on the same filesystem.
    pub fn fs(directory: impl AsRef<Path>) -> Result<Self> {
        let directory = directory.as_ref();
        let staging = directory.join(".staging");
        let backend = Fs::default()
            .root(directory.to_str().ok_or(StorageError::InvalidRoot)?)
            .atomic_write_dir(&staging.to_string_lossy());
        let operator = Operator::new(backend)?;
        // OpenDAL's root string can lose non-UTF-8 bytes in a symlink target.
        let root = Url::from_directory_path(directory.canonicalize()?)
            .map_err(|_| StorageError::InvalidRoot)?;
        Ok(Self::new(root, operator))
    }
}
