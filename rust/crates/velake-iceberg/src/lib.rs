//! Iceberg metadata for Velake managed tables.

mod commit;
mod error;
mod metadata;
mod reader;
mod schema;
mod storage;
mod table;
mod writer;

pub use error::{Result, TableError};
pub use schema::build_schema;
pub use storage::{TableRef, TableStorage};
pub use table::IcebergTable;
