use tonic::{Request, Response, Status};
use velake_iceberg::{IcebergTable, TableStorage};
use velake_storage::Storage;

use super::convert::table_response;
use super::schema::table_schema;
use super::status;
use crate::proto::table_metadata_service_server::TableMetadataService as TableMetadataGrpc;
use crate::proto::{CreateTableRequest, GetTableMetadataRequest, TableReference, TableResponse};

pub struct TableMetadataService {
    storage: Storage,
}

impl TableMetadataService {
    pub fn new(storage: Storage) -> Self {
        Self { storage }
    }

    fn table_storage(&self, table: Option<TableReference>) -> Result<TableStorage, Status> {
        let table = table.ok_or_else(|| Status::invalid_argument("missing table reference"))?;
        let table_ref = table.try_into().map_err(Status::invalid_argument)?;
        TableStorage::new(self.storage.clone(), table_ref).map_err(status::from_error)
    }
}

#[tonic::async_trait]
impl TableMetadataGrpc for TableMetadataService {
    async fn create_table(
        &self,
        request: Request<CreateTableRequest>,
    ) -> Result<Response<TableResponse>, Status> {
        let request = request.into_inner();
        let storage = self.table_storage(request.table)?;
        let (schema, spec) = table_schema(request.columns).map_err(status::create)?;
        let table = IcebergTable::create(&storage, schema, spec)
            .await
            .map_err(status::create)?;
        table_response(table)
    }

    async fn get_table_metadata(
        &self,
        request: Request<GetTableMetadataRequest>,
    ) -> Result<Response<TableResponse>, Status> {
        let request = request.into_inner();
        let storage = self.table_storage(request.table)?;
        let table = IcebergTable::read(&storage, &request.metadata_location)
            .await
            .map_err(status::from_error)?;
        table_response(table)
    }
}
