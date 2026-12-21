use iceberg::ErrorKind;
use tonic::Status;
use velake_iceberg::TableError;
use velake_storage::StorageError;

// DataInvalid describes caller input only when building a new table.
pub(super) fn create(error: TableError) -> Status {
    match error {
        TableError::Iceberg(error) if error.kind() == ErrorKind::DataInvalid => {
            Status::invalid_argument(error.message())
        }
        error => from_error(error),
    }
}

pub(super) fn from_error(error: TableError) -> Status {
    match error {
        TableError::InvalidSchema(message) => Status::invalid_argument(message),
        TableError::Storage(StorageError::InvalidPath) => {
            Status::invalid_argument("invalid table or metadata location")
        }
        TableError::Storage(StorageError::AlreadyExists) => {
            Status::already_exists("metadata file already exists")
        }
        TableError::Storage(StorageError::NotFound) => {
            Status::not_found("table metadata not found")
        }
        TableError::MetadataMismatch | TableError::DecodeMetadata(_) => {
            Status::data_loss("invalid table metadata")
        }
        TableError::EncodeMetadata(error) => {
            tracing::error!(%error, "Metadata serialization failed");
            Status::internal("metadata serialization failed")
        }
        TableError::Storage(error) => {
            tracing::error!(%error, "Table storage operation failed");
            Status::internal("table storage operation failed")
        }
        TableError::Iceberg(error) => {
            tracing::error!(%error, "Iceberg operation failed");
            Status::internal("iceberg operation failed")
        }
    }
}
