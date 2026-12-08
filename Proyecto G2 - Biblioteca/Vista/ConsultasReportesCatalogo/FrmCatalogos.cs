using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Proyecto_G2___Yandry_Cepeda.Vista.ConsultasReportesCatalogo
{
    public partial class FrmCatalogos : Form
    {
        public FrmCatalogos()
        {
            InitializeComponent();
        }

        private void FrmCatalogos_Load(object sender, EventArgs e)
        {
            cmbFiltroCategoria.Items.Clear();
            cmbFiltroCategoria.Items.Add("Todas");
            cmbFiltroCategoria.Items.Add("Novela");
            cmbFiltroCategoria.Items.Add("Ciencia");
            cmbFiltroCategoria.Items.Add("Historia");
            cmbFiltroCategoria.SelectedIndex = -1;




            // 3. Hacer que la columna del ID sea de solo lectura (para que no la modifiquen)
            dgvCatalogo.Columns[0].ReadOnly = true;


            btnBuscarLibro.Enabled = true;
            btnIngresarLibro.Enabled = false;
            btnModificarLibro.Enabled = false;
            btnEliminarLibro.Enabled = false;
        }

        private void txtBuscarLibroId_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("Solo se permiten números en el ID.", "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnBuscarLibro_Click(object sender, EventArgs e)
        {
            // 1. VALIDACIÓN: Si todo está vacío o sin seleccionar, no busca
            if (string.IsNullOrWhiteSpace(txtBuscarLibroId.Text) &&
                cmbFiltroCategoria.SelectedIndex == -1 )
            {
                MessageBox.Show("Por favor, ingrese un ID o seleccione una categoría para buscar.",
                                "Validación de Búsqueda",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }
            dgvCatalogo.Rows.Clear();

            //buscar por id
            if (!string.IsNullOrEmpty(txtBuscarLibroId.Text))
            {
                dgvCatalogo.Rows.Add(txtBuscarLibroId.Text, "El Quijote", "Cervantes", "Novela", "Real Academia", "5", "Disponible");
            }
            // Si busca por Filtros (Categoría o Sanción)
            else
            {
                dgvCatalogo.Rows.Add("1", "Cien Años de Soledad", "G. Márquez", cmbFiltroCategoria.Text, "Sudamericana", "3", "Disponible");
                dgvCatalogo.Rows.Add("2", "Fundación", "I. Asimov", "Ciencia", "Debolsillo", "0", "Prestado");
                dgvCatalogo.Rows.Add("3", "Historia de Roma", "Tito Livio", "Historia", "Gredos", "2", "Dañado");
            }
        }

        private void btnIngresarLibro_Click(object sender, EventArgs e)
        {
            // 1. Generar un ID automático (buscamos el más alto en la tabla)
            int nuevoId = 1;
            foreach (DataGridViewRow fila in dgvCatalogo.Rows)
            {
                string idTexto = fila.Cells[0].Value?.ToString() ?? "";

                
                if (int.TryParse(idTexto, out int idExistente))
                {
                    if (idExistente >= nuevoId) nuevoId = idExistente + 1;
                }
            }

            // 2. Agregamos la nueva fila vacía con el ID generado
            dgvCatalogo.Rows.Add(nuevoId.ToString(), "", "", "", "", "0", "Disponible");

            // 3. Movemos el cursor a la nueva fila para que el usuario empiece a escribir el título
            dgvCatalogo.CurrentCell = dgvCatalogo.Rows[dgvCatalogo.Rows.Count - 1].Cells[1];
            dgvCatalogo.BeginEdit(true);

            MessageBox.Show($"Se ha creado el espacio para el libro con ID {nuevoId}. Por favor, llena los datos en la tabla.",
                            "Ingresar Libro", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnModificarLibro_Click(object sender, EventArgs e)
        {
            if (dgvCatalogo.SelectedRows.Count > 0)
            {
                // Si ya se editó directamente en la tabla, solo confirmamos
                MessageBox.Show("Los cambios han sido guardados correctamente en la tabla.",
                                "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Por favor, selecciona un libro de la tabla primero.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEliminarLibro_Click(object sender, EventArgs e)
        {
            if (dgvCatalogo.SelectedRows.Count > 0)
            {
                DialogResult resultado = MessageBox.Show("¿Estás seguro de que deseas eliminar este libro del catálogo?",
                                                         "Confirmar eliminación",
                                                         MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    dgvCatalogo.Rows.RemoveAt(dgvCatalogo.SelectedRows[0].Index);
                    MessageBox.Show("Libro eliminado correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecciona un libro de la tabla primero.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void cmbFiltroCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFiltroCategoria.SelectedIndex >= 0)
            {
                // Habilitamos los botones
                btnBuscarLibro.Enabled = true;
                btnIngresarLibro.Enabled = true;
                btnModificarLibro.Enabled = true;
                btnEliminarLibro.Enabled = true;

                // Limpiamos la tabla
                dgvCatalogo.Rows.Clear();
                txtBuscarLibroId.Clear();
            }
        }

        

        private void dgvCatalogo_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (dgvCatalogo.Columns[e.ColumnIndex].Name == "colDisponibilidad")
            {
                // Si la celda no está vacía y lo que se escribió no es un número
                if (!string.IsNullOrEmpty(e.FormattedValue?.ToString()) &&
                    !int.TryParse(e.FormattedValue.ToString(), out _))
                {
                    MessageBox.Show("La disponibilidad debe ser un número entero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    e.Cancel = true; // Impide salir de la celda
                }
            }
        }
    }
}
