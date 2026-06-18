# Alquimiasoft - API REST de Clientes

API REST desarrollada en C# con ASP.NET Core para la gestión de clientes y direcciones del sistema Mi Negocio.

## Tecnologías utilizadas

- C# / .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- xUnit + Moq (pruebas unitarias)
- Swagger / OpenAPI

## Arquitectura

El proyecto está estructurado en capas:

- **Alquimiasoft.Modelo** → Entidades y DTOs
- **Alquimiasoft.Datos** → DbContext y repositorios
- **Alquimiasoft.Negocio** → Lógica de negocio y servicios
- **Alquimiasoft.Servicio** → Controllers y configuración
- **Alquimiasoft.Tests** → Pruebas unitarias

## Requisitos previos

- .NET 8 SDK
- PostgreSQL instalado y corriendo
- Visual Studio 2022 o superior

## Configuración

1. Clona el repositorio
2. Crea una base de datos en PostgreSQL llamada `alquimiasoft`
3. Abre `Alquimiasoft.Servicio/appsettings.json` y configura la cadena de conexión:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=alquimiasoft;Username=postgres;Password=TU_PASSWORD"
  }
}
```

4. Aplica las migraciones para crear las tablas:

```bash
dotnet ef database update --project Alquimiasoft.Datos --startup-project Alquimiasoft.Servicio
```

5. Ejecuta el proyecto desde Visual Studio con `F5`

## Endpoints disponibles

### Clientes

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | /api/cliente | Obtener todos los clientes |
| GET | /api/cliente/search?parametro=valor | Buscar cliente por nombre o número de identificación |
| POST | /api/cliente | Crear nuevo cliente con dirección matriz |
| PUT | /api/cliente/{id} | Actualizar datos del cliente |
| DELETE | /api/cliente/{id} | Eliminar cliente |

### Direcciones

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | /api/direccion/{clienteId} | Listar direcciones de un cliente |
| POST | /api/direccion/{clienteId} | Agregar dirección a un cliente |

## Ejemplos de uso

### Crear cliente
```json
POST /api/cliente
{
    "tipoIdentificacion": "Cedula",
    "numeroIdentificacion": "1805123456",
    "nombres": "Daniel Sandoval",
    "email": "daniel@test.com",
    "celular": "0999999999",
    "direccionMatriz": {
        "provincia": "Tungurahua",
        "ciudad": "Ambato",
        "direccionTexto": "Calle principal",
        "esMatriz": true
    }
}
```

### Agregar dirección adicional
```json
POST /api/direccion/1
{
    "provincia": "Pichincha",
    "ciudad": "Quito",
    "direccionTexto": "Av. Amazonas 123",
    "esMatriz": false
}
```

## Reglas de negocio

- El número de identificación debe ser único entre clientes
- Todo cliente debe tener exactamente una dirección matriz
- No puede haber más de una dirección matriz por cliente
- Al eliminar un cliente se eliminan todas sus direcciones automáticamente