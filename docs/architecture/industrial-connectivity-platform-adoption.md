# Evolving AspireAppFirst into Industrial Connectivity Platform

> Status: Architecture proposal. This document does not claim that the industrial platform has been implemented.
> Decision: Evolve this repository incrementally instead of creating a separate repository.

## 1. Decision

Use the existing `Ya-wenWu/AspireAppFirst` repository as the home of the future Industrial Connectivity Platform.

Keep .NET Aspire as the application composition, local orchestration, service-discovery, health-check, and observability layer. Aspire is not the domain architecture and must not become a dependency of Domain projects.

Adopt a Modular Monolith for the first production-shaped implementation. Start with one backend process and one independent equipment simulator process. Add separately deployable services only when a measured operational or scaling requirement justifies the split.

The target runtime is .NET 10 LTS.

## 2. Current repository baseline

The inspected repository currently contains:

- `AspireAppFirst.AppHost`
- `AspireAppFirst.ApiService`
- `AspireAppFirst.Web`
- `AspireAppFirst.ServiceDefaults`
- `AspireAppFirst.Tests`
- `AspireAppFirst.slnx`

The projects target `net10.0`.

Current implementation observations:

- AppHost composes the API service and Web frontend.
- AppHost declares an external connection string named `GcpRedisCloud` and passes it to the API service. This is a connection-string reference, not an Aspire-managed Redis resource.
- The API service still contains the template WeatherForecast endpoint.
- The Web project is an interactive-server Razor Components application.
- ServiceDefaults already configures OpenTelemetry, health checks, service discovery, and standard HTTP resilience.
- The API service references Azure.Identity and a preview Microsoft.Agents.AI.Foundry package.
- Aspire package versions need review: AppHost currently uses Aspire.AppHost.Sdk 13.2.4, while the test project references Aspire.Hosting.Testing 13.4.6. Align compatible Aspire package versions as a dedicated maintenance task before relying on distributed application tests.
- No complete SECS/GEM equipment connectivity flow is present in this repository today.

Do not remove the existing AI/Agent experiments blindly. First determine whether they are still used; isolate them from the industrial equipment domain if retained.

## 3. Target architecture

Keep Aspire's AppHost as the composition root for development and deployment topology.

Initial process topology:

```text
Aspire AppHost
├── Industrial Backend (single process)
│   ├── Equipment module
│   ├── Connectivity module
│   ├── DataCollection module
│   ├── ASP.NET Core API
│   └── Background connection worker
├── Equipment Simulator (separate process)
└── PostgreSQL (container resource)

Future optional resources:
├── Redis (only after a concrete cache / coordination requirement)
├── MQTT broker (when an MQTT adapter is implemented)
└── Kafka or RabbitMQ (when event throughput / delivery requirements justify it)
```

The first milestone does not require Kafka, Redis, MQTT, Kubernetes, or microservices. Keep the existing external Redis connection-string experiment separate from the first equipment data path.

## 4. Proposed solution structure

Evolve the current solution incrementally toward:

```text
IndustrialConnectivityPlatform.slnx
│
├── src/
│   ├── Industrial.AppHost/                 # Aspire orchestration
│   ├── Industrial.Api/                     # HTTP presentation
│   ├── Industrial.Host/                    # backend composition root / worker host
│   ├── BuildingBlocks/
│   │   ├── BuildingBlocks.Abstractions/
│   │   └── BuildingBlocks.Domain/
│   ├── Modules/
│   │   ├── Equipment/
│   │   │   ├── Equipment.Domain/
│   │   │   ├── Equipment.Application/
│   │   │   └── Equipment.Infrastructure/
│   │   ├── Connectivity/
│   │   │   ├── Connectivity.Domain/
│   │   │   ├── Connectivity.Application/
│   │   │   └── Connectivity.Infrastructure/
│   │   └── DataCollection/
│   │       ├── DataCollection.Domain/
│   │       ├── DataCollection.Application/
│   │       └── DataCollection.Infrastructure/
│   ├── Adapters/
│   │   └── Protocol.SecsGem/
│   └── Web/                                # existing UI, retained if useful
│
├── simulator/
│   └── Equipment.Simulator/
├── tests/
│   ├── UnitTests/
│   ├── IntegrationTests/
│   └── ArchitectureTests/
└── docs/
    ├── architecture/
    ├── adr/
    └── protocols/
```

This is a target structure, not a request to rename or move every existing project in one large commit. Keep changes incremental and preserve a working solution at each step.

## 5. Module dependency rules

- Domain projects do not reference Aspire, ASP.NET Core, EF Core, Secs4Net, or transport implementations.
- Application projects reference their own Domain and application-facing abstractions.
- Infrastructure projects implement persistence and external-service ports.
- `Protocol.SecsGem` encapsulates Secs4Net and implements platform-owned connectivity contracts.
- API projects depend on Application contracts, not Infrastructure.
- AppHost references executable projects and resource definitions only; it does not contain business logic.
- The equipment simulator runs as a separate process and communicates over HSMS; it must not invoke backend internals directly.
- Cross-module access uses explicit application contracts or integration events, not another module's DbContext.

## 6. Initial domain and persistence scope

First database concepts:

- Equipment: identity, equipment code, manufacturer/model, business operational state.
- EquipmentEndpoint: equipment association, protocol, host, port, HSMS connection mode, enabled flag.
- ConnectionSession: connection start/end, transport/session state, disconnect reason.
- EquipmentEvent: equipment association, event code/name, equipment occurrence time, gateway receive time, normalized JSON payload, source.

Keep these state dimensions separate:

1. TCP/HSMS transport state.
2. GEM communication and control state.
3. Business-facing equipment operational state.

A connected HSMS session does not imply GEM Online Remote or equipment Running.

Use PostgreSQL for the first persistent event path. Redis is not required to store equipment state in the initial milestone.

## 7. First vertical slice

1. Register an equipment and its HSMS endpoint.
2. Start the Aspire AppHost and backend.
3. Start an independent HSMS equipment simulator.
4. Establish an HSMS session and complete the selected communication-establishment flow.
5. Receive one supported equipment message/event.
6. Normalize it into a platform-owned event contract.
7. Persist event and connection-session history in PostgreSQL.
8. Query equipment, connection status, and event history through REST.
9. Stop the simulator and verify disconnect detection.
10. Restart it and verify the documented reconnect behavior.

The first milestone is complete only when integration tests prove this end-to-end behavior.

## 8. Migration plan

### Step 0 — Repository governance
- Keep the existing repository and history.
- Add architecture documentation and ADRs.
- Align Aspire package versions.
- Introduce SDK pinning and central package management after validating current package compatibility.
- Keep CI green.

### Step 1 — Remove template ambiguity
- Replace or clearly isolate the WeatherForecast sample.
- Decide whether the current AI Agent experiment remains in this repository; if retained, isolate it as a separate module/sample.
- Clarify the purpose of the existing Web frontend.
- Make AppHost composition explicit and environment-safe.

### Step 2 — Modular backend foundation
- Add Equipment and Connectivity Domain/Application projects.
- Add architecture tests for dependency boundaries.
- Add PostgreSQL through Aspire AppHost for local development.
- Add EF Core persistence and migrations.

### Step 3 — Equipment connectivity
- Add the independent simulator.
- Add the Secs4Net adapter after verifying .NET 10 compatibility and actual library APIs.
- Implement connection lifecycle, cancellation, timeouts, and bounded reconnect behavior.

### Step 4 — Event path and API
- Normalize and persist the first supported event.
- Add equipment, session, and event query endpoints.
- Add integration tests for normal flow, disconnect, reconnect, malformed input, and graceful shutdown.

### Step 5 — Observability and future integrations
- Extend OpenTelemetry with domain metrics and protocol/connection diagnostics.
- Add Redis, MQTT, or a message broker only when a concrete requirement and acceptance test exist.

## 9. Explicit non-goals for the first milestone

- Microservices or distributed deployment.
- Kafka, Redis, MQTT, and SignalR as mandatory infrastructure.
- Kubernetes.
- GEM300 and E87/E90/E94.
- Production-ready IEC 62443 certification claims.
- Claims of complete SEMI conformance.
- Treating an in-memory UI simulation as a live equipment simulator.

## 10. Engineering acceptance criteria

- The Aspire AppHost starts the backend, simulator, and PostgreSQL development resource.
- Backend and simulator run as separate processes.
- Domain projects have no Aspire or infrastructure dependencies.
- Secs4Net types do not leak into Equipment Domain or public API contracts.
- Equipment, HSMS, GEM, and business operational states remain distinct.
- Long-running operations accept and honor CancellationToken.
- Connection lifecycle has unit and integration tests.
- Reconnect behavior is bounded, observable, and tested.
- README and demo instructions accurately describe implemented versus simulated behavior.
