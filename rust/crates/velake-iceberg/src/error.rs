use thiserror::Error;
use velake_storage::StorageError;

pub type Result<T> = std::result::Result<T, TableError>;

#[derive(Debug, Error)]
pub enum TableError {
    #[error("invalid table schema: {0}")]
    InvalidSchema(String),
    #[error("metadata does not match the requested table")]
    MetadataMismatch,
    #[error("invalid Iceberg metadata: {0}")]
    DecodeMetadata(#[source] serde_json::Error),
    #[error("failed to encode Iceberg metadata: {0}")]
    EncodeMetadata(#[from] serde_json::Error),
    #[error(transparent)]
    Iceberg(#[from] iceberg::Error),
    #[error(transparent)]
    Storage(#[from] StorageError),
}
