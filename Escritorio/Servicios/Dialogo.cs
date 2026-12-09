using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ReservasRestaurante.Escritorio.Servicios
{
    public static class Dialogo
    {
        public static async Task<bool> Intentar(Control pantalla, Func<Task> accion)
        {
            pantalla.UseWaitCursor = true;
            try
            {
                await accion();
                return true;
            }
            catch (HttpRequestException)
            {
                Error($"No se pudo conectar con el servidor ({ApiCliente.Direccion}). Verifique que la API esté en ejecución.");
            }
            catch (TaskCanceledException)
            {
                Error("El servidor tardó demasiado en responder.");
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                Error(ex.Message);
            }
            finally
            {
                pantalla.UseWaitCursor = false;
            }
            return false;
        }

        public static void Error(string mensaje)
        {
            MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void Informar(string mensaje)
        {
            MessageBox.Show(mensaje, "Reservas", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static bool Confirmar(string mensaje)
        {
            return MessageBox.Show(mensaje, "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }
}
