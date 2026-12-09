using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MySqlConnector;
using ReservasRestaurante.Api;
using ReservasRestaurante.Datos;
using ReservasRestaurante.Negocio;

// Servidor del sistema: expone la lógica de negocio por HTTP para que el cliente de escritorio
WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

ConexionBD bd = new ConexionBD(builder.Configuration.GetConnectionString("MySql"));
bd.Inicializar();
builder.Services.AddSingleton(new Restaurante(bd));

WebApplication app = builder.Build();

app.Use(async (contexto, siguiente) =>
{
    try
    {
        await siguiente(contexto);
    }
    catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
    {
        contexto.Response.StatusCode = StatusCodes.Status400BadRequest;
        await contexto.Response.WriteAsJsonAsync(new { mensaje = ex.Message });
    }
    catch (MySqlException ex)
    {
        contexto.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await contexto.Response.WriteAsJsonAsync(new { mensaje = "Error de base de datos: " + ex.Message });
    }
});

app.MapGet("/", () => "FyTable API · Control de reservas para restaurantes");
app.MapMesas();
app.MapClientes();
app.MapReservas();
app.MapConsultas();

app.Run();
