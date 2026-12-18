use iceberg::spec::{NestedField, Schema, UnboundPartitionSpec};
use tonic::{Response, Status};
use uuid::Uuid;
use velake_iceberg::{IcebergTable, TableError, TableRef, build_schema, column_type};

use super::status;
use crate::proto::{Column, TableKey, TableResponse};

impl TryFrom<TableKey> for TableRef {
    type Error = &'static str;

    fn try_from(key: TableKey) -> Result<Self, Self::Error> {
        Ok(Self {
            workspace_id: Uuid::parse_str(&key.workspace_id).map_err(|_| "invalid workspace ID")?,
            catalog_id: Uuid::parse_str(&key.catalog_id).map_err(|_| "invalid catalog ID")?,
            schema_id: Uuid::parse_str(&key.schema_id).map_err(|_| "invalid schema ID")?,
            table_id: Uuid::parse_str(&key.table_id).map_err(|_| "invalid table ID")?,
        })
    }
}

impl Column {
    fn into_field(self, id: i32) -> Result<NestedField, TableError> {
        let data_type = column_type(&self.type_name, self.type_text.as_deref())?;
        let required = self.nullable == Some(false);
        let mut field = NestedField::new(id, self.name, data_type, required);
        field.doc = self.comment;
        Ok(field)
    }
}

pub(super) fn table_schema(
    columns: Vec<Column>,
) -> Result<(Schema, UnboundPartitionSpec), TableError> {
    let mut fields = Vec::with_capacity(columns.len());
    for (index, column) in columns.into_iter().enumerate() {
        let id = i32::try_from(index + 1)
            .map_err(|_| TableError::InvalidSchema("too many columns".into()))?;
        let position = column.partition_index;
        fields.push((column.into_field(id)?, position));
    }
    build_schema(fields)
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
