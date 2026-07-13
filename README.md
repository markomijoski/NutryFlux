# NutryFlux: Intelligent Nutrition & Inventory Management System

**NutryFlux** is a sophisticated, backend-heavy platform designed to automate kitchen inventory management and
personalize nutritional planning. Built on **.NET 10** using a robust **Onion Architecture**, the system transforms raw
ingredient data into actionable, inventory-aware meal plans, ensuring minimal food waste and optimal nutritional
adherence.

## Core Value Proposition

NutriFlux bridges the gap between raw supply (pantry inventory) and nutritional objectives. The system utilizes **BMR (
Basal Metabolic Rate)**—the energy required for basic bodily functions—and **TDEE (Total Daily Energy Expenditure)**—the
total calories burned in a day—to provide personalized caloric targets. By leveraging predictive logic and automated
data pipelines, the system minimizes manual input and maximizes dietary consistency.

## Technical Architecture & Design

* **Framework**: .NET 10.
* **Design Pattern**: Clean/Onion Architecture (ensuring high testability and separation of concerns).
* **Database Strategy**: Relational persistence managed via Entity Framework Core, featuring complex ternary
  relationships to track precise ingredient consumption.

## Key System Capabilities

### 1. Automated Data Pipeline (ETL)

* **Smart Enrichment**: Users register ingredients, which are automatically enriched with nutritional profiles (
  macronutrients) via the **OpenFoodFacts API**.
* **Sync Logic**: A specialized background service handles the ETL process, using `EtlSyncLog` to track synchronization
  status and ensure data integrity.

### 2. Intelligent Inventory Logistics

* **Inventory-Aware Planning**: The system cross-references active pantry stock (`InventoryItem`) against recipe
  requirements.
* **FEFO (First-Expired-First-Out) Strategy**: Implements **First-Expired-First-Out** logic to prioritize ingredients
  nearing their `ExpirationDate`, actively reducing food waste.
* **Allocation Engine**: Uses a specialized `MealPlanEntryAllocation` ternary relationship to track exactly which
  inventory lot (batch) was consumed for a specific meal, ensuring high-fidelity stock tracking.

### 3. Nutritional Optimization & TDEE Engine

* **Metabolic Calculation**: Utilizes the **Mifflin-St Jeor formula** to compute precise BMR and TDEE based on
  individual user metrics (`NutriUser`).
* **Goal-Oriented Analytics**: Dynamically compares daily caloric intake against user-defined goals (weight loss,
  maintenance, or gain).

### 4. Background Operations & Asynchronous Processing

* **Non-Blocking Workflow**: Uses **`Channel<T>`** and dedicated **Background Services** to handle heavy lifting—such as
  sending email notifications and generating Excel shopping lists—ensuring the main API remains responsive.
* **Automated Reporting**: Generates data-driven shopping lists that identify specific ingredient deficits based on the
  upcoming `MealPlan` requirements.

## Data Model Highlights

* **Aggregates**: The system treats `Recipe` and `MealPlan` as aggregate roots to ensure data consistency.
* **Precision Tracking**: The `MealPlanEntryAllocation` model acts as the core of the system’s traceability, linking
  planned meals directly to specific inventory items.

---

### Project Specification & Implementation Details

| Requirement                | NutriFlux Implementation                                                                                                                                                                             |
|:---------------------------|:-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| **Onion Architecture**     | Domain (entities, enums, DTOs, domain services) → Repository (generic `IRepository<T>` + `IIngredientRepository`) → Service (ETL, email) → Web (API/Mapper layers) with strict dependency inversion. |
| **Data Models**            | 8 models including `NutriUser`, `Ingredient`, `Recipe`, and ternary relation `MealPlanEntryAllocation`.                                                                                              |
| **CRUD Policy**            | Aggregate roots expose REST endpoints; internal entities managed exclusively via their Aggregate Root.                                                                                               |
| **Business Logic**         | `Smart Calorie Engine` (Mifflin-St Jeor) + `FEFO Inventory-Aware Allocation`.                                                                                                                        |
| **ETL Process**            | `IngredientEtlService` with `EtlSyncLog` audit trail.                                                                                                                                                |
| **External API**           | **OpenFoodFacts API (v2)** for barcode-based nutritional enrichment.                                                                                                                                 |
| **Async Processing**       | `Channel<T>` (producer/consumer) + `BackgroundService` for decoupled email queues.                                                                                                                   |
| **Integration**            | SMTP email (Gmail) + Excel shopping list export (ClosedXML).                                                                                                                                         |
| **Implementation Quality** | Global Exception Handling, `FluentValidation`, `IOptions<T>`, and JWT/ASP.NET Identity.                                                                                                              |

*NutryFlux demonstrates an advanced understanding of enterprise-grade software design, emphasizing scalability, data
consistency, and user-centric automation.*