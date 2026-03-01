# Database Schema Explanation - Layman's Guide

## Overview
This database is like a massive filing cabinet that stores everything about a fleet of vehicles (like trucks, vans, cars) including where they go, how they perform, who drives them, and when they need maintenance. Think of it as the "brain" that remembers everything about your vehicle fleet.

---

## TABLE-BY-TABLE EXPLANATION

### 1. ORGANIZATIONS Table
**What it is:** The top-level company or business that owns vehicles.

**Think of it like:** The company name on the building - "ABC Logistics Inc."

**Columns explained:**
- `organization_id`: A unique number assigned automatically (like an employee ID, but for companies)
- `organization_name`: The actual company name (e.g., "ABC Logistics")
- `organization_code`: A short code for the company (e.g., "ABC-LOG")
- `industry_type`: What type of business (e.g., "Transportation", "Delivery", "Construction")
- `country_code`: Two-letter country code (e.g., "US", "CA", "UK")
- `timezone`: What timezone the company operates in (stored as "UTC" for consistency)
- `contact_email`: Main email address for the company
- `contact_phone`: Main phone number
- `address_line1`: Street address (first line)
- `address_line2`: Additional address info (apt, suite, etc.)
- `city`: City name
- `state_province`: State or province
- `postal_code`: ZIP or postal code
- `is_active`: Is this company still active? (true/false checkbox)
- `created_at`: When this record was first added to the database
- `updated_at`: When this record was last changed

---

### 2. FLEETS Table
**What it is:** A group of vehicles within a company (like "East Coast Trucks" or "Delivery Vans")

**Think of it like:** Different departments - one company might have a "Delivery Fleet" and a "Service Fleet"

**Columns explained:**
- `fleet_id`: Unique number for this fleet
- `organization_id`: Which company owns this fleet (links to organizations table)
- `fleet_name`: Name of the fleet (e.g., "East Coast Delivery")
- `fleet_code`: Short code (e.g., "EC-DEL")
- `fleet_type`: Type of fleet (e.g., "Delivery", "Transport", "Service")
- `description`: Additional details about this fleet
- `manager_name`: Who manages this fleet
- `manager_email`: Fleet manager's email
- `manager_phone`: Fleet manager's phone
- `is_active`: Is this fleet still active?
- `created_at`: When created
- `updated_at`: When last updated

---

### 3. VEHICLE_MAKES Table
**What it is:** Car manufacturers (like Toyota, Ford, Mercedes)

**Think of it like:** The brand logo on the car

**Columns explained:**
- `vehicle_make_id`: Unique number for each manufacturer
- `make_name`: The brand name (e.g., "Toyota", "Ford")
- `country_of_origin`: Where the manufacturer is from (e.g., "Japan", "USA")
- `created_at`: When added to database

---

### 4. VEHICLE_MODELS Table
**What it is:** Specific car models made by manufacturers (like "Toyota Camry 2024" or "Ford F-150 2023")

**Think of it like:** The specific type of car, not just the brand

**Columns explained:**
- `vehicle_model_id`: Unique number for this model
- `vehicle_make_id`: Which manufacturer makes it (links to vehicle_makes)
- `model_name`: Model name (e.g., "Camry", "F-150")
- `model_year`: What year (e.g., 2024)
- `vehicle_type`: Type of vehicle (e.g., "Sedan", "Truck", "Van")
- `fuel_type`: What fuel it uses (e.g., "Gasoline", "Diesel", "Electric", "Hybrid")
- `engine_capacity_liters`: Engine size in liters (e.g., 2.5)
- `transmission_type`: Type of transmission (e.g., "Automatic", "Manual")
- `drivetrain`: How power is delivered (e.g., "Front-wheel drive", "All-wheel drive")
- `seating_capacity`: Number of seats
- `cargo_capacity_cubic_meters`: How much cargo space
- `gross_vehicle_weight_kg`: Total weight the vehicle can be when fully loaded
- `created_at`: When added

---

### 5. VEHICLES Table
**What it is:** The actual individual vehicles you own (like the specific truck with license plate "ABC-123")

**Think of it like:** Each individual car in your parking lot, with its own license plate

**Columns explained:**
- `vehicle_id`: Unique number for this specific vehicle
- `fleet_id`: Which fleet it belongs to (links to fleets)
- `vehicle_model_id`: What model it is (links to vehicle_models)
- `vehicle_identification_number`: VIN number (like a social security number for cars)
- `license_plate`: The license plate number
- `registration_number`: Registration/tag number
- `registration_country`: Where it's registered
- `registration_expiry_date`: When registration expires
- `purchase_date`: When you bought it
- `purchase_price`: How much you paid
- `current_odometer_km`: Current mileage/kilometers on odometer
- `current_engine_hours`: How many hours the engine has run
- `fuel_tank_capacity_liters`: How much fuel the tank holds
- `battery_capacity_kwh`: For electric vehicles, battery size
- `color`: Vehicle color
- `status`: Current status (e.g., "active", "maintenance", "retired")
- `is_active`: Still in service?
- `decommission_date`: When it was retired
- `decommission_reason`: Why it was retired
- `notes`: Any additional notes
- `created_at`: When added
- `updated_at`: When last updated

---

### 6. DRIVERS Table
**What it is:** People authorized to drive your vehicles

**Think of it like:** Employee records for your drivers

**Columns explained:**
- `driver_id`: Unique number for each driver
- `organization_id`: Which company they work for (links to organizations)
- `driver_code`: Short code for the driver (like employee number)
- `first_name`: Driver's first name
- `last_name`: Driver's last name
- `date_of_birth`: Birth date
- `license_number`: Driver's license number
- `license_class`: Type of license (e.g., "Commercial", "Class A", "Class B")
- `license_issuing_country`: Where license was issued
- `license_expiry_date`: When license expires
- `contact_phone`: Driver's phone
- `contact_email`: Driver's email
- `address_line1`: Street address
- `address_line2`: Additional address
- `city`: City
- `state_province`: State/province
- `postal_code`: ZIP/postal code
- `hire_date`: When driver was hired
- `termination_date`: When driver left (if applicable)
- `is_active`: Still employed?
- `notes`: Additional notes
- `created_at`: When added
- `updated_at`: When last updated

---

### 7. DRIVER_VEHICLE_ASSIGNMENTS Table
**What it is:** Records of which drivers are assigned to which vehicles and when

**Think of it like:** A schedule showing "John drives Truck #5 from Jan to March"

**Columns explained:**
- `assignment_id`: Unique number for each assignment
- `driver_id`: Which driver (links to drivers)
- `vehicle_id`: Which vehicle (links to vehicles)
- `assignment_start_timestamp`: When assignment started
- `assignment_end_timestamp`: When assignment ended (blank if still ongoing)
- `is_primary_driver`: Is this the main driver for this vehicle?
- `notes`: Additional notes
- `created_at`: When recorded

---

### 8. SENSOR_TYPES Table
**What it is:** Types of sensors that can be installed in vehicles (like temperature sensors, speed sensors, fuel sensors)

**Think of it like:** A catalog of different measuring instruments

**Columns explained:**
- `sensor_type_id`: Unique number for each sensor type
- `sensor_type_name`: Name of sensor (e.g., "Engine Temperature Sensor")
- `sensor_category`: Category (e.g., "Engine", "Fuel", "GPS")
- `measurement_unit`: What unit it measures in (e.g., "Celsius", "Liters", "KM/H")
- `data_type`: What type of data (e.g., "Numeric", "Boolean", "Text")
- `min_value`: Minimum value this sensor can read
- `max_value`: Maximum value this sensor can read
- `description`: Details about the sensor
- `created_at`: When added

---

### 9. VEHICLE_SENSORS Table
**What it is:** Actual physical sensors installed on specific vehicles

**Think of it like:** The actual thermometer installed in truck #5's engine

**Columns explained:**
- `vehicle_sensor_id`: Unique number for this specific sensor installation
- `vehicle_id`: Which vehicle it's on (links to vehicles)
- `sensor_type_id`: What type of sensor (links to sensor_types)
- `sensor_serial_number`: Manufacturer's serial number on the sensor
- `sensor_manufacturer`: Who made the sensor
- `sensor_model`: Model number
- `installation_date`: When it was installed
- `calibration_date`: When it was last calibrated (set to accurate readings)
- `next_calibration_date`: When it needs calibration next
- `sampling_rate_hz`: How many times per second it takes readings
- `is_active`: Is it currently working?
- `deactivation_date`: When it stopped working
- `notes`: Additional notes
- `created_at`: When added
- `updated_at`: When last updated

---

### 10. TELEMETRY_READINGS Table
**What it is:** Raw data coming from sensors - every single measurement recorded

**Think of it like:** A huge spreadsheet of every reading from every sensor, every second

**Columns explained:**
- `telemetry_reading_id`: Unique number for each reading
- `vehicle_sensor_id`: Which sensor took this reading (links to vehicle_sensors)
- `reading_timestamp`: Exact moment this reading was taken
- `reading_value`: The actual measurement value
- `reading_quality_score`: How reliable is this reading? (0-1, where 1 is perfect)
- `is_anomaly`: Does this reading look suspicious or wrong?
- `anomaly_reason`: Why it's flagged as suspicious
- `created_at`: When this was stored in database

---

### 11. GPS_TELEMETRY Table
**What it is:** Location data - where each vehicle is at any given moment

**Think of it like:** A breadcrumb trail showing everywhere the vehicle has been

**Columns explained:**
- `gps_telemetry_id`: Unique number for each GPS reading
- `vehicle_id`: Which vehicle (links to vehicles)
- `gps_timestamp`: When this location was recorded
- `latitude`: North-South position (like coordinates on a map)
- `longitude`: East-West position
- `altitude_meters`: How high above sea level
- `speed_kmh`: How fast the vehicle was moving (kilometers per hour)
- `heading_degrees`: Which direction it was facing (0-360 degrees, 0=North)
- `gps_accuracy_meters`: How accurate is this location? (smaller is better)
- `satellite_count`: How many satellites were used for this reading
- `odometer_km`: Vehicle's total distance traveled
- `created_at`: When stored

---

### 12. ENGINE_TELEMETRY Table
**What it is:** Data about how the engine is performing

**Think of it like:** The dashboard gauges showing engine temp, RPM, etc.

**Columns explained:**
- `engine_telemetry_id`: Unique number
- `vehicle_id`: Which vehicle (links to vehicles)
- `telemetry_timestamp`: When recorded
- `engine_rpm`: Engine speed (revolutions per minute)
- `engine_load_percent`: How hard the engine is working (0-100%)
- `coolant_temperature_celsius`: Engine coolant temperature
- `oil_pressure_kpa`: Oil pressure (kilopascals)
- `oil_temperature_celsius`: Oil temperature
- `intake_air_temperature_celsius`: Temperature of air entering engine
- `throttle_position_percent`: How much the gas pedal is pressed (0-100%)
- `fuel_pressure_kpa`: Fuel system pressure
- `engine_runtime_hours`: Total hours engine has run
- `created_at`: When stored

---

### 13. FUEL_TELEMETRY Table
**What it is:** Information about fuel consumption and efficiency

**Think of it like:** A fuel gauge that tracks not just level, but also consumption rate and efficiency

**Columns explained:**
- `fuel_telemetry_id`: Unique number
- `vehicle_id`: Which vehicle (links to vehicles)
- `telemetry_timestamp`: When recorded
- `fuel_level_liters`: How much fuel is in the tank (liters)
- `fuel_level_percent`: Fuel level as percentage (0-100%)
- `fuel_rate_liters_per_hour`: How fast fuel is being consumed
- `instantaneous_fuel_economy_kmpl`: Current fuel efficiency (kilometers per liter)
- `average_fuel_economy_kmpl`: Average fuel efficiency
- `distance_to_empty_km`: How far can you drive before running out?
- `created_at`: When stored

---

### 14. BATTERY_TELEMETRY Table
**What it is:** Battery information for electric vehicles

**Think of it like:** Like a phone battery indicator, but for cars

**Columns explained:**
- `battery_telemetry_id`: Unique number
- `vehicle_id`: Which vehicle (links to vehicles)
- `telemetry_timestamp`: When recorded
- `battery_charge_percent`: How charged is the battery (0-100%)
- `battery_voltage_volts`: Battery voltage
- `battery_current_amps`: Current flowing to/from battery
- `battery_temperature_celsius`: Battery temperature
- `battery_health_percent`: Overall battery condition (100% = brand new)
- `range_remaining_km`: How far can you drive on current charge?
- `charging_status`: Is it charging, discharging, or idle?
- `estimated_time_to_full_charge_minutes`: How long until fully charged?
- `created_at`: When stored

---

### 15. DIAGNOSTIC_TROUBLE_CODES Table
**What it is:** Error codes from the vehicle's computer (like "check engine light" codes)

**Think of it like:** A log of all warning lights and error messages

**Columns explained:**
- `dtc_id`: Unique number
- `vehicle_id`: Which vehicle (links to vehicles)
- `dtc_code`: The actual error code (e.g., "P0420", "P0171")
- `dtc_description`: What the code means in plain English
- `dtc_severity`: How serious (e.g., "Critical", "Warning", "Info")
- `occurrence_timestamp`: When the error occurred
- `cleared_timestamp`: When the error was fixed/cleared
- `is_active`: Is this error still present?
- `odometer_at_occurrence_km`: Vehicle mileage when error occurred
- `created_at`: When recorded

---

### 16. TRIPS Table
**What it is:** Records of complete journeys from start to destination

**Think of it like:** A logbook entry for each time someone drives somewhere

**Columns explained:**
- `trip_id`: Unique number for each trip
- `vehicle_id`: Which vehicle (links to vehicles)
- `driver_id`: Who was driving (links to drivers, optional)
- `trip_start_timestamp`: When the trip started
- `trip_end_timestamp`: When the trip ended
- `start_latitude`: Starting location (north-south)
- `start_longitude`: Starting location (east-west)
- `end_latitude`: Ending location (north-south)
- `end_longitude`: Ending location (east-west)
- `start_odometer_km`: Odometer reading at start
- `end_odometer_km`: Odometer reading at end
- `total_distance_km`: Total distance traveled
- `total_duration_minutes`: How long the trip took
- `average_speed_kmh`: Average speed during trip
- `max_speed_kmh`: Fastest speed reached
- `idle_time_minutes`: Time spent idling (engine on, not moving)
- `fuel_consumed_liters`: Fuel used during trip
- `energy_consumed_kwh`: Energy used (for electric vehicles)
- `trip_purpose`: Why this trip? (e.g., "Delivery", "Service Call")
- `trip_status`: Current status (e.g., "in_progress", "completed")
- `created_at`: When recorded
- `updated_at`: When last updated

---

### 17. TRIP_WAYPOINTS Table
**What it is:** Points along the route during a trip

**Think of it like:** Checkpoints or breadcrumbs showing the path taken

**Columns explained:**
- `waypoint_id`: Unique number for each waypoint
- `trip_id`: Which trip this belongs to (links to trips)
- `waypoint_timestamp`: When vehicle was at this point
- `waypoint_sequence`: Order number (1st point, 2nd point, etc.) — **unique within each trip** (a trip cannot have two waypoints with the same sequence number)
- `latitude`: Location (north-south)
- `longitude`: Location (east-west)
- `speed_kmh`: Speed at this point
- `heading_degrees`: Direction facing
- `odometer_km`: Odometer reading at this point
- `created_at`: When recorded

---

### 18. GEOFENCES Table
**What it is:** Virtual boundaries on a map (like drawing a circle or polygon on Google Maps)

**Think of it like:** An invisible fence that triggers alerts when vehicles cross it

**Columns explained:**
- `geofence_id`: Unique number
- `organization_id`: Which company owns this fence (links to organizations)
- `geofence_name`: Name (e.g., "Warehouse District", "Customer Zone A")
- `geofence_type`: Type of boundary (e.g., "Circle", "Polygon", "Route")
- `center_latitude`: Center point (north-south) for circular fences
- `center_longitude`: Center point (east-west) for circular fences
- `radius_meters`: Size of circular fence in meters
- `polygon_coordinates`: For complex shapes, list of corner points
- `description`: What this fence is for
- `is_active`: Is this fence currently active?
- `created_at`: When created
- `updated_at`: When last updated

---

### 19. GEOFENCE_EVENTS Table
**What it is:** Records of when vehicles enter or exit geofenced areas

**Think of it like:** A log saying "Truck #5 entered Warehouse Zone at 2:00 PM"

**Columns explained:**
- `geofence_event_id`: Unique number
- `vehicle_id`: Which vehicle (links to vehicles)
- `geofence_id`: Which fence (links to geofences)
- `event_type`: What happened (e.g., "Entered", "Exited")
- `event_timestamp`: When it happened
- `latitude`: Exact location where crossing occurred
- `longitude`: Exact location where crossing occurred
- `speed_kmh`: How fast vehicle was moving
- `created_at`: When recorded

---

### 20. MAINTENANCE_TYPES Table
**What it is:** Categories of maintenance work (like oil changes, tire rotations, inspections)

**Think of it like:** A menu of services a mechanic performs

**Columns explained:**
- `maintenance_type_id`: Unique number
- `maintenance_type_name`: Name (e.g., "Oil Change", "Tire Rotation")
- `maintenance_category`: Category (e.g., "Preventive", "Repair", "Inspection")
- `typical_interval_km`: How often needed (in kilometers)
- `typical_interval_months`: How often needed (in months)
- `typical_cost_estimate`: Estimated cost
- `description`: Details about this type of maintenance
- `created_at`: When added

---

### 21. MAINTENANCE_RECORDS Table
**What it is:** Actual maintenance work performed on vehicles

**Think of it like:** Service receipts from the mechanic

**Columns explained:**
- `maintenance_record_id`: Unique number
- `vehicle_id`: Which vehicle (links to vehicles)
- `maintenance_type_id`: What type of service (links to maintenance_types)
- `scheduled_date`: When it was supposed to happen
- `completed_date`: When it actually happened
- `odometer_at_service_km`: Vehicle mileage at service time
- `engine_hours_at_service`: Engine hours at service time
- `service_provider_name`: Who did the work (shop name)
- `service_provider_contact`: Shop's phone/email
- `labor_cost`: Cost for labor
- `parts_cost`: Cost for parts
- `total_cost`: Total amount paid
- `service_description`: What was done
- `parts_replaced`: List of parts changed
- `next_service_due_km`: When next service is needed (mileage)
- `next_service_due_date`: When next service is needed (date)
- `status`: Current status (e.g., "scheduled", "completed", "overdue")
- `created_at`: When recorded
- `updated_at`: When last updated

---

### 22. FUEL_TRANSACTIONS Table
**What it is:** Records of refueling events (gas station visits)

**Think of it like:** Gas receipts

**Columns explained:**
- `fuel_transaction_id`: Unique number
- `vehicle_id`: Which vehicle (links to vehicles)
- `driver_id`: Who was driving (links to drivers, optional)
- `transaction_timestamp`: When refueling happened
- `fuel_type`: Type of fuel (e.g., "Regular", "Diesel", "Premium")
- `quantity_liters`: How much fuel added
- `price_per_liter`: Cost per liter
- `total_cost`: Total amount paid
- `odometer_km`: Vehicle mileage at refueling
- `is_full_tank`: Did they fill it completely?
- `fuel_station_name`: Gas station name
- `fuel_station_location`: Station address
- `latitude`: Station location (north-south)
- `longitude`: Station location (east-west)
- `payment_method`: How paid (e.g., "Credit Card", "Fleet Card")
- `receipt_number`: Receipt number
- `notes`: Additional notes
- `created_at`: When recorded

---

### 23. CHARGING_SESSIONS Table
**What it is:** Records of electric vehicle charging events

**Think of it like:** EV charging receipts (like gas receipts but for electricity)

**Columns explained:**
- `charging_session_id`: Unique number
- `vehicle_id`: Which vehicle (links to vehicles)
- `driver_id`: Who was there (links to drivers, optional)
- `session_start_timestamp`: When charging started
- `session_end_timestamp`: When charging finished
- `charging_station_name`: Charging station name
- `charging_station_location`: Station address
- `latitude`: Station location (north-south)
- `longitude`: Station location (east-west)
- `charger_type`: Type of charger (e.g., "Level 2", "DC Fast Charge")
- `start_charge_percent`: Battery level at start
- `end_charge_percent`: Battery level at end
- `energy_delivered_kwh`: How much electricity added
- `charging_rate_kw`: How fast it charged (kilowatts)
- `cost_per_kwh`: Price per kilowatt-hour
- `total_cost`: Total amount paid
- `session_duration_minutes`: How long it took
- `payment_method`: How paid
- `receipt_number`: Receipt number
- `notes`: Additional notes
- `created_at`: When recorded

---

### 24. ALERT_RULES Table
**What it is:** Configurable conditions that trigger alerts (like "alert me if speed > 120 km/h")

**Think of it like:** Setting up notifications on your phone, but for vehicles

**Columns explained:**
- `alert_rule_id`: Unique number
- `organization_id`: Which company (links to organizations)
- `rule_name`: Name of rule (e.g., "Speeding Alert")
- `rule_type`: Type (e.g., "Speed", "Geofence", "Maintenance")
- `rule_category`: Category (e.g., "Safety", "Efficiency", "Compliance")
- `rule_condition`: The actual condition in code/text
- `threshold_value`: The limit that triggers the alert
- `severity_level`: How serious (e.g., "Critical", "Warning", "Info")
- `description`: Details about the rule
- `is_active`: Is this rule currently active?
- `created_at`: When created
- `updated_at`: When last updated

---

### 25. ALERTS Table
**What it is:** Actual alert instances that were triggered

**Think of it like:** A list of all notifications that have fired

**Columns explained:**
- `alert_id`: Unique number
- `alert_rule_id`: Which rule triggered this (links to alert_rules)
- `vehicle_id`: Which vehicle (links to vehicles)
- `driver_id`: Which driver (links to drivers, optional)
- `alert_timestamp`: When the alert occurred
- `severity_level`: How serious
- `alert_message`: Main alert text
- `alert_details`: Additional details
- `latitude`: Where it happened (north-south)
- `longitude`: Where it happened (east-west)
- `odometer_km`: Vehicle mileage when alert triggered
- `is_acknowledged`: Has someone seen/acknowledged this?
- `acknowledged_by`: Who acknowledged it
- `acknowledged_at`: When acknowledged
- `resolution_notes`: What was done about it
- `created_at`: When recorded

---

### 26. DRIVER_BEHAVIOR_EVENTS Table
**What it is:** Records of specific driving behaviors (like hard braking, rapid acceleration)

**Think of it like:** A report card showing every time a driver did something noteworthy

**Columns explained:**
- `behavior_event_id`: Unique number
- `trip_id`: Which trip (links to trips)
- `driver_id`: Which driver (links to drivers)
- `event_timestamp`: When it happened
- `event_type`: What happened (e.g., "Harsh Braking", "Rapid Acceleration", "Sharp Turn")
- `severity_level`: How bad it was
- `latitude`: Where it happened
- `longitude`: Where it happened
- `speed_kmh`: Speed at the time
- `acceleration_g`: G-force experienced (measure of how sudden the event was)
- `event_duration_seconds`: How long the event lasted
- `event_details`: Additional information
- `created_at`: When recorded

---

### 27. DRIVER_SAFETY_SCORES Table
**What it is:** Aggregated safety ratings for drivers over time

**Think of it like:** A monthly report card for each driver's performance

**Columns explained:**
- `safety_score_id`: Unique number
- `driver_id`: Which driver (links to drivers)
- `evaluation_period_start`: Start of evaluation period (e.g., Jan 1)
- `evaluation_period_end`: End of evaluation period (e.g., Jan 31)
- `total_trips`: How many trips during period
- `total_distance_km`: Total distance driven
- `total_duration_hours`: Total driving time
- `harsh_acceleration_count`: How many times they accelerated too fast
- `harsh_braking_count`: How many times they braked too hard
- `harsh_cornering_count`: How many times they turned too sharply
- `speeding_count`: How many times they exceeded speed limits
- `idling_minutes`: Time spent idling
- `overall_score`: Overall safety score (0-100, higher is better)
- `acceleration_score`: Score for acceleration behavior
- `braking_score`: Score for braking behavior
- `cornering_score`: Score for turning behavior
- `speeding_score`: Score for speed compliance
- `efficiency_score`: Score for fuel efficiency
- `created_at`: When calculated

---

### 28. VEHICLE_DAILY_STATISTICS Table
**What it is:** Daily summary of each vehicle's activity and metrics

**Think of it like:** A daily summary report for each vehicle

**Columns explained:**
- `statistic_id`: Unique number
- `vehicle_id`: Which vehicle (links to vehicles)
- `statistic_date`: Which day
- `total_trips`: Number of trips that day
- `total_distance_km`: Total distance traveled
- `total_duration_minutes`: Total time in use
- `total_idle_time_minutes`: Time spent idling
- `total_fuel_consumed_liters`: Fuel used
- `total_energy_consumed_kwh`: Energy used (electric vehicles)
- `average_speed_kmh`: Average speed
- `max_speed_kmh`: Highest speed
- `average_fuel_economy_kmpl`: Fuel efficiency
- `engine_runtime_hours`: Engine hours
- `alert_count`: Number of alerts
- `dtc_count`: Number of error codes
- `created_at`: When calculated

---

### 29. FLEET_DAILY_STATISTICS Table
**What it is:** Daily summary of entire fleet's performance

**Think of it like:** A daily executive summary for all vehicles combined

**Columns explained:**
- `statistic_id`: Unique number
- `fleet_id`: Which fleet (links to fleets)
- `statistic_date`: Which day
- `active_vehicle_count`: How many vehicles were used
- `total_trips`: Total trips by all vehicles
- `total_distance_km`: Total distance by all vehicles
- `total_duration_hours`: Total driving time
- `total_fuel_consumed_liters`: Total fuel used
- `total_energy_consumed_kwh`: Total energy used
- `average_fleet_utilization_percent`: What % of fleet was in use
- `average_fuel_economy_kmpl`: Average fuel efficiency
- `total_maintenance_cost`: Total spent on maintenance
- `total_fuel_cost`: Total spent on fuel
- `total_alert_count`: Total alerts
- `created_at`: When calculated

---

### 30. SYSTEM_USERS Table
**What it is:** People who can log into the system to view reports and data

**Think of it like:** User accounts like email accounts, but for this fleet system

**Columns explained:**
- `user_id`: Unique number
- `organization_id`: Which company they work for (links to organizations)
- `username`: Login username
- `email`: Email address
- `password_hash`: Encrypted password (not the actual password, for security)
- `first_name`: User's first name
- `last_name`: User's last name
- `role`: Their role (e.g., "Admin", "Manager", "Viewer")
- `contact_phone`: Phone number
- `is_active`: Can they still log in?
- `last_login_timestamp`: When they last logged in
- `failed_login_attempts`: How many times they tried wrong password
- `account_locked_until`: If locked out, when can they try again?
- `password_last_changed`: When they last changed password
- `created_at`: When account was created
- `updated_at`: When last updated

---

### 31. USER_SESSIONS Table
**What it is:** Records of active login sessions

**Think of it like:** Keeping track of who's currently logged in

**Columns explained:**
- `session_id`: Unique number
- `user_id`: Which user (links to system_users)
- `session_token`: Secret code that proves they're logged in
- `login_timestamp`: When they logged in
- `logout_timestamp`: When they logged out
- `ip_address`: Their computer's internet address
- `user_agent`: What browser/device they're using
- `is_active`: Is this session still active?
- `created_at`: When session started

---

### 32. AUDIT_LOGS Table
**What it is:** Complete history of all actions taken in the system

**Think of it like:** A security camera recording everything everyone does

**Columns explained:**
- `audit_log_id`: Unique number
- `user_id`: Who did it (links to system_users, optional)
- `action_type`: What type of action (e.g., "Create", "Update", "Delete", "View")
- `action_timestamp`: When it happened
- `entity_type`: What type of thing was affected (e.g., "Vehicle", "Driver")
- `entity_id`: Which specific thing was affected
- `action_description`: Description in plain English
- `old_values`: What the data was before
- `new_values`: What the data is now
- `ip_address`: From which computer
- `user_agent`: What browser/device
- `status`: Did it succeed or fail?
- `error_message`: If failed, why?
- `created_at`: When recorded

---

## HOW THE TABLES CONNECT (Relationships)

### Parent-Child Relationships:
1. **organizations** → **fleets**: One company has many fleets
2. **fleets** → **vehicles**: One fleet has many vehicles
3. **vehicle_makes** → **vehicle_models**: One manufacturer makes many models
4. **vehicle_models** → **vehicles**: One model type has many individual vehicles
5. **organizations** → **drivers**: One company has many drivers
6. **vehicles** → All telemetry tables: One vehicle produces lots of data
7. **trips** → **trip_waypoints**: One trip has many waypoints along the route
8. **sensor_types** → **vehicle_sensors**: One sensor type can be installed many times
9. **vehicle_sensors** → **telemetry_readings**: One sensor produces many readings

### Many-to-Many Relationships:
- **drivers** ↔ **vehicles** (through **driver_vehicle_assignments**): Drivers can be assigned to multiple vehicles over time, and vehicles can have multiple drivers

---

## COMMON DATA FLOWS

### Example 1: Tracking a Vehicle's Trip
1. Trip starts → Record created in **trips** table
2. GPS readings every second → Stored in **gps_telemetry**
3. Engine data every second → Stored in **engine_telemetry**
4. Fuel consumption → Stored in **fuel_telemetry**
5. Specific checkpoints → Stored in **trip_waypoints**
6. Trip ends → **trips** record updated with totals
7. End of day → Summary created in **vehicle_daily_statistics**

### Example 2: Driver Safety Monitoring
1. Driver drives → **trips** record created
2. Hard braking detected → **driver_behavior_events** record created
3. Speeding detected → **alerts** table records alert
4. End of month → System calculates **driver_safety_scores**

### Example 3: Maintenance Management
1. **maintenance_types** defines "Oil Change"
2. Schedule created in **maintenance_records** (status: "scheduled")
3. Service performed → Record updated (status: "completed")
4. Next service date calculated and stored

---

This schema captures EVERYTHING about running a vehicle fleet - from basic info like vehicle color to detailed engine telemetry collected every second!
