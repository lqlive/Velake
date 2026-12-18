use tonic::{Request, Response, Status};
use velake_iceberg::{IcebergTable, TableStorage};
use velake_storage::Storage;

use super::convert::table_response;
use super::schema::table_schema;
use super::status;
use crate::proto::iceberg_service_server::IcebergService as IcebergRpc;
use crate::proto::{CreateTableRequest, LoadTableRequest, TableKey, TableResponse};

pub struct IcebergService {
    storage: Storage,
}

impl IcebergService {
    pub fn new(storage: Storage) -> Self {
        Self { storage }
    }

    fn table_storage(&self, key: Option<TableKey>) -> Result<TableStorage, Status> {
        let key = key.ok_or_else(|| Status::invalid_argument("missing table key"))?;
        let table_ref = key.try_into().map_err(Status::invalid_argument)?;
        TableStorage::new(self.storage.clone(), table_ref).map_err(status::from_error)
    }
}

#[tonic::async_trait]
impl IcebergRpc for IcebergService {
    async fn create_table(
        &self,
        request: Request<CreateTableRequest>,
    ) -> Result<Response<TableResponse>, Status> {
        let request = request.into_inner();
        let storage = self.table_storage(request.key)?;
        let (schema, spec) = table_schema(request.columns).map_err(status::create)?;
        let table = IcebergTable::create(&storage, schema, spec)
            .await
            .map_err(status::create)?;
        table_response(table)
    }

    async fn load_table(
        &self,
        request: Request<LoadTableRequest>,
    ) -> Result<Response<TableResponse>, Status> {
        let request = request.into_inner();
        let storage = self.table_storage(request.key)?;
        let table = IcebergTable::load(&storage, request.version)
            .await
            .map_err(status::from_error)?;
        table_response(table)
    }
}
