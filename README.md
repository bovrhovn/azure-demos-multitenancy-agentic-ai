# Azure Multi-Tenancy Demos

This repository contains demonstrations and examples of multi-tenancy patterns and implementations in Azure. The project showcases various approaches to building multi-tenant applications using Azure services and technologies.

## 📊 Presentation

> **[View the Multi-Tenancy Slide Deck](./docs/slides-multitenancy.pdf)** 📄
> 
> Explore our comprehensive presentation covering multi-tenancy concepts, architectural patterns, and best practices for Azure implementations. This slide deck provides visual explanations and diagrams to help you understand the key principles demonstrated in this repository.

## Overview

Multi-tenancy is an architectural pattern where a single instance of an application serves multiple customers (tenants). This repository provides practical examples, deployment scripts, containerization configurations, and comprehensive documentation for implementing multi-tenancy in Azure environments.

## Repository Structure

This project is organized into the following directories:

### 📦 [containers/](./containers)
Docker files and configurations for creating container images. This folder contains Dockerfiles and related resources needed to build and manage Docker images for various components of the multi-tenancy demo project.

### 🚀 [infra/](./infra)
Scripts and configurations for deploying to production and test environments. Includes:
- **dev/** - Development scripts for container compilation and environment configuration
- **install/** - Installation scripts for Azure CLI and Bicep
- **sql/** - Database initialization scripts and schema diagrams

### 💻 [src/](./src)
Source code for the MTOA (Multi-Tenancy Orchestration Application) solution. A .NET 10.0 Aspire-based application demonstrating multi-tenancy patterns with AI-powered recommendations and link management capabilities. Contains multiple projects including web UI, API services, data access layers, and shared libraries.

### 📚 [docs/](./docs)
Comprehensive documentation in Markdown format. Includes detailed explanations of the source code, deployment guides, container image documentation, and architectural decisions.

## Getting Started

1. Explore the [documentation](./docs) to understand the different multi-tenancy patterns
2. Review the [source code](./src) for implementation examples
3. Check the [infrastructure](./infra) folder for deployment scripts
4. Use the [containers](./containers) folder to build Docker images

## Contributing

Contributions are welcome! Please ensure that any new features or components include corresponding documentation and follow the established project structure.

## License

This repository is licensed under the MIT License, modified for demonstration and educational purposes. The code is provided as-is without any warranties or guarantees. **This code is intended for demonstration and educational purposes only and is not intended for production use.**

For complete license terms and conditions, please refer to the [LICENSE.md](docs/LICENSE.md) file.
