using Proyecto_G2___Yandry_Cepeda.Vista;
using Proyecto_G2___Yandry_Cepeda.Vista.ConsultasReportesCatalogo;
using Proyecto_G2___Yandry_Cepeda.Vista.GestionPrestamosDevoluciones;
using Proyecto_G2___Yandry_Cepeda.Vista.GestionUsuariosLectores;
using Proyecto_G2___Yandry_Cepeda.Vista.Sanciones_y_notificaciones;
using Proyecto_G2___Yandry_Cepeda.Vistas;
namespace Proyecto_G2___Yandry_Cepeda
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new FormPrincipal());
        }
    }
}