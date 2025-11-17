Event-Driven Architecture Assignment

This project implements an event-driven webhook system using:

AWS Lambda

AWS API Gateway

Slack Incoming Webhooks

GitHub Issues Webhook Events

When an Issue is created or updated inside a GitHub repository, GitHub sends a JSON payload to the API Gateway endpoint. 
API Gateway invokes the Lambda function, which parses the incoming event and posts a notification message to Slack.


GitHub Issue Event
        ↓ (POST webhook)
API Gateway (REST API)
        ↓
AWS Lambda Function (C# .NET)
        ↓
Slack Incoming Webhook (Message posted)


Technologies Used:
C# (.NET 8 Lambda Function)
Amazon API Gateway — REST API
AWS Lambda
Slack Incoming Webhooks
GitHub Webhooks (Issues event)
