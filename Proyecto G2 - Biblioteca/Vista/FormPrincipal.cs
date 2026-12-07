using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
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

        private void mnuLibrosGestion_Click(object sender, EventArgs e)
        {

            foreach (Form hijo in this.MdiChildren)
            {
                hijo.Close();
            }

            frmGestionLibros libros = new frmGestionLibros();


            libros.MdiParent = this;

            libros.Show();
        }

        private void MnuLibrosBusqueda_Click(object sender, EventArgs e)
        {

            FormBusquedaLibros busqueda = new FormBusquedaLibros();
            busqueda.MdiParent = this;
            busqueda.Show();

        }


        private void prestamosYDevolucionesToolStripMenuItem1_Click(object sender, EventArgs e)
        {

            foreach (Form hijo in this.MdiChildren)
            {
                hijo.Close();
            }

            FrmGestionPrestamos prestamos = new FrmGestionPrestamos();


            prestamos.MdiParent = this;

            prestamos.WindowState = FormWindowState.Maximized;

            prestamos.Show();
        }

        private void consultaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form hijo in this.MdiChildren)
            {
                hijo.Close();
            }

            FrmConsultas ventana = new FrmConsultas();


            ventana.MdiParent = this;

            ventana.WindowState = FormWindowState.Maximized;

            ventana.Show();
        }

        private void reportesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form hijo in this.MdiChildren)
            {
                hijo.Close();
            }

            FrmReportes ventana = new FrmReportes();


            ventana.MdiParent = this;

            ventana.WindowState = FormWindowState.Maximized;

            ventana.Show();
        }

        private void catalogosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form hijo in this.MdiChildren)
            {
                hijo.Close();
            }

            FrmCatalogos ventana = new FrmCatalogos();


            ventana.MdiParent = this;


            ventana.WindowState = FormWindowState.Maximized;

            ventana.Show();
        }

        private void registrarUsuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form hijo in this.MdiChildren)
            {
                hijo.Close();
            }

            FrmRegistro registro = new FrmRegistro();


            registro.MdiParent = this;


            registro.WindowState = FormWindowState.Maximized;

            registro.Show();
        }

        private void gestionUsuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form hijo in this.MdiChildren)
            {
                hijo.Close();
            }

            FrmUsuarios usuarios = new FrmUsuarios();


            usuarios.MdiParent = this;


            usuarios.WindowState = FormWindowState.Maximized;

            usuarios.Show();
        }

        private void sancionesYNotificaionesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form hijo in this.MdiChildren)
            {
                hijo.Close();
            }

            frmSancionesNotificaciones sanciones = new frmSancionesNotificaciones();


            sanciones.MdiParent = this;


            sanciones.WindowState = FormWindowState.Maximized;

            sanciones.Show();
        }
    }
}
