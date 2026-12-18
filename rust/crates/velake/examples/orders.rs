use velake::proto::{
    Column, CreateTableRequest, LoadTableRequest, TableKey,
    iceberg_service_client::IcebergServiceClient,
};

#[tokio::main]
async fn main() -> Result<(), Box<dyn std::error::Error>> {
    // Keep the IDs stable so a second process can load the same table.
    let key = Some(TableKey {
        workspace_id: "11111111-1111-4111-8111-111111111111".into(),
        catalog_id: "22222222-2222-4222-8222-222222222222".into(),
        schema_id: "33333333-3333-4333-8333-333333333333".into(),
        table_id: "44444444-4444-4444-8444-444444444444".into(),
    });
    let mut client = IcebergServiceClient::connect("http://127.0.0.1:50061").await?;
    let response = match std::env::args().nth(1).as_deref() {
        Some("create") => {
            let columns = vec![
                Column {
                    name: "id".into(),
                    type_name: "BIGINT".into(),
                    nullable: Some(false),
                    ..Default::default()
                },
                Column {
                    name: "customer_name".into(),
                    type_name: "STRING".into(),
                    ..Default::default()
                },
                Column {
                    name: "amount".into(),
                    type_name: "DECIMAL".into(),
                    type_text: Some("DECIMAL(12,2)".into()),
                    ..Default::default()
                },
            ];
            client
                .create_table(CreateTableRequest { key, columns })
                .await?
        }
        Some("load") => {
            client
                .load_table(LoadTableRequest { key, version: 0 })
                .await?
        }
        _ => return Err("usage: orders <create|load>".into()),
    };
    let table = response.into_inner();
    println!("{}", table.metadata_location);
    println!("{}", table.metadata_json);
    Ok(())
}
