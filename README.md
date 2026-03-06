<div align="center">

# 🎬 MovieAPI - Enterprise Backend Architecture 🚀

**A modern, scalable, and cloud-native backend service built for the entertainment industry.**

<p align="center">
  <img src="https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 9.0" />
  <img src="https://img.shields.io/badge/Aspire-Cloud_Ready-8A2BE2?style=for-the-badge&logo=microsoftazure&logoColor=white" alt=".NET Aspire" />
  <img src="https://img.shields.io/badge/PostgreSQL-316192?style=for-the-badge&logo=postgresql&logoColor=white" alt="PostgreSQL" />
  <img src="https://img.shields.io/badge/Redis-DC382D?style=for-the-badge&logo=redis&logoColor=white" alt="Redis" />
  <img src="https://img.shields.io/badge/Docker-2496ED?style=for-the-badge&logo=docker&logoColor=white" alt="Docker" />
  <br />
  <img src="https://img.shields.io/badge/Azure_Service_Bus-0089D6?style=for-the-badge&logo=microsoft-azure&logoColor=white" alt="Azure Service Bus" />
  <img src="https://img.shields.io/badge/Azure_Storage-0089D6?style=for-the-badge&logo=microsoft-azure&logoColor=white" alt="Azure Storage" />
  <img src="https://img.shields.io/badge/App_Insights-0089D6?style=for-the-badge&logo=microsoft-azure&logoColor=white" alt="Application Insights" />
  <img src="https://img.shields.io/badge/Azure_DevOps-0078D7?style=for-the-badge&logo=azure-devops&logoColor=white" alt="Azure DevOps" />
  <img src="https://img.shields.io/badge/Semantic_Kernel-0A0A0A?style=for-the-badge&logo=openai&logoColor=white" alt="Semantic Kernel" />
  <img src="https://img.shields.io/badge/ML.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt="ML.NET" />
</p>

</div>

---

## 🌟 Overview

**MovieAPI** is a meticulously crafted API designed to handle complex movie and series data, user interactions, and core streaming platform features. Built using strict architectural principles, this project prioritizes **maintainability**, **scalability**, and **performance**.

By utilizing **.NET Aspire**, the project seamlessly orchestrates its cloud-native capabilities, making local development a breeze and production deployments highly reliable.

---

## 🏗️ Architecture & Design Patterns

This project takes no shortcuts. It is designed using industry-leading architectural patterns:

- **🧅 Clean Architecture (Onion Architecture):** Strict separation of concerns across Domain, Application, Infrastructure, Persistence, and Presentation layers. Core business logic is isolated from external frameworks.
- **⚙️ CQRS (Command Query Responsibility Segregation):** Implemented using **MediatR**. Read and Write operations are decoupled, unlocking massive optimization potential for database queries and commands.
- **📦 Modular Core:** A dedicated `Core` layer (`Core.Application`, `Core.Persistence`, `Core.Security`, etc.) encapsulating reusable components like generic repositories, JWT authentication, and file storage.

---

## 🚀 Technologies & Services

### 💻 Core Tech Stack
- **.NET 9.0:** The latest, fastest framework from Microsoft.
- **C# 13:** Leveraging modern language features.
- **Entity Framework Core 9:** High-performance ORM.
- **MediatR:** For strict CQRS implementation.
- **FluentValidation:** For elegant and strongly-typed request validation.

### ☁️ Cloud & Orchestration
- **.NET Aspire (`MovieAPI.AppHost`):** Orchestrates all distributed services (Databases, Caches, Message Brokers) locally and prepares them for the cloud.
- **Docker:** Containerized setup for consistent environments.

### 🤖 AI & Machine Learning Integration
To provide a next-generation user experience, the system incorporates advanced Artificial Intelligence and Machine Learning paradigms directly into the .NET ecosystem:
- **Semantic Kernel:** Utilized for advanced **Text Generation**. Automatically generates dynamic movie synopses, summarizes reviews, and curates rich metadata content using Large Language Models (LLMs).
- **ML.NET:** Powers the **Movie Similarity & Recommendation Engine**. By analyzing movie features (genres, tags, descriptions) natively within .NET, it accurately suggests related movies tailored to user preferences and content affinity.

### 🗄️ Databases & Caching
- **PostgreSQL:** The primary relational database, chosen for its robustness and JSON capabilities.
- **Redis Cache:** Distributed caching mechanism to ensure lightning-fast response times for heavy queries and rate-limiting.

### 🌐 Azure Portal Integration
- **Azure Service Bus:** Enterprise-grade message broker for event-driven flows and asynchronous task processing.
- **Azure Blob Storage:** Secure, scalable storage for media files, posters, and user-generated content.
- **Azure Application Insights:** Real-time logging, telemetry, and performance monitoring.

---

## 🎯 Domain Features

The system supports a rich domain model catering to entertainment platforms:

* 🎥 **Movies & Series:** Full management of cinematic content, episodes, and seasons.
* 🎭 **Casts:** Tracking actors, directors, and crew members.
* 🏷️ **Categories & Tags:** Advanced taxonomy for content discovery.
* 💬 **Reviews & Ratings:** User engagement through sophisticated review systems.
* 🔔 **Notifications:** Real-time alerts and user messaging.
* 🔐 **Users & Auths:** Secure JWT-based authentication, role-based access control (RBAC), and profile management.
* 🔗 **Related Movies:** Intelligent suggestion mappings.

---

## 🚀 CI/CD & Deployment (Azure DevOps)

The project features a complete, automated Continuous Integration and Continuous Deployment (CI/CD) pipeline configured with **Azure DevOps**.

* **Continuous Integration (CI):** Every code push triggers automated builds, testing, and validation, ensuring code stability and quality before it moves forward.
* **Continuous Deployment (CD):** Artifacts are automatically packaged using **Docker** and seamlessly published to the cloud.
* **Azure Web Services & Portal:** The application is already successfully published to the **Azure Portal**, benefiting from Azure’s secure, autoscale, and high-availability enterprise infrastructure.

---

## 📂 Project Structure

```text
MovieAPI
├── 📁 Core                      # Reusable cross-cutting abstractions
│   ├── Core.Application         # Base application rules
│   ├── Core.Persistence         # Generic Repository implementations
│   ├── Core.Security            # JWT Auth, Hashing, Roles
│   ├── Core.Mailing             # Email integrations (MailKit)
│   └── Core.FileStorage         # Storage abstractions
├── 📁 MovieAPI.Domain           # Core Enterprise Entities & Enums
├── 📁 MovieAPI.Application      # Use Cases, CQRS Handlers, FluentValidation rules
├── 📁 MovieAPI.Infrastructure   # External integrations (Stripe, AI Prompts, etc.)
├── 📁 MovieAPI.Persistence      # EF Core DbContext, Migrations, Repositories
├── 📁 MovieAPI.WebAPI           # Presentation Layer (Controllers, Middlewares)
└── 📁 MovieAPI.AppHost          # .NET Aspire Orchestrator Layer
```

---

## ⚙️ Getting Started

### Prerequisites
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop) (for Aspire local resources)
- Azure Account (for Production connections)

### Running Locally (The Aspire Way)

Thanks to **.NET Aspire**, you don't need to manually configure Docker containers for Postgres, Redis, or Service Bus. Aspire handles it.

1. Clone the repository setting up your favorite IDE (Visual Studio 2022 or Rider is recommended).
2. Set `MovieAPI.AppHost` as the **Startup Project**.
3. Run the application (F5).
4. The **Aspire Dashboard** will automatically launch in your browser, showing Health Checks, Traces, Telemetry, and allowing you to access the WebAPI Swagger UI.

### Environment Configurations

- `appsettings.Development.json`: Configured for local **PostgreSQL** driven through Aspire.
- `appsettings.Production.json`: Wired up for high-availability cloud services including **Azure Service Bus**, **Redis**, and **Azure Storage**.

---

<div align="center">
  <i>Architected with ❤️ for scale and performance.</i>
</div>
