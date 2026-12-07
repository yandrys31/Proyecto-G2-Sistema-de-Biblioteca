using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;


namespace Proyecto_G2___Yandry_Cepeda.Vistas
{
    public partial class FormBusquedaLibros : Form
    {
        public FormBusquedaLibros()
        {
            InitializeComponent();
        }



        private void FormBusquedaLibros_Load_1(object sender, EventArgs e)
        {
            RedondeoHelper.Redondear(panel2, 15);
            RedondeoHelper.Redondear(panel11, 15);
            RedondeoHelper.Redondear(panel5, 15);
            RedondeoHelper.Redondear(panel4, 15);
            RedondeoHelper.Redondear(btnConsultar, 15);
            RedondeoHelper.Redondear(btnLimpiar, 15);

            // ==========================================
            // 4. DATAGRIDVIEW (LA TABLA DE RESULTADOS)
            // ==========================================
            dgvResultados.BackgroundColor = ColorTranslator.FromHtml("#F6F1E7");
            dgvResultados.GridColor = ColorTranslator.FromHtml("#DCE4EE");
            dgvResultados.BorderStyle = BorderStyle.None;
            dgvResultados.RowHeadersVisible = false; // Por si acaso

            // Cabeceras (Azul niebla con texto Tinta)
            dgvResultados.EnableHeadersVisualStyles = false;
            dgvResultados.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#DCE4EE");
            dgvResultados.ColumnHeadersDefaultCellStyle.ForeColor = ColorTranslator.FromHtml("#2B2B2B");
            dgvResultados.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#DCE4EE");
            dgvResultados.ColumnHeadersDefaultCellStyle.SelectionForeColor = ColorTranslator.FromHtml("#2B2B2B");
            dgvResultados.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            // Celdas normales (Blanco)
            dgvResultados.DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#FFFFFF");
            dgvResultados.DefaultCellStyle.ForeColor = ColorTranslator.FromHtml("#2B2B2B");

            // Filas alternas (Pergamino suave para que no sea todo blanco)
            dgvResultados.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F6F1E7");

            // Celdas seleccionadas (Azul medio con texto blanco)
            dgvResultados.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#2F5D8C");
            dgvResultados.DefaultCellStyle.SelectionForeColor = Color.White;
        }

        private void grpFiltros_Enter(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel11_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
