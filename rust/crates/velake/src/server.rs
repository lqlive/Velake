use tonic::transport::{Server as GrpcServer, server::TcpIncoming};
use velake_storage::Storage;

use crate::proto::table_metadata_service_server::TableMetadataServiceServer;
use crate::{Config, TableMetadataService};

pub struct Server {
    config: Config,
}

impl Server {
    pub fn new(config: Config) -> Self {
        Self { config }
    }

    /// Serves table metadata until shutdown is requested.
    pub async fn serve(self) -> Result<(), Box<dyn std::error::Error>> {
        let incoming = TcpIncoming::bind(self.config.address)?;
        let storage = Storage::fs(self.config.storage_root)?;
        let metadata = TableMetadataService::new(storage);

        tracing::info!(address = %incoming.local_addr()?, "Velake table metadata service listening");
        GrpcServer::builder()
            .add_service(TableMetadataServiceServer::new(metadata))
            .serve_with_incoming_shutdown(incoming, shutdown())
            .await?;
        Ok(())
    }
}

async fn shutdown() {
    if let Err(error) = tokio::signal::ctrl_c().await {
        tracing::warn!(%error, "Could not listen for Ctrl+C, shutting down");
    }
}
