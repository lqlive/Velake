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
    // Keep the IDs stable so a second process can load the same table.
    let key = Some(TableReference {
        workspace_id: "11111111-1111-4111-8111-111111111111".into(),
        catalog_id: "22222222-2222-4222-8222-222222222222".into(),
        schema_id: "33333333-3333-4333-8333-333333333333".into(),
        table_id: "44444444-4444-4444-8444-444444444444".into(),
    });
    let mut client = TableMetadataServiceClient::connect("http://127.0.0.1:50061").await?;
    let response = match std::env::args().nth(1).as_deref() {
        Some("create") => {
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
                .create_table(CreateTableRequest { key, columns })
                .await?
        }
        Some("load") => {
            client
                .get_table_metadata(GetTableMetadataRequest { key, version: 0 })
                .await?
        }
        _ => return Err("usage: orders <create|load>".into()),
    };
    let table = response.into_inner();
    println!("{}", table.metadata_location);
    println!("{}", table.metadata_json);
    Ok(())
}
