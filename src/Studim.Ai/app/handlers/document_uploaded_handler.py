# handlers/document_uploaded_handler.py
from contracts.events import DocumentUploadedEvent, DocumentValidatedEvent
from services.document_validation import validate_document
from datetime import datetime

class DocumentUploadedHandler:
    def __init__(self, rabbitmq_client):
        self.rabbitmq_client = rabbitmq_client

    def handle(self, event_data: dict):
        event = DocumentUploadedEvent(**event_data)
        validation_results = validate_document(event.blob_uri)
        is_valid = validation_results.get('isValid', 'false') == 'true'
        validated_event = DocumentValidatedEvent(
            document_id=event.document_id,
            validation_results=validation_results,
            is_valid=is_valid,
            tenant_id=event.tenant_id,
            occurred_at=datetime.utcnow()
        )
        self.rabbitmq_client.publish('DocumentValidatedEvent', validated_event.__dict__)
