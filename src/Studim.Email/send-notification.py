#!/usr/bin/env python3
"""
Send notification using the new notification structure
"""

import pika
import json
import sys

def send_invitation(recipient_email, registration_url):
    """Send an INVITATION notification"""
    
    # Connect to RabbitMQ
    credentials = pika.PlainCredentials('emailservice', 'emailservice123')
    connection = pika.BlockingConnection(
        pika.ConnectionParameters('localhost', 5672, '/', credentials)
    )
    channel = connection.channel()
    
    # Create notification message - NEW STRUCTURE
    notification = {
        "toEmail": recipient_email,
        "type": "INVITATION",
        "data": {
            "URL": registration_url  # Only URL needed now
        }
    }
    
    # Send to queue
    channel.basic_publish(
        exchange='',
        routing_key='email-queue',
        body=json.dumps(notification)
    )
    
    connection.close()
    
    print("✅ Invitation notification sent!")
    print(f"📬 To: {recipient_email}")
    print(f"📝 Type: INVITATION")
    print(f"🔗 URL: {registration_url}")
    print(f"⏳ Check inbox in a few seconds...")

if __name__ == "__main__":
    if len(sys.argv) < 3:
        print("Usage: python3 send-notification.py <email> <registration_url>")
        print("\nExample:")
        print('  python3 send-notification.py user@gmail.com "https://studim.com/register/abc123"')
        sys.exit(1)
    
    recipient_email = sys.argv[1]
    registration_url = sys.argv[2]
    
    send_invitation(recipient_email, registration_url)
