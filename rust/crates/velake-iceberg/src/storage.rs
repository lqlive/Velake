use uuid::Uuid;
use velake_storage::{Location, Storage, StorageError};

use crate::Result;

/// A managed table and its catalog-assigned directory.
#[derive(Clone, Debug, PartialEq, Eq)]
pub struct TableRef {
    pub table_id: Uuid,
    pub storage_location: String,
}

/// Storage scoped to one managed table.
#[derive(Clone, Debug)]
pub struct TableStorage {
    backend: Storage,
    table_id: Uuid,
    location: Location,
}

impl TableStorage {
    pub fn new(backend: Storage, table: TableRef) -> Result<Self> {
        let location = backend.resolve(table.storage_location.trim_end_matches('/'))?;
        Ok(Self {
            backend,
            table_id: table.table_id,
            location,
        })
    }

    pub fn table_id(&self) -> Uuid {
        self.table_id
    }

    pub fn location(&self) -> &Location {
        &self.location
    }

    pub(crate) fn new_metadata_location(&self, version: u32) -> Result<Location> {
        let root = self.location.path();
        let id = Uuid::new_v4();
        let path = format!("{root}/metadata/{version:05}-{id}.metadata.json");
        Ok(self.backend.location(path)?)
    }

    pub(crate) fn metadata_location(&self, uri: &str) -> Result<Location> {
        let location = self.backend.resolve(uri)?;
        let directory = format!("{}/", self.location.path());
        if !location.path().starts_with(&directory) {
            return Err(StorageError::InvalidPath.into());
        }
        Ok(location)
    }

    pub fn data_location(&self) -> Result<Location> {
        let path = format!("{}/data", self.location.path());
        Ok(self.backend.location(path)?)
    }

    pub(crate) fn backend(&self) -> &Storage {
        &self.backend
    }
}
