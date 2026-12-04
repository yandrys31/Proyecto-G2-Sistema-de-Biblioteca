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
       
            // 1. FONDO DEL FORMULARIO Y CONTENEDORES
            // ==========================================
            this.BackColor = ColorTranslator.FromHtml("#F6F1E7"); // Pergamino

            // GroupBox de Filtros (Blanco)
            grpFiltros.BackColor = ColorTranslator.FromHtml("#FFFFFF");
            grpFiltros.ForeColor = ColorTranslator.FromHtml("#2B2B2B"); // Tinta para el título "Filtros de búsqueda"

            // GroupBox de "Buscar por" (Blanco)
            grpBuscarPor.BackColor = ColorTranslator.FromHtml("#FFFFFF");
            grpBuscarPor.ForeColor = ColorTranslator.FromHtml("#2B2B2B");

            // GroupBox de Resultados (Blanco)
            grpResultados.BackColor = ColorTranslator.FromHtml("#FFFFFF");
            grpResultados.ForeColor = ColorTranslator.FromHtml("#2B2B2B"); // Tinta para el título "Resultados"

            // ==========================================
            // 2. ETIQUETAS Y CAMPOS DE ENTRADA
            // ==========================================
            // Etiquetas (Labels)
            lblCategoria.ForeColor = ColorTranslator.FromHtml("#2B2B2B");
            lblCriterio.ForeColor = ColorTranslator.FromHtml("#2B2B2B");
            lblTotalResultados.ForeColor = ColorTranslator.FromHtml("#2B2B2B");

            // Campos de texto (TextBox y ComboBox)
            txtCriterio.BackColor = ColorTranslator.FromHtml("#FFFFFF");
            txtCriterio.ForeColor = ColorTranslator.FromHtml("#2B2B2B");

            cboCategoria.BackColor = ColorTranslator.FromHtml("#FFFFFF");
            cboCategoria.ForeColor = ColorTranslator.FromHtml("#2B2B2B");

            // Checkbox y RadioButtons
            chkSoloDisponibles.ForeColor = ColorTranslator.FromHtml("#2B2B2B");
            rdoPorTitulo.ForeColor = ColorTranslator.FromHtml("#2B2B2B");
            rdoPorAutor.ForeColor = ColorTranslator.FromHtml("#2B2B2B");
            rdoPorIsbn.ForeColor = ColorTranslator.FromHtml("#2B2B2B");

            // ==========================================
            // 3. BOTONES
            // ==========================================
            // Botón Buscar (Azul biblioteca)
            btnBuscar.BackColor = ColorTranslator.FromHtml("#1F3A5F");
            btnBuscar.ForeColor = Color.White;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.Cursor = Cursors.Hand;

            // Botón Limpiar (Gris pizarra)
            btnLimpiar.BackColor = ColorTranslator.FromHtml("#6B7280");
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.Cursor = Cursors.Hand;

            // Botón Cerrar (Rojo ladrillo)
            btnCerrar.BackColor = ColorTranslator.FromHtml("#A63D40");
            btnCerrar.ForeColor = Color.White;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.Cursor = Cursors.Hand;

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
    }
}
