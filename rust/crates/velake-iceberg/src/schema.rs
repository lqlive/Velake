use std::sync::Arc;

use iceberg::spec::{NestedField, Schema, Transform, UnboundPartitionSpec};

use crate::{Result, TableError::InvalidSchema};

/// Builds an Iceberg schema in declaration order. The optional index orders identity partitions.
pub fn build_schema(
    columns: Vec<(NestedField, Option<u32>)>,
) -> Result<(Schema, UnboundPartitionSpec)> {
    let spec = partition_spec(&columns)?;
    let fields = columns.into_iter().map(|(field, _)| Arc::new(field));
    let schema = Schema::builder().with_fields(fields).build()?;
    Ok((schema, spec))
}

fn partition_spec(columns: &[(NestedField, Option<u32>)]) -> Result<UnboundPartitionSpec> {
    let mut partitions: Vec<_> = columns
        .iter()
        .filter_map(|(field, position)| position.map(|index| (index, field)))
        .collect();
    partitions.sort_unstable_by_key(|(index, _)| *index);

    let mut spec = UnboundPartitionSpec::builder();
    for (index, (position, field)) in (0..).zip(partitions) {
        if index != position {
            return Err(InvalidSchema(
                "partition indices must be consecutive from zero".into(),
            ));
        }
        spec = spec.add_partition_field(field.id, &field.name, Transform::Identity)?;
    }
    Ok(spec.build())
}
