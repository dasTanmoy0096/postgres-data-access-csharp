-- =============================================================================
-- Cross-Platform Fleet Telemetry & Analytics System - Initial Database Schema
-- =============================================================================
-- Version: 1.0.1
-- Standard: ISO/IEC 9075:2023 (SQL:2023)
-- Database: PostgreSQL 18.1
-- Created: 2026-02-11
-- Description: Comprehensive schema for fleet telemetry data collection,
--              processing, and analytics across multiple organizations,
--              fleets, vehicles, sensors, and operational contexts.
-- =============================================================================

-- =============================================================================
-- ORGANIZATION AND FLEET MANAGEMENT
-- =============================================================================

-- Organizations: Top-level entities that own and manage fleets
CREATE TABLE organizations (
    organization_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    organization_name VARCHAR(255) NOT NULL,
    organization_code VARCHAR(50) NOT NULL UNIQUE,
    industry_type VARCHAR(100),
    country_code CHAR(2),
    timezone VARCHAR(50) NOT NULL DEFAULT 'UTC',
    contact_email VARCHAR(255),
    contact_phone VARCHAR(50),
    address_line1 VARCHAR(255),
    address_line2 VARCHAR(255),
    city VARCHAR(100),
    state_province VARCHAR(100),
    postal_code VARCHAR(20),
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    created_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    updated_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC')
);

-- Fleets: Logical groupings of vehicles within an organization
CREATE TABLE fleets (
    fleet_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    organization_id BIGINT NOT NULL,
    fleet_name VARCHAR(255) NOT NULL,
    fleet_code VARCHAR(50) NOT NULL,
    fleet_type VARCHAR(50),
    description TEXT,
    manager_name VARCHAR(255),
    manager_email VARCHAR(255),
    manager_phone VARCHAR(50),
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    created_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    updated_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    FOREIGN KEY (organization_id) REFERENCES organizations (organization_id) ON DELETE CASCADE,
    UNIQUE (organization_id, fleet_code)
);

-- =============================================================================
-- VEHICLE MANAGEMENT
-- =============================================================================

-- Vehicle Makes: Manufacturers of vehicles
CREATE TABLE vehicle_makes (
    vehicle_make_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    make_name VARCHAR(100) NOT NULL UNIQUE,
    country_of_origin VARCHAR(100),
    created_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC')
);

-- Vehicle Models: Specific models produced by manufacturers
CREATE TABLE vehicle_models (
    vehicle_model_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    vehicle_make_id BIGINT NOT NULL,
    model_name VARCHAR(100) NOT NULL,
    model_year INTEGER NOT NULL,
    vehicle_type VARCHAR(50) NOT NULL,
    fuel_type VARCHAR(50),
    engine_capacity_liters NUMERIC(5, 2),
    transmission_type VARCHAR(50),
    drivetrain VARCHAR(50),
    seating_capacity INTEGER,
    cargo_capacity_cubic_meters NUMERIC(8, 2),
    gross_vehicle_weight_kg NUMERIC(10, 2),
    created_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    FOREIGN KEY (vehicle_make_id) REFERENCES vehicle_makes (vehicle_make_id) ON DELETE RESTRICT,
    UNIQUE (vehicle_make_id, model_name, model_year)
);

-- Vehicles: Individual vehicle instances in the fleet
CREATE TABLE vehicles (
    vehicle_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    fleet_id BIGINT NOT NULL,
    vehicle_model_id BIGINT NOT NULL,
    vehicle_identification_number VARCHAR(17) NOT NULL UNIQUE,
    license_plate VARCHAR(50),
    registration_number VARCHAR(50),
    registration_country VARCHAR(100),
    registration_expiry_date DATE,
    purchase_date DATE,
    purchase_price NUMERIC(15, 2),
    current_odometer_km NUMERIC(12, 2) NOT NULL DEFAULT 0,
    current_engine_hours NUMERIC(10, 2) NOT NULL DEFAULT 0,
    fuel_tank_capacity_liters NUMERIC(8, 2),
    battery_capacity_kwh NUMERIC(8, 2),
    color VARCHAR(50),
    status VARCHAR(50) NOT NULL DEFAULT 'active',
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    decommission_date DATE,
    decommission_reason TEXT,
    notes TEXT,
    created_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    updated_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    FOREIGN KEY (fleet_id) REFERENCES fleets (fleet_id) ON DELETE CASCADE,
    FOREIGN KEY (vehicle_model_id) REFERENCES vehicle_models (vehicle_model_id) ON DELETE RESTRICT
);

-- =============================================================================
-- DRIVER MANAGEMENT
-- =============================================================================

-- Drivers: Personnel authorized to operate vehicles
CREATE TABLE drivers (
    driver_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    organization_id BIGINT NOT NULL,
    driver_code VARCHAR(50) NOT NULL,
    first_name VARCHAR(100) NOT NULL,
    last_name VARCHAR(100) NOT NULL,
    date_of_birth DATE,
    license_number VARCHAR(50) NOT NULL,
    license_class VARCHAR(50),
    license_issuing_country VARCHAR(100),
    license_expiry_date DATE,
    contact_phone VARCHAR(50),
    contact_email VARCHAR(255),
    address_line1 VARCHAR(255),
    address_line2 VARCHAR(255),
    city VARCHAR(100),
    state_province VARCHAR(100),
    postal_code VARCHAR(20),
    hire_date DATE,
    termination_date DATE,
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    notes TEXT,
    created_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    updated_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    FOREIGN KEY (organization_id) REFERENCES organizations (organization_id) ON DELETE CASCADE,
    UNIQUE (organization_id, driver_code)
);

-- Driver Vehicle Assignments: Links drivers to vehicles
CREATE TABLE driver_vehicle_assignments (
    assignment_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    driver_id BIGINT NOT NULL,
    vehicle_id BIGINT NOT NULL,
    assignment_start_timestamp TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    assignment_end_timestamp TIMESTAMP,
    is_primary_driver BOOLEAN NOT NULL DEFAULT FALSE,
    notes TEXT,
    created_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    FOREIGN KEY (driver_id) REFERENCES drivers (driver_id) ON DELETE CASCADE,
    FOREIGN KEY (vehicle_id) REFERENCES vehicles (vehicle_id) ON DELETE CASCADE
);

-- =============================================================================
-- SENSOR AND TELEMETRY CONFIGURATION
-- =============================================================================

-- Sensor Types: Categories of sensors that can be installed
CREATE TABLE sensor_types (
    sensor_type_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    sensor_type_name VARCHAR(100) NOT NULL UNIQUE,
    sensor_category VARCHAR(50) NOT NULL,
    measurement_unit VARCHAR(50),
    data_type VARCHAR(50) NOT NULL,
    min_value NUMERIC(20, 6),
    max_value NUMERIC(20, 6),
    description TEXT,
    created_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC')
);

-- Vehicle Sensors: Actual sensor instances installed on vehicles
CREATE TABLE vehicle_sensors (
    vehicle_sensor_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    vehicle_id BIGINT NOT NULL,
    sensor_type_id BIGINT NOT NULL,
    sensor_serial_number VARCHAR(100),
    sensor_manufacturer VARCHAR(100),
    sensor_model VARCHAR(100),
    installation_date DATE,
    calibration_date DATE,
    next_calibration_date DATE,
    sampling_rate_hz NUMERIC(10, 2),
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    deactivation_date DATE,
    notes TEXT,
    created_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    updated_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    FOREIGN KEY (vehicle_id) REFERENCES vehicles (vehicle_id) ON DELETE CASCADE,
    FOREIGN KEY (sensor_type_id) REFERENCES sensor_types (sensor_type_id) ON DELETE RESTRICT
);

-- =============================================================================
-- TELEMETRY DATA (Time-Series Core)
-- =============================================================================

-- Telemetry Readings: Raw sensor data collected from vehicles
CREATE TABLE telemetry_readings (
    telemetry_reading_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    vehicle_sensor_id BIGINT NOT NULL,
    reading_timestamp TIMESTAMP NOT NULL,
    reading_value NUMERIC(20, 6) NOT NULL,
    reading_quality_score NUMERIC(3, 2),
    is_anomaly BOOLEAN NOT NULL DEFAULT FALSE,
    anomaly_reason TEXT,
    created_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    FOREIGN KEY (vehicle_sensor_id) REFERENCES vehicle_sensors (vehicle_sensor_id) ON DELETE CASCADE
);

-- GPS Telemetry: Geolocation and movement data
CREATE TABLE gps_telemetry (
    gps_telemetry_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    vehicle_id BIGINT NOT NULL,
    gps_timestamp TIMESTAMP NOT NULL,
    latitude NUMERIC(10, 8) NOT NULL,
    longitude NUMERIC(11, 8) NOT NULL,
    altitude_meters NUMERIC(8, 2),
    speed_kmh NUMERIC(6, 2),
    heading_degrees NUMERIC(5, 2),
    gps_accuracy_meters NUMERIC(6, 2),
    satellite_count INTEGER,
    odometer_km NUMERIC(12, 2),
    created_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    FOREIGN KEY (vehicle_id) REFERENCES vehicles (vehicle_id) ON DELETE CASCADE
);

-- Engine Telemetry: Engine-specific metrics
CREATE TABLE engine_telemetry (
    engine_telemetry_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    vehicle_id BIGINT NOT NULL,
    telemetry_timestamp TIMESTAMP NOT NULL,
    engine_rpm INTEGER,
    engine_load_percent NUMERIC(5, 2),
    coolant_temperature_celsius NUMERIC(5, 2),
    oil_pressure_kpa NUMERIC(6, 2),
    oil_temperature_celsius NUMERIC(5, 2),
    intake_air_temperature_celsius NUMERIC(5, 2),
    throttle_position_percent NUMERIC(5, 2),
    fuel_pressure_kpa NUMERIC(6, 2),
    engine_runtime_hours NUMERIC(10, 2),
    created_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    FOREIGN KEY (vehicle_id) REFERENCES vehicles (vehicle_id) ON DELETE CASCADE
);

-- Fuel Telemetry: Fuel consumption and efficiency metrics
CREATE TABLE fuel_telemetry (
    fuel_telemetry_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    vehicle_id BIGINT NOT NULL,
    telemetry_timestamp TIMESTAMP NOT NULL,
    fuel_level_liters NUMERIC(8, 2),
    fuel_level_percent NUMERIC(5, 2),
    fuel_rate_liters_per_hour NUMERIC(8, 2),
    instantaneous_fuel_economy_kmpl NUMERIC(6, 2),
    average_fuel_economy_kmpl NUMERIC(6, 2),
    distance_to_empty_km NUMERIC(8, 2),
    created_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    FOREIGN KEY (vehicle_id) REFERENCES vehicles (vehicle_id) ON DELETE CASCADE
);

-- Battery Telemetry: Electric vehicle battery metrics
CREATE TABLE battery_telemetry (
    battery_telemetry_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    vehicle_id BIGINT NOT NULL,
    telemetry_timestamp TIMESTAMP NOT NULL,
    battery_charge_percent NUMERIC(5, 2),
    battery_voltage_volts NUMERIC(6, 2),
    battery_current_amps NUMERIC(8, 2),
    battery_temperature_celsius NUMERIC(5, 2),
    battery_health_percent NUMERIC(5, 2),
    range_remaining_km NUMERIC(8, 2),
    charging_status VARCHAR(50),
    estimated_time_to_full_charge_minutes INTEGER,
    created_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    FOREIGN KEY (vehicle_id) REFERENCES vehicles (vehicle_id) ON DELETE CASCADE
);

-- Diagnostic Trouble Codes: OBD-II error codes
CREATE TABLE diagnostic_trouble_codes (
    dtc_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    vehicle_id BIGINT NOT NULL,
    dtc_code VARCHAR(10) NOT NULL,
    dtc_description TEXT,
    dtc_severity VARCHAR(50),
    occurrence_timestamp TIMESTAMP NOT NULL,
    cleared_timestamp TIMESTAMP,
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    odometer_at_occurrence_km NUMERIC(12, 2),
    created_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    FOREIGN KEY (vehicle_id) REFERENCES vehicles (vehicle_id) ON DELETE CASCADE
);

-- =============================================================================
-- TRIP AND JOURNEY MANAGEMENT
-- =============================================================================

-- Trips: Complete journeys from start to end
CREATE TABLE trips (
    trip_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    vehicle_id BIGINT NOT NULL,
    driver_id BIGINT,
    trip_start_timestamp TIMESTAMP NOT NULL,
    trip_end_timestamp TIMESTAMP,
    start_latitude NUMERIC(10, 8),
    start_longitude NUMERIC(11, 8),
    end_latitude NUMERIC(10, 8),
    end_longitude NUMERIC(11, 8),
    start_odometer_km NUMERIC(12, 2),
    end_odometer_km NUMERIC(12, 2),
    total_distance_km NUMERIC(10, 2),
    total_duration_minutes INTEGER,
    average_speed_kmh NUMERIC(6, 2),
    max_speed_kmh NUMERIC(6, 2),
    idle_time_minutes INTEGER,
    fuel_consumed_liters NUMERIC(8, 2),
    energy_consumed_kwh NUMERIC(8, 2),
    trip_purpose VARCHAR(100),
    trip_status VARCHAR(50) NOT NULL DEFAULT 'in_progress',
    created_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    updated_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    FOREIGN KEY (vehicle_id) REFERENCES vehicles (vehicle_id) ON DELETE CASCADE,
    FOREIGN KEY (driver_id) REFERENCES drivers (driver_id) ON DELETE SET NULL
);

-- Trip Waypoints: Intermediate points during a trip
CREATE TABLE trip_waypoints (
    waypoint_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    trip_id BIGINT NOT NULL,
    waypoint_timestamp TIMESTAMP NOT NULL,
    waypoint_sequence INTEGER NOT NULL,
    latitude NUMERIC(10, 8) NOT NULL,
    longitude NUMERIC(11, 8) NOT NULL,
    speed_kmh NUMERIC(6, 2),
    heading_degrees NUMERIC(5, 2),
    odometer_km NUMERIC(12, 2),
    created_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    FOREIGN KEY (trip_id) REFERENCES trips (trip_id) ON DELETE CASCADE,
    UNIQUE (trip_id, waypoint_sequence)
);

-- Geofences: Virtual geographic boundaries
CREATE TABLE geofences (
    geofence_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    organization_id BIGINT NOT NULL,
    geofence_name VARCHAR(255) NOT NULL,
    geofence_type VARCHAR(50) NOT NULL,
    center_latitude NUMERIC(10, 8),
    center_longitude NUMERIC(11, 8),
    radius_meters NUMERIC(10, 2),
    polygon_coordinates TEXT,
    description TEXT,
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    created_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    updated_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    FOREIGN KEY (organization_id) REFERENCES organizations (organization_id) ON DELETE CASCADE
);

-- Geofence Events: Vehicle entry/exit from geofenced areas
CREATE TABLE geofence_events (
    geofence_event_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    vehicle_id BIGINT NOT NULL,
    geofence_id BIGINT NOT NULL,
    event_type VARCHAR(50) NOT NULL,
    event_timestamp TIMESTAMP NOT NULL,
    latitude NUMERIC(10, 8) NOT NULL,
    longitude NUMERIC(11, 8) NOT NULL,
    speed_kmh NUMERIC(6, 2),
    created_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    FOREIGN KEY (vehicle_id) REFERENCES vehicles (vehicle_id) ON DELETE CASCADE,
    FOREIGN KEY (geofence_id) REFERENCES geofences (geofence_id) ON DELETE CASCADE
);

-- =============================================================================
-- MAINTENANCE AND SERVICE MANAGEMENT
-- =============================================================================

-- Maintenance Types: Categories of maintenance activities
CREATE TABLE maintenance_types (
    maintenance_type_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    maintenance_type_name VARCHAR(100) NOT NULL UNIQUE,
    maintenance_category VARCHAR(50) NOT NULL,
    typical_interval_km INTEGER,
    typical_interval_months INTEGER,
    typical_cost_estimate NUMERIC(10, 2),
    description TEXT,
    created_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC')
);

-- Maintenance Records: Service history for vehicles
CREATE TABLE maintenance_records (
    maintenance_record_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    vehicle_id BIGINT NOT NULL,
    maintenance_type_id BIGINT NOT NULL,
    scheduled_date DATE,
    completed_date DATE,
    odometer_at_service_km NUMERIC(12, 2),
    engine_hours_at_service NUMERIC(10, 2),
    service_provider_name VARCHAR(255),
    service_provider_contact VARCHAR(255),
    labor_cost NUMERIC(10, 2),
    parts_cost NUMERIC(10, 2),
    total_cost NUMERIC(10, 2),
    service_description TEXT,
    parts_replaced TEXT,
    next_service_due_km NUMERIC(12, 2),
    next_service_due_date DATE,
    status VARCHAR(50) NOT NULL DEFAULT 'scheduled',
    created_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    updated_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    FOREIGN KEY (vehicle_id) REFERENCES vehicles (vehicle_id) ON DELETE CASCADE,
    FOREIGN KEY (maintenance_type_id) REFERENCES maintenance_types (maintenance_type_id) ON DELETE RESTRICT
);

-- =============================================================================
-- FUEL AND ENERGY MANAGEMENT
-- =============================================================================

-- Fuel Transactions: Refueling events
CREATE TABLE fuel_transactions (
    fuel_transaction_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    vehicle_id BIGINT NOT NULL,
    driver_id BIGINT,
    transaction_timestamp TIMESTAMP NOT NULL,
    fuel_type VARCHAR(50) NOT NULL,
    quantity_liters NUMERIC(8, 2) NOT NULL,
    price_per_liter NUMERIC(8, 4),
    total_cost NUMERIC(10, 2),
    odometer_km NUMERIC(12, 2),
    is_full_tank BOOLEAN NOT NULL DEFAULT FALSE,
    fuel_station_name VARCHAR(255),
    fuel_station_location VARCHAR(255),
    latitude NUMERIC(10, 8),
    longitude NUMERIC(11, 8),
    payment_method VARCHAR(50),
    receipt_number VARCHAR(100),
    notes TEXT,
    created_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    FOREIGN KEY (vehicle_id) REFERENCES vehicles (vehicle_id) ON DELETE CASCADE,
    FOREIGN KEY (driver_id) REFERENCES drivers (driver_id) ON DELETE SET NULL
);

-- Charging Sessions: EV charging events
CREATE TABLE charging_sessions (
    charging_session_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    vehicle_id BIGINT NOT NULL,
    driver_id BIGINT,
    session_start_timestamp TIMESTAMP NOT NULL,
    session_end_timestamp TIMESTAMP,
    charging_station_name VARCHAR(255),
    charging_station_location VARCHAR(255),
    latitude NUMERIC(10, 8),
    longitude NUMERIC(11, 8),
    charger_type VARCHAR(50),
    start_charge_percent NUMERIC(5, 2),
    end_charge_percent NUMERIC(5, 2),
    energy_delivered_kwh NUMERIC(8, 2),
    charging_rate_kw NUMERIC(6, 2),
    cost_per_kwh NUMERIC(8, 4),
    total_cost NUMERIC(10, 2),
    session_duration_minutes INTEGER,
    payment_method VARCHAR(50),
    receipt_number VARCHAR(100),
    notes TEXT,
    created_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    FOREIGN KEY (vehicle_id) REFERENCES vehicles (vehicle_id) ON DELETE CASCADE,
    FOREIGN KEY (driver_id) REFERENCES drivers (driver_id) ON DELETE SET NULL
);

-- =============================================================================
-- ALERTS AND NOTIFICATIONS
-- =============================================================================

-- Alert Rules: Configurable conditions for alerts
CREATE TABLE alert_rules (
    alert_rule_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    organization_id BIGINT NOT NULL,
    rule_name VARCHAR(255) NOT NULL,
    rule_type VARCHAR(50) NOT NULL,
    rule_category VARCHAR(50) NOT NULL,
    rule_condition TEXT NOT NULL,
    threshold_value NUMERIC(20, 6),
    severity_level VARCHAR(50) NOT NULL,
    description TEXT,
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    created_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    updated_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    FOREIGN KEY (organization_id) REFERENCES organizations (organization_id) ON DELETE CASCADE
);

-- Alerts: Triggered alert instances
CREATE TABLE alerts (
    alert_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    alert_rule_id BIGINT NOT NULL,
    vehicle_id BIGINT NOT NULL,
    driver_id BIGINT,
    alert_timestamp TIMESTAMP NOT NULL,
    severity_level VARCHAR(50) NOT NULL,
    alert_message TEXT NOT NULL,
    alert_details TEXT,
    latitude NUMERIC(10, 8),
    longitude NUMERIC(11, 8),
    odometer_km NUMERIC(12, 2),
    is_acknowledged BOOLEAN NOT NULL DEFAULT FALSE,
    acknowledged_by VARCHAR(255),
    acknowledged_at TIMESTAMP,
    resolution_notes TEXT,
    created_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    FOREIGN KEY (alert_rule_id) REFERENCES alert_rules (alert_rule_id) ON DELETE CASCADE,
    FOREIGN KEY (vehicle_id) REFERENCES vehicles (vehicle_id) ON DELETE CASCADE,
    FOREIGN KEY (driver_id) REFERENCES drivers (driver_id) ON DELETE SET NULL
);

-- =============================================================================
-- DRIVER BEHAVIOR AND SCORING
-- =============================================================================

-- Driver Behavior Events: Specific driving incidents
CREATE TABLE driver_behavior_events (
    behavior_event_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    trip_id BIGINT NOT NULL,
    driver_id BIGINT NOT NULL,
    event_timestamp TIMESTAMP NOT NULL,
    event_type VARCHAR(50) NOT NULL,
    severity_level VARCHAR(50) NOT NULL,
    latitude NUMERIC(10, 8),
    longitude NUMERIC(11, 8),
    speed_kmh NUMERIC(6, 2),
    acceleration_g NUMERIC(5, 3),
    event_duration_seconds INTEGER,
    event_details TEXT,
    created_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    FOREIGN KEY (trip_id) REFERENCES trips (trip_id) ON DELETE CASCADE,
    FOREIGN KEY (driver_id) REFERENCES drivers (driver_id) ON DELETE CASCADE
);

-- Driver Safety Scores: Aggregated driver performance metrics
CREATE TABLE driver_safety_scores (
    safety_score_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    driver_id BIGINT NOT NULL,
    evaluation_period_start DATE NOT NULL,
    evaluation_period_end DATE NOT NULL,
    total_trips INTEGER NOT NULL DEFAULT 0,
    total_distance_km NUMERIC(12, 2) NOT NULL DEFAULT 0,
    total_duration_hours NUMERIC(10, 2) NOT NULL DEFAULT 0,
    harsh_acceleration_count INTEGER NOT NULL DEFAULT 0,
    harsh_braking_count INTEGER NOT NULL DEFAULT 0,
    harsh_cornering_count INTEGER NOT NULL DEFAULT 0,
    speeding_count INTEGER NOT NULL DEFAULT 0,
    idling_minutes INTEGER NOT NULL DEFAULT 0,
    overall_score NUMERIC(5, 2) NOT NULL,
    acceleration_score NUMERIC(5, 2),
    braking_score NUMERIC(5, 2),
    cornering_score NUMERIC(5, 2),
    speeding_score NUMERIC(5, 2),
    efficiency_score NUMERIC(5, 2),
    created_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    FOREIGN KEY (driver_id) REFERENCES drivers (driver_id) ON DELETE CASCADE
);

-- =============================================================================
-- ANALYTICS AND AGGREGATIONS
-- =============================================================================

-- Vehicle Daily Statistics: Daily aggregated vehicle metrics
CREATE TABLE vehicle_daily_statistics (
    statistic_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    vehicle_id BIGINT NOT NULL,
    statistic_date DATE NOT NULL,
    total_trips INTEGER NOT NULL DEFAULT 0,
    total_distance_km NUMERIC(10, 2) NOT NULL DEFAULT 0,
    total_duration_minutes INTEGER NOT NULL DEFAULT 0,
    total_idle_time_minutes INTEGER NOT NULL DEFAULT 0,
    total_fuel_consumed_liters NUMERIC(8, 2),
    total_energy_consumed_kwh NUMERIC(8, 2),
    average_speed_kmh NUMERIC(6, 2),
    max_speed_kmh NUMERIC(6, 2),
    average_fuel_economy_kmpl NUMERIC(6, 2),
    engine_runtime_hours NUMERIC(8, 2),
    alert_count INTEGER NOT NULL DEFAULT 0,
    dtc_count INTEGER NOT NULL DEFAULT 0,
    created_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    FOREIGN KEY (vehicle_id) REFERENCES vehicles (vehicle_id) ON DELETE CASCADE,
    UNIQUE (vehicle_id, statistic_date)
);

-- Fleet Daily Statistics: Daily aggregated fleet metrics
CREATE TABLE fleet_daily_statistics (
    statistic_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    fleet_id BIGINT NOT NULL,
    statistic_date DATE NOT NULL,
    active_vehicle_count INTEGER NOT NULL DEFAULT 0,
    total_trips INTEGER NOT NULL DEFAULT 0,
    total_distance_km NUMERIC(12, 2) NOT NULL DEFAULT 0,
    total_duration_hours NUMERIC(10, 2) NOT NULL DEFAULT 0,
    total_fuel_consumed_liters NUMERIC(10, 2),
    total_energy_consumed_kwh NUMERIC(10, 2),
    average_fleet_utilization_percent NUMERIC(5, 2),
    average_fuel_economy_kmpl NUMERIC(6, 2),
    total_maintenance_cost NUMERIC(12, 2),
    total_fuel_cost NUMERIC(12, 2),
    total_alert_count INTEGER NOT NULL DEFAULT 0,
    created_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    FOREIGN KEY (fleet_id) REFERENCES fleets (fleet_id) ON DELETE CASCADE,
    UNIQUE (fleet_id, statistic_date)
);

-- =============================================================================
-- SYSTEM USERS AND ACCESS CONTROL
-- =============================================================================

-- System Users: Application users with access rights
CREATE TABLE system_users (
    user_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    organization_id BIGINT NOT NULL,
    username VARCHAR(100) NOT NULL UNIQUE,
    email VARCHAR(255) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    first_name VARCHAR(100) NOT NULL,
    last_name VARCHAR(100) NOT NULL,
    role VARCHAR(50) NOT NULL,
    contact_phone VARCHAR(50),
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    last_login_timestamp TIMESTAMP,
    failed_login_attempts INTEGER NOT NULL DEFAULT 0,
    account_locked_until TIMESTAMP,
    password_last_changed TIMESTAMP,
    created_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    updated_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    FOREIGN KEY (organization_id) REFERENCES organizations (organization_id) ON DELETE CASCADE
);

-- User Sessions: Active login sessions
CREATE TABLE user_sessions (
    session_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    user_id BIGINT NOT NULL,
    session_token VARCHAR(255) NOT NULL UNIQUE,
    login_timestamp TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    logout_timestamp TIMESTAMP,
    ip_address VARCHAR(50),
    user_agent TEXT,
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    created_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    FOREIGN KEY (user_id) REFERENCES system_users (user_id) ON DELETE CASCADE
);

-- =============================================================================
-- AUDIT AND COMPLIANCE
-- =============================================================================

-- Audit Logs: Comprehensive system activity tracking
CREATE TABLE audit_logs (
    audit_log_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    user_id BIGINT,
    action_type VARCHAR(50) NOT NULL,
    action_timestamp TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    entity_type VARCHAR(100),
    entity_id BIGINT,
    action_description TEXT,
    old_values TEXT,
    new_values TEXT,
    ip_address VARCHAR(50),
    user_agent TEXT,
    status VARCHAR(50) NOT NULL,
    error_message TEXT,
    created_at TIMESTAMP NOT NULL DEFAULT (CURRENT_TIMESTAMP AT TIME ZONE 'UTC'),
    FOREIGN KEY (user_id) REFERENCES system_users (user_id) ON DELETE SET NULL
);

-- =============================================================================
-- END OF SCHEMA
-- =============================================================================
