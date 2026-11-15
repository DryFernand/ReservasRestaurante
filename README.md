# Control de Reservas para Restaurante

Aplicación de consola en C# para registrar mesas, clientes y reservas. Permite crear reservas, consultar disponibilidad y cancelar registros.

**Asignatura:** Programación I  
**Estudiante:** Dary Fernandez

## Cómo ejecutar

Requiere [.NET 8 SDK](https://dotnet.microsoft.com/download).

```bash
cd ReservasRestaurante
dotnet run
```

## Estructura (Tarea 3: Programación Orientada a Objetos)

```
ReservasRestaurante/
├── Program.cs              Punto de entrada
├── Modelos/
│   ├── Mesa.cs             Número, capacidad, ubicación
│   ├── Cliente.cs          Cédula, nombre, teléfono
│   └── Reserva.cs          Cliente, mesa, fecha, personas, estado (enum EstadoReserva)
├── Servicios/
│   └── Restaurante.cs      Colecciones de objetos y reglas del negocio
└── Interfaz/
    ├── Consola.cs          Lectura y validación de entradas
    └── Menu.cs             Menús y pantallas
```

- **Encapsulamiento:** cada clase valida sus propios datos en propiedades y constructores; los campos son privados y lo que no debe cambiar es de solo lectura.
- **Objetos relacionados:** una `Reserva` guarda referencias a su `Cliente` y su `Mesa`.
- **Comportamiento en los objetos:** `Reserva.Cancelar()`, `Reserva.Reprogramar()`, `Reserva.OcupaMesa()`, `ToString()` en cada modelo.
- **Separación de responsabilidades:** modelos, lógica (`Restaurante`) e interfaz (`Menu`, `Consola`).
- **Excepciones:** los modelos y el servicio lanzan `ArgumentException` / `InvalidOperationException`; el menú las captura y muestra el mensaje.

## Funcionalidades

| Módulo  | Agregar | Buscar | Modificar | Eliminar | Listar | Extra |
|---------|:-:|:-:|:-:|:-:|:-:|---|
| Mesas    | ✓ | número, capacidad mínima, ubicación | ✓ | ✓ | ✓ | |
| Clientes | ✓ | cédula, nombre, teléfono | ✓ | ✓ | ✓ | |
| Reservas | ✓ | número, cédula, fecha, mesa, estado | ✓ | ✓ | ✓ | Cancelar |
| Disponibilidad | | | | | | Mesas libres por fecha/hora y personas |

- Datos en memoria con listas de objetos (`List<Mesa>`, `List<Cliente>`, `List<Reserva>`).
- Validación de toda entrada: números, rangos, cédula (11 dígitos), teléfono (10 dígitos), fechas futuras, confirmaciones s/n.
- Reglas: una mesa queda ocupada 2 horas por reserva; no se puede eliminar una mesa o cliente con reservas activas; no se puede bajar la capacidad de una mesa por debajo de una reserva activa.
- Errores inesperados se capturan con `try/catch`; el programa solo termina al elegir **Salir** y confirmar.
- Se cargan datos de ejemplo al iniciar.

## Entregas

| Tarea | Descripción | Versión |
|---|---|---|
| 2 | Estructura base: CRUD en memoria con listas y diccionarios | tag `tarea-2` |
| 3 | Transformación a Programación Orientada a Objetos | tag `tarea-3` |
| 4 | Modelo de datos | tag `tarea-4` |
