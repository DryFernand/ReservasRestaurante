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

## Funcionalidades (Tarea 2)

| Módulo  | Agregar | Buscar | Modificar | Eliminar | Listar | Extra |
|---------|:-:|:-:|:-:|:-:|:-:|---|
| Mesas    | ✓ | número, capacidad mínima, ubicación | ✓ | ✓ | ✓ | |
| Clientes | ✓ | cédula, nombre, teléfono | ✓ | ✓ | ✓ | |
| Reservas | ✓ | número, cédula, fecha, mesa, estado | ✓ | ✓ | ✓ | Cancelar |
| Disponibilidad | | | | | | Mesas libres por fecha/hora y personas |

- Datos en memoria con `Dictionary` (mesas, clientes) y `List` paralelas (reservas).
- Validación de toda entrada: números, rangos, cédula (11 dígitos), teléfono (10 dígitos), fechas futuras, confirmaciones s/n.
- Reglas: una mesa queda ocupada 2 horas por reserva; no se puede eliminar una mesa o cliente con reservas activas; no se puede bajar la capacidad de una mesa por debajo de una reserva activa.
- Errores inesperados se capturan con `try/catch`; el programa solo termina al elegir **Salir** y confirmar.
- Se cargan datos de ejemplo al iniciar.

## Entregas

| Tarea | Descripción | Versión |
|---|---|---|
| 2 | Estructura base: CRUD en memoria con listas y diccionarios | tag `tarea-2` |
| 3 | Continuación de la base | tag `tarea-3` |
| 4 | Modelo de datos (clases `Mesa`, `Cliente`, `Reserva`) | tag `tarea-4` |
