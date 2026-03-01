# Database Schema Relationship Diagram

## Visual Entity Relationship Diagram

```mermaid
erDiagram
    %% =============================================
    %% ORGANIZATION HIERARCHY
    %% =============================================
    organizations ||--o{ fleets : "owns"
    organizations ||--o{ drivers : "employs"
    organizations ||--o{ geofences : "defines"
    organizations ||--o{ alert_rules : "configures"
    organizations ||--o{ system_users : "has"

    %% =============================================
    %% VEHICLE MANAGEMENT
    %% =============================================
    vehicle_makes ||--o{ vehicle_models : "produces"
    vehicle_models ||--o{ vehicles : "is_type_of"
    fleets ||--o{ vehicles : "contains"

    %% =============================================
    %% DRIVER-VEHICLE RELATIONSHIP
    %% =============================================
    drivers ||--o{ driver_vehicle_assignments : "is_assigned_to"
    vehicles ||--o{ driver_vehicle_assignments : "has_assigned"
    drivers ||--o{ trips : "drives_on"
    drivers ||--o{ fuel_transactions : "performs"
    drivers ||--o{ charging_sessions : "performs"
    drivers ||--o{ alerts : "triggers"
    drivers ||--o{ driver_behavior_events : "generates"
    drivers ||--o{ driver_safety_scores : "receives"

    %% =============================================
    %% SENSOR INFRASTRUCTURE
    %% =============================================
    sensor_types ||--o{ vehicle_sensors : "is_installed_as"
    vehicles ||--o{ vehicle_sensors : "has_installed"
    vehicle_sensors ||--o{ telemetry_readings : "produces"

    %% =============================================
    %% VEHICLE TELEMETRY
    %% =============================================
    vehicles ||--o{ telemetry_readings : "generates"
    vehicles ||--o{ gps_telemetry : "reports"
    vehicles ||--o{ engine_telemetry : "sends"
    vehicles ||--o{ fuel_telemetry : "transmits"
    vehicles ||--o{ battery_telemetry : "provides"
    vehicles ||--o{ diagnostic_trouble_codes : "emits"

    %% =============================================
    %% TRIP MANAGEMENT
    %% =============================================
    vehicles ||--o{ trips : "makes"
    trips ||--o{ trip_waypoints : "has"
    trips ||--o{ driver_behavior_events : "contains"

    %% =============================================
    %% GEOFENCING
    %% =============================================
    vehicles ||--o{ geofence_events : "triggers"
    geofences ||--o{ geofence_events : "monitors"

    %% =============================================
    %% MAINTENANCE
    %% =============================================
    maintenance_types ||--o{ maintenance_records : "categorizes"
    vehicles ||--o{ maintenance_records : "undergoes"

    %% =============================================
    %% FUEL AND ENERGY
    %% =============================================
    vehicles ||--o{ fuel_transactions : "has"
    vehicles ||--o{ charging_sessions : "has"

    %% =============================================
    %% ALERTS
    %% =============================================
    alert_rules ||--o{ alerts : "generates"
    vehicles ||--o{ alerts : "triggers"

    %% =============================================
    %% ANALYTICS
    %% =============================================
    vehicles ||--o{ vehicle_daily_statistics : "summarized_in"
    fleets ||--o{ fleet_daily_statistics : "summarized_in"

    %% =============================================
    %% ACCESS CONTROL
    %% =============================================
    system_users ||--o{ user_sessions : "has"
    system_users ||--o{ audit_logs : "performs"

    %% =============================================
    %% TABLE DEFINITIONS
    %% =============================================

    organizations {
        BIGINT organization_id PK
        VARCHAR organization_name
        VARCHAR organization_code UK
        VARCHAR industry_type
        CHAR country_code
        VARCHAR timezone
        VARCHAR contact_email
        VARCHAR contact_phone
        VARCHAR address_line1
        VARCHAR address_line2
        VARCHAR city
        VARCHAR state_province
        VARCHAR postal_code
        BOOLEAN is_active
        TIMESTAMP created_at
        TIMESTAMP updated_at
    }

    fleets {
        BIGINT fleet_id PK
        BIGINT organization_id FK
        VARCHAR fleet_name
        VARCHAR fleet_code
        VARCHAR fleet_type
        TEXT description
        VARCHAR manager_name
        VARCHAR manager_email
        VARCHAR manager_phone
        BOOLEAN is_active
        TIMESTAMP created_at
        TIMESTAMP updated_at
    }

    vehicle_makes {
        BIGINT vehicle_make_id PK
        VARCHAR make_name UK
        VARCHAR country_of_origin
        TIMESTAMP created_at
    }

    vehicle_models {
        BIGINT vehicle_model_id PK
        BIGINT vehicle_make_id FK
        VARCHAR model_name
        INTEGER model_year
        VARCHAR vehicle_type
        VARCHAR fuel_type
        NUMERIC engine_capacity_liters
        VARCHAR transmission_type
        VARCHAR drivetrain
        INTEGER seating_capacity
        NUMERIC cargo_capacity_cubic_meters
        NUMERIC gross_vehicle_weight_kg
        TIMESTAMP created_at
    }

    vehicles {
        BIGINT vehicle_id PK
        BIGINT fleet_id FK
        BIGINT vehicle_model_id FK
        VARCHAR vehicle_identification_number UK
        VARCHAR license_plate
        VARCHAR registration_number
        VARCHAR registration_country
        DATE registration_expiry_date
        DATE purchase_date
        NUMERIC purchase_price
        NUMERIC current_odometer_km
        NUMERIC current_engine_hours
        NUMERIC fuel_tank_capacity_liters
        NUMERIC battery_capacity_kwh
        VARCHAR color
        VARCHAR status
        BOOLEAN is_active
        DATE decommission_date
        TEXT decommission_reason
        TEXT notes
        TIMESTAMP created_at
        TIMESTAMP updated_at
    }

    drivers {
        BIGINT driver_id PK
        BIGINT organization_id FK
        VARCHAR driver_code
        VARCHAR first_name
        VARCHAR last_name
        DATE date_of_birth
        VARCHAR license_number
        VARCHAR license_class
        VARCHAR license_issuing_country
        DATE license_expiry_date
        VARCHAR contact_phone
        VARCHAR contact_email
        VARCHAR address_line1
        VARCHAR address_line2
        VARCHAR city
        VARCHAR state_province
        VARCHAR postal_code
        DATE hire_date
        DATE termination_date
        BOOLEAN is_active
        TEXT notes
        TIMESTAMP created_at
        TIMESTAMP updated_at
    }

    driver_vehicle_assignments {
        BIGINT assignment_id PK
        BIGINT driver_id FK
        BIGINT vehicle_id FK
        TIMESTAMP assignment_start_timestamp
        TIMESTAMP assignment_end_timestamp
        BOOLEAN is_primary_driver
        TEXT notes
        TIMESTAMP created_at
    }

    sensor_types {
        BIGINT sensor_type_id PK
        VARCHAR sensor_type_name UK
        VARCHAR sensor_category
        VARCHAR measurement_unit
        VARCHAR data_type
        NUMERIC min_value
        NUMERIC max_value
        TEXT description
        TIMESTAMP created_at
    }

    vehicle_sensors {
        BIGINT vehicle_sensor_id PK
        BIGINT vehicle_id FK
        BIGINT sensor_type_id FK
        VARCHAR sensor_serial_number
        VARCHAR sensor_manufacturer
        VARCHAR sensor_model
        DATE installation_date
        DATE calibration_date
        DATE next_calibration_date
        NUMERIC sampling_rate_hz
        BOOLEAN is_active
        DATE deactivation_date
        TEXT notes
        TIMESTAMP created_at
        TIMESTAMP updated_at
    }

    telemetry_readings {
        BIGINT telemetry_reading_id PK
        BIGINT vehicle_sensor_id FK
        TIMESTAMP reading_timestamp
        NUMERIC reading_value
        NUMERIC reading_quality_score
        BOOLEAN is_anomaly
        TEXT anomaly_reason
        TIMESTAMP created_at
    }

    gps_telemetry {
        BIGINT gps_telemetry_id PK
        BIGINT vehicle_id FK
        TIMESTAMP gps_timestamp
        NUMERIC latitude
        NUMERIC longitude
        NUMERIC altitude_meters
        NUMERIC speed_kmh
        NUMERIC heading_degrees
        NUMERIC gps_accuracy_meters
        INTEGER satellite_count
        NUMERIC odometer_km
        TIMESTAMP created_at
    }

    engine_telemetry {
        BIGINT engine_telemetry_id PK
        BIGINT vehicle_id FK
        TIMESTAMP telemetry_timestamp
        INTEGER engine_rpm
        NUMERIC engine_load_percent
        NUMERIC coolant_temperature_celsius
        NUMERIC oil_pressure_kpa
        NUMERIC oil_temperature_celsius
        NUMERIC intake_air_temperature_celsius
        NUMERIC throttle_position_percent
        NUMERIC fuel_pressure_kpa
        NUMERIC engine_runtime_hours
        TIMESTAMP created_at
    }

    fuel_telemetry {
        BIGINT fuel_telemetry_id PK
        BIGINT vehicle_id FK
        TIMESTAMP telemetry_timestamp
        NUMERIC fuel_level_liters
        NUMERIC fuel_level_percent
        NUMERIC fuel_rate_liters_per_hour
        NUMERIC instantaneous_fuel_economy_kmpl
        NUMERIC average_fuel_economy_kmpl
        NUMERIC distance_to_empty_km
        TIMESTAMP created_at
    }

    battery_telemetry {
        BIGINT battery_telemetry_id PK
        BIGINT vehicle_id FK
        TIMESTAMP telemetry_timestamp
        NUMERIC battery_charge_percent
        NUMERIC battery_voltage_volts
        NUMERIC battery_current_amps
        NUMERIC battery_temperature_celsius
        NUMERIC battery_health_percent
        NUMERIC range_remaining_km
        VARCHAR charging_status
        INTEGER estimated_time_to_full_charge_minutes
        TIMESTAMP created_at
    }

    diagnostic_trouble_codes {
        BIGINT dtc_id PK
        BIGINT vehicle_id FK
        VARCHAR dtc_code
        TEXT dtc_description
        VARCHAR dtc_severity
        TIMESTAMP occurrence_timestamp
        TIMESTAMP cleared_timestamp
        BOOLEAN is_active
        NUMERIC odometer_at_occurrence_km
        TIMESTAMP created_at
    }

    trips {
        BIGINT trip_id PK
        BIGINT vehicle_id FK
        BIGINT driver_id FK
        TIMESTAMP trip_start_timestamp
        TIMESTAMP trip_end_timestamp
        NUMERIC start_latitude
        NUMERIC start_longitude
        NUMERIC end_latitude
        NUMERIC end_longitude
        NUMERIC start_odometer_km
        NUMERIC end_odometer_km
        NUMERIC total_distance_km
        INTEGER total_duration_minutes
        NUMERIC average_speed_kmh
        NUMERIC max_speed_kmh
        INTEGER idle_time_minutes
        NUMERIC fuel_consumed_liters
        NUMERIC energy_consumed_kwh
        VARCHAR trip_purpose
        VARCHAR trip_status
        TIMESTAMP created_at
        TIMESTAMP updated_at
    }

    trip_waypoints {
        BIGINT waypoint_id PK
        BIGINT trip_id FK "UK(trip_id, waypoint_sequence)"
        TIMESTAMP waypoint_timestamp
        INTEGER waypoint_sequence "UK(trip_id, waypoint_sequence)"
        NUMERIC latitude
        NUMERIC longitude
        NUMERIC speed_kmh
        NUMERIC heading_degrees
        NUMERIC odometer_km
        TIMESTAMP created_at
    }

    geofences {
        BIGINT geofence_id PK
        BIGINT organization_id FK
        VARCHAR geofence_name
        VARCHAR geofence_type
        NUMERIC center_latitude
        NUMERIC center_longitude
        NUMERIC radius_meters
        TEXT polygon_coordinates
        TEXT description
        BOOLEAN is_active
        TIMESTAMP created_at
        TIMESTAMP updated_at
    }

    geofence_events {
        BIGINT geofence_event_id PK
        BIGINT vehicle_id FK
        BIGINT geofence_id FK
        VARCHAR event_type
        TIMESTAMP event_timestamp
        NUMERIC latitude
        NUMERIC longitude
        NUMERIC speed_kmh
        TIMESTAMP created_at
    }

    maintenance_types {
        BIGINT maintenance_type_id PK
        VARCHAR maintenance_type_name UK
        VARCHAR maintenance_category
        INTEGER typical_interval_km
        INTEGER typical_interval_months
        NUMERIC typical_cost_estimate
        TEXT description
        TIMESTAMP created_at
    }

    maintenance_records {
        BIGINT maintenance_record_id PK
        BIGINT vehicle_id FK
        BIGINT maintenance_type_id FK
        DATE scheduled_date
        DATE completed_date
        NUMERIC odometer_at_service_km
        NUMERIC engine_hours_at_service
        VARCHAR service_provider_name
        VARCHAR service_provider_contact
        NUMERIC labor_cost
        NUMERIC parts_cost
        NUMERIC total_cost
        TEXT service_description
        TEXT parts_replaced
        NUMERIC next_service_due_km
        DATE next_service_due_date
        VARCHAR status
        TIMESTAMP created_at
        TIMESTAMP updated_at
    }

    fuel_transactions {
        BIGINT fuel_transaction_id PK
        BIGINT vehicle_id FK
        BIGINT driver_id FK
        TIMESTAMP transaction_timestamp
        VARCHAR fuel_type
        NUMERIC quantity_liters
        NUMERIC price_per_liter
        NUMERIC total_cost
        NUMERIC odometer_km
        BOOLEAN is_full_tank
        VARCHAR fuel_station_name
        VARCHAR fuel_station_location
        NUMERIC latitude
        NUMERIC longitude
        VARCHAR payment_method
        VARCHAR receipt_number
        TEXT notes
        TIMESTAMP created_at
    }

    charging_sessions {
        BIGINT charging_session_id PK
        BIGINT vehicle_id FK
        BIGINT driver_id FK
        TIMESTAMP session_start_timestamp
        TIMESTAMP session_end_timestamp
        VARCHAR charging_station_name
        VARCHAR charging_station_location
        NUMERIC latitude
        NUMERIC longitude
        VARCHAR charger_type
        NUMERIC start_charge_percent
        NUMERIC end_charge_percent
        NUMERIC energy_delivered_kwh
        NUMERIC charging_rate_kw
        NUMERIC cost_per_kwh
        NUMERIC total_cost
        INTEGER session_duration_minutes
        VARCHAR payment_method
        VARCHAR receipt_number
        TEXT notes
        TIMESTAMP created_at
    }

    alert_rules {
        BIGINT alert_rule_id PK
        BIGINT organization_id FK
        VARCHAR rule_name
        VARCHAR rule_type
        VARCHAR rule_category
        TEXT rule_condition
        NUMERIC threshold_value
        VARCHAR severity_level
        TEXT description
        BOOLEAN is_active
        TIMESTAMP created_at
        TIMESTAMP updated_at
    }

    alerts {
        BIGINT alert_id PK
        BIGINT alert_rule_id FK
        BIGINT vehicle_id FK
        BIGINT driver_id FK
        TIMESTAMP alert_timestamp
        VARCHAR severity_level
        TEXT alert_message
        TEXT alert_details
        NUMERIC latitude
        NUMERIC longitude
        NUMERIC odometer_km
        BOOLEAN is_acknowledged
        VARCHAR acknowledged_by
        TIMESTAMP acknowledged_at
        TEXT resolution_notes
        TIMESTAMP created_at
    }

    driver_behavior_events {
        BIGINT behavior_event_id PK
        BIGINT trip_id FK
        BIGINT driver_id FK
        TIMESTAMP event_timestamp
        VARCHAR event_type
        VARCHAR severity_level
        NUMERIC latitude
        NUMERIC longitude
        NUMERIC speed_kmh
        NUMERIC acceleration_g
        INTEGER event_duration_seconds
        TEXT event_details
        TIMESTAMP created_at
    }

    driver_safety_scores {
        BIGINT safety_score_id PK
        BIGINT driver_id FK
        DATE evaluation_period_start
        DATE evaluation_period_end
        INTEGER total_trips
        NUMERIC total_distance_km
        NUMERIC total_duration_hours
        INTEGER harsh_acceleration_count
        INTEGER harsh_braking_count
        INTEGER harsh_cornering_count
        INTEGER speeding_count
        INTEGER idling_minutes
        NUMERIC overall_score
        NUMERIC acceleration_score
        NUMERIC braking_score
        NUMERIC cornering_score
        NUMERIC speeding_score
        NUMERIC efficiency_score
        TIMESTAMP created_at
    }

    vehicle_daily_statistics {
        BIGINT statistic_id PK
        BIGINT vehicle_id FK
        DATE statistic_date
        INTEGER total_trips
        NUMERIC total_distance_km
        INTEGER total_duration_minutes
        INTEGER total_idle_time_minutes
        NUMERIC total_fuel_consumed_liters
        NUMERIC total_energy_consumed_kwh
        NUMERIC average_speed_kmh
        NUMERIC max_speed_kmh
        NUMERIC average_fuel_economy_kmpl
        NUMERIC engine_runtime_hours
        INTEGER alert_count
        INTEGER dtc_count
        TIMESTAMP created_at
    }

    fleet_daily_statistics {
        BIGINT statistic_id PK
        BIGINT fleet_id FK
        DATE statistic_date
        INTEGER active_vehicle_count
        INTEGER total_trips
        NUMERIC total_distance_km
        NUMERIC total_duration_hours
        NUMERIC total_fuel_consumed_liters
        NUMERIC total_energy_consumed_kwh
        NUMERIC average_fleet_utilization_percent
        NUMERIC average_fuel_economy_kmpl
        NUMERIC total_maintenance_cost
        NUMERIC total_fuel_cost
        INTEGER total_alert_count
        TIMESTAMP created_at
    }

    system_users {
        BIGINT user_id PK
        BIGINT organization_id FK
        VARCHAR username UK
        VARCHAR email UK
        VARCHAR password_hash
        VARCHAR first_name
        VARCHAR last_name
        VARCHAR role
        VARCHAR contact_phone
        BOOLEAN is_active
        TIMESTAMP last_login_timestamp
        INTEGER failed_login_attempts
        TIMESTAMP account_locked_until
        TIMESTAMP password_last_changed
        TIMESTAMP created_at
        TIMESTAMP updated_at
    }

    user_sessions {
        BIGINT session_id PK
        BIGINT user_id FK
        VARCHAR session_token UK
        TIMESTAMP login_timestamp
        TIMESTAMP logout_timestamp
        VARCHAR ip_address
        TEXT user_agent
        BOOLEAN is_active
        TIMESTAMP created_at
    }

    audit_logs {
        BIGINT audit_log_id PK
        BIGINT user_id FK
        VARCHAR action_type
        TIMESTAMP action_timestamp
        VARCHAR entity_type
        BIGINT entity_id
        TEXT action_description
        TEXT old_values
        TEXT new_values
        VARCHAR ip_address
        TEXT user_agent
        VARCHAR status
        TEXT error_message
        TIMESTAMP created_at
    }
```

---

## Simplified Hierarchy Diagram

```
organizations (Companies)
├── fleets (Vehicle Groups)
│   ├── vehicles (Individual Vehicles)
│   │   ├── vehicle_sensors (Installed Sensors)
│   │   │   └── telemetry_readings (Raw Sensor Data)
│   │   ├── gps_telemetry (Location Data)
│   │   ├── engine_telemetry (Engine Data)
│   │   ├── fuel_telemetry (Fuel Data)
│   │   ├── battery_telemetry (EV Battery Data)
│   │   ├── diagnostic_trouble_codes (Error Codes)
│   │   ├── trips (Journeys)
│   │   │   ├── trip_waypoints (Route Points)
│   │   │   └── driver_behavior_events (Driving Events)
│   │   ├── maintenance_records (Service History)
│   │   ├── fuel_transactions (Refueling)
│   │   ├── charging_sessions (EV Charging)
│   │   ├── geofence_events (Area Entry/Exit)
│   │   ├── alerts (Triggered Alerts)
│   │   └── vehicle_daily_statistics (Daily Summary)
│   └── fleet_daily_statistics (Fleet Summary)
├── drivers (Personnel)
│   ├── driver_vehicle_assignments (Vehicle Assignments)
│   ├── trips (Trips Driven)
│   ├── driver_behavior_events (Driving Events)
│   └── driver_safety_scores (Performance Scores)
├── geofences (Virtual Boundaries)
│   └── geofence_events (Boundary Crossings)
├── alert_rules (Alert Configurations)
│   └── alerts (Triggered Alerts)
└── system_users (Application Users)
    ├── user_sessions (Login Sessions)
    └── audit_logs (Action History)

Reference Data:
├── vehicle_makes (Manufacturers)
│   └── vehicle_models (Model Specifications)
├── sensor_types (Sensor Catalog)
└── maintenance_types (Service Types)
```

---

## Data Flow Diagram - Real-Time Telemetry

```
┌─────────────────────────────────────────────────────────┐
│                    PHYSICAL VEHICLE                      │
│  (Sensors: GPS, Engine, Fuel, Battery, OBD-II, etc.)   │
└──────────────────────┬──────────────────────────────────┘
                       │ Transmits Data
                       ▼
┌─────────────────────────────────────────────────────────┐
│              TELEMETRY COLLECTION SYSTEM                 │
└──────────────────────┬──────────────────────────────────┘
                       │ Stores in Database
           ┌───────────┴───────────┐
           │                       │
           ▼                       ▼
    ┌─────────────┐        ┌─────────────────┐
    │ gps_telemetry│        │ engine_telemetry│
    └─────────────┘        └─────────────────┘
           │                       │
           ▼                       ▼
    ┌─────────────┐        ┌─────────────────┐
    │fuel_telemetry│       │battery_telemetry│
    └─────────────┘        └─────────────────┘
           │                       │
           ▼                       ▼
    ┌─────────────────────────────────┐
    │  diagnostic_trouble_codes       │
    └─────────────────────────────────┘
                   │
                   ▼
    ┌─────────────────────────────────┐
    │         ALERT ENGINE             │
    │   (Checks alert_rules)          │
    └─────────────────────────────────┘
                   │
                   ▼
    ┌─────────────────────────────────┐
    │      alerts (Triggered)          │
    └─────────────────────────────────┘
                   │
                   ▼
    ┌─────────────────────────────────┐
    │    NOTIFICATION SYSTEM           │
    │ (Email, SMS, Dashboard)         │
    └─────────────────────────────────┘
```

---

## Trip Lifecycle Diagram

```
START TRIP
    │
    ▼
┌─────────────────────┐
│  CREATE: trips      │ ◄─── driver_id, vehicle_id, start_time
└──────────┬──────────┘
           │
           │ During Trip (Every second):
           ├─► gps_telemetry (location updates)
           ├─► engine_telemetry (engine metrics)
           ├─► fuel_telemetry (fuel consumption)
           ├─► trip_waypoints (route points)
           │
           │ Events Detected:
           ├─► driver_behavior_events (harsh braking, etc.)
           ├─► geofence_events (boundary crossings)
           └─► alerts (speeding, etc.)
           │
END TRIP   │
    │      ▼
    │  ┌─────────────────────┐
    └─►│  UPDATE: trips      │ ◄─── end_time, totals calculated
       └──────────┬──────────┘
                  │
       End of Day │
                  ▼
       ┌──────────────────────────┐
       │vehicle_daily_statistics  │ ◄─── Daily aggregation
       └──────────────────────────┘
                  │
                  ▼
       ┌──────────────────────────┐
       │fleet_daily_statistics    │ ◄─── Fleet-wide aggregation
       └──────────────────────────┘
```

---

## Maintenance Workflow Diagram

```
┌──────────────────────┐
│ maintenance_types    │ ◄─── "Oil Change", "Tire Rotation"
│  (Service Catalog)   │
└──────────┬───────────┘
           │
           ▼
┌──────────────────────┐
│ CREATE:              │
│ maintenance_records  │ ◄─── scheduled_date, vehicle_id
│ status: "scheduled"  │
└──────────┬───────────┘
           │
           │ Service Performed
           ▼
┌──────────────────────┐
│ UPDATE:              │
│ maintenance_records  │ ◄─── completed_date, costs, parts
│ status: "completed"  │
└──────────┬───────────┘
           │
           │ Calculate Next Service
           ▼
┌──────────────────────┐
│ next_service_due_km  │
│ next_service_due_date│
└──────────────────────┘
           │
           │ When Due
           ▼
┌──────────────────────┐
│  CREATE: alerts      │ ◄─── "Maintenance Due"
└──────────────────────┘
```

---

## Key Relationship Types

### One-to-Many (Parent → Children)
- `organizations` → `fleets` (One company has many fleets)
- `fleets` → `vehicles` (One fleet contains many vehicles)
- `vehicles` → `trips` (One vehicle makes many trips)
- `vehicles` → `gps_telemetry` (One vehicle generates many GPS readings)
- `trips` → `trip_waypoints` (One trip has many waypoints)

### Many-to-Many (Through Junction Table)
- `drivers` ↔ `vehicles` via `driver_vehicle_assignments`
  - A driver can be assigned to multiple vehicles over time
  - A vehicle can have multiple drivers assigned to it

### Lookup/Reference Tables
- `vehicle_makes` (Referenced by `vehicle_models`)
- `vehicle_models` (Referenced by `vehicles`)
- `sensor_types` (Referenced by `vehicle_sensors`)
- `maintenance_types` (Referenced by `maintenance_records`)

### Time-Series Tables (High Volume)
- `telemetry_readings` (Millions of rows - every sensor reading)
- `gps_telemetry` (Millions of rows - GPS updates every second)
- `engine_telemetry` (Millions of rows - engine metrics every second)
- `fuel_telemetry` (High volume - fuel consumption tracking)
- `battery_telemetry` (High volume - EV battery monitoring)

### Aggregation Tables (Pre-computed)
- `vehicle_daily_statistics` (One row per vehicle per day)
- `fleet_daily_statistics` (One row per fleet per day)
- `driver_safety_scores` (One row per driver per evaluation period)

---

## Legend

- **PK** = Primary Key (Unique identifier for each row)
- **FK** = Foreign Key (Links to another table)
- **UK** = Unique Key (Must be unique, but not the primary identifier)
- **||--o{** = One-to-Many relationship
- **}o--o{** = Many-to-Many relationship
- **NUMERIC(x,y)** = Number with x total digits, y decimal places
- **VARCHAR(x)** = Text up to x characters
- **TEXT** = Unlimited text
- **BOOLEAN** = True/False
- **TIMESTAMP** = Date and time
- **DATE** = Date only
- **INTEGER** = Whole number
