using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace Proyecto_G2___Yandry_Cepeda.Vistas
{
    public partial class FrmGestionLibros : Form
    {
        // ===================== VARIABLES GLOBALES =====================
        private readonly List<string[]> libros = new List<string[]>();
        private int idSeleccionado = 0;

        // Bandera para evitar que el mensaje salte en bucle si te vas a otra ventana
        private bool isbnYaFueValidado = false;

        public FrmGestionLibros()
        {
            InitializeComponent();
            // Evita que el formulario bloquee la salida
            this.AutoValidate = AutoValidate.EnableAllowFocusChange;
        }

        // ===================== CARGA DEL FORMULARIO =====================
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
            RedondeoHelper.Redondear(btnRegistrar, 15);
            RedondeoHelper.Redondear(btnActualizar, 15);
            RedondeoHelper.Redondear(btnConsultar, 15);
            RedondeoHelper.Redondear(btnLimpiar, 15);
            RedondeoHelper.Redondear(btnEliminar, 15);

            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;

            cboAutor.Items.AddRange(new string[] { "Gabriel García Márquez", "Jorge Icaza", "Isabel Allende" });
            cboCategoria.Items.AddRange(new string[] { "Novela", "Ciencia", "Historia" });
            cboEditorial.Items.AddRange(new string[] { "Planeta", "Alfaguara", "Santillana" });

            cboAutor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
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

        // ===================== LÓGICA CRUD (BOTONES) =====================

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

            MessageBox.Show("Libro registrado correctamente.", "Registro exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnActualizar_Click_1(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un libro de la tabla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            MessageBox.Show("Libro modificado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un libro de la tabla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult r = MessageBox.Show("¿Eliminar este libro?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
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
                MessageBox.Show("Libro eliminado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            string isbnBuscar = txtIsbn.Text.Replace("-", "").Trim();

            if (string.IsNullOrWhiteSpace(isbnBuscar))
            {
                MessageBox.Show("Por favor, ingrese un ISBN para consultar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIsbn.Focus();
                return;
            }

            bool encontrado = false;

            foreach (string[] libro in libros)
            {
                if (libro[1].Replace("-", "").Trim() == isbnBuscar)
                {
                    idSeleccionado = Convert.ToInt32(libro[0]);
                    txtTitulo.Text = libro[2];
                    cboAutor.SelectedItem = libro[3];
                    cboCategoria.SelectedItem = libro[4];
                    cboEditorial.SelectedItem = libro[5];
                    dtpFechaPublicacion.Value = Convert.ToDateTime(libro[6]);
                    nudEjemplares.Value = Convert.ToDecimal(libro[7]);
                    chkDisponible.Checked = libro[8] == "Sí";

                    btnActualizar.Enabled = true;
                    btnEliminar.Enabled = true;

                    encontrado = true;
                    break;
                }
            }

            if (!encontrado)
            {
                MessageBox.Show("No se encontró ningún libro con ese ISBN.", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
            }
        }

        // ===================== MÉTODOS =====================

        public void LimpiarFormulario()
        {
            idSeleccionado = 0;
            txtIsbn.Clear();
            txtTitulo.Clear();
            cboAutor.SelectedIndex = -1;
            cboCategoria.SelectedIndex = -1;
            cboEditorial.SelectedIndex = -1;
            dtpFechaPublicacion.Value = DateTime.Today;
            nudEjemplares.Value = 0;
            chkDisponible.Checked = false;
            dgvLibros.ClearSelection();
            txtIsbn.Focus();

            isbnYaFueValidado = false; // Reseteamos la bandera al limpiar

            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
        }

        private void MostrarLibros()
        {
            dgvLibros.Rows.Clear();
            foreach (string[] libro in libros)
            {
                dgvLibros.Rows.Add(libro);
            }
        }

        // VALIDACIÓN AL PRESIONAR REGISTRAR O ACTUALIZAR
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

            return true;
        }

        // =========================================================
        // ========== EVENTOS DE VALIDACIÓN EN TIEMPO REAL =========
        // =========================================================

        private void txtIsbn_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            // Bloquea letras y símbolos (solo deja números, guiones y borrar)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '-')
            {
                e.Handled = true;
            }
        }

        // VALIDACIÓN CUANDO SALES DEL CAMPO (Sin bloquear la navegación)
        private void txtIsbn_Leave(object sender, EventArgs e)
        {
            string digitos = txtIsbn.Text.Replace("-", "").Trim();

            // Si el campo está vacío, simplemente salimos y reseteamos
            if (digitos.Length == 0)
            {
                isbnYaFueValidado = false;
                return;
            }

            // Si NO tiene 10 ni 13 dígitos
            if (digitos.Length != 10 && digitos.Length != 13)
            {
                // Si aún no le hemos mostrado el error en esta salida, se lo mostramos
                if (!isbnYaFueValidado)
                {
                    MessageBox.Show("El identificador (ISBN) debe tener 10 o 13 dígitos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    isbnYaFueValidado = true; // Marcamos que ya se le avisó para que no salte en bucle
                }
                // NO PONGAS txtIsbn.Focus() AQUÍ
            }
            else
            {
                // Si tiene los dígitos correctos, reseteamos la bandera
                isbnYaFueValidado = false;
            }
        }

        // RESETEA LA BANDERA MIENTRAS EL USUARIO ESCRIBE
        private void txtIsbn_TextChanged(object sender, EventArgs e)
        {
            // Cada vez que el usuario escriba o borre, reseteamos la bandera
            isbnYaFueValidado = false;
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

            btnActualizar.Enabled = true;
            btnEliminar.Enabled = true;
        }

        private void dgvLibros_SelectionChanged_1(object sender, EventArgs e)
        {
            bool haySeleccion = dgvLibros.SelectedRows.Count > 0;
            btnActualizar.Enabled = haySeleccion;
            btnEliminar.Enabled = haySeleccion;
        }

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

        private void cboCategoria_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cboCategoria.SelectedIndex != -1)
            {
                cboCategoria.BackColor = System.Drawing.Color.White;
                cboCategoria.ForeColor = System.Drawing.Color.Gray;
            }
        }
    }
}