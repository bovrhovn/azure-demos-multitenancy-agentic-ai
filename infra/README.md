# Infrastructure

This directory contains scripts and configurations for deploying the application to different environments.

## Purpose

The infra folder holds deployment scripts, infrastructure-as-code templates, and configuration files needed to deploy and manage the multi-tenancy demo application in various environments.

## Structure

### 📁 [dev/](./dev)
Development and utility scripts for container management and environment configuration:
- **Compile-Containers.ps1** - Compiles container images using Azure CLI and pushes to Azure Container Registry
- **Add-DirToSystemEnv.ps1** - Adds directories to system environment variables for easier command-line access
- **Set-EnvVariables.ps1** - Loads and sets environment variables from local.env configuration files

### 📁 [install/](./install)
Installation scripts for required Azure development tools:
- **Install-AZCLI.ps1** - Installs Azure CLI on Windows systems for Azure resource management
- **Install-Bicep.ps1** - Installs or upgrades Bicep CLI for infrastructure-as-code deployment

### 📁 [sql/](./sql)
Database schema and initialization scripts for the MTOA application:
- **01-initialization.sql** - SQL Server database initialization script with table definitions
- **02-database-diagram.png** - Visual representation of the database schema
- **diagram.md** - Mermaid diagram showing database relationships

#### Database Schema

The SQL database contains the following tables:

**Users**
- Stores user information including full name, email, and authentication phrase
- Fields: UserId (PK), FullName, Email, Phrase, DateCreated

**Groups**
- Manages link groups created by users
- Fields: GroupId (PK), Name, Description, DateCreated, IsPublic, UserId (FK)

**LinkItems**
- Stores individual links within groups
- Fields: LinkItemId (PK), Name, Description, SourceLink, LastUpdated, DateCreated, GroupId (FK)

**Categories**
- Defines categories for organizing groups
- Fields: CategoryId (PK), Name

**Group2Categories** (junction table)
- Links groups to categories (many-to-many relationship)
- Fields: GroupId (FK), CategoryId (FK)

**Settings**
- User-specific application settings
- Fields: SettingsId (PK), FromEmail, UserId (FK)

## Environments

The infrastructure supports deployment to multiple environments:
- **Development**: Local development with Docker containers and SQL Server
- **Test/Staging**: Azure-based test environment with Azure Container Registry
- **Production**: Production deployment with full Azure services integration

## Prerequisites

Before using these scripts, ensure you have:
- PowerShell 5.1 or higher
- Azure CLI (can be installed via Install-AZCLI.ps1)
- Bicep CLI (can be installed via Install-Bicep.ps1)
- Azure subscription with appropriate permissions
- SQL Server (local or Azure SQL Database)

## Usage

### Setting Up Development Environment

1. Install required tools:
   ```powershell
   .\install\Install-AZCLI.ps1
   .\install\Install-Bicep.ps1
   ```

2. Configure environment variables:
   ```powershell
   .\dev\Set-EnvVariables.ps1
   ```

3. Initialize database:
   - Run the SQL scripts in the `sql/` folder in order
   - Execute `01-initialization.sql` to create tables

4. Build and deploy containers (if needed):
   ```powershell
   .\dev\Compile-Containers.ps1
   ```

## Database Setup

The application requires a SQL Server database. Use the scripts in the `sql/` folder to:
1. Create the required tables
2. Set up relationships between entities
3. Initialize any necessary seed data

Refer to `sql/diagram.md` for the complete database schema and relationships.
