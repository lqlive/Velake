use iceberg::spec::{
    ListType, MapType, NestedField, PrimitiveType as IcebergPrimitive, Schema, StructType, Type,
    UnboundPartitionSpec,
};
use velake_iceberg::{Result, TableError::InvalidSchema, build_schema};

use crate::proto::{Column, DataType, PrimitiveType, data_type::Kind};

pub(super) fn table_schema(columns: Vec<Column>) -> Result<(Schema, UnboundPartitionSpec)> {
    let mut converter = SchemaConverter::default();
    let mut fields = Vec::with_capacity(columns.len());
    for column in columns {
        let required = column.nullable == Some(false);
        let mut field = converter.field(&column.name, column.data_type.as_ref(), required)?;
        field.doc = column.comment;
        fields.push((field, column.partition_index));
    }
    build_schema(fields)
}

// All fields, including list elements and map keys and values, share one ID space.
#[derive(Default)]
struct SchemaConverter {
    last_id: i32,
}

impl SchemaConverter {
    fn next_id(&mut self) -> i32 {
        self.last_id += 1;
        self.last_id
    }

    fn field(
        &mut self,
        name: &str,
        data_type: Option<&DataType>,
        required: bool,
    ) -> Result<NestedField> {
        let id = self.next_id();
        let field_type = self.field_type(data_type)?;
        Ok(NestedField::new(id, name, field_type, required))
    }

    fn field_type(&mut self, data_type: Option<&DataType>) -> Result<Type> {
        let kind = data_type
            .and_then(|t| t.kind.as_ref())
            .ok_or_else(|| InvalidSchema("missing data type".into()))?;

        match kind {
            Kind::Primitive(value) => primitive_type(*value),
            Kind::Decimal(decimal) => {
                if decimal.scale > decimal.precision {
                    return Err(InvalidSchema("decimal scale exceeds precision".into()));
                }
                Ok(Type::decimal(decimal.precision, decimal.scale)?)
            }
            Kind::Array(array) => {
                let element_type = self.field_type(array.element_type.as_deref())?;
                let element =
                    NestedField::list_element(self.next_id(), element_type, !array.contains_null);
                Ok(Type::List(ListType::new(element.into())))
            }
            Kind::Map(map) => {
                let key_type = self.field_type(map.key_type.as_deref())?;
                let value_type = self.field_type(map.value_type.as_deref())?;
                let key = NestedField::map_key_element(self.next_id(), key_type);
                let value = NestedField::map_value_element(
                    self.next_id(),
                    value_type,
                    !map.value_contains_null,
                );
                Ok(Type::Map(MapType::new(key.into(), value.into())))
            }
            Kind::StructType(record) => {
                let mut fields = Vec::with_capacity(record.fields.len());
                for field in &record.fields {
                    let nested =
                        self.field(&field.name, field.data_type.as_ref(), !field.nullable)?;
                    fields.push(nested.into());
                }
                Ok(Type::Struct(StructType::new(fields)))
            }
        }
    }
}

fn primitive_type(value: i32) -> Result<Type> {
    let primitive = match PrimitiveType::try_from(value).unwrap_or_default() {
        PrimitiveType::Boolean => IcebergPrimitive::Boolean,
        PrimitiveType::Int => IcebergPrimitive::Int,
        PrimitiveType::Long => IcebergPrimitive::Long,
        PrimitiveType::Float => IcebergPrimitive::Float,
        PrimitiveType::Double => IcebergPrimitive::Double,
        PrimitiveType::String => IcebergPrimitive::String,
        PrimitiveType::Binary => IcebergPrimitive::Binary,
        PrimitiveType::Date => IcebergPrimitive::Date,
        PrimitiveType::Time => IcebergPrimitive::Time,
        PrimitiveType::Timestamp => IcebergPrimitive::Timestamp,
        PrimitiveType::Timestamptz => IcebergPrimitive::Timestamptz,
        PrimitiveType::Uuid => IcebergPrimitive::Uuid,
        PrimitiveType::Unspecified => return Err(InvalidSchema("invalid primitive type".into())),
    };
    Ok(primitive.into())
}
