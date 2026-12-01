# TaskManager

## Estado actual

Solución en desarrollo sobre .NET 10. Incluye una API de tareas, una interfaz Blazor Server y un servicio separado de identidad. Identity permite registrar e iniciar sesión con JWT; Web contiene la API protegida y las páginas de autenticación.

Se añadió una primera página de Dashboard con tarjetas de métricas y una barra de progreso. Es por ahora una maqueta visual: usa un modelo inicializado localmente y todavía no obtiene datos de tareas.

## Proyectos

| Proyecto | Responsabilidad |
| --- | --- |
| `TaskManager.Domain` | Entidades y enums del dominio de tareas. |
| `TaskManager.Application` | Servicios, DTOs e interfaces de aplicación. |
| `TaskManager.Infrastructure` | Persistencia SQL Server, Entity Framework Core y repositorios. |
| `TaskManager.Contracts` | Requests y responses compartidos entre Web e Identity. |
| `TaskManager.Identity` | Registro, inicio de sesión, validación de credenciales y emisión de JWT. |
| `TaskManager.Web` | Interfaz Blazor Server y API protegida de tareas. |
| `TaskManager.Identity.UnitTests` | Pruebas unitarias de reglas de credenciales. |
| `TaskManager.Identity.IntegrationTests` | Pruebas HTTP de registro e inicio de sesión. |

## Funcionalidad implementada

### Tareas y persistencia

- API para crear, consultar, actualizar y eliminar tareas.
- Operaciones de tareas filtradas por el identificador del usuario autenticado.
- Persistencia de tareas, comparticiones y tareas programadas con EF Core y SQL Server.
- Repositorio, `UnitOfWork`, servicios de Application y DTOs para tareas.

### Identidad e interfaz

- Endpoints `POST /api/auth/register` y `POST /api/auth/login`.
- Hash de contraseñas con `IPasswordHasher`, validación de registro y normalización de nombre/correo.
- Emisión de JWT con claims de identificador, nombre y correo.
- Validación de JWT y protección de la API de tareas con `[Authorize]`.
- Páginas Blazor de registro e inicio de sesión, proveedor de estado de autenticación y menú de sesión.
- Contratos de autenticación compartidos mediante `TaskManager.Contracts`.
- Manejo centralizado de excepciones en el host de Identity.

### Interfaz de Dashboard

- Página con métricas para total, pendientes, en progreso, completadas y vencidas.
- Indicador visual de porcentaje de tareas completadas.
- Enlace visual para crear una tarea; aún no existe una página de tareas que complete ese flujo.

### Pruebas disponibles

- Pruebas unitarias para normalización de nombre/correo y reglas de contraseña.
- Pruebas de integración de Identity para registro correcto, inicio de sesión correcto y contraseña incorrecta, usando `WebApplicationFactory` y una base InMemory.

## Limitaciones y pendientes conocidos

- **Dashboard sin datos reales:** sus métricas se calculan desde un modelo local vacío; falta consultar tareas y calcular los totales a partir de la API o Application.
- **Rutas duplicadas:** `Home.razor` y `Dashboard.razor` declaran la ruta `/`; hay que decidir cuál será la página inicial y asignar rutas distintas o retirar la página sobrante.
- **Sesión no persistente:** `TokenSession` mantiene el JWT en memoria del circuito Blazor. Al terminar o recrear el circuito, el usuario puede perder la sesión.
- **La interfaz aún no consume la API de tareas:** el cliente registrado llama a Identity, pero no hay un cliente de tareas que adjunte el bearer token para listar, crear o modificar tareas desde Blazor.
- **Enlace de creación sin destino:** Dashboard muestra `/tasks/create`, pero no se encontró una página para esa ruta.
- **Clave JWT de desarrollo versionada:** los archivos de configuración contienen una clave de ejemplo; debe usarse configuración segura por ambiente antes de desplegar.
- **Migración de tareas heredada:** la migración inicial y el snapshot de `TaskManagerDbContext` aún contienen `Users` y relaciones que ya no forman parte del modelo actual de Infrastructure.
- **Respuestas de tareas:** `GET /api/tasks/{taskId}` devuelve `200` con `null` cuando no encuentra la tarea; debe responder `404`.
- **Errores y pruebas de Web:** el middleware centralizado está en Identity; faltan manejo HTTP coherente y pruebas de autorización, aislamiento por usuario y persistencia para Web.
- Todavía no se expone el cambio de estado por API ni están implementadas la compartición efectiva y la ejecución de tareas programadas.

## Próximos pasos recomendados

1. Resolver la ruta duplicada entre Home y Dashboard, y definir cuál será la pantalla inicial protegida.
2. Conectar el Dashboard con datos reales; agregar un servicio/endpoint de resumen o derivar las métricas desde las tareas del usuario autenticado.
3. Implementar las páginas y operaciones de tareas, empezando por listado y creación; adjuntar y validar el JWT en las llamadas protegidas.
4. Definir persistencia y expiración de la sesión JWT de acuerdo con el modelo de seguridad de Blazor Server.
5. Reemplazar la clave de ejemplo por secretos o variables de entorno compartidos entre Identity y Web.
6. Alinear la migración y el snapshot de tareas con el modelo actual, y planear la actualización de bases existentes sin perder datos.
7. Responder `404` en `GetById` cuando no exista una tarea y estandarizar los errores HTTP de Web.
8. Ampliar las pruebas para JWT, autorización, datos por usuario, persistencia, Dashboard y flujos de interfaz.
9. Agregar cambio de estado y luego compartición con aplicación de permisos.
10. Implementar tareas programadas y decidir si requieren procesamiento de fondo y notificaciones.
11. Priorizar perfil, preferencias e internacionalización según las necesidades del producto.

## Alcance futuro

Compartición funcional, procesamiento de tareas programadas y notificaciones, perfil y preferencias, y mejoras de Dashboard. OData o más microservicios pueden evaluarse cuando haya una necesidad concreta.
