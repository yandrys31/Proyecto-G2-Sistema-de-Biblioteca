using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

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
    }
}
