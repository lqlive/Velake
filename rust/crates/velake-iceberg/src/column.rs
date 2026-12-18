use iceberg::spec::{PrimitiveType, Type};

use crate::{Result, TableError::InvalidSchema};

/// Resolves a catalog type name and its optional DECIMAL(p, s) definition.
pub fn column_type(name: &str, type_text: Option<&str>) -> Result<Type> {
    let primitive = match name.trim().to_ascii_uppercase().as_str() {
        "BOOLEAN" => PrimitiveType::Boolean,
        "INT" | "INTEGER" => PrimitiveType::Int,
        "LONG" | "BIGINT" => PrimitiveType::Long,
        "FLOAT" => PrimitiveType::Float,
        "DOUBLE" => PrimitiveType::Double,
        "STRING" => PrimitiveType::String,
        "BINARY" => PrimitiveType::Binary,
        "DATE" => PrimitiveType::Date,
        "TIME" => PrimitiveType::Time,
        "TIMESTAMP" | "TIMESTAMP_NTZ" => PrimitiveType::Timestamp,
        "TIMESTAMPTZ" => PrimitiveType::Timestamptz,
        "UUID" => PrimitiveType::Uuid,
        "DECIMAL" => return decimal_type(type_text.unwrap_or_default()),
        other => return Err(InvalidSchema(format!("unsupported type {other}"))),
    };
    Ok(primitive.into())
}

fn decimal_type(text: &str) -> Result<Type> {
    let invalid = || InvalidSchema("expected DECIMAL(precision, scale)".into());
    let (name, args) = text.trim().split_once('(').ok_or_else(invalid)?;
    if !name.eq_ignore_ascii_case("DECIMAL") {
        return Err(invalid());
    }

    let args = args.strip_suffix(')').ok_or_else(invalid)?;
    let (precision, scale) = args.split_once(',').ok_or_else(invalid)?;
    let precision = precision.trim().parse::<u32>().map_err(|_| invalid())?;
    let scale = scale.trim().parse::<u32>().map_err(|_| invalid())?;
    if scale > precision {
        return Err(InvalidSchema("decimal scale exceeds precision".into()));
    }

    Ok(Type::decimal(precision, scale)?)
}
