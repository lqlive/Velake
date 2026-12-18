//! Storage backends and object locations for Velake.

mod error;
mod location;
mod services;
mod storage;

pub use error::{Result, StorageError};
pub use location::Location;
pub use storage::Storage;
