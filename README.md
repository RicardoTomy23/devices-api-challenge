===============================================================================
DEVICES API
Enterprise Backend Engineering Challenge
===============================================================================

-------------------------------------------------------------------------------
1. Executive Summary
-------------------------------------------------------------------------------

This project delivers a production-oriented RESTful API responsible for
managing device lifecycle operations, designed following
enterprise-grade architectural principles and modern backend engineering
practices.

The solution was implemented using .NET 9 and C# 13, emphasizing:

• Clean Architecture
• Domain-Driven Design principles
• High cohesion and low coupling
• Testability and maintainability
• Containerized deployment
• Production-ready design
• End-to-end validation through automated testing

The API enables creation, management, querying and lifecycle control of
devices while enforcing strict domain invariants independently from
delivery or infrastructure concerns.

-------------------------------------------------------------------------------
2. Architectural Overview
-------------------------------------------------------------------------------

The system adopts a layered Clean Architecture model separating
business rules from infrastructure and delivery mechanisms.

Layers:

1. Presentation Layer

• ASP.NET Core Web API
• REST controllers
• Swagger/OpenAPI documentation
• Global exception handling middleware
• Health monitoring endpoint

2. Application Layer

• Use Case–based orchestration
• Command and Query execution
• DTO mapping
• Workflow coordination
• Repository abstraction

3. Domain Layer

• Device aggregate entity
• Business rules enforcement
• Domain validations
• State transition protection
• Domain exception model

4. Infrastructure Layer

• Entity Framework Core
• SQLite relational persistence
• Repository implementations
• Database configuration and migrations

Dependencies always flow inward toward the Domain layer, ensuring business
logic independence from frameworks and persistence technologies.

-------------------------------------------------------------------------------
3. Domain Model
-------------------------------------------------------------------------------
Device Entity

Attributes:

• Id
• Name
• Brand
• State (Available | InUse | Inactive)
• CreationTime

Domain Rules

• CreationTime is immutable after creation
• Name and Brand cannot be modified while device is InUse
• Devices marked as InUse cannot be deleted
• State transitions are validated within the aggregate

Business validation resides exclusively in the Domain layer to guarantee
consistency regardless of API entry point or integration mechanism.

-------------------------------------------------------------------------------
4. API Capabilities
-------------------------------------------------------------------------------

Supported operations:

• Create device
• Full update (PUT)
• Partial update (PATCH)
• Retrieve device by id
• Retrieve all devices
• Filter devices by brand
• Filter devices by state
• Delete device
• Health check endpoint

All endpoints are documented using Swagger UI.

-------------------------------------------------------------------------------
5. Persistence Strategy
-------------------------------------------------------------------------------

Persistence is implemented using Entity Framework Core with a
relational database powered by SQLite.

SQLite was intentionally selected to provide:

• Lightweight relational persistence
• Zero external infrastructure dependency
• Deterministic local execution
• Docker portability
• Reliable integration testing environment

Characteristics:

• Code-first approach
• Migration support
• Repository abstraction
• Async data access
• Transaction-safe operations

In-memory databases were intentionally avoided to preserve realistic
database behavior.

-------------------------------------------------------------------------------
6. Containerization & Deployment
-------------------------------------------------------------------------------

The application is fully containerized using Docker.

Components:

• Dockerfile
• docker-compose.yml
• SQLite database storage
• API container exposed on port 8080

Execution:
docker compose up --build

Swagger UI:
http://localhost:8080/swagger

Containerization guarantees runtime consistency across environments.

-------------------------------------------------------------------------------
7. Testing Strategy
-------------------------------------------------------------------------------

Testing is treated as a first-class architectural concern and implemented
across multiple validation layers.

Covered areas:

1. Domain Tests

Validate business invariants and entity behavior.

• Device state transitions
• Domain rule enforcement
• Exception scenarios

2. Application Tests

Validate Use Case orchestration logic.

• CreateDeviceUseCase
• UpdateDeviceUseCase
• PatchDeviceUseCase
• DeleteDeviceUseCase
• Query use cases

Focus areas:

• Workflow correctness
• Repository interaction
• Business rule delegation

3. Integration Tests

Full end-to-end integration tests validate the complete execution
pipeline:

HTTP Request
→ Middleware
→ Controller
→ Use Case
→ Repository
→ SQLite Database

Implemented using:

• CustomWebApplicationFactory
• Real ASP.NET Core test host
• Isolated SQLite test database

Validated concerns:

• API endpoint behavior
• Serialization contracts
• Middleware exception handling
• Persistence interaction
• HTTP response correctness

Objectives:

• Prevent regression
• Protect business invariants
• Ensure API stability
• Validate production-like execution

-------------------------------------------------------------------------------
8. Non-Functional Requirements
-------------------------------------------------------------------------------

Performance

• Asynchronous processing
• Efficient database querying

Scalability

• Stateless API design
• Horizontal scaling readiness

Maintainability

• Clear separation of concerns
• Dependency injection
• Replaceable infrastructure layer

Observability (Future-Ready)

• Centralized exception middleware
• Health endpoint
• Logging integration points

-------------------------------------------------------------------------------
9. Architectural Decisions (ADR Highlights)
-------------------------------------------------------------------------------

ADR-001 — Clean Architecture
Chosen to isolate domain logic and enable long-term scalability.

ADR-002 — Repository Pattern
Provides persistence abstraction and improves testability.

ADR-003 — SQLite Relational Storage
Ensures realistic persistence with minimal operational overhead.

ADR-004 — Global Exception Middleware
Guarantees consistent API error handling.

ADR-005 — Integration Testing Strategy
Validates the system through full request pipeline execution.

-------------------------------------------------------------------------------
10. Future Improvements
-------------------------------------------------------------------------------

• Authentication & Authorization (JWT / OAuth2)
• CQRS segregation
• Domain Events
• Event-driven architecture
• Distributed tracing
• Rate limiting
• Caching layer
• CI/CD pipelines
• Kubernetes deployment
• API versioning
• OpenTelemetry observability

-------------------------------------------------------------------------------
11. Production Readiness Considerations
-------------------------------------------------------------------------------

Recommended production additions:

• Secrets management
• Structured logging
• Centralized monitoring
• Automated rollback strategies
• Database resilience policies
• Distributed configuration management

-------------------------------------------------------------------------------
12. Project Structure
-------------------------------------------------------------------------------

src/
 ├── Devices.Api
 │    ├── Controllers
 │    ├── Contracts
 │    └── Middlewares
 │
 ├── Devices.Application
 │    ├── DTOs
 │    ├── Interfaces
 │    └── UseCases
 │
 ├── Devices.Domain
 │    ├── Entities
 │    ├── Enums
 │    └── Exceptions
 │
 ├── Devices.Infrastructure
 │    ├── Data
 │    ├── Repositories
 │    └── Migrations
 │
 ├── Devices.Application.Tests
 ├── Devices.Domain.Tests
 └── Devices.IntegrationTests
 
-------------------------------------------------------------------------------
13. Running the Application
-------------------------------------------------------------------------------

Prerequisites

• Docker
• .NET 9 SDK

Steps
1. Clone repository

2. Execute:
docker compose up --build

3. Access Swagger UI:
http://localhost:8080/swagger

-------------------------------------------------------------------------------
14. Conclusion
-------------------------------------------------------------------------------

This implementation demonstrates a scalable backend foundation aligned
with modern enterprise software engineering practices and Principal-level
architectural expectations.

The architecture prioritizes correctness, extensibility, and operational
consistency while enabling future evolution toward microservices,
event-driven systems, and cloud-native deployment models.

The solution reflects engineering maturity focused on long-term
maintainability rather than short-term feature delivery.

-------------------------------------------------------------------------------
15. Author
-------------------------------------------------------------------------------

Implementation designed and developed by:

Ricardo Tomy
Senior Backend Engineer

Implementation Date: March 2026
Last Updated: March 2026
Document Version: 1.0

Engineering Responsibilities

• Solution architecture definition
• Domain modeling and business rule design
• Clean Architecture implementation
• REST API development
• Persistence and repository design
• Docker containerization
• Automated testing strategy (Domain, Application and Integration)
• End-to-end system validation

Technical Scope

The implementation covers the complete backend lifecycle including:

• Architectural design decisions
• Domain-driven modeling
• Application orchestration
• Infrastructure implementation
• Automated testing layers
• Production-oriented deployment setup

This project was developed as an enterprise backend engineering exercise
demonstrating architectural maturity, maintainability practices, and
production-ready backend development standards.

-------------------------------------------------------------------------------
16. License & Copyright
-------------------------------------------------------------------------------

© 2026 Ricardo Tomy. All rights reserved.

This source code and implementation are provided solely for technical
evaluation and demonstration purposes as part of an engineering challenge.

Unauthorized commercial use, distribution, or reproduction of this
implementation without explicit permission is prohibited.
