using System;
using System.Windows.Forms;
using Proyecto_G2___Yandry_Cepeda.Vista;
using Proyecto_G2___Yandry_Cepeda.Vista.ConsultasReportesCatalogo;
using Proyecto_G2___Yandry_Cepeda.Vista.GestionPrestamosDevoluciones;
using Proyecto_G2___Yandry_Cepeda.Vista.GestionUsuariosLectores;
using Proyecto_G2___Yandry_Cepeda.Vista.Sanciones_y_notificaciones;

namespace Proyecto_G2___Yandry_Cepeda.Vistas
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        // =====================================================================
        // MÉTODO DE APOYO PARA ABRIR VENTANAS MDI SIN DUPLICADOS
        // =====================================================================
        private void AbrirFormularioHijo(Form formularioHijo)
        {
            // 1. Revisar si ya hay una ventana de este tipo abierta
            foreach (Form hijo in this.MdiChildren)
            {
                if (hijo.GetType() == formularioHijo.GetType())
                {
                    hijo.Activate(); // Si ya está abierta, la trae al frente
                    hijo.WindowState = FormWindowState.Maximized;
                    return; // Sale del método para no crear otra
                }
            }

            // 2. Si no está abierta, se configura y se muestra
            formularioHijo.MdiParent = this;
            formularioHijo.WindowState = FormWindowState.Maximized;
            formularioHijo.Show();
        }

        // =====================================================================
        // EVENTOS DEL MENÚ
        // =====================================================================

        private void mnuLibrosGestion_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new frmGestionLibros());
        }

        private void MnuLibrosBusqueda_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FormBusquedaLibros());
        }

        private void prestamosYDevolucionesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FrmGestionPrestamos());
        }

        private void consultaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FrmConsultas());
        }

        private void reportesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FrmReportes());
        }

        private void catalogosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FrmCatalogos());
        }

        private void registrarUsuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FrmRegistro());
        }

        private void gestionUsuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FrmUsuarios());
        }

        private void sancionesYNotificaionesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FrmSancionesNotificaciones());
        }
    }
}