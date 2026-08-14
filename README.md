<h1 align="center">
  🚀 VentusTech Exam - Sistema de Gestión de Tareas
</h1>

<p align="center">
  <strong>Prueba Técnica para Senior Fullstack Developer</strong>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET%208-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 8" />
  <img src="https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white" alt="C#" />
  <img src="https://img.shields.io/badge/Entity_Framework-0078D4?style=for-the-badge&logo=nuget&logoColor=white" alt="EF Core" />
  <img src="https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white" alt="SQL Server" />
  <img src="https://img.shields.io/badge/Angular_16-DD0031?style=for-the-badge&logo=angular&logoColor=white" alt="Angular" />
</p>

## 📋 Descripción del Proyecto

Este proyecto es la solución desarrollada para la prueba técnica de VentusTech. Consiste en un sistema completo Fullstack (Frontend, Backend y Base de Datos) para la gestión, filtrado y auditoría de tareas corporativas.

La arquitectura del Backend está construida bajo los principios de **Clean Architecture**, asegurando una alta cohesión, bajo acoplamiento y un sistema altamente escalable orientado al dominio, complementado con el patrón **CQRS** (Command Query Responsibility Segregation).

---

## 🏗️ Arquitectura y Patrones (Backend)

La solución de backend en .NET 8 se divide en capas estrictas:

*   **Dominio (VentusTechExam.Domain)**: Núcleo del negocio. Entidades (TaskItem), Enums (TaskPriority, TaskStatus), e Interfaces de Repositorio. Ninguna dependencia externa.
*   **Aplicación (VentusTechExam.Application)**: Casos de uso de la aplicación mediante el patrón **CQRS** (implementado con MediatR). Incluye validaciones robustas mediante **FluentValidation** inyectadas en un *Pipeline Behavior*.
*   **Infraestructura (VentusTechExam.Infrastructure)**: Implementación de interfaces (Data Access). Configuración de **Entity Framework Core 8**, Migraciones, *Stored Procedures* y *SQL Triggers* manejados vía código.
*   **API (VentusTechExam.API)**: Capa de presentación. Controladores RESTful, Middleware de manejo global de excepciones y configuración de inyección de dependencias.

---

## 🛠️ Características Principales Requeridas

✅ **Backend & BD (SQL Server)**
- Implementación de patrón CQRS y Clean Architecture.
- Middleware de intercepción de errores para estandarizar respuestas HTTP (200, 201, 400, 404, 500).
- **Stored Procedure** (GetTaskSummary): Retorna las métricas agrupadas de las tareas.
- **Trigger SQL** (	rg_AuditTaskStatusChange): Realiza una inserción automática en la tabla TaskStatusAudit ante cualquier cambio de estado.

✅ **Validaciones y Reglas de Negocio**
- Integración de FluentValidation para impedir títulos vacíos y fechas de término en el pasado.
- Validación asíncrona a nivel dominio que impide que un mismo usuario tenga dos tareas con el mismo título (DuplicateTaskTitleException).

✅ **Frontend (Angular)**
- Desarrollo modular con *Lazy Loading* (Core, Shared, Features).
- Interfaces reactivas, notificaciones personalizadas e inyección dinámica del reporte desde el Stored Procedure.

---

## 🚀 Pre-requisitos y Ejecución

### 1. Backend (.NET & SQL Server)
1. Instalar [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).
2. Tener instalado SQL Server (LocalDB o Express).
3. Clonar el repositorio.
4. Abrir la solución en Visual Studio o VS Code.
5. **Configuración de la Base de Datos:**
   Tienes dos opciones profesionales para levantar la base de datos:
   - **Opción A (Recomendada - EF Core):** Ejecuta las migraciones directamente desde la terminal:
     `ash
     dotnet ef database update --project src/VentusTechExam.Infrastructure --startup-project src/VentusTechExam.API
     `
   - **Opción B (Script SQL Puro - DBA):** Si prefieres no usar EF Core CLI, puedes ejecutar el script SQL oficial ubicado en database/database_schema.sql en tu gestor de base de datos (SSMS o Azure Data Studio). Este script creará la base de datos, tablas, índices, *Stored Procedures* y *Triggers* automáticamente.
6. Compilar y correr el proyecto VentusTechExam.API. Swagger estará disponible en https://localhost:7004/swagger.

### 2. Frontend (Angular)
El repositorio del Frontend ha sido desacoplado para asegurar escalabilidad y modularidad independiente. 
Puedes encontrar el código fuente, la interfaz gráfica y sus respectivas instrucciones de despliegue en su propio repositorio:
👉 **[Repositorio del Frontend (VentusTechExamClient)](https://github.com/GioKaz/VentusTechExamClient)**

---

## 🧪 Pruebas (Testing)
El proyecto incluye un robusto conjunto de pruebas unitarias implementadas con **xUnit**, **Moq** y **FluentAssertions**.
- Pruebas a la lógica de Dominio (comportamiento de la entidad TaskItem).
- Pruebas a los Handlers de Aplicación (Command/Query testing).
- Pruebas de integración sobre los Controladores usando InMemoryDatabase.

Para ejecutarlas:
`ash
dotnet test
`

---

<p align="center">
  <i>Desarrollado por Giovanni Castro para la posición de Senior Fullstack Developer.</i>
</p>
