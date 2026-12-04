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
            // ==========================================
            // 1. FONDO DEL FORMULARIO Y CONTENEDORES
            // ==========================================
            // Fondo general (Pergamino)
            this.BackColor = ColorTranslator.FromHtml("#F6F1E7");

            // GroupBox de Datos (Blanco)
            grpDatosLibro.BackColor = ColorTranslator.FromHtml("#FFFFFF");
            grpDatosLibro.ForeColor = ColorTranslator.FromHtml("#2B2B2B"); // Color del texto "Datos del libro"

            // GroupBox del Listado (Blanco)
            grpListado.BackColor = ColorTranslator.FromHtml("#FFFFFF");
            grpListado.ForeColor = ColorTranslator.FromHtml("#2B2B2B"); // Color del texto "Listado de libros"

            // ==========================================
            // 2. ETIQUETAS (LABELS)
            // ==========================================
            // Recorremos todos los labels del GroupBox para ponerlos en color Tinta
            foreach (Control c in grpDatosLibro.Controls)
            {
                if (c is Label)
                {
                    c.ForeColor = ColorTranslator.FromHtml("#2B2B2B");
                }
                // Aprovechamos para poner los TextBox y ComboBox en blanco con texto Tinta
                if (c is TextBox || c is ComboBox || c is NumericUpDown)
                {
                    c.BackColor = ColorTranslator.FromHtml("#FFFFFF");
                    c.ForeColor = ColorTranslator.FromHtml("#2B2B2B");
                }
            }
            // El checkbox también en Tinta
            chkDisponible.ForeColor = ColorTranslator.FromHtml("#2B2B2B");

            // ==========================================
            // 3. BOTONES (CREAR, CONSULTAR, ACTUALIZAR)
            // ==========================================
            // Botón Crear (Azul biblioteca)
            btnCrear.BackColor = ColorTranslator.FromHtml("#1F3A5F");
            btnCrear.ForeColor = Color.White;

            // Botón Consultar (Azul biblioteca)
            btnConsultar.BackColor = ColorTranslator.FromHtml("#1F3A5F");
            btnConsultar.ForeColor = Color.White;

            // Botón Actualizar (Azul biblioteca)
            btnActualizar.BackColor = ColorTranslator.FromHtml("#1F3A5F");
            btnActualizar.ForeColor = Color.White;

            // Botón Eliminar (Rojo ladrillo)
            btnEliminar.BackColor = ColorTranslator.FromHtml("#A63D40");
            btnEliminar.ForeColor = Color.White;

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
    }
}
