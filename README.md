# AgroManager

**Sistema de gestión de pedidos e inventario para un distribuidor de insumos agrícolas.**

AgroManager es un proyecto personal desarrollado con el objetivo de profundizar en C#, .NET y el desarrollo backend mediante la resolución de problemas habituales de gestión comercial.

## Objetivo

Construir una aplicación que permita administrar productos, controlar existencias, gestionar clientes y procesar pedidos, priorizando la consistencia de los datos, la seguridad y la mantenibilidad del código.

El sistema está pensado para funcionar con una API centralizada, a la que podrán conectarse distintos clientes de escritorio dentro de una organización.

## Tecnologías

- **Lenguaje:** C#
- **Backend:** ASP.NET Core Web API (.NET 10)
- **ORM:** Entity Framework Core
- **Base de datos actual:** SQLite
- **Base de datos prevista:** PostgreSQL
- **Autenticación:** JWT (JSON Web Tokens)
- **Gestión de contraseñas:** ASP.NET Core PasswordHasher
- **Control de versiones:** Git y GitHub
- **Entorno de despliegue previsto:** Linux / Ubuntu Server

## Funcionalidades implementadas

### Gestión comercial

- [x] Gestión de productos.
- [x] Activación y desactivación lógica de productos.
- [x] Separación de lógica de negocio de productos mediante ProductService.
- [x] Gestión de categorías.
- [x] Gestión de clientes.
- [x] Activación y desactivación lógica de clientes.
- [x] Validación de clientes activos al crear pedidos.
- [x] Gestión de pedidos.
- [x] Confirmación de pedidos e inicio de su procesamiento.
- [x] Registro de despachos parciales y completos.
- [x] Reserva de stock al confirmar pedidos.
- [x] Distribución de reservas entre múltiples lotes/pallets.
- [x] Selección de lotes mediante criterio FEFO para reservar existencias.
- [x] Liberación automática de reservas pendientes al cancelar pedidos.
- [x] Conservación de las cantidades ya despachadas al cancelar pedidos.
- [x] Registro de movimientos de auditoría para reservas, despachos y liberaciones.
- [x] Consulta de reservas de inventario.
- [x] Filtrado de reservas por pedido, detalle, producto y lote/pallet.
- [x] Paginación y consulta individual de reservas.
- [x] Consulta del historial de movimientos de auditoría de reservas.
- [x] Filtrado de movimientos de reserva por reserva, usuario, tipo y rango de fechas.
- [x] Paginación y consulta individual de movimientos de auditoría de reservas.
- [x] Control de concurrencia optimista en pedidos, detalles y lotes/pallets.
- [x] Uso de transacciones para garantizar la consistencia de las operaciones de reserva, despacho y cancelación.
- [x] Descuento automático del stock mediante los lotes disponibles.
- [x] Registro de movimientos de inventario asociados a los despachos.
- [x] Cálculo de cantidades despachadas y pendientes por detalle del pedido.
- [x] Actualización automática del estado del pedido según el progreso del despacho.
- [x] Gestión de proveedores (CRUD).
- [x] Activación y desactivación lógica de proveedores.
- [x] Validación de documentos únicos para proveedores, sin distinguir mayúsculas y minúsculas.
- [x] Modelado inicial de entidades relacionadas con inventario.
- [x] Definición de unidades de medida y tipos de movimientos de inventario.
- [x] Validador de cantidades según la unidad de medida.
- [x] Programación de entregas de proveedores.
- [x] Listado y consulta de entregas programadas.
- [x] Registro de recepciones parciales y completas.
- [x] Generación automática de lotes/pallets al recibir mercadería.
- [x] Consulta de lotes y pallets.
- [x] Consulta de lotes asociados a un producto.
- [x] Registro automático de movimientos de inventario asociados a las recepciones.
- [x] Consulta de movimientos de inventario.
- [x] Filtrado de movimientos por producto, tipo y rango de fechas.
- [x] Combinación de filtros en las consultas de movimientos.
- [x] Paginación de resultados en el historial de movimientos.
- [x] Consulta individual de movimientos por ID.
- [x] Asociación de movimientos con productos, lotes/pallets y usuarios responsables.
- [x] Actualización de las cantidades recibidas y pendientes de cada entrega.
- [x] Cancelación de entregas programadas y parcialmente recibidas.
- [x] Conservación de lotes y movimientos de inventario al cancelar entregas parcialmente recibidas.
- [x] Validación de estados para impedir nuevas recepciones en entregas canceladas.
- [x] Validación del estado del proveedor antes de programar entregas y registrar recepciones.

### Autenticación y usuarios

- [x] Inicialización del primer administrador.
- [x] Inicio de sesión mediante JWT.
- [x] Almacenamiento seguro de contraseñas mediante hashing.
- [x] Creación de empleados por parte de administradores.
- [x] Listado y consulta de usuarios.
- [x] Desactivación de empleados.
- [x] Autorización de endpoints según roles.
- [x] Validación del estado de la cuenta en cada petición autenticada.
- [x] Invalidación efectiva del acceso de cuentas desactivadas, incluso con JWT previamente emitidos.
- [x] Validación de nombres de usuario únicos, sin distinguir mayúsculas y minúsculas.

## Funcionalidades en desarrollo y planificadas
- [ ] Asignación automática de nuevo stock disponible a pedidos pendientes de completar sus reservas.
- [ ] Seguimiento del estado de los pedidos hasta su entrega efectiva al cliente.
- [ ] Pruebas automatizadas de concurrencia y validación de consistencia de las operaciones de inventario.
- [ ] Validación y ampliación de reglas de negocio.
- [ ] Trazabilidad de operaciones realizadas por usuarios.
- [ ] Pruebas automatizadas.
- [ ] Procesamiento de tareas en segundo plano.
- [ ] Migración de SQLite a PostgreSQL.
- [ ] Despliegue en Linux.

## Autenticación y autorización

AgroManager utiliza JWT para autenticar a los usuarios y proteger los endpoints de la API.

El sistema contempla dos roles:

- **Admin:** puede gestionar las cuentas de empleados y acceder a las operaciones administrativas.
- **Employee:** puede acceder a las funcionalidades operativas autorizadas, pero no administrar usuarios.

No existe un registro público de usuarios. El primer administrador se crea mediante un proceso de inicialización protegido por un secreto configurado fuera del código fuente. A partir de ese momento, los administradores pueden crear empleados.

Las contraseñas no se almacenan en texto plano: se procesan mediante `PasswordHasher<User>`.

Los JWT incluyen la identidad y el rol del usuario, y tienen una duración configurable. Además, un middleware consulta el estado actual de la cuenta en SQLite para impedir que una cuenta desactivada continúe utilizando un token previamente emitido.

### Configuración local

La configuración sensible se administra mediante **.NET User Secrets**, evitando almacenar claves y secretos en el repositorio.

Las claves necesarias son:

- `Jwt:SigningKey`: clave utilizada para firmar y validar los JWT. Debe ser una clave aleatoria segura, codificada en Base64, de al menos 32 bytes.
- `AdminSetup:Secret`: secreto independiente utilizado para autorizar la inicialización del primer administrador.

Para configurar el proyecto en un entorno local:

```powershell
dotnet user-secrets init
dotnet user-secrets set "Jwt:SigningKey" "<CLAVE_BASE64_SEGURA>"
dotnet user-secrets set "AdminSetup:Secret" "<SECRETO_ALEATORIO_SEGURO>"
```

Los valores anteriores son marcadores de posición: deben reemplazarse por secretos generados de forma segura. Nunca deben incluirse en Git.

Los parámetros no sensibles del JWT se configuran en `appsettings.json`, incluyendo issuer, audience y tiempo de expiración.

### Endpoints de autenticación

| Método | Endpoint | Descripción |
|---|---|---|
| POST | `/api/Autenticacion/inicializar` | Inicializa el primer administrador |
| POST | `/api/Autenticacion/iniciar-sesion` | Inicia sesión y genera un JWT |

La inicialización requiere enviar el secreto configurado en el encabezado `X-Admin-Setup`. Solo puede realizarse cuando todavía no existen usuarios registrados.

### Endpoints de usuarios

Todos estos endpoints requieren autenticación y el rol `Admin`.

| Método | Endpoint | Descripción |
|---|---|---|
| POST | `/api/Usuarios` | Crear empleado |
| GET | `/api/Usuarios` | Listar usuarios |
| GET | `/api/Usuarios/{id}` | Consultar usuario |
| PATCH | `/api/Usuarios/{id}/desactivar` | Desactivar empleado |

### Endpoints de productos

Todos los endpoints requieren autenticación mediante JWT. Las operaciones de activación y desactivación requieren el rol `Admin`.

| Método | Endpoint | Descripción | Permiso |
|---|---|---|---|
| POST | `/api/Productos` | Crear producto | Autenticado |
| GET | `/api/Productos` | Listar productos activos | Autenticado |
| GET | `/api/Productos/{id}` | Consultar producto por ID | Autenticado |
| PUT | `/api/Productos/{id}` | Actualizar producto | Autenticado |
| PATCH | `/api/Productos/{id}/activar` | Activar producto | Admin |
| PATCH | `/api/Productos/{id}/desactivar` | Desactivar producto | Admin |

Los productos utilizan una desactivación lógica mediante la propiedad `IsActive`, conservando sus registros y relaciones históricas.

El listado general devuelve únicamente productos activos, mientras que la consulta individual permite recuperar también productos desactivados.

La eliminación física de productos no está disponible.

### Endpoints de clientes

Todos los endpoints requieren autenticación mediante JWT. Las operaciones de activación y desactivación requieren el rol `Admin`.

| Método | Endpoint | Descripción | Permiso |
|---|---|---|---|
| POST | `/api/clientes` | Crear cliente | Autenticado |
| GET | `/api/clientes` | Listar clientes activos | Autenticado |
| GET | `/api/clientes/{id}` | Consultar cliente por ID | Autenticado |
| PUT | `/api/clientes/{id}` | Actualizar cliente | Autenticado |
| PATCH | `/api/clientes/{id}/activar` | Activar cliente | Admin |
| PATCH | `/api/clientes/{id}/desactivar` | Desactivar cliente | Admin |

Los clientes utilizan una desactivación lógica mediante la propiedad `Activo`, conservando sus registros y relaciones históricas.

El listado general devuelve únicamente clientes activos, mientras que la consulta individual permite recuperar también clientes desactivados.

No se permite crear pedidos para clientes desactivados. La eliminación física de clientes no está disponible.

### Endpoints de proveedores

Todos los endpoints requieren autenticación. Las operaciones de creación, modificación, activación y desactivación requieren el rol `Admin`.

| Método | Endpoint | Descripción | Permiso |
|---|---|---|---|
| POST | `/api/proveedores` | Crear proveedor | Admin |
| GET | `/api/proveedores` | Listar proveedores | Autenticado |
| GET | `/api/proveedores/{id}` | Consultar proveedor | Autenticado |
| PUT | `/api/proveedores/{id}` | Actualizar proveedor | Admin |
| PATCH | `/api/proveedores/{id}/activar` | Activar proveedor | Admin |
| PATCH | `/api/proveedores/{id}/desactivar` | Desactivar proveedor | Admin |

Los proveedores utilizan una desactivación lógica mediante la propiedad `Activo`, conservando sus registros y relaciones históricas.

El documento de cada proveedor debe ser único. La comparación no distingue mayúsculas y minúsculas y la restricción también está garantizada mediante un índice único en la base de datos.

### Endpoints de pedidos

Todos los endpoints requieren autenticación mediante JWT.

| Método | Endpoint | Descripción |
|---|---|---|
| GET | `/api/pedidos` | Listar pedidos |
| GET | `/api/pedidos/{id}` | Consultar pedido por ID |
| POST | `/api/pedidos` | Crear pedido |
| PATCH | `/api/pedidos/{id}/confirmar` | Confirmar pedido |
| PATCH | `/api/pedidos/{id}/iniciar-proceso` | Iniciar procesamiento del pedido |
| POST | `/api/pedidos/{id}/despachos` | Registrar despacho parcial o completo |
| PATCH | `/api/pedidos/{id}/cancelar` | Cancelar pedido y liberar reservas pendientes |

Los pedidos comienzan en estado `Pendiente` y deben confirmarse antes de iniciar su procesamiento.

Al confirmar un pedido, el sistema reserva automáticamente el stock disponible, distribuyendo las cantidades entre los lotes existentes mediante el criterio FEFO. Si no existe stock suficiente, se reserva la cantidad disponible y el pedido conserva una cantidad pendiente de reserva.

Los despachos consumen las reservas correspondientes y descuentan el stock físico de los lotes utilizados. Pueden realizarse de forma parcial o completa. Cada despacho genera movimientos de inventario de tipo `Venta` y movimientos de auditoría asociados a las reservas.

Los pedidos pueden cancelarse mientras se encuentren en estado `Pendiente`, `Confirmado`, `EnProceso` o `ParcialmenteEnviado`. Al cancelarlos, el sistema libera las reservas pendientes, conservando las cantidades que ya fueron despachadas.

La cantidad pendiente de cada reserva se calcula descontando de la cantidad reservada las cantidades despachadas y liberadas.

El sistema utiliza control de concurrencia optimista para detectar modificaciones simultáneas sobre pedidos, detalles y lotes/pallets. Las operaciones transaccionales revierten sus cambios cuando se detecta un conflicto de concurrencia.

Los estados del pedido se actualizan según el progreso:

- `Pendiente`: pedido creado, todavía sin confirmar.
- `Confirmado`: pedido confirmado y stock disponible reservado.
- `EnProceso`: pedido preparado para comenzar los despachos.
- `ParcialmenteEnviado`: se despachó una parte del pedido.
- `Enviado`: todos los productos fueron despachados.
- `Cancelado`: pedido cancelado y reservas pendientes liberadas.

### Endpoints de entregas programadas

Todos los endpoints requieren autenticación mediante JWT. Actualmente, las operaciones están disponibles para usuarios autenticados, independientemente de su rol.

| Método | Endpoint | Descripción |
|---|---|---|
| POST | `/api/entregasprogramadas` | Programar una entrega |
| GET | `/api/entregasprogramadas` | Listar entregas programadas |
| GET | `/api/entregasprogramadas/{id}` | Consultar una entrega |
| POST | `/api/entregasprogramadas/{id}/recepciones` | Registrar una recepción de mercadería |
| PATCH | `/api/entregasprogramadas/{id}/cancelar` | Cancelar una entrega programada |

Las recepciones pueden realizarse de forma parcial o completa. Cada recepción genera automáticamente un lote/pallet y un movimiento de inventario asociado.

Las entregas pueden cancelarse mientras se encuentren en estado `Programada` o `ParcialmenteRecibida`. Si una entrega parcialmente recibida se cancela, las cantidades ya recibidas, sus lotes y movimientos de inventario se conservan. No se permiten nuevas recepciones después de la cancelación.

El sistema actualiza las cantidades recibidas y pendientes de la entrega, modificando su estado según corresponda:

- `Programada`: todavía no se recibió mercadería.
- `ParcialmenteRecibida`: se recibió una parte de la cantidad esperada.
- `Recibida`: se completó la recepción.
- `Cancelada`: entrega cancelada.

### Endpoints de lotes

Todos los endpoints requieren autenticación mediante JWT.

| Método | Endpoint | Descripción |
|---|---|---|
| GET | `/api/lotes` | Listar todos los lotes |
| GET | `/api/lotes/{id}` | Consultar lote por ID |
| GET | `/api/lotes/producto/{productoId}` | Listar lotes de un producto |

Los lotes se generan automáticamente durante el registro de recepciones de mercadería.

La cantidad inicial representa la cantidad recibida originalmente, mientras que la cantidad actual refleja las existencias disponibles en cada lote.

La propiedad `Agotado` se calcula a partir de la cantidad actual del lote.

### Endpoints de movimientos de inventario

Todos los endpoints requieren autenticación mediante JWT.

| Método | Endpoint | Descripción |
|---|---|---|
| GET | `/api/MovimientosInventario` | Listar movimientos de inventario |
| GET | `/api/MovimientosInventario/{id}` | Consultar movimiento por ID |

El listado permite aplicar filtros opcionales mediante parámetros de consulta:

| Parámetro | Descripción |
|---|---|
| `productoId` | Filtrar por ID de producto |
| `tipo` | Filtrar por tipo de movimiento |
| `fechaDesde` | Establecer la fecha inicial del período |
| `fechaHasta` | Establecer la fecha final del período |
| `pagina` | Número de página solicitada |
| `tamanioPagina` | Cantidad de registros por página |

Los filtros pueden combinarse en una misma consulta. `fechaDesde` establece el inicio del período y `fechaHasta` incluye el día completo indicado, independientemente de la hora de sus movimientos.

La paginación devuelve los siguientes metadatos:

- `Pagina`: página solicitada.
- `TamanioPagina`: cantidad de registros por página.
- `TotalRegistros`: cantidad total de movimientos que cumplen los filtros.
- `TotalPaginas`: cantidad total de páginas disponibles.
- `Movimientos`: movimientos correspondientes a la página solicitada.

El tamaño de página predeterminado es de 10 registros y se limita a un máximo de 100.

Los movimientos se ordenan por fecha descendente y, en caso de coincidencia, por ID descendente.

Cada movimiento conserva su relación con el producto, lote/pallet y usuario responsable. También puede estar asociado a un detalle de pedido o a una entrega programada.

Los movimientos de inventario se generan automáticamente durante las recepciones de mercadería y los despachos de pedidos. Este módulo permite consultar el historial de movimientos físicos sin modificar los registros de inventario.

Los movimientos de auditoría de reservas se administran por separado y permiten registrar las reservas, los despachos asociados y las liberaciones de cantidades pendientes.

### Reservas de inventario

Las reservas de inventario representan las cantidades de stock comprometidas para cada detalle de pedido.

Cada reserva está asociada a un lote/pallet y registra:

- Cantidad reservada.
- Cantidad despachada.
- Cantidad liberada.
- Cantidad pendiente.

La cantidad pendiente se obtiene mediante la diferencia entre la cantidad reservada y las cantidades despachadas y liberadas.

El sistema mantiene un historial de movimientos de reserva mediante los siguientes tipos:

- `Reserva`: stock comprometido para un pedido.
- `Despacho`: consumo de una reserva durante un despacho.
- `Liberacion`: liberación de cantidades reservadas que ya no serán utilizadas.

Estos movimientos permiten mantener la trazabilidad de las operaciones sin confundir las reservas con los movimientos físicos de inventario.

### Endpoints de reservas de inventario

Todos los endpoints requieren autenticación mediante JWT.

| Método | Endpoint | Descripción |
|---|---|---|
| GET | `/api/ReservasInventario` | Listar reservas de inventario |
| GET | `/api/ReservasInventario/{id}` | Consultar reserva por ID |

El listado permite aplicar filtros opcionales mediante parámetros de consulta:

| Parámetro | Descripción |
|---|---|
| `pedidoId` | Filtrar por ID de pedido |
| `pedidoDetalleId` | Filtrar por ID del detalle del pedido |
| `productoId` | Filtrar por ID de producto |
| `lotePalletId` | Filtrar por ID de lote/pallet |
| `pagina` | Número de página solicitada |
| `tamanioPagina` | Cantidad de registros por página |

Los filtros pueden combinarse en una misma consulta.

La respuesta incluye los datos de la reserva, el pedido, el producto, el lote/pallet y las cantidades reservadas, despachadas, liberadas y pendientes.

El tamaño de página predeterminado es de 10 registros y se limita a un máximo de 100.

### Endpoints de movimientos de auditoría de reservas

Todos los endpoints requieren autenticación mediante JWT.

| Método | Endpoint | Descripción |
|---|---|---|
| GET | `/api/MovimientosReservaInventario` | Listar movimientos de auditoría de reservas |
| GET | `/api/MovimientosReservaInventario/{id}` | Consultar movimiento de auditoría por ID |

El listado permite aplicar filtros opcionales mediante parámetros de consulta:

| Parámetro | Descripción |
|---|---|
| `reservaInventarioId` | Filtrar por ID de reserva |
| `userId` | Filtrar por ID de usuario responsable |
| `tipoMovimiento` | Filtrar por tipo de movimiento |
| `fechaDesde` | Establecer la fecha inicial del período |
| `fechaHasta` | Establecer la fecha final del período |
| `pagina` | Número de página solicitada |
| `tamanioPagina` | Cantidad de registros por página |

Los filtros pueden combinarse en una misma consulta. `fechaHasta` incluye el día completo indicado, independientemente de la hora de sus movimientos.

La respuesta incluye información del movimiento, la reserva asociada, el pedido, el producto, el lote/pallet y el usuario responsable.

Los movimientos se ordenan por fecha descendente y, en caso de coincidencia, por ID descendente. El tamaño de página predeterminado es de 10 registros y se limita a un máximo de 100.

Para acceder a endpoints protegidos se debe enviar el token recibido durante el inicio de sesión mediante el encabezado:

```http
Authorization: Bearer <JWT>
```

## Objetivos técnicos

Además de implementar las funcionalidades, el proyecto busca explorar:

- Separación de responsabilidades y diseño de aplicaciones backend.
- Modelado relacional y consultas SQL.
- Uso de Entity Framework Core y LINQ.
- Manejo de errores y validación de datos.
- Transacciones y consistencia de operaciones.
- Concurrencia y prevención de inconsistencias en el inventario.
- Autenticación y seguridad de aplicaciones web.
- Identificación y trazabilidad de operaciones realizadas por usuarios.
- Pruebas de lógica de negocio.
- Ejecución, configuración y diagnóstico de aplicaciones en Linux.

## Arquitectura

AgroManager está pensado como un sistema centralizado:

- Una API central desarrollada con ASP.NET Core.
- Una base de datos centralizada.
- Clientes de escritorio que se comunicarán con la API.
- Usuarios individuales para identificar a los empleados que realizan operaciones.

La lógica de negocio y las validaciones importantes estarán del lado del backend, evitando depender de la aplicación cliente para garantizar la integridad de los datos.

## Estado del proyecto

**En desarrollo.**

El proyecto se construye de forma incremental. Las funcionalidades se marcan como completadas cuando están implementadas y verificadas.

## Aprendizajes y documentación

Las decisiones técnicas, los problemas encontrados y las soluciones adoptadas se documentarán a medida que avance el desarrollo.