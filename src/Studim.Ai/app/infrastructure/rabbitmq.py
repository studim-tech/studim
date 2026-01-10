# infrastructure/rabbitmq.py

import pika
import json
from typing import Callable
class RabbitMqClient:
    def __init__(self, host: str, username: str, password: str):
        credentials = pika.PlainCredentials(username, password)
        self.connection = pika.BlockingConnection(pika.ConnectionParameters(host=host, credentials=credentials))
        self.channel = self.connection.channel()

    def consume(self, queue: str, callback: Callable):
        def on_message(ch, method, properties, body):
            data = json.loads(body)
            callback(data)
            ch.basic_ack(delivery_tag=method.delivery_tag)
        self.channel.basic_consume(queue=queue, on_message_callback=on_message)
        self.channel.start_consuming()

    def publish(self, queue: str, message: dict):
        self.channel.basic_publish(
            exchange='',
            routing_key=queue,
            body=json.dumps(message).encode('utf-8')
        )

    def close(self):
        self.connection.close()
