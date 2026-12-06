using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Proyecto_G2___Yandry_Cepeda.Vistas
{
    public partial class FormLibros : Form
    {
        public FormLibros()
        {
            InitializeComponent();
        }

        private void FormLibros_Load(object sender, EventArgs e)
        {
            RedondeoHelper.Redondear(panel2, 15);
            RedondeoHelper.Redondear(panel3, 15);
            RedondeoHelper.Redondear(panel4, 15);
            RedondeoHelper.Redondear(panel5, 15);
            RedondeoHelper.Redondear(panel6, 15);
            RedondeoHelper.Redondear(panel7, 15);
            RedondeoHelper.Redondear(panel8, 15);
            RedondeoHelper.Redondear(panel9, 15);
            RedondeoHelper.Redondear(panel11, 15);
            RedondeoHelper.Redondear(button1, 15);
            RedondeoHelper.Redondear(dgvLibros, 15);
            RedondeoHelper.Redondear(btnEliminar, 15);
            RedondeoHelper.Redondear(btnActualizar, 15);
            RedondeoHelper.Redondear(btnConsultar, 15);
            RedondeoHelper.Redondear(btnCrear, 15);
            // ==========================================
            // 1. FONDO DEL FORMULARIO Y CONTENEDORES
            // ==========================================
            // Fondo general (Pergamino)
            this.BackColor = ColorTranslator.FromHtml("#F6F1E7");

            // GroupBox de Datos (Blanco)

            // GroupBox del Listado (Blanco)
            


            // El checkbox también en Tinta
            chkDisponible.ForeColor = ColorTranslator.FromHtml("#2B2B2B");



            // ==========================================
            // 4. DATAGRIDVIEW (LA TABLA)
            // ==========================================
            dgvLibros.BackgroundColor = ColorTranslator.FromHtml("#F6F1E7");
            dgvLibros.GridColor = ColorTranslator.FromHtml("#DCE4EE");

            // Cabeceras (Azul niebla con texto Tinta)
            dgvLibros.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#DCE4EE");
            dgvLibros.ColumnHeadersDefaultCellStyle.ForeColor = ColorTranslator.FromHtml("#2B2B2B");
            dgvLibros.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#DCE4EE");
            dgvLibros.ColumnHeadersDefaultCellStyle.SelectionForeColor = ColorTranslator.FromHtml("#2B2B2B");

            // Filas alternas (Pergamino suave para que no sea blanco puro)
            dgvLibros.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F6F1E7");

            // Celdas normales (Blanco)
            dgvLibros.DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#FFFFFF");
            dgvLibros.DefaultCellStyle.ForeColor = ColorTranslator.FromHtml("#2B2B2B");

            // Celdas seleccionadas (Azul medio)
            dgvLibros.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#2F5D8C");
            dgvLibros.DefaultCellStyle.SelectionForeColor = Color.White;
        }

        private void grpDatosLibro_Enter(object sender, EventArgs e)
        {

        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {

        }

        private void dgvLibros_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
