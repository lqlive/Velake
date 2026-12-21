use opendal::{Buffer, ErrorKind, Operator};
use percent_encoding::percent_decode_str;
use url::Url;

use crate::{Location, Result, StorageError};

/// A storage root and the operator configured for that root.
#[derive(Clone, Debug)]
pub struct Storage {
    root: Url,
    operator: Operator,
}

impl Storage {
    pub fn new(root: Url, operator: Operator) -> Self {
        Self { root, operator }
    }

    pub fn root(&self) -> &Url {
        &self.root
    }

    pub fn operator(&self) -> &Operator {
        &self.operator
    }

    /// Resolves a relative object key without treating it as a URL.
    pub fn location(&self, path: impl Into<String>) -> Result<Location> {
        Location::new(&self.root, path.into())
    }

    /// Resolves an absolute URI under this backend's configured root.
    pub fn resolve(&self, uri: &str) -> Result<Location> {
        let root = self.root.as_str();
        let root = root.strip_suffix('/').unwrap_or(root);
        let relative = uri
            .strip_prefix(root)
            .and_then(|path| path.strip_prefix('/'))
            .ok_or(StorageError::InvalidPath)?;
        let path = percent_decode_str(relative)
            .decode_utf8()
            .map_err(|_| StorageError::InvalidPath)?;

        // Reject ambiguous spellings, including encoded path separators.
        let location = self.location(path)?;
        if location.uri() != uri {
            return Err(StorageError::InvalidPath);
        }
        Ok(location)
    }

    pub async fn read(&self, location: &Location) -> Result<Buffer> {
        self.validate_object_path(location.path()).await?;
        Ok(self.operator.read(location.path()).await?)
    }

    /// Creates an object without overwriting an existing one.
    pub async fn create(&self, location: &Location, data: Vec<u8>) -> Result<()> {
        self.validate_object_path(location.path()).await?;
        self.operator
            .write_with(location.path(), data)
            .if_not_exists(true)
            .await
            .map_err(|error| match error.kind() {
                ErrorKind::ConditionNotMatch => StorageError::AlreadyExists,
                _ => error.into(),
            })?;
        Ok(())
    }
}
