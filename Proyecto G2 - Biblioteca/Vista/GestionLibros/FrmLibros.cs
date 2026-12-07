using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace Proyecto_G2___Yandry_Cepeda.Vistas
{
    public partial class FrmLibros : Form
    {
        // Lista simple para guardar los libros (sin modelo ni controlador)
        private readonly List<string[]> libros = new List<string[]>();
        private int idSeleccionado = 0;

        public FrmLibros()
        {
            InitializeComponent();
        }

        private void FrmLibros_Load_1(object sender, EventArgs e)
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
            RedondeoHelper.Redondear(panel9, 11);
            RedondeoHelper.Redondear(btnCrear, 15);
            RedondeoHelper.Redondear(btnActualizar, 15);
            RedondeoHelper.Redondear(btnConsultar, 15);
            RedondeoHelper.Redondear(btnLimpiar, 15);
            RedondeoHelper.Redondear(btnEliminar, 15);
            // ===================== DESABILITAR BOTONES =====================

            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;

            // ===================== PROPIEDADES =====================
            cboAutor.Items.Add("Gabriel García Márquez");
            cboAutor.Items.Add("Jorge Icaza");
            cboAutor.Items.Add("Isabel Allende");
            cboAutor.DropDownStyle = ComboBoxStyle.DropDownList;

            cboCategoria.Items.Add("Novela");
            cboCategoria.Items.Add("Ciencia");
            cboCategoria.Items.Add("Historia");
            cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList;

            cboEditorial.Items.Add("Planeta");
            cboEditorial.Items.Add("Alfaguara");
            cboEditorial.Items.Add("Santillana");
            cboEditorial.DropDownStyle = ComboBoxStyle.DropDownList;

            dtpFechaPublicacion.MinDate = new DateTime(1900, 1, 1);
            dtpFechaPublicacion.MaxDate = DateTime.Today;
            dtpFechaPublicacion.Value = DateTime.Today;

            nudEjemplares.Minimum = 0;
            nudEjemplares.Maximum = 10000;

            chkDisponible.Enabled = false;

            dgvLibros.ReadOnly = true;
            dgvLibros.AllowUserToAddRows = false;
            dgvLibros.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLibros.MultiSelect = false;
            dgvLibros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLibros.RowHeadersVisible = false;

            // Columnas del grid
            dgvLibros.Columns.Clear();
            dgvLibros.Columns.Add("Id", "Id");
            dgvLibros.Columns.Add("Isbn", "ISBN");
            dgvLibros.Columns.Add("Titulo", "Título");
            dgvLibros.Columns.Add("Autor", "Autor");
            dgvLibros.Columns.Add("Categoria", "Categoría");
            dgvLibros.Columns.Add("Editorial", "Editorial");
            dgvLibros.Columns.Add("Fecha", "Fecha Publicación");
            dgvLibros.Columns.Add("Ejemplares", "Ejemplares");
            dgvLibros.Columns.Add("Disponible", "Disponible");

            dgvLibros.Columns["Id"]?.Visible = false;


        }


        // ================ REGISTRAR ================ //

        private void btnCrear_Click(object sender, EventArgs e)
        {
            if (!ValidarFormulario()) return;

            string[] libro = new string[9];
            libro[0] = (libros.Count + 1).ToString();
            libro[1] = txtIsbn.Text.Trim();
            libro[2] = txtTitulo.Text.Trim();
            libro[3] = cboAutor.SelectedItem?.ToString() ?? "";
            libro[4] = cboCategoria.SelectedItem?.ToString() ?? "";
            libro[5] = cboEditorial.SelectedItem?.ToString() ?? "";
            libro[6] = dtpFechaPublicacion.Value.ToShortDateString();
            libro[7] = nudEjemplares.Value.ToString();
            libro[8] = chkDisponible.Checked ? "Sí" : "No";

            libros.Add(libro);
            MostrarLibros();
            LimpiarFormulario();

            MessageBox.Show("Libro registrado correctamente.", "Registro exitoso",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }



        // ================ MODIFICAR ================ //

        private void btnActualizar_Click_1(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un libro de la tabla.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidarFormulario()) return;

            foreach (string[] libro in libros)
            {
                if (libro[0] == idSeleccionado.ToString())
                {
                    libro[1] = txtIsbn.Text.Trim();
                    libro[2] = txtTitulo.Text.Trim();
                    libro[3] = cboAutor.SelectedItem?.ToString() ?? "";
                    libro[4] = cboCategoria.SelectedItem?.ToString() ?? "";
                    libro[5] = cboEditorial.SelectedItem?.ToString() ?? "";
                    libro[6] = dtpFechaPublicacion.Value.ToShortDateString();
                    libro[7] = nudEjemplares.Value.ToString();
                    libro[8] = chkDisponible.Checked ? "Sí" : "No";
                    break;
                }
            }

            MostrarLibros();
            LimpiarFormulario();

            MessageBox.Show("Libro modificado correctamente.", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        // ================ ELIMINAR ================ //

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un libro de la tabla.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult r = MessageBox.Show("¿Eliminar este libro?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (r == DialogResult.Yes)
            {
                for (int i = 0; i < libros.Count; i++)
                {
                    if (libros[i][0] == idSeleccionado.ToString())
                    {
                        libros.RemoveAt(i);
                        break;
                    }
                }

                MostrarLibros();
                LimpiarFormulario();

                MessageBox.Show("Libro eliminado.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }



        // ================ LIMPIAR ================ //

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        public void LimpiarFormulario()
        {
            idSeleccionado = 0;
            txtIsbn.Clear();
            txtTitulo.Clear();

            cboAutor.SelectedIndex = -1;
            cboAutor.BackColor = System.Drawing.Color.MistyRose; // Rosado

            cboCategoria.SelectedIndex = -1;
            cboCategoria.BackColor = System.Drawing.Color.MistyRose; // Rosado

            cboEditorial.SelectedIndex = -1;
            cboEditorial.BackColor = System.Drawing.Color.MistyRose; // Rosado

            dtpFechaPublicacion.Value = DateTime.Today;
            nudEjemplares.Value = 0;
            chkDisponible.Checked = false;

            dgvLibros.ClearSelection();
            txtIsbn.Focus();
        }

        private void MostrarLibros()
        {
            dgvLibros.Rows.Clear();
            foreach (string[] libro in libros)
            {
                dgvLibros.Rows.Add(libro);
            }
        }




        // ================ VALIRDAR FORULARIO ================ //

        private bool ValidarFormulario()
        {
            string digitos = txtIsbn.Text.Replace("-", "").Trim();

            if (digitos == "")
            {
                MessageBox.Show("El ISBN es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIsbn.Focus();
                return false;
            }
            else if (digitos.Length != 10 && digitos.Length != 13)
            {
                MessageBox.Show("El ISBN debe tener 10 o 13 dígitos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIsbn.Focus();
                return false;
            }

            if (txtTitulo.Text.Trim() == "")
            {
                MessageBox.Show("El título es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitulo.Focus();
                return false;
            }

            if (cboAutor.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un autor.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboAutor.Focus();
                return false;
            }

            if (cboCategoria.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione una categoría.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboCategoria.Focus();
                return false;
            }

            if (cboEditorial.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione una editorial.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboEditorial.Focus();
                return false;
            }

            if (dtpFechaPublicacion.Value.Date > DateTime.Today)
            {
                MessageBox.Show("La fecha no puede ser futura.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }



            return true;
        }




        // ================ SELECCIÓN EN LA TABLA ================ //

        private void dgvLibros_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvLibros.Rows[e.RowIndex];

            idSeleccionado = Convert.ToInt32(fila.Cells["Id"].Value);
            txtIsbn.Text = fila.Cells["Isbn"].Value?.ToString() ?? "";
            txtTitulo.Text = fila.Cells["Titulo"].Value?.ToString() ?? "";
            cboAutor.SelectedItem = fila.Cells["Autor"].Value?.ToString() ?? "";
            cboCategoria.SelectedItem = fila.Cells["Categoria"].Value?.ToString() ?? "";
            cboEditorial.SelectedItem = fila.Cells["Editorial"].Value?.ToString() ?? "";
            dtpFechaPublicacion.Value = Convert.ToDateTime(fila.Cells["Fecha"].Value);
            nudEjemplares.Value = Convert.ToDecimal(fila.Cells["Ejemplares"].Value);
            chkDisponible.Checked = fila.Cells["Disponible"].Value?.ToString() == "Sí";
        }




        // ================ VALIDACIONES POR EVENTOS ============= //

        private void txtIsbn_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '-')
            {
                e.Handled = true;
            }
        }

        private void txtIsbn_Leave_1(object sender, EventArgs e)
        {
            string digitos = txtIsbn.Text.Replace("-", "").Trim();

            if (digitos == "")
            {
                MessageBox.Show("El ISBN es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (digitos.Length != 10 && digitos.Length != 13)
            {
                MessageBox.Show("El ISBN debe tener 10 o 13 dígitos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtTitulo_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;

            if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        private void txtTitulo_Leave_1(object sender, EventArgs e)
        {
            txtTitulo.Text = txtTitulo.Text.ToUpper();
        }


        private void dtpFechaPublicacion_ValueChanged_1(object sender, EventArgs e)
        {
            if (dtpFechaPublicacion.Value.Date > DateTime.Today)
            {
                MessageBox.Show("La fecha no puede ser futura.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpFechaPublicacion.Value = DateTime.Today;
            }
        }

        private void nudEjemplares_ValueChanged_1(object sender, EventArgs e)
        {
            if (nudEjemplares.Value == 0)
            {
                chkDisponible.Checked = false;
                chkDisponible.Enabled = false;
            }
            else
            {
                chkDisponible.Enabled = true;
            }
        }

        private void chkDisponible_CheckedChanged_1(object sender, EventArgs e)
        {
            if (chkDisponible.Checked && nudEjemplares.Value == 0)
            {
                MessageBox.Show("No puede estar disponible sin ejemplares.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                chkDisponible.Checked = false;
            }
        }

        private void dgvLibros_SelectionChanged_1(object sender, EventArgs e)
        {
            bool haySeleccion = dgvLibros.SelectedRows.Count > 0;
            btnActualizar.Enabled = haySeleccion;
            btnEliminar.Enabled = haySeleccion;
        }

        // ================ EVENTOS DE CAMBIO DE COLOR ============= //

        private void cboAutor_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cboAutor.SelectedIndex != -1)
            {
                cboAutor.BackColor = System.Drawing.Color.White;
                cboAutor.ForeColor = System.Drawing.Color.Gray;
            }
        }



        private void cboEditorial_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboEditorial.SelectedIndex != -1)
            {
                cboEditorial.BackColor = System.Drawing.Color.White;
                cboEditorial.ForeColor = System.Drawing.Color.Gray;
            }
        }

        private void cboCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboCategoria.SelectedIndex != -1)
            {
                cboCategoria.BackColor = System.Drawing.Color.White;
                cboCategoria.ForeColor = System.Drawing.Color.Gray;
            }
        }
    }
}