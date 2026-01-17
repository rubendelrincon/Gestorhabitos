# MEMORIA DEL PROYECTO
## Gestor de Hábitos Personales

---

**Asignatura:** Desarrollo de Aplicaciones Web  
**Alumno/a:** [Tu Nombre]  
**Fecha:** Enero 2026  
**Tecnología:** ASP.NET Core 8.0 MVC con MySQL

---

## 1. TEMA ELEGIDO

Se ha desarrollado un **Gestor de Hábitos Personales**, una aplicación web que permite a los usuarios:

- Definir hábitos personales (hacer deporte, leer, beber agua, estudiar, etc.)
- Registrar el cumplimiento diario de cada hábito
- Visualizar estadísticas de progreso y porcentaje de cumplimiento
- Gestionar de forma completa sus hábitos y registros

El objetivo principal es ayudar a los usuarios a mantener un seguimiento de sus rutinas y metas personales de forma organizada y accesible desde cualquier dispositivo.

---

## 2. ENTIDADES CREADAS Y SUS ASOCIACIONES

### 2.1. Entidad ApplicationUser
Extiende la clase `IdentityUser` de ASP.NET Core Identity.

**Propiedades principales:**
- `Id` (string): Identificador único del usuario
- `Email` (string): Correo electrónico
- `UserName` (string): Nombre de usuario para login
- `NombreCompleto` (string): Nombre completo del usuario
- `FechaRegistro` (DateTime): Fecha de registro en el sistema

**Relaciones:**
- Un usuario puede tener **muchos hábitos** (relación 1:N con Habito)

---

### 2.2. Entidad Habito
Representa un hábito personal del usuario.

**Propiedades principales:**
- `HabitoId` (int): Identificador único [Primary Key]
- `Nombre` (string): Nombre del hábito (máximo 100 caracteres)
- `Descripcion` (string): Descripción opcional (máximo 500 caracteres)
- `Frecuencia` (string): Tipo de frecuencia (Diario, Semanal, Mensual)
- `FechaCreacion` (DateTime): Fecha de creación del hábito
- `Activo` (bool): Indica si el hábito está activo o pausado
- `UserId` (string): ID del usuario propietario [Foreign Key]

**Relaciones:**
- Pertenece a **un usuario** (relación N:1 con ApplicationUser)
- Tiene **muchos registros de cumplimiento** (relación 1:N con RegistroCumplimiento)

**Validaciones:**
- Nombre obligatorio
- UserId obligatorio
- Frecuencia obligatoria

---

### 2.3. Entidad RegistroCumplimiento
Representa el registro diario del cumplimiento de un hábito.

**Propiedades principales:**
- `RegistroId` (int): Identificador único [Primary Key]
- `Fecha` (DateTime): Fecha del registro
- `Completado` (bool): Indica si el hábito se completó ese día
- `Notas` (string): Notas opcionales del usuario (máximo 300 caracteres)
- `HabitoId` (int): ID del hábito asociado [Foreign Key]

**Relaciones:**
- Pertenece a **un hábito** (relación N:1 con Habito)

**Validaciones:**
- Fecha obligatoria
- HabitoId obligatorio

---




**Tipos de relación:**
- **ApplicationUser → Habito**: Relación uno a muchos (1:N) con eliminación en cascada
- **Habito → RegistroCumplimiento**: Relación uno a muchos (1:N) con eliminación en cascada

---

## 4. ARQUITECTURA UTILIZADA

El proyecto implementa una arquitectura en capas con separación de responsabilidades, siguiendo las mejores prácticas de desarrollo:

### 4.1. Capa de Entidades (Models/Entities)
Contiene las clases de dominio que representan las tablas de la base de datos:
- `ApplicationUser.cs`
- `Habito.cs`
- `RegistroCumplimiento.cs`

**Responsabilidad:** Definir la estructura de datos y las relaciones entre entidades.

---

### 4.2. Capa de DTOs (Models/DTOs)
Data Transfer Objects utilizados para transferir datos entre capas:

**Para Hábitos:**
- `CrearHabitoDTO.cs`: Datos necesarios para crear un hábito
- `EditarHabitoDTO.cs`: Datos para editar un hábito existente
- `HabitoDTO.cs`: Datos de visualización con estadísticas calculadas

**Para Registros:**
- `CrearRegistroDTO.cs`: Datos para crear/editar un registro
- `RegistroDTO.cs`: Datos de visualización de registros

**Responsabilidad:** Evitar exponer las entidades directamente y permitir validaciones específicas por operación.

---

### 4.3. Capa de Repositorios (Repositories)
Implementa el patrón Repository para encapsular el acceso a datos:

**Interfaces:**
- `IHabitoRepository.cs`
- `IRegistroRepository.cs`

**Implementaciones:**
- `HabitoRepository.cs`: CRUD de hábitos con Entity Framework Core
- `RegistroRepository.cs`: CRUD de registros con consultas específicas

**Métodos principales:**
- `GetHabitosByUserIdAsync()`: Obtener hábitos de un usuario
- `GetHabitoByIdAsync()`: Obtener un hábito específico
- `CreateHabitoAsync()`: Crear nuevo hábito
- `UpdateHabitoAsync()`: Actualizar hábito existente
- `DeleteHabitoAsync()`: Eliminar hábito
- `GetRegistrosByHabitoIdAsync()`: Obtener registros de un hábito
- `GetTotalRegistrosByHabitoAsync()`: Contar registros totales
- `GetRegistrosCompletadosByHabitoAsync()`: Contar registros completados

**Responsabilidad:** Acceso directo a la base de datos usando Entity Framework Core.

---

### 4.4. Capa de Servicios (Services)
Contiene la lógica de negocio de la aplicación:

**Interfaces:**
- `IHabitoService.cs`
- `IRegistroService.cs`

**Implementaciones:**
- `HabitoService.cs`: Lógica de negocio para hábitos
- `RegistroService.cs`: Lógica de negocio para registros

**Funcionalidades principales:**
- Conversión entre entidades y DTOs
- Cálculo de estadísticas (porcentaje de cumplimiento)
- Validaciones de negocio (verificar permisos de usuario)
- Operaciones compuestas (crear hábito con datos iniciales)

**Responsabilidad:** Implementar las reglas de negocio y coordinar las operaciones entre repositorios.

---

### 4.5. Capa de Controladores (Controllers)
Controladores MVC que manejan las peticiones HTTP:

- `AccountController.cs`: Gestión de autenticación (login, registro, logout)
- `HabitosController.cs`: CRUD completo de hábitos
- `RegistrosController.cs`: CRUD completo de registros
- `HomeController.cs`: Página principal

**Responsabilidad:** Recibir peticiones HTTP, invocar servicios y devolver vistas.

---

### 4.6. Capa de Presentación (Views)
Vistas Razor que componen la interfaz de usuario:

**Layout y parciales:**
- `_Layout.cshtml`: Plantilla principal con navegación

**Vistas de autenticación:**
- `Login.cshtml`, `Register.cshtml`, `AccessDenied.cshtml`

**Vistas de hábitos:**
- `Index.cshtml`: Listado de hábitos
- `Create.cshtml`: Crear nuevo hábito
- `Edit.cshtml`: Editar hábito
- `Details.cshtml`: Ver detalles y estadísticas
- `Delete.cshtml`: Confirmar eliminación

**Vistas de registros:**
- `Index.cshtml`: Listado de registros por hábito
- `Create.cshtml`: Crear nuevo registro
- `Edit.cshtml`: Editar registro
- `Delete.cshtml`: Confirmar eliminación

**Responsabilidad:** Mostrar la información al usuario y capturar sus acciones.

---

### 4.7. Capa de Datos (Data)
- `ApplicationDbContext.cs`: Contexto de Entity Framework Core que gestiona la conexión con MySQL y define las configuraciones de las entidades.

**Responsabilidad:** Configurar Entity Framework Core y las relaciones entre entidades.

---


---

## 6. TECNOLOGÍAS UTILIZADAS

- **Framework:** ASP.NET Core 8.0 MVC
- **Lenguaje:** C# 12.0
- **Base de Datos:** MySQL 8.0 (XAMPP)
- **ORM:** Entity Framework Core 8.0.11
- **Provider:** Pomelo.EntityFrameworkCore.MySql 8.0.2
- **Autenticación:** ASP.NET Core Identity 8.0.11
- **Frontend:** Bootstrap 5, HTML5, CSS3
- **Herramientas:** Visual Studio 2022, dotnet CLI

---

## 7. FUNCIONALIDADES IMPLEMENTADAS

### 7.1. Sistema de Autenticación
✅ Registro de usuarios con validación de contraseña  
✅ Inicio de sesión  
✅ Cierre de sesión  
✅ Protección de rutas (solo usuarios autenticados)  
✅ Bloqueo de cuenta tras intentos fallidos  

### 7.2. Gestión de Hábitos (CRUD Completo)
✅ **Crear:** Definir nuevos hábitos con nombre, descripción y frecuencia  
✅ **Leer:** Ver lista de hábitos personales y detalles individuales  
✅ **Actualizar:** Editar información y activar/desactivar hábitos  
✅ **Eliminar:** Borrar hábitos con confirmación  

### 7.3. Gestión de Registros (CRUD Completo)
✅ **Crear:** Registrar cumplimiento diario con fecha y notas  
✅ **Leer:** Ver historial de registros por hábito  
✅ **Actualizar:** Editar registros existentes  
✅ **Eliminar:** Borrar registros con confirmación  

### 7.4. Estadísticas y Seguimiento
✅ Porcentaje de cumplimiento por hábito  
✅ Total de registros vs registros completados  
✅ Visualización con barras de progreso  
✅ Filtrado por hábito  

### 7.5. Seguridad
✅ Cada usuario solo puede ver y gestionar sus propios hábitos  
✅ Validación de permisos en todas las operaciones  
✅ Protección contra CSRF  
✅ Validación de datos en cliente y servidor  

---




