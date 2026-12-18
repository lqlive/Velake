use opendal::{ErrorKind, Operator};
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

    /// Creates an object without overwriting an existing one.
    pub async fn create(&self, location: &Location, data: Vec<u8>) -> Result<()> {
        match self
            .operator
            .write_with(location.path(), data)
            .if_not_exists(true)
            .await
        {
            Ok(_) => Ok(()),
            Err(error) if error.kind() == ErrorKind::ConditionNotMatch => {
                Err(StorageError::AlreadyExists)
            }
            Err(error) => Err(error.into()),
        }
    }
}
