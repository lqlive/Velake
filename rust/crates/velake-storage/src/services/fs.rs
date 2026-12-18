use std::path::Path;

use opendal::{Operator, services::Fs};
use url::Url;

use crate::{Result, Storage, StorageError};

impl Storage {
    /// Opens a local directory and stages writes on the same filesystem.
    pub fn fs(directory: impl AsRef<Path>) -> Result<Self> {
        std::fs::create_dir_all(&directory)?;
        let directory = directory.as_ref().canonicalize()?;
        let staging = directory.join(".staging");
        let backend = Fs::default()
            .root(directory.to_str().ok_or(StorageError::InvalidRoot)?)
            .atomic_write_dir(staging.to_str().ok_or(StorageError::InvalidRoot)?);
        let root = Url::from_directory_path(directory).map_err(|_| StorageError::InvalidRoot)?;
        Ok(Self::new(root, Operator::new(backend)?))
    }
}
