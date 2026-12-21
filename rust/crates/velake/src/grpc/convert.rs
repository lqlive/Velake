use tonic::{Response, Status};
use uuid::Uuid;
use velake_iceberg::{IcebergTable, TableError, TableRef};

use super::status;
use crate::proto::{TableReference, TableResponse};

impl TryFrom<TableReference> for TableRef {
    type Error = &'static str;

    fn try_from(key: TableReference) -> Result<Self, Self::Error> {
        Ok(Self {
            workspace_id: Uuid::parse_str(&key.workspace_id).map_err(|_| "invalid workspace ID")?,
            catalog_id: Uuid::parse_str(&key.catalog_id).map_err(|_| "invalid catalog ID")?,
            schema_id: Uuid::parse_str(&key.schema_id).map_err(|_| "invalid schema ID")?,
            table_id: Uuid::parse_str(&key.table_id).map_err(|_| "invalid table ID")?,
        })
    }
}

impl TryFrom<IcebergTable> for TableResponse {
    type Error = TableError;

    fn try_from(table: IcebergTable) -> Result<Self, Self::Error> {
        Ok(Self {
            storage_location: table.metadata().location().to_owned(),
            metadata_location: table.metadata_location().to_owned(),
            metadata_json: serde_json::to_string(table.metadata())?,
        })
    }
}

pub(super) fn table_response(table: IcebergTable) -> Result<Response<TableResponse>, Status> {
    let response = TableResponse::try_from(table).map_err(status::from_error)?;
    Ok(Response::new(response))
}
