//! Velake data plane gRPC server.

mod config;
mod grpc;
pub mod proto;
mod server;

pub use config::Config;
pub use grpc::TableMetadataService;
pub use server::Server;
