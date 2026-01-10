# contracts/events.py

from dataclasses import dataclass
from datetime import datetime
from typing import Dict

@dataclass
class DocumentUploadedEvent:
    blob_uri: str
    document_id: int
    tenant_id: str
    occurred_at: datetime

@dataclass
class DocumentValidatedEvent:
    document_id: int
    validation_results: Dict[str, str]
    is_valid: bool
    tenant_id: str
    occurred_at: datetime
