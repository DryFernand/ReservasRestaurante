# Documento de requerimientos

**Proyecto:** FyTable, control de reservas para restaurantes  
**Estudiante:** Dary Fernandez  
**Asignatura:** Programación I

## 1. Idea del proyecto

Pensé en un restaurante pequeño que todavía apunta las reservas en una libreta. Funciona hasta que un viernes alguien anota la mesa 4 a las 8:00 y otra persona la vuelve a dar a las 8:30, porque no vio la línea de arriba. También pasa que sientan a seis personas en una mesa de cuatro, o que un cliente llama preguntando si hay espacio para mañana y quien contesta tiene que revisar página por página.

FyTable reemplaza esa libreta. El personal registra las mesas del local, los clientes y las reservas, y el sistema se niega a guardar una reserva si la mesa no tiene capacidad o si ya está ocupada en ese horario. Tomé 2 horas como lo que dura una cena normal, así que dos reservas de la misma mesa tienen que estar separadas por al menos eso.

Lo que busco con el sistema:

- Que no se puedan dar dos reservas de la misma mesa que se crucen.
- Saber rápido qué mesas están libres para un día, una hora y una cantidad de personas.
- Guardar las reservas canceladas en vez de borrarlas, para tener historial.
- Que más de una computadora del restaurante pueda trabajar con los mismos datos a la vez.

## 2. Quién lo usa

| Actor | Qué hace |
|---|---|
| Recepcionista o anfitrión | Registra clientes, crea, cambia y cancela reservas y consulta qué mesas hay libres |
| Administrador | Lo mismo, y además da de alta las mesas del local (número, capacidad, ubicación) |

En esta versión no hay inicio de sesión, así que los dos actores usan las mismas pantallas. Separar permisos quedó fuera del alcance.

## 3. Requerimientos funcionales

| Código | Requerimiento |
|---|---|
| RF-01 | Registrar mesas con número único, capacidad de 1 a 20 personas y ubicación (Terraza, Salón, Privado…). |
| RF-02 | Cambiar la capacidad y la ubicación de una mesa. No se puede bajar la capacidad por debajo de una reserva activa que ya tenga. |
| RF-03 | Eliminar una mesa, pero solo si no tiene reservas activas. |
| RF-04 | Registrar clientes con cédula de 11 dígitos, nombre y teléfono de 10 dígitos. La cédula no se repite. |
| RF-05 | Cambiar el nombre y el teléfono de un cliente. Eliminarlo solo si no tiene reservas activas. |
| RF-06 | Crear una reserva con cliente, mesa, fecha y hora futura, y cantidad de personas. |
| RF-07 | Una reserva ocupa la mesa 2 horas. No se acepta otra reserva activa de esa mesa que caiga dentro de ese tiempo. |
| RF-08 | La cantidad de personas no puede pasar de la capacidad de la mesa. |
| RF-09 | Reprogramar una reserva activa (mesa, fecha, personas) con las mismas validaciones de cuando se crea. |
| RF-10 | Cancelar una reserva. Queda guardada con estado *Cancelada*. |
| RF-11 | Eliminar una reserva de forma definitiva. |
| RF-12 | Consultar las mesas libres para una fecha, hora y cantidad de personas, y reservar desde esa misma consulta. |
| RF-13 | Listar y buscar mesas, clientes y reservas. Las reservas se filtran por estado, por día y por cliente. |
| RF-14 | Mostrar al entrar cuántas mesas, clientes, reservas de hoy y reservas activas hay. |

## 4. Requerimientos no funcionales

| Código | Requerimiento |
|---|---|
| RNF-01 | Aplicación de escritorio con interfaz gráfica en Windows Forms. |
| RNF-02 | Los datos se guardan en MySQL 8. |
| RNF-03 | El código está separado en capas: entidades, datos, negocio, servidor y presentación. |
| RNF-04 | Arquitectura distribuida. Una API REST es la única que toca la base de datos, y las apps de escritorio se conectan a ella por la red. |
| RNF-05 | Todas las consultas SQL usan parámetros. |
| RNF-06 | Si el usuario mete un dato inválido o se cae la conexión, la app muestra un mensaje y sigue abierta. |
| RNF-07 | La ventana no se congela mientras espera al servidor. |
| RNF-08 | C# con .NET 8, aplicando clases, constructores, encapsulamiento, herencia, clases abstractas y sobrecargas. |

## 5. Entidades

| Entidad | Datos | Qué hace |
|---|---|---|
| Mesa | Número, capacidad, ubicación | Rechaza capacidades fuera de 1 a 20 y ubicaciones vacías |
| Cliente | Cédula, nombre, teléfono | Revisa que cédula y teléfono tengan la cantidad de dígitos correcta |
| Reserva | Id, cliente, mesa, fecha, personas, estado | `Reprogramar()` y `Cancelar()` |

El detalle de cada clase está en [DiagramaClases.md](DiagramaClases.md).
