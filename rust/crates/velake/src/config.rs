use std::env;
use std::net::{Ipv4Addr, SocketAddr};
use std::path::PathBuf;

const DEFAULT_PORT: u16 = 50061;

#[derive(Clone, Debug)]
pub struct Config {
    pub address: SocketAddr,
    pub storage_root: PathBuf,
}

impl Config {
    /// Parses `velake <storage-root> [port]` for local development.
    pub fn parse() -> Result<Self, Box<dyn std::error::Error>> {
        let mut args = env::args_os().skip(1);
        let storage_root = args.next().ok_or("usage: velake <storage-root> [port]")?;
        let port = match args.next() {
            Some(port) => port.to_string_lossy().parse()?,
            None => DEFAULT_PORT,
        };

        Ok(Self {
            address: SocketAddr::from((Ipv4Addr::LOCALHOST, port)),
            storage_root: PathBuf::from(storage_root),
        })
    }
}
