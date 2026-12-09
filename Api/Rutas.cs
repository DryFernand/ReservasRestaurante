using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ReservasRestaurante.Entidades;
using ReservasRestaurante.Negocio;

namespace ReservasRestaurante.Api
{
    // Endpoints REST agrupados por recurso. 
    public static class Rutas
    {
        public static void MapMesas(this WebApplication app)
        {
            RouteGroupBuilder grupo = app.MapGroup("/api/mesas");

            grupo.MapGet("/", (Restaurante r) => r.ListarMesas());

            grupo.MapPost("/", (Mesa mesa, Restaurante r) =>
            {
                r.AgregarMesa(mesa);
                return Results.Created($"/api/mesas/{mesa.Numero}", mesa);
            });

            grupo.MapPut("/{numero:int}", (int numero, Mesa mesa, Restaurante r) =>
            {
                r.ModificarMesa(numero, mesa.Capacidad, mesa.Ubicacion);
                return Results.NoContent();
            });

            grupo.MapDelete("/{numero:int}", (int numero, Restaurante r) =>
            {
                r.EliminarMesa(numero);
                return Results.NoContent();
            });
        }

        public static void MapConsultas(this WebApplication app)
        {
            app.MapGet("/api/disponibilidad", (DateTime fecha, int personas, Restaurante r) =>
                r.MesasDisponibles(fecha, personas));

            app.MapGet("/api/resumen", (Restaurante r) => r.ObtenerResumen());
        }

        public static void MapClientes(this WebApplication app)
        {
            RouteGroupBuilder grupo = app.MapGroup("/api/clientes");

            grupo.MapGet("/", (Restaurante r) => r.ListarClientes());

            grupo.MapPost("/", (Cliente cliente, Restaurante r) =>
            {
                r.AgregarCliente(cliente);
                return Results.Created($"/api/clientes/{cliente.Cedula}", cliente);
            });

            grupo.MapPut("/{cedula}", (string cedula, Cliente cliente, Restaurante r) =>
            {
                r.ModificarCliente(cedula, cliente.Nombre, cliente.Telefono);
                return Results.NoContent();
            });

            grupo.MapDelete("/{cedula}", (string cedula, Restaurante r) =>
            {
                r.EliminarCliente(cedula);
                return Results.NoContent();
            });
        }

        public static void MapReservas(this WebApplication app)
        {
            RouteGroupBuilder grupo = app.MapGroup("/api/reservas");

            grupo.MapGet("/", (DateTime? dia, EstadoReserva? estado, Restaurante r) => r.BuscarReservas(dia, estado));

            grupo.MapPost("/", (SolicitudReserva solicitud, Restaurante r) =>
            {
                Reserva reserva = r.CrearReserva(solicitud);
                return Results.Created($"/api/reservas/{reserva.Id}", reserva);
            });

            grupo.MapPut("/{id:int}", (int id, SolicitudReserva solicitud, Restaurante r) =>
            {
                r.ModificarReserva(id, solicitud);
                return Results.NoContent();
            });

            grupo.MapPost("/{id:int}/cancelar", (int id, Restaurante r) =>
            {
                r.CancelarReserva(id);
                return Results.NoContent();
            });

            grupo.MapDelete("/{id:int}", (int id, Restaurante r) =>
            {
                r.EliminarReserva(id);
                return Results.NoContent();
            });
        }
    }
}
