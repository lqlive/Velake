use iceberg::spec::TableMetadata;
use velake_storage::{Location, StorageError};

use crate::{Result, TableError, TableStorage};

impl TableStorage {
    pub(crate) async fn create_metadata(&self, metadata: &TableMetadata) -> Result<Location> {
        let location = self.metadata_location(0)?;
        let data = serde_json::to_vec(metadata)?;
        self.backend().create(&location, data).await?;
        Ok(location)
    }

    pub(crate) async fn read_metadata(&self, location: &Location) -> Result<TableMetadata> {
        let operator = self.backend().operator();
        let path = location.path();
        let data = operator.read(path).await.map_err(StorageError::from)?;
        let metadata: TableMetadata =
            serde_json::from_slice(&data.to_bytes()).map_err(TableError::DecodeMetadata)?;

        let table_id = self.table_ref().table_id;
        if metadata.uuid() != table_id || metadata.location() != self.location().uri() {
            return Err(TableError::MetadataMismatch);
        }
        Ok(metadata)
    }
}
