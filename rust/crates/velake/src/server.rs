use tonic::transport::{Server as GrpcServer, server::TcpIncoming};
use velake_storage::Storage;

use crate::proto::iceberg_service_server::IcebergServiceServer;
use crate::{Config, IcebergService};

pub struct Server {
    config: Config,
}

impl Server {
    pub fn new(config: Config) -> Self {
        Self { config }
    }

    /// Serves the configured warehouse until shutdown is requested.
    pub async fn serve(self) -> Result<(), Box<dyn std::error::Error>> {
        let incoming = TcpIncoming::bind(self.config.address)?;
        let storage = Storage::fs(self.config.warehouse)?;
        let iceberg = IcebergService::new(storage);

        tracing::info!(address = %incoming.local_addr()?, "Velake Iceberg service listening");
        GrpcServer::builder()
            .add_service(IcebergServiceServer::new(iceberg))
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
