# ThroughputLab

### Benchmarking Messaging Patterns in Distributed Systems

**Project Developer & Researcher:** Janko Soskic  
**Project:** ThroughputLab  
**Status:** Active — Phase 1: Infrastructure Foundation

---

## Navigation

| Section | Description | Status |
|---|---|---|
| [Introduction](#introduction) | Purpose and research methodology | In progress |
| [Tech Stack](#tech-stack) | Technologies and infrastructure | In progress |
| [Experiment Domain](#experiment-domain) | Bidding system and business domain | Planned |
| [Phase 1 — Infrastructure](#phase-1--infrastructure-foundation) | Development and testing environment | In progress |
| Phase 2 — Application Design | Business logic and service architecture | Planned |
| Phase 3 — Testing Foundation | Unit and integration testing | Planned |
| Phase 4 — Performance Experiments | Benchmarking and analysis | Planned |

---

# Introduction

## Purpose of the Experiment

ThroughputLab is an experimental software engineering project focused on benchmarking common messaging patterns and communication strategies used in distributed microservice architectures.

The primary objective is to investigate how different messaging patterns behave under varying workloads, identify their performance characteristics, and understand the trade-offs they introduce in terms of throughput, latency, reliability, and resource consumption.

The experiment will focus on identifying:

- Performance characteristics of commonly used messaging patterns.
- The workload thresholds at which particular patterns begin to degrade.
- The impact of additional reliability guarantees on overall system performance.
- The points at which infrastructure scaling becomes necessary.
- Whether vertical or horizontal scaling provides the most effective improvement.
- Database, messaging broker, and application-level bottlenecks.

Ultimately, the goal is to establish practical performance observations that can help determine when a particular architectural pattern is appropriate and when additional infrastructure or architectural changes are required.

## Research Methodology

The experiment will use a controlled environment in which different implementations can be tested against the same workloads.

Each implementation will receive equivalent input data and be subjected to consistent stress-testing scenarios. This will allow performance differences to be attributed more reliably to the implementation strategy rather than differences in test conditions.

The primary performance indicators will include:

- **P50:** Median request latency.
- **P75:** 75th percentile latency.
- **P90:** 90th percentile latency.
- **P99:** 99th percentile latency.
- Throughput (requests/messages processed per second).
- Error and failure rates.
- CPU and memory consumption.
- Message processing delays and consumer lag.

Stress tests will run for extended periods to observe not only short-term performance but also sustained system behavior.

Workloads will gradually increase, allowing us to identify performance degradation points and potential bottlenecks.

When necessary, we will introduce vertical or horizontal scaling and repeat the same tests to measure the resulting improvements.

All experiments will be documented with their configurations, conditions, and results to ensure reproducibility and meaningful comparisons.

---

# Tech Stack

The project uses the following technologies and infrastructure:

| Technology | Purpose |
|---|---|
| **.NET 10 / ASP.NET Core** | Microservice development |
| **C#** | Application development |
| **Apache Kafka** | Distributed messaging and event streaming |
| **SQL Server** | Relational database and persistence |
| **Entity Framework Core** | Data access and database management |
| **NBomber** | Load and stress testing |
| **Docker** | Containerization and application hosting |
| **Docker Compose** | Local multi-container orchestration |
| **WSL2** | Linux environment integration on Windows |
| **Visual Studio 2026** | Development and debugging |
| **Git** | Source control and experiment versioning |

### Development and Hosting Environment

Development is performed on a Windows environment, using Docker Desktop with the WSL2 backend.

Applications and infrastructure components run in Linux containers, providing a consistent and isolated local hosting environment.

This setup allows individual services and infrastructure components to be built, deployed, restarted, and scaled independently.

---

# Experiment Domain

## Bidding System

The experimental business domain will be an online bidding platform.

The system will allow users to create items for sale, define starting prices, and specify how long each item will remain available for bidding.

Other users will be able to participate by submitting bids and competing against one another.

The platform will maintain the current highest bid and allow participants to follow the bidding process. Once the defined bidding period expires, the highest bidder will be declared the winner.

### Core Business Operations

- Creating items for bidding.
- Defining starting prices and bidding durations.
- Submitting bids.
- Validating bids against current bidding state.
- Maintaining the current highest bid.
- Tracking bid history and participant activity.
- Closing auctions and determining winners.

### Expected Workloads

The system will be tested under different levels of concurrent activity, gradually increasing the number of incoming requests.

Initial workload targets will range from approximately 10 requests per second to 10,000 and eventually 50,000 requests per second.

These are target test scenarios, not assumed system capacities. Actual achievable throughput will be measured.

---

## Messaging Strategies Under Investigation

The system will support interchangeable processing implementations, allowing different messaging and reliability strategies to be benchmarked against equivalent workloads.

Initial strategies:

1. **Basic Kafka Publishing** — Direct message publishing without additional processing guarantees.
2. **Idempotent Processing** — Preventing duplicate bid processing through idempotency mechanisms.
3. **Transactional Outbox** — Persisting business changes and outgoing messages within the same database transaction.
4. **Combined Idempotency and Outbox** — Combining both approaches to investigate their cumulative performance and reliability characteristics.

This list is intended to evolve as the project progresses and additional messaging patterns or architectural approaches are identified.

---

# Phase 1 — Solution, Environment and Infrastructure Setup

The first phase focuses on establishing the development environment, organizing the solution structure, and preparing the infrastructure required to run and test a distributed .NET application locally.

The objective is to create a repeatable environment in which multiple microservices and supporting infrastructure components can be independently built, deployed, executed, and tested.

## 1. Development Environment Setup

The following development tools and technologies were installed and configured:

- Docker Desktop — Containerization and local infrastructure management.
- WSL2 — Linux environment integration for Docker.
- .NET 10 SDK — Application development and compilation.
- Visual Studio 2026 — Primary development environment.

## 2. Solution Structure

The solution was organized into two main directories:

- `src` — Application services and business logic.
- `test` — Automated testing and performance testing projects.

### Source Projects (`src`)

Three independent .NET 10 ASP.NET Core Web API projects were created.

| Project | Responsibility |
|---|---|
| `BidCapture.Api` | Responsible for consuming and processing incoming bid events. |
| `BidProducer.Api` | Entry point for incoming bid requests and event publishing. |
| `BidTracking.Api` | Responsible for consuming bid events and maintaining tracking information. |

Each project contains its own Dockerfile, defining the instructions required to build and publish the application into a Docker container.

## 3. Testing Projects (`test`)

Separate testing projects were created to keep performance, unit, and infrastructure testing independent from application source projects.

### ThroughPut.StressTest

A .NET 10 Console Application dedicated to performance and stress testing.

The project uses the **NBomber** NuGet package to generate workloads against running services and measure their performance.

Primary responsibilities:

- Generate configurable HTTP workloads.
- Measure request throughput and latency.
- Collect P50, P75, P90, and P99 measurements.
- Identify performance degradation under increasing workloads.
- Compare different application implementations.

### ThroughPut.UnitTest

A dedicated project for testing individual application components and their functionality in isolation.

**Technologies and NuGet packages:**

- `xunit.v3` — Unit testing framework.
- `Moq` — Mocking dependencies and isolating components under test.

Primary responsibilities:

- Test business rules and validation.
- Test individual services and components.
- Test idempotency logic.
- Test processing strategies and factory selection.
- Verify expected behavior under different conditions.

Unit tests should not depend on external infrastructure such as Kafka, SQL Server, Redis, or running HTTP services.

### ThroughPut.InfrastructureTest

A dedicated project for verifying the integration and connectivity of external infrastructure components.

**Technologies and NuGet packages:**

- `xunit.v3` — Testing framework.
- `Testcontainers` — Docker container lifecycle management for infrastructure tests.
- `Testcontainers.XunitV3` — Integration between Testcontainers and xUnit v3.
- `Testcontainers.Kafka` — Provisioning real Kafka instances in Docker for testing.

Primary responsibilities:

- Verify Kafka broker connectivity.
- Test Kafka producer and consumer communication.
- Verify message publishing and consumption.
- Test infrastructure availability and failure scenarios.
- Verify database and Redis connectivity as additional infrastructure components are introduced.
- Validate application health checks against actual infrastructure dependencies.

Infrastructure tests use real infrastructure components rather than mocks whenever the purpose is to verify actual connectivity and behavior.

### Testing Strategy

The testing responsibilities are separated into three categories:

| Testing type | Purpose | Infrastructure |
|---|---|---|
| Unit testing | Validate isolated business logic and components. | Mocked dependencies |
| Infrastructure testing | Validate external infrastructure connectivity and behavior. | Real Docker containers through Testcontainers |
| Stress testing | Measure throughput, latency, and resource consumption. | Running application and infrastructure environment |

## 4. Infrastructure Configuration

A `docker-compose.yml` file was created in the solution root to orchestrate the application services and supporting infrastructure.

The Compose configuration provides a centralized way to build, start, stop, and manage the project's containers.

### Configured services

| Component | Purpose |
|---|---|
| BidCapture | Bid processing API |
| BidProducer | Bid entry-point API |
| BidTracking | Bid tracking API |
| Apache Kafka | Distributed messaging broker |

Kafka was configured using KRaft mode, eliminating the need for a separate ZooKeeper service.

An initial Kafka topic, `bid-events`, was created with three partitions.

The local networking configuration allows:

- Applications running on Windows to access mapped container ports.
- Containers to communicate with one another through Docker Compose service names.
- NBomber to generate requests against the locally hosted APIs.

## 5. Phase Completion Criteria

Phase 1 will be considered complete when:

- All development tools are installed and configured.
- All source and testing projects are created.
- Each application can be built and published independently.
- Docker Compose can reliably orchestrate the environment.
- Kafka is operational and accessible to the applications.
- SQL Server is configured and accessible.
- Unit testing infrastructure is established.
- Infrastructure testing infrastructure is established.
- NBomber can execute repeatable performance tests against the running services.

**Expected outcome:**

A fully operational local development and testing environment, ready for implementing the bidding domain and beginning controlled performance experiments.

*ThroughputLab — Experimental Distributed Systems Performance Research*

*Developed by Janko Soskic.*

