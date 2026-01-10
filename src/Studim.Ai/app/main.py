# main.py
from infrastructure.rabbitmq import RabbitMqClient
from handlers.document_uploaded_handler import DocumentUploadedHandler
import os

def main():
    rabbit_host = os.getenv('RABBITMQ_HOST', 'localhost')
    rabbit_user = os.getenv('RABBITMQ_USER', 'guest')
    rabbit_pass = os.getenv('RABBITMQ_PASS', 'guest')
    rabbitmq = RabbitMqClient(rabbit_host, rabbit_user, rabbit_pass)
    handler = DocumentUploadedHandler(rabbitmq)
    print('Waiting for DocumentUploadedEvent...')
    rabbitmq.consume('DocumentUploadedEvent', handler.handle)

if __name__ == '__main__':
    main()
