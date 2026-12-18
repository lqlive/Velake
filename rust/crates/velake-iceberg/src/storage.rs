use uuid::Uuid;
use velake_storage::{Location, Storage};

use crate::Result;

/// Stable identifiers resolved by the Velake catalog.
#[derive(Clone, Copy, Debug, PartialEq, Eq)]
pub struct TableRef {
    pub workspace_id: Uuid,
    pub catalog_id: Uuid,
    pub schema_id: Uuid,
    pub table_id: Uuid,
}

/// Storage scoped to one managed table.
#[derive(Clone, Debug)]
pub struct TableStorage {
    backend: Storage,
    table_ref: TableRef,
    location: Location,
}

impl TableStorage {
    pub fn new(backend: Storage, table_ref: TableRef) -> Result<Self> {
        let path = format!(
            "{}/{}/{}/{}",
            table_ref.workspace_id, table_ref.catalog_id, table_ref.schema_id, table_ref.table_id
        );
        let location = backend.location(path)?;
        Ok(Self {
            backend,
            table_ref,
            location,
        })
    }

    pub fn table_ref(&self) -> &TableRef {
        &self.table_ref
    }

    pub fn location(&self) -> &Location {
        &self.location
    }

    pub fn metadata_location(&self, version: u32) -> Result<Location> {
        let root = self.location.path();
        let id = self.table_ref.table_id;
        let path = format!("{root}/metadata/{version:05}-{id}.metadata.json");
        Ok(self.backend.location(path)?)
    }

    pub fn data_location(&self) -> Result<Location> {
        let path = format!("{}/data", self.location.path());
        Ok(self.backend.location(path)?)
    }

    pub(crate) fn backend(&self) -> &Storage {
        &self.backend
    }
}
