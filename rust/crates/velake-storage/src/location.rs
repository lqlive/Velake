use url::Url;

use crate::{Result, StorageError};

/// An OpenDAL object key and its corresponding absolute URI.
#[derive(Clone, Debug)]
pub struct Location {
    path: String,
    uri: Url,
}

impl Location {
    pub(crate) fn new(root: &Url, path: String) -> Result<Self> {
        let mut uri = root.clone();
        {
            let mut segments = uri
                .path_segments_mut()
                .map_err(|_| StorageError::InvalidRoot)?;
            segments.pop_if_empty();
            for segment in path.split('/') {
                if matches!(segment, "" | "." | "..") || segment.contains(['\\', '\0']) {
                    return Err(StorageError::InvalidPath);
                }
                segments.push(segment);
            }
        }
        Ok(Self { path, uri })
    }

    /// Relative object key used by the storage operator.
    pub fn path(&self) -> &str {
        &self.path
    }

    /// Absolute, percent-encoded URI used in persisted references.
    pub fn uri(&self) -> &str {
        self.uri.as_str()
    }
}
