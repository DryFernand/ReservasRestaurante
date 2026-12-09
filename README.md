# FyTable

Control de reservas para restaurantes, hecho en C# como proyecto final de Programación I.

**Estudiante:** Dary Fernandez

FyTable sirve para llevar las mesas de un restaurante, sus clientes y las reservas. Antes de guardar una reserva revisa que la mesa tenga espacio para ese grupo y que nadie la tenga ocupada a esa hora. También puedes preguntarle qué mesas quedan libres un día y una hora concretos, y reservar desde ahí.

El proyecto empezó como una aplicación de consola y para la entrega final lo pasé a Windows Forms, lo separé en capas y lo dividí en servidor y cliente.

- Requerimientos: [`docs/Requerimientos.md`](docs/Requerimientos.md)
- Diagrama de clases: [`docs/DiagramaClases.md`](docs/DiagramaClases.md)

## Cómo está armado

Son dos programas. La **API** (ASP.NET Core) es la única que habla con MySQL. La **app de escritorio** (Windows Forms) no sabe nada de la base de datos: le pide todo a la API por HTTP. Así varias computadoras del restaurante pueden usar la app al mismo tiempo contra el mismo servidor.

```
Escritorio (WinForms)  ──HTTP/JSON──▶  Api (ASP.NET Core)  ──ADO.NET──▶  MySQL
```

| Carpeta | Capa | Qué tiene | Usa a |
|---|---|---|---|
| `Entidades` | Dominio | `Entidad` (abstracta), `Mesa`, `Cliente`, `Reserva` y los objetos que viajan por la red | nadie |
| `Datos` | Acceso a datos | `ConexionBD`, `Repositorio<T>` (abstracto) y un repositorio por tabla | Entidades |
| `Negocio` | Reglas | `Restaurante`: disponibilidad, validaciones, CRUD | Datos |
| `Api` | Servidor | Los endpoints REST | Negocio |
| `Escritorio` | Cliente | Las pantallas y `ApiCliente` | Entidades |

Escritorio solo referencia a Entidades. Si alguien quisiera conectarse a MySQL desde la interfaz no podría, porque ese proyecto ni siquiera ve la capa de datos.

## Cómo ejecutarlo

Hace falta el [.NET 8 SDK](https://dotnet.microsoft.com/download) y MySQL 8.

Primero copia `Api/appsettings.example.json` como `Api/appsettings.json` y pon tu usuario y contraseña de MySQL. Ese archivo está en el `.gitignore`, así que tu contraseña no se sube al repositorio.

Después, en una terminal:

```bash
dotnet run --project Api
```

La primera vez crea la base `reservas_restaurante`, las tablas y unos datos de ejemplo (5 mesas, 2 clientes y una reserva). Deja esa terminal abierta y en otra:

```bash
dotnet run --project Escritorio
```

En Visual Studio se abre `FyTable.sln` y se ponen Api y Escritorio como proyectos de inicio.

La API escucha en `http://localhost:5080`. Para usar la app desde otra computadora de la red, define la variable de entorno `RESERVAS_API_URL` con la dirección del servidor (por ejemplo `http://192.168.1.10:5080/`).

Ojo con Windows 11: si tienes **Smart App Control** activado, puede bloquear la app recién compilada con un error de "Application Control policy". No es un error del código. Se desactiva en Seguridad de Windows → Control de aplicaciones y navegador.

## Pantallas

Todo pasa en una sola ventana. Al principio quería abrir una ventana por módulo, pero había que estar cerrándolas, así que cambié a navegación: cada módulo es un `UserControl` que se muestra dentro de la ventana principal, y la pantalla anterior se guarda en una pila. El botón **← Atrás** (o `Alt + ←`) vuelve a ella.

| Vista | Qué se hace ahí |
|---|---|
| `VistaInicio` | Totales de mesas, clientes, reservas de hoy y reservas activas, y botones a los módulos |
| `VistaMesas` | Agregar, editar, eliminar y buscar mesas por número o ubicación |
| `VistaClientes` | Lo mismo con clientes, buscando por cédula, nombre o teléfono |
| `VistaReservas` | Crear, reprogramar, cancelar y eliminar reservas. Se filtra por estado, por día y por cliente |
| `VistaDisponibilidad` | Mesas libres para una fecha, hora y cantidad de personas. Desde aquí se salta a Reservas con la mesa ya puesta |

Los colores son neutros: barra negra, fondo gris claro y tarjetas blancas. Está todo en `Escritorio/Servicios/Estilo.cs`.

## API

| Método | Ruta | Para qué |
|---|---|---|
| GET / POST | `/api/mesas` | Listar o agregar mesas |
| PUT / DELETE | `/api/mesas/{numero}` | Editar o eliminar una mesa |
| GET / POST | `/api/clientes` | Listar o agregar clientes |
| PUT / DELETE | `/api/clientes/{cedula}` | Editar o eliminar un cliente |
| GET | `/api/reservas?dia=&estado=` | Listar reservas (los dos filtros son opcionales) |
| POST | `/api/reservas` | Crear una reserva |
| PUT / DELETE | `/api/reservas/{id}` | Reprogramar o eliminar |
| POST | `/api/reservas/{id}/cancelar` | Cancelar |
| GET | `/api/disponibilidad?fecha=&personas=` | Mesas libres |
| GET | `/api/resumen` | Los totales de la pantalla de inicio |

Cuando algo no cumple una regla (cédula mal escrita, mesa ocupada, etc.) la API responde 400 con `{ "mensaje": "..." }` y la app muestra ese texto en un cuadro de diálogo.

## Base de datos

El script está en [`Datos/BaseDatos.sql`](Datos/BaseDatos.sql) y va incrustado dentro de la DLL de Datos, para no tener que copiarlo a mano junto al ejecutable.

| Tabla | Columnas | Llaves e índices |
|---|---|---|
| `mesas` | numero, capacidad, ubicacion | PK `numero` |
| `clientes` | cedula, nombre, telefono | PK `cedula` |
| `reservas` | id, cedula, mesa, fecha, personas, estado | PK `id`, FK a clientes y a mesas, índices `(mesa, fecha)` y `(estado, fecha)` |

Uso MySQL porque ya lo tenía montado desde la tarea 4. Todas las consultas van con parámetros (`@numero`, `@cedula`…), nunca concatenando lo que escribe el usuario.

## Programación orientada a objetos

| Tema | Dónde está |
|---|---|
| Clases | `Mesa`, `Cliente`, `Reserva`, `Restaurante`, `ConexionBD`, los repositorios, las vistas, `ApiCliente` |
| Constructores | `Mesa(numero, capacidad, ubicacion)`, `Cliente(cedula, nombre, telefono)`, dos en `Reserva`, dos en `VistaReservas`, y los repositorios llaman a `base(bd)` |
| Encapsulamiento | Los campos son privados y las propiedades validan (`Capacidad`, `Telefono`, `Nombre`). Una `Reserva` solo cambia con `Reprogramar()` o `Cancelar()` |
| Clases abstractas | `Entidad`, con `Clave` y `Descripcion()` abstractos. `Repositorio<T>`, que deja abstractos la tabla, la consulta, `Leer()`, `Insertar()` y `Actualizar()` |
| Herencia y polimorfismo | Las tres entidades heredan de `Entidad`, y como `ToString()` usa `Descripcion()`, los `ComboBox` muestran "Mesa 2 · 4 personas · Salón" sin código extra. Las vistas heredan de `UserControl` e implementan `IVista`, así la ventana principal las maneja todas igual |
| Sobrecargas | `Reserva(...)`, `VistaReservas(...)`, `Restaurante.CrearReserva(...)` y `Restaurante.MesasDisponibles(...)`, dos versiones de cada una |
| Genéricos | `Repositorio<T> where T : Entidad` |
| Excepciones | Entidades y negocio lanzan `ArgumentException` o `InvalidOperationException`. La API las convierte en 400 y la app las muestra |

## Optimización

Lo que más cambió fue la disponibilidad. En la versión de consola traía todas las reservas a memoria y las recorría con LINQ cada vez que alguien preguntaba por una mesa, y con pocas reservas no se notaba, pero eso crece sin límite. Ahora `ReservaRepositorio.MesasOcupadas()` le pide a MySQL solo las mesas ocupadas dentro de las 2 horas alrededor de la fecha pedida, con el índice `(mesa, fecha)`. El resultado va a un `HashSet<int>` y comprobar cada mesa es inmediato.

Otras cosas más pequeñas:

- Reglas como "esta mesa tiene reservas activas" se resuelven con un `EXISTS`, `COUNT` o `MAX` en SQL, sin traer filas.
- El filtro de reservas por día y estado va en el `WHERE`, así por la red viaja solo lo que se va a mostrar.
- Cada operación abre y cierra su conexión con `using`. MySqlConnector las reutiliza con su pool.
- La app tiene un solo `HttpClient` estático, que es lo que recomienda Microsoft.
- Las llamadas a la API son `async`, y la ventana no se congela mientras espera.

## Sin `Main`

Ningún proyecto tiene `static void Main`. La API y la app arrancan con instrucciones de nivel superior en `Program.cs`. En la app hubo un detalle: Windows Forms necesita un hilo STA y las instrucciones de nivel superior no aceptan `[STAThread]`. Lo resolví creando un `Thread`, poniéndolo en `ApartmentState.STA` y corriendo ahí `Application.Run(new FormPrincipal())`.

## Entregas

| Tarea | Qué se hizo | Versión |
|---|---|---|
| 2 | Estructura base, CRUD en memoria con listas y diccionarios | tag `tarea-2` |
| 3 | Paso a programación orientada a objetos | tag `tarea-3` |
| 4 | Conexión con MySQL | tag `tarea-4` |
| Final | FyTable: Windows Forms, capas y servidor/cliente | rama `main` |
