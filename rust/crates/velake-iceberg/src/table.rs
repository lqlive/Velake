use iceberg::spec::{
    FormatVersion, Schema, SortOrder, TableMetadata, TableMetadataBuilder, UnboundPartitionSpec,
};
use velake_storage::Location;

use crate::{Result, TableStorage};

/// One version of a managed table and the file that stores its metadata.
#[derive(Debug)]
pub struct IcebergTable {
    metadata: TableMetadata,
    metadata_location: Location,
}

impl IcebergTable {
    /// Writes initial metadata for the catalog to publish.
    pub async fn create(
        storage: &TableStorage,
        schema: Schema,
        partition_spec: UnboundPartitionSpec,
    ) -> Result<Self> {
        let builder = TableMetadataBuilder::new(
            schema,
            partition_spec,
            SortOrder::unsorted_order(),
            storage.location().uri().to_owned(),
            FormatVersion::V2,
            Default::default(),
        )?;
        let builder = builder.assign_uuid(storage.table_id());
        let metadata = builder.build()?.metadata;
        let metadata_location = storage.create_metadata(&metadata).await?;
        Ok(Self {
            metadata,
            metadata_location,
        })
    }

    /// Reads the exact metadata file selected by the catalog.
    pub async fn read(storage: &TableStorage, metadata_location: &str) -> Result<Self> {
        let metadata_location = storage.metadata_location(metadata_location)?;
        let metadata = storage.read_metadata(&metadata_location).await?;
        Ok(Self {
            metadata,
            metadata_location,
        })
    }

    pub fn metadata(&self) -> &TableMetadata {
        &self.metadata
    }

    pub fn metadata_location(&self) -> &str {
        self.metadata_location.uri()
    }
}
