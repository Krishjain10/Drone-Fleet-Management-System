# Drone Fleet Management & Mission Planning System (Drone Fleet Ops)

![Drone Fleet Ops Dashboard](https://img.shields.io/badge/Status-Active-brightgreen)
![.NET Core](https://img.shields.io/badge/.NET%208-ASP.NET%20MVC-blue)
![Architecture](https://img.shields.io/badge/Architecture-Layered-orange)

Drone Fleet Ops is a full-stack, enterprise-grade fleet dispatch and mission planning platform designed for managing autonomous delivery and survey drones.

## 🚀 Key Features
* **Live Telemetry Dashboard:** Real-time, asynchronous mapping of the entire drone fleet using vanilla JS polling and Leaflet.js.
* **Airspace Validation Engine:** Dynamic No-Fly Zone (NFZ) enforcement using the **Ray-Casting algorithm** to validate drone trajectories and prevent spatial intersections.
* **Dynamic Route Optimization:** Accurate geographic waypoint mapping and distance estimation leveraging the **Haversine formula**.
* **Intelligent Maintenance Scheduler:** Automated maintenance prioritization utilizing a custom **Min-Heap Data Structure** to rank drones based on real-time battery degradation and flight hours.

## 💻 Technical Stack
* **Backend:** C#, ASP.NET Core MVC (.NET 8)
* **Database:** SQLite / SQL Server via Entity Framework Core (Code-First, Repository Pattern)
* **Frontend:** HTML5, CSS3 (Custom Glassmorphism UI), Vanilla JavaScript (ES6+)
* **Mapping:** Leaflet.js with OpenStreetMap

## 🏗️ Architecture
The system strictly adheres to Object-Oriented Programming (OOP) principles and follows a modular layered architecture to ensure maintainability across the Software Development Life Cycle (SDLC):
* **Controllers:** Handles HTTP routing and model validation.
* **Services:** Encapsulates complex business logic (e.g., `RouteOptimizer`, `MaintenanceScheduler`).
* **Repositories:** Manages database interactions, decoupling the ORM from application logic.
* **Hosted Services:** Background workers simulate real-time drone telemetry generation.

## ⚙️ Local Setup
1. Clone the repository.
2. Navigate to the project directory: `cd DroneFleetOps`
3. Run the application: `dotnet run`
4. The application will auto-migrate the database and start at `http://localhost:5000`.
