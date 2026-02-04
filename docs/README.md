# Documentation

This directory contains comprehensive documentation in Markdown format for the MTOA multi-tenancy demo project.

## Purpose

The docs folder provides detailed documentation covering all aspects of the project, including source code explanations, deployment guides, and architectural decisions.

## Documentation Structure

Documentation is organized to cover:

### Application Documentation
- **[MTOA Architecture](mtoa-architecture.md)**: Comprehensive overview with Mermaid diagrams showing interface hierarchy, implementation mapping, entity relationships, and service dependencies
- **[Interface Reference](mtoa-interfaces.md)**: Complete documentation of all interfaces including method signatures, parameters, return types, and relationships
- **[Implementation Reference](mtoa-implementations.md)**: Detailed implementation documentation with database operations, dependencies, and 1:1 mapping to interfaces
- **[Entity Reference](mtoa-entities.md)**: Domain model documentation with entity properties, relationships, and usage patterns
- **Component Documentation**: Detailed explanations of each project in the solution
  - MTOA.AppHost - Aspire orchestration
  - MTOA.LinkGenerator - Web UI
  - MTOA.LinkGenerator.Api - REST API
  - Data access layers (MTOA.Data.SQL, MTOA.Data.AI)
  - Shared libraries and interfaces

### Development Guides
- **Getting Started**: Quick-start tutorials and setup instructions
- **Local Development**: Setting up the development environment
- **Database Setup**: Instructions for initializing and managing the SQL database
- **AI Integration**: Configuring Azure OpenAI services

### Deployment Documentation
- **Environment Configuration**: Setting up development, test, and production environments
- **Azure Deployment**: Step-by-step guides for deploying to Azure services
- **Container Deployment**: Building and deploying Docker images
- **Infrastructure as Code**: Using Bicep and ARM templates

### Architecture Documentation
- **Multi-Tenancy Patterns**: Overview of implemented patterns
- **Data Isolation**: Database schema and tenant separation strategies
- **Service Architecture**: Microservices design and communication
- **Security**: Authentication, authorization, and data protection

### API Documentation
- **REST API Endpoints**: LinkGenerator.Api endpoint documentation
- **Request/Response Examples**: Sample API calls and responses
- **Integration Guide**: Using the API in external applications

## Format

All documentation is written in Markdown (.md) format for:
- Easy readability in any text editor
- Version control compatibility
- Rendering on GitHub and other platforms
- Easy integration with documentation generators

## Contributing

When adding new features or components to the MTOA application, please:
1. Update relevant existing documentation
2. Add new documentation files as needed
3. Include code examples and usage instructions
4. Keep documentation synchronized with code changes
5. Use clear, concise language and proper formatting

## MTOA Architecture Documentation

The following comprehensive documentation covers the complete MTOA architecture:

### Core Architecture
- **[Architecture Overview](mtoa-architecture.md)** - Visual diagrams and high-level architecture
  - Interface hierarchy with Mermaid class diagrams
  - Implementation mapping flow diagrams
  - Entity relationship diagrams (ERD)
  - Service dependency graphs
  - Layer architecture visualization

### API Documentation
- **[Interface Reference](mtoa-interfaces.md)** - Complete interface specifications
  - All interfaces in MTOA.Interfaces namespace
  - Method signatures and parameters (required vs optional)
  - Return types (OperationStatus, ReturnObject patterns)
  - Interface inheritance hierarchy
  - 1:1, 1:many relationship mappings

### Implementation Documentation
- **[Implementation Reference](mtoa-implementations.md)** - Concrete class implementations
  - All implementations in Data.SQL, Data.AI, GeneralServices
  - Constructor dependencies
  - Database operations and SQL queries
  - External service integrations (Azure OpenAI, Azure Communication Services)
  - 1:1 interface-to-implementation mapping matrix

### Data Model Documentation
- **[Entity Reference](mtoa-entities.md)** - Domain entities and data models
  - Entity properties and types
  - Required vs optional fields
  - Entity relationships (1:1, 1:many, many:1)
  - Operation models (OperationStatus, ReturnObject)
  - Usage patterns and code examples

## Related Resources

For additional information, refer to:
- [Source Code README](../src/README.md) - Detailed component descriptions
- [Infrastructure README](../infra/README.md) - Deployment and configuration
- [Database Schema](../infra/sql/diagram.md) - Database structure and relationships
- [API Documentation](api-documentation.md) - REST API endpoints
- [Web Documentation](web-documentation.md) - Web UI documentation
- [Database Documentation](database-documentation.md) - Database setup and configuration
