use iceberg::spec::TableMetadata;
use velake_storage::Location;

use crate::{Result, TableError, TableStorage};

impl TableStorage {
    pub(crate) async fn create_metadata(&self, metadata: &TableMetadata) -> Result<Location> {
        let location = self.new_metadata_location(0)?;
        let data = serde_json::to_vec(metadata)?;
        self.backend().create(&location, data).await?;
        Ok(location)
    }

    pub(crate) async fn read_metadata(&self, location: &Location) -> Result<TableMetadata> {
        let data = self.backend().read(location).await?;
        let metadata: TableMetadata =
            serde_json::from_slice(&data.to_bytes()).map_err(TableError::DecodeMetadata)?;

        if metadata.uuid() != self.table_id() || metadata.location() != self.location().uri() {
            return Err(TableError::MetadataMismatch);
        }
        Ok(metadata)
    }
}
