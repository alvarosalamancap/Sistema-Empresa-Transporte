# Proyecto de Integración - Empresa de Transporte de Carga

Este repositorio contiene una aplicación ASP.NET Core para la empresa de transporte de carga. Cubre el **Sistema de Mantención de Camiones** y el **Sistema de Transporte** sobre una base de datos MySQL compartida. El proyecto usa Entity Framework Core 8 con enfoque Database First.

## Descripción del problema

La empresa posee una flota de camiones para realizar viajes entre distintas ciudades. Para su gestión, requiere de dos sistemas:

1. **Sistema de Mantención de Camiones**: Permite registrar y administrar el mantenimiento preventivo de los camiones, actualizar estados (Disponible, EnViaje, Malo, EnReparación) y el kilometraje.
2. **Sistema de Transporte**: Registra y administra los viajes realizados, asociados a un camión, con control de estado (Iniciado/Terminado) y selección de camiones disponibles.

## Tecnologías utilizadas

- .NET 8
- ASP.NET Core Razor Pages
- Entity Framework Core 8
- MySQL
- Bootstrap
- C#

## Funciones

### Sistema de Mantención de Camiones

- Listar camiones
- Agregar camiones
- Modificar estado del camión
- Actualizar kilometraje
- Registrar mantenciones
- Listar mantenciones de un camión

Al guardar una mantención de un camión disponible, el camión pasa a **EnReparación**. No se puede registrar una mantención mientras el camión está **EnViaje**.

### Sistema de Transporte

- Registrar nuevo viaje (solo con camiones disponibles)
- Listar viajes
- Cambiar estado del viaje (Iniciado/Terminado)

Al registrar un viaje, el camión queda **EnViaje**. Al terminar el viaje, el camión vuelve a **Disponible** si no tiene otro viaje iniciado. Si se reabre un viaje terminado, el camión debe estar disponible y vuelve a **EnViaje**.

## Cómo ejecutarlo

1. Instala el SDK de .NET 8 y MySQL Server.
2. Usa la base de datos `transporte` ya creada, con las tablas `camiones`, `mantenciones` y `viaje`. El estado de `camiones` usa el enum `Disponible`, `EnViaje`, `Malo`, `EnReparación`.
3. Ajusta la cadena `DefaultConnection` en `appsettings.json` con el servidor, usuario y clave de tu MySQL local.
4. Desde la carpeta del proyecto:

```bash
dotnet restore
dotnet run
```

5. Abre `http://localhost:5005`.

La aplicación lee la conexión desde `appsettings.json`. No subas una clave real distinta a la de tu entorno local.
