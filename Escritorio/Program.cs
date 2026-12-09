using System.Threading;
using System.Windows.Forms;
using ReservasRestaurante.Escritorio.Formularios;

Thread hiloInterfaz = new Thread(() =>
{
    Application.SetHighDpiMode(HighDpiMode.SystemAware);
    Application.EnableVisualStyles();
    Application.SetCompatibleTextRenderingDefault(false);
    Application.Run(new FormPrincipal());
});
hiloInterfaz.SetApartmentState(ApartmentState.STA);
hiloInterfaz.Start();
hiloInterfaz.Join();
