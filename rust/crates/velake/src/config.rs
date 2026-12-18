use std::env;
use std::net::{Ipv4Addr, SocketAddr};
use std::path::PathBuf;

const DEFAULT_PORT: u16 = 50061;

#[derive(Clone, Debug)]
pub struct Config {
    pub address: SocketAddr,
    pub warehouse: PathBuf,
}

impl Config {
    /// Parses `velake <warehouse-directory> [port]` for local development.
    pub fn parse() -> Result<Self, Box<dyn std::error::Error>> {
        let mut args = env::args_os().skip(1);
        let warehouse = args
            .next()
            .ok_or("usage: velake <warehouse-directory> [port]")?;
        let port = match args.next() {
            Some(port) => port.to_str().ok_or("invalid port")?.parse()?,
            None => DEFAULT_PORT,
        };

        Ok(Self {
            address: SocketAddr::from((Ipv4Addr::LOCALHOST, port)),
            warehouse: PathBuf::from(warehouse),
        })
    }
}
