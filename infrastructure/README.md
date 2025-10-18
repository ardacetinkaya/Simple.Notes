# Notes Application Infra

This directory contains the CloudFormation mock templates to show provisioing of required resources for AWS to give some idea about infrastructure of application

## Infrastructure Architecture for UI

- **VPC**: New VPC with public/private subnets
- **Application Load Balancer**: Internet-facing ALB for high availability
- **ECS Fargate**: Serverless container service for the React app
- **ECR**: Container registry for Docker images
- **Auto Scaling**: Automatic scaling based on CPU utilization
- **Security Groups**: Proper network security
- **CloudWatch**: Logging and monitoring

## Infrastructure Architecture for API

- **API Gateway**: REST API with custom domain
- **AWS Lambda**: Serverless .NET 9 API functions with container images
- **Application Load Balancer**: Alternative ECS-based deployment option
- **RDS PostgreSQL**: Managed database with Multi-AZ deployment
- **VPC**: Shared or dedicated VPC with private subnets for database
- **Secrets Manager**: Secure storage for database credentials
- **CloudWatch**: API monitoring, logging, and custom metrics
- **ECR**: Container registry for Lambda container images


## Cost Optimization

### Lambda Approach:
- **Pay-per-request**: Only pay when API is used
- **Auto-scaling**: No idle resource costs
- **Managed infrastructure**: No server maintenance costs

### ECS Approach:
- **Reserved capacity**: Predictable costs for steady workloads
- **Spot instances**: FARGATE_SPOT might good for cost savings
- **Right-sizing**: Adjust CPU/Memory based on actual usage

## Security Features

- **VPC isolation**: Database in private subnets
- **WAF protection**: Rate limiting and common attack prevention
- **Secrets Manager**: Encrypted credential storage
- **Security Groups**: Network-level access controls
- **HTTPS/TLS**: Encrypted data in transit
- **Database encryption**: Encrypted data at rest