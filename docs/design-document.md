# Drone Fleet Ops — Design Document

## Problem Statement

A drone fleet management company needs a centralized platform to manage its fleet of delivery and survey drones. The system must handle mission planning with route optimization, enforce airspace restrictions (no-fly zones), schedule maintenance based on urgency, and provide real-time fleet visibility — all without requiring physical drone hardware (telemetry is fully simulated).

---

## Requirements

### Functional Requirements
1. **Fleet Registry**: CRUD operations for drones with status/type filtering and detailed views
2. **Mission Planning**: Create missions with waypoints, auto-assign suitable drones using polymorphic type checks
3. **Route Optimization**: Compute shortest visiting order using nearest-neighbor + 2-opt approximate TSP
4. **Airspace Validation**: Block routes that intersect active no-fly zones using ray-casting and segment intersection
5. **Maintenance Scheduling**: Priority queue (min-heap) ranking drones by maintenance urgency
6. **Telemetry Simulation**: Background service simulating drone flight, battery consumption, and mission lifecycle
7. **Live Dashboard**: Real-time map visualization with drone positions, fleet stats, and mission progress

### Non-Functional Requirements
1. Server-side input validation (Data Annotations)
2. Global exception handling middleware
3. Seeded database with sample data on first run
4. Layered architecture with dependency injection
5. Repository pattern for all data access

---

## ER Diagram

```mermaid
erDiagram
    Drones {
        int Id PK
        string Name
        string Type
        int BatteryCapacityMinutes
        double CurrentBatteryPercent
        double PayloadCapacityKg
        string Status
        double CurrentLat
        double CurrentLng
        double FlightHoursTotal
        datetime LastMaintenanceDate
        bool HasCamera
        bool HasLidar
    }
    Missions {
        int Id PK
        int DroneId FK
        string Name
        string Status
        datetime CreatedAt
        datetime StartedAt
        datetime CompletedAt
        double TotalDistanceKm
        double RequiredPayloadKg
        bool RequiresCamera
        bool RequiresLidar
    }
    Waypoints {
        int Id PK
        int MissionId FK
        int SequenceOrder
        double Lat
        double Lng
        bool IsDeliveryPoint
    }
    MaintenanceLogs {
        int Id PK
        int DroneId FK
        datetime ScheduledDate
        datetime CompletedDate
        string Reason
        string Status
    }
    NoFlyZones {
        int Id PK
        string Name
        string PolygonCoordinates
        bool IsActive
    }
    TelemetryLogs {
        int Id PK
        int DroneId FK
        datetime Timestamp
        double Lat
        double Lng
        double BatteryPercent
    }

    Drones ||--o{ Missions : "assigned to"
    Drones ||--o{ MaintenanceLogs : "has"
    Drones ||--o{ TelemetryLogs : "generates"
    Missions ||--o{ Waypoints : "contains"
```

---

## Module Breakdown

| Module | Responsibility | Key Classes |
|--------|---------------|-------------|
| Fleet Registry | Drone CRUD, filtering, detail views | `DronesController`, `DroneService`, `DroneRepository` |
| Mission Planning | Mission creation, route optimization, airspace validation | `MissionsController`, `MissionService`, `RouteOptimizer`, `AirspaceValidator` |
| No-Fly Zones | Zone CRUD, polygon coordinate management | `NoFlyZonesController`, `NoFlyZoneService` |
| Maintenance | Priority queue scheduling, maintenance logging | `MaintenanceController`, `MaintenanceScheduler` |
| Telemetry | Background flight simulation, position interpolation | `TelemetrySimulatorService` |
| Dashboard | Live fleet view, map, stats, polling API | `DashboardController`, `dashboard.js` |

---

## Architecture

```
┌─────────────────────────────────────────────────────┐
│                   Presentation Layer                 │
│   Razor Views + Leaflet.js + Vanilla JS (polling)   │
├─────────────────────────────────────────────────────┤
│                   Controller Layer                   │
│  Dashboard │ Drones │ Missions │ Maintenance │ NFZ   │
├─────────────────────────────────────────────────────┤
│                    Service Layer                     │
│  DroneService │ MissionService │ RouteOptimizer      │
│  AirspaceValidator │ MaintenanceScheduler            │
├─────────────────────────────────────────────────────┤
│                  Repository Layer                    │
│  IDroneRepo │ IMissionRepo │ IWaypointRepo │ etc.   │
├─────────────────────────────────────────────────────┤
│                   Data Layer                         │
│           EF Core + SQLite (Code-First)              │
└─────────────────────────────────────────────────────┘
         ↑
┌────────┴────────┐
│ BackgroundService│
│ TelemetrySim     │
└──────────────────┘
```

---

## Sprint Plan

| Sprint | Duration | Focus | Deliverables |
|--------|----------|-------|-------------|
| **Sprint 1** | Week 1 | Database + Fleet Registry | Models, DbContext, migrations, seed data, drone CRUD |
| **Sprint 2** | Week 2 | Mission Planning + Route Optimization | Mission CRUD, NN + 2-opt solver, Haversine distance |
| **Sprint 3** | Week 3 | Airspace + Simulator | No-fly zone CRUD, ray-casting validator, telemetry BackgroundService |
| **Sprint 4** | Week 4 | Dashboard + Maintenance + Polish | Leaflet.js live map, min-heap scheduler, global exception middleware, README |

---

## Technology Stack

| Layer | Technology |
|-------|-----------|
| Backend | ASP.NET Core 8 MVC, C# |
| ORM | Entity Framework Core 8 (Code-First) |
| Database | SQLite |
| Frontend | Vanilla HTML/CSS/JS |
| Maps | Leaflet.js 1.9.4 + OpenStreetMap |
| Background | IHostedService / BackgroundService |
| Design | Dark theme, glassmorphism, Inter font |
