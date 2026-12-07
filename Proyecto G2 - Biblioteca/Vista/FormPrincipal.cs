using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Proyecto_G2___Yandry_Cepeda.Vista;
using Proyecto_G2___Yandry_Cepeda.Vista.ConsultasReportesCatalogo;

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

            FrmLibros libros = new FrmLibros();
            libros.MdiParent = this;
            libros.Show();
        }

        private void MnuLibrosBusqueda_Click(object sender, EventArgs e)
        {

            FormBusquedaLibros busqueda = new FormBusquedaLibros();
            busqueda.MdiParent = this;
            busqueda.Show();
     
        }

        private void prestamosYDevolucionesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void prestamosYDevolucionesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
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
    }
}
