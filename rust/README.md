# Velake Iceberg

Velake Iceberg is a local Rust gRPC service for Apache Iceberg v2 metadata.
The catalog supplies a table ID and directory URI under the storage root.
Each create writes a new file. The catalog chooses which URI to publish and
passes that exact URI back for reads.

See [iceberg.proto](crates/velake/proto/iceberg.proto) for the service definition
and [orders.rs](crates/velake/examples/orders.rs) for a client example.

```sh
cargo run --bin velake -- /tmp/velake
# In a second terminal
table=file:///tmp/velake/orders
metadata=$(cargo run --example orders -- create "$table" | sed -n '1p')
cargo run --example orders -- load "$table" "$metadata"
```
