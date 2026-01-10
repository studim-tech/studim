# services/document_validation.py

from typing import Dict

def validate_document(blob_uri: str) -> Dict[str, str]:
    # TODO: Add OCR and LLM logic here
    # For now, return a stub result
    return {
        'isValid': 'true',
        'reason': 'Stub validation always passes.'
    }
