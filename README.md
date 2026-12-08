# Proyecto: Sistema de Alquiler de Vehiculos

**Estudiante:** Luis A. Melo Lara - A00124465
**Tecnologias:** PostgreSQL + C# (.NET 10) + Npgsql

## Como ejecutarlo

1. Crear la base de datos: `CREATE DATABASE alquiler_vehiculos;`
2. Ejecutar `alquiler_vehiculos.sql` sobre esa base de datos.
3. Ajustar la cadena de conexion en `AlquilerVehiculos/Program.cs`
   (o definir la variable de entorno `ALQUILER_DB`).
4. Desde la carpeta `AlquilerVehiculos`:

```
dotnet restore
dotnet run
```

## Estructura

- `alquiler_vehiculos.sql` - tablas, datos y consultas
- `AlquilerVehiculos/` - aplicacion de consola en C#
