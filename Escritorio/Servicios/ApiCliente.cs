using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using ReservasRestaurante.Entidades;

namespace ReservasRestaurante.Escritorio.Servicios
{
    public class ApiCliente
    {
        public static readonly string Direccion =
            Environment.GetEnvironmentVariable("RESERVAS_API_URL") ?? "http://localhost:5080/";

        private static readonly HttpClient http = new HttpClient
        {
            BaseAddress = new Uri(Direccion),
            Timeout = TimeSpan.FromSeconds(15)
        };

        public Task<Resumen> ObtenerResumen() => Obtener<Resumen>("api/resumen");

        public Task<List<Mesa>> ListarMesas() => Obtener<List<Mesa>>("api/mesas");
        public Task AgregarMesa(Mesa mesa) => Enviar(HttpMethod.Post, "api/mesas", mesa);
        public Task ModificarMesa(Mesa mesa) => Enviar(HttpMethod.Put, $"api/mesas/{mesa.Numero}", mesa);
        public Task EliminarMesa(int numero) => Enviar(HttpMethod.Delete, $"api/mesas/{numero}");

        public Task<List<Cliente>> ListarClientes() => Obtener<List<Cliente>>("api/clientes");
        public Task AgregarCliente(Cliente cliente) => Enviar(HttpMethod.Post, "api/clientes", cliente);
        public Task ModificarCliente(Cliente cliente) => Enviar(HttpMethod.Put, $"api/clientes/{cliente.Cedula}", cliente);
        public Task EliminarCliente(string cedula) => Enviar(HttpMethod.Delete, $"api/clientes/{cedula}");

        public Task<List<Reserva>> ListarReservas(DateTime? dia, EstadoReserva? estado)
        {
            List<string> filtros = new List<string>();
            if (dia.HasValue)
                filtros.Add("dia=" + dia.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            if (estado.HasValue)
                filtros.Add("estado=" + estado.Value);
            string consulta = filtros.Count == 0 ? "" : "?" + string.Join("&", filtros);
            return Obtener<List<Reserva>>("api/reservas" + consulta);
        }

        public Task CrearReserva(SolicitudReserva solicitud) => Enviar(HttpMethod.Post, "api/reservas", solicitud);
        public Task ModificarReserva(int id, SolicitudReserva solicitud) => Enviar(HttpMethod.Put, $"api/reservas/{id}", solicitud);
        public Task CancelarReserva(int id) => Enviar(HttpMethod.Post, $"api/reservas/{id}/cancelar");
        public Task EliminarReserva(int id) => Enviar(HttpMethod.Delete, $"api/reservas/{id}");

        public Task<List<Mesa>> MesasDisponibles(DateTime fecha, int personas)
        {
            string momento = fecha.ToString("s", CultureInfo.InvariantCulture);
            return Obtener<List<Mesa>>($"api/disponibilidad?fecha={momento}&personas={personas}");
        }

        private static async Task<T> Obtener<T>(string ruta)
        {
            using HttpResponseMessage respuesta = await http.GetAsync(ruta);
            await Verificar(respuesta);
            return await respuesta.Content.ReadFromJsonAsync<T>();
        }

        private static async Task Enviar(HttpMethod metodo, string ruta, object cuerpo = null)
        {
            using HttpRequestMessage solicitud = new HttpRequestMessage(metodo, ruta);
            if (cuerpo != null)
                solicitud.Content = JsonContent.Create(cuerpo, cuerpo.GetType());
            using HttpResponseMessage respuesta = await http.SendAsync(solicitud);
            await Verificar(respuesta);
        }

        private static async Task Verificar(HttpResponseMessage respuesta)
        {
            if (respuesta.IsSuccessStatusCode)
                return;

            string mensaje = $"El servidor respondió con el código {(int)respuesta.StatusCode}.";
            try
            {
                using JsonDocument json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
                if (json.RootElement.TryGetProperty("mensaje", out JsonElement texto))
                    mensaje = texto.GetString();
            }
            catch (JsonException)
            {
            }
            throw new InvalidOperationException(mensaje);
        }
    }
}
