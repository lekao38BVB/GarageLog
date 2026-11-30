# Infrastructure schema boundary

The Infrastructure project owns SQL Server schema initialization through
`Persistence\DatabaseInitializer`. In Development, both API hosts run the
initializer at startup. It creates the `Users`, `Vehicles`, and
`MaintenanceRecords` tables idempotently and seeds the local demo data.

The initializer is a development convenience and is not a replacement for a
versioned production migration process.
