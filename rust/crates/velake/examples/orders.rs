use velake::proto::{
    Column, CreateTableRequest, DataType, DecimalType, GetTableMetadataRequest, PrimitiveType,
    TableReference, data_type::Kind, table_metadata_service_client::TableMetadataServiceClient,
};

fn column(name: &str, kind: Kind) -> Column {
    Column {
        name: name.into(),
        data_type: Some(DataType { kind: Some(kind) }),
        ..Default::default()
    }
}

#[tokio::main]
async fn main() -> Result<(), Box<dyn std::error::Error>> {
    const USAGE: &str = "usage: orders create <table-uri> | orders load <table-uri> <metadata-uri>";
    let mut args = std::env::args().skip(1);
    let command = args.next().ok_or(USAGE)?;
    let table = Some(TableReference {
        table_id: "44444444-4444-4444-8444-444444444444".into(),
        storage_location: args.next().ok_or(USAGE)?,
    });
    let mut client = TableMetadataServiceClient::connect("http://127.0.0.1:50061").await?;
    let response = match (command.as_str(), args.next()) {
        ("create", None) => {
            let columns = vec![
                Column {
                    nullable: Some(false),
                    ..column("id", Kind::Primitive(PrimitiveType::Long.into()))
                },
                column(
                    "customer_name",
                    Kind::Primitive(PrimitiveType::String.into()),
                ),
                column(
                    "amount",
                    Kind::Decimal(DecimalType {
                        precision: 12,
                        scale: 2,
                    }),
                ),
            ];
            client
                .create_table(CreateTableRequest { table, columns })
                .await?
        }
        ("load", Some(metadata_location)) => {
            client
                .get_table_metadata(GetTableMetadataRequest {
                    table,
                    metadata_location,
                })
                .await?
        }
        _ => return Err(USAGE.into()),
    };
    let table = response.into_inner();
    println!("{}", table.metadata_location);
    println!("{}", table.metadata_json);
    Ok(())
}
