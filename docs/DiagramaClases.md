# Diagrama de clases

Los diagramas están en Mermaid, así que GitHub los dibuja solo al abrir este archivo. Los separé en tres partes porque en uno solo no se leía nada: primero las entidades, después datos y negocio, y al final la app de escritorio.

## Entidades

```mermaid
classDiagram
    class Entidad {
        <<abstract>>
        +Clave string*
        +Descripcion() string*
        +ToString() string
        #Requerido(valor, campo) string$
    }
    class Mesa {
        +CapacidadMaxima int$
        +Numero int
        +Capacidad int
        +Ubicacion string
        +Mesa(numero, capacidad, ubicacion)
    }
    class Cliente {
        +LargoCedula int$
        +LargoTelefono int$
        +Cedula string
        +Nombre string
        +Telefono string
        +Cliente(cedula, nombre, telefono)
    }
    class Reserva {
        +FormatoFecha string$
        +DuracionHoras int$
        +Id int
        +Fecha DateTime
        +Personas int
        +Estado EstadoReserva
        +EstaActiva bool
        +Reserva(cliente, mesa, fecha, personas)
        +Reserva(id, cliente, mesa, fecha, personas, estado)
        +Reprogramar(mesa, fecha, personas)
        +Cancelar()
    }
    class EstadoReserva {
        <<enumeration>>
        Activa
        Cancelada
    }
    class SolicitudReserva {
        <<record>>
        +Cedula string
        +Mesa int
        +Fecha DateTime
        +Personas int
    }
    class Resumen {
        <<record>>
        +Mesas int
        +Clientes int
        +ReservasHoy int
        +ReservasActivas int
    }

    Entidad <|-- Mesa
    Entidad <|-- Cliente
    Entidad <|-- Reserva
    Reserva --> "1" Cliente
    Reserva --> "1" Mesa
    Reserva --> EstadoReserva
```

## Datos y negocio

```mermaid
classDiagram
    class ConexionBD {
        -cadenaConexion string
        +ConexionBD(cadenaConexion)
        +Abrir() MySqlConnection
        +Inicializar()
    }
    class Repositorio~T~ {
        <<abstract>>
        #bd ConexionBD
        #Tabla string*
        #ColumnaClave string*
        #Consulta string*
        #Orden string*
        #Leer(lector) T*
        +Insertar(T)*
        +Actualizar(T)*
        +ObtenerTodos() List~T~
        +ObtenerPorClave(clave) T
        +Contar() int
        +Eliminar(clave)
        #Consultar(condicion, parametros) List~T~
        #Ejecutar(sql, parametros) int
        #Escalar(sql, parametros) object
    }
    class MesaRepositorio {
        +ObtenerConCapacidad(personas) List~Mesa~
    }
    class ClienteRepositorio
    class ReservaRepositorio {
        +ObtenerFiltradas(dia, estado) List~Reserva~
        +MesasOcupadas(fecha, ignorar) HashSet~int~
        +ExisteActivaDeMesa(numero) bool
        +ExisteActivaDeCliente(cedula) bool
        +MaximoPersonasActivas(numero) int
        +ContarActivas(dia) int
    }
    class Restaurante {
        +ObtenerResumen() Resumen
        +ListarMesas() List~Mesa~
        +AgregarMesa(mesa)
        +ModificarMesa(numero, capacidad, ubicacion)
        +EliminarMesa(numero)
        +ListarClientes() List~Cliente~
        +AgregarCliente(cliente)
        +ModificarCliente(cedula, nombre, telefono)
        +EliminarCliente(cedula)
        +BuscarReservas(dia, estado) List~Reserva~
        +CrearReserva(cedula, mesa, fecha, personas) Reserva
        +CrearReserva(solicitud) Reserva
        +ModificarReserva(id, solicitud)
        +CancelarReserva(id)
        +EliminarReserva(id)
        +MesasDisponibles(fecha, personas) List~Mesa~
        +MesasDisponibles(fecha, personas, ignorar) List~Mesa~
    }

    Repositorio~T~ <|-- MesaRepositorio
    Repositorio~T~ <|-- ClienteRepositorio
    Repositorio~T~ <|-- ReservaRepositorio
    Repositorio~T~ --> ConexionBD
    Restaurante --> MesaRepositorio
    Restaurante --> ClienteRepositorio
    Restaurante --> ReservaRepositorio
```

## Presentación (cliente de escritorio)

```mermaid
classDiagram
    class ApiCliente {
        +Direccion string$
        -http HttpClient$
        +ObtenerResumen() Task~Resumen~
        +ListarMesas() Task~List~Mesa~~
        +ListarClientes() Task~List~Cliente~~
        +ListarReservas(dia, estado) Task~List~Reserva~~
        +CrearReserva(solicitud) Task
        +MesasDisponibles(fecha, personas) Task~List~Mesa~~
    }
    class Dialogo {
        <<static>>
        +Intentar(pantalla, accion) Task~bool~
        +Error(mensaje)
        +Informar(mensaje)
        +Confirmar(mensaje) bool
    }
    class IVista {
        <<interface>>
        +Titulo string
        +AlMostrar() Task
    }
    class FormPrincipal {
        -historial Stack~IVista~
        -actual IVista
        +Navegar(vista) Task
        +Atras() Task
    }
    class VistaInicio
    class VistaMesas
    class VistaClientes
    class VistaReservas {
        +VistaReservas()
        +VistaReservas(mesa, fecha, personas)
    }
    class VistaDisponibilidad

    Form <|-- FormPrincipal
    UserControl <|-- VistaInicio
    UserControl <|-- VistaMesas
    UserControl <|-- VistaClientes
    UserControl <|-- VistaReservas
    UserControl <|-- VistaDisponibilidad
    IVista <|.. VistaInicio
    IVista <|.. VistaMesas
    IVista <|.. VistaClientes
    IVista <|.. VistaReservas
    IVista <|.. VistaDisponibilidad
    FormPrincipal o-- IVista : historial
    VistaInicio ..> FormPrincipal : Navegar
    VistaDisponibilidad ..> VistaReservas
    VistaMesas --> ApiCliente
    VistaClientes --> ApiCliente
    VistaReservas --> ApiCliente
    VistaDisponibilidad --> ApiCliente
```
