<!-- @ClaudeCode: touch here - bilingual project README -->
# inventory.cars

> **Español** · [English](#english)

## Español

Proyecto **guía y de pruebas**: un sistema de inventario de carros desarrollado por un desarrollador junior que está aprendiendo a usar [Claude Code](https://claude.com/claude-code). El código, los commits y la documentación muestran paso a paso cómo se construye una aplicación .NET con ayuda de un asistente de IA.

### Objetivo

Un inventario para una agencia de autos que permita:

- Registrar vehículos con marca, modelo, año, color, kilometraje, imágenes, condición y precio (USD y pesos dominicanos).
- Controlar la ubicación del vehículo y de sus llaves.
- Buscar vehículos y ver un dashboard con el inventario disponible.
- Administrar catálogos (marcas, modelos, años), usuarios y permisos.
- Proteger el sistema con autenticación y permisos por usuario.

El detalle está en [resume/CLAUDE.md](resume/CLAUDE.md).

### Estructura

| Proyecto | Descripción |
| --- | --- |
| [`inventory.cars.api`](inventory.cars.api) | API REST en ASP.NET Core (autenticación JWT, repositorios y servicios) |
| [`inventory.cars.site`](inventory.cars.site) | Aplicación web MVC que consume el API (login con cookies) |

### Requisitos

- .NET SDK reciente con soporte para `net10.0`.
- Certificado HTTPS de desarrollo: `dotnet dev-certs https --trust`.

### Cómo ejecutarlo

1. Abre `inventory.cars.slnx` en Visual Studio.
2. Configura varios proyectos de inicio: `inventory.cars.api` e `inventory.cars.site`.
3. Ejecuta. El usuario de desarrollo está en `inventory.cars.api/appsettings.Development.json` (sección `SeedUsers`).

Desde la terminal, en dos ventanas:

```bash
dotnet run --project inventory.cars.api --launch-profile https
dotnet run --project inventory.cars.site --launch-profile https
```

### Guías

- [Guía práctica: JWT en el API y cookies en el sitio web](https://claude.ai/artifact/KfptzXCjkUBs533zp9rMKL)

### Licencia

[Apache 2.0](LICENSE.txt)

---

## English

A **guide and testing project**: a car inventory system built by a junior developer who is learning to use [Claude Code](https://claude.com/claude-code). The code, commits and documentation show, step by step, how a .NET application is built with the help of an AI assistant.

### Goal

An inventory for a car dealership that allows you to:

- Register vehicles with make, model, year, color, mileage, images, condition and price (USD and Dominican pesos).
- Track the location of each vehicle and its keys.
- Search vehicles and see a dashboard of the available stock.
- Manage catalogs (makes, models, years), users and permissions.
- Secure the system with authentication and per-user permissions.

Details in [resume/CLAUDE.md](resume/CLAUDE.md).

### Structure

| Project | Description |
| --- | --- |
| [`inventory.cars.api`](inventory.cars.api) | ASP.NET Core REST API (JWT authentication, repositories and services) |
| [`inventory.cars.site`](inventory.cars.site) | MVC web application that consumes the API (cookie login) |

### Requirements

- A recent .NET SDK that supports `net10.0`.
- HTTPS development certificate: `dotnet dev-certs https --trust`.

### Running it

1. Open `inventory.cars.slnx` in Visual Studio.
2. Set multiple startup projects: `inventory.cars.api` and `inventory.cars.site`.
3. Run. The development user is in `inventory.cars.api/appsettings.Development.json` (`SeedUsers` section).

From the terminal, in two windows:

```bash
dotnet run --project inventory.cars.api --launch-profile https
dotnet run --project inventory.cars.site --launch-profile https
```

### Guides

- [Practical guide: JWT in the API and cookies in the web app (Spanish)](https://claude.ai/artifact/KfptzXCjkUBs533zp9rMKL)

### License

[Apache 2.0](LICENSE.txt)
