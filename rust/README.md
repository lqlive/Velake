# Velake Iceberg

Velake Iceberg is a local gRPC service written in Rust. It uses OpenDAL to
create and load Apache Iceberg v2 table metadata.

See [iceberg.proto](crates/velake/proto/iceberg.proto) for the service definition
and [orders.rs](crates/velake/examples/orders.rs) for a client example.
