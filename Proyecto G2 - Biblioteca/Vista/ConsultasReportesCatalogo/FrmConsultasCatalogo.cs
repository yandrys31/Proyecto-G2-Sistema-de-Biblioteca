using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Proyecto_G2___Yandry_Cepeda.Vista.ConsultasReportesCatalogo
{
    public partial class FrmConsultasCatalogo : Form
    {
        public FrmConsultasCatalogo()
        {
            InitializeComponent();
        }

        private void txtBuscarId_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("Solo se permiten números en el ID.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (char.IsDigit(e.KeyChar))
            {
                cmbBuscarCategoria.SelectedIndex = 0;
                btnBuscar.Enabled = true;
            }
        }

        private void cmbBuscarCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnBuscar.Enabled = true;

            if (cmbBuscarCategoria.SelectedIndex > 0)
            {
                txtBuscarId.Clear();
            }

            dgvLibros.Rows.Clear();
            LimpiarDetalles();
        }

        private void FrmConsultas_Load(object sender, EventArgs e)
        {

            RedondeoHelper.Redondear(panel2, 15);
            RedondeoHelper.Redondear(dgvLibros, 15);
            RedondeoHelper.Redondear(panel5, 15);
            RedondeoHelper.Redondear(panel4, 15);
            RedondeoHelper.Redondear(panel6, 15);
            RedondeoHelper.Redondear(btnIngresar, 15);
            RedondeoHelper.Redondear(btnConsultar, 15);
            RedondeoHelper.Redondear(btnEliminar, 15);
            RedondeoHelper.Redondear(btnModificar, 15);
            RedondeoHelper.Redondear(txtTitulo, 15);
            RedondeoHelper.Redondear(txtAutor, 15);
            RedondeoHelper.Redondear(textBox6, 15);
            RedondeoHelper.Redondear(txtCategoria, 15);
            RedondeoHelper.Redondear(txtEditorial, 15);

            cmbBuscarCategoria.Items.Clear();

            cmbBuscarCategoria.Items.Add("Todas");
            cmbBuscarCategoria.Items.Add("Novela");
            cmbBuscarCategoria.Items.Add("Ciencia");
            cmbBuscarCategoria.Items.Add("Historia");

            cmbBuscarCategoria.SelectedIndex = 0;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            dgvLibros.Rows.Clear();

            if (!string.IsNullOrEmpty(txtBuscarId.Text))
            {
                dgvLibros.Rows.Add(txtBuscarId.Text, "El Quijote", "Novela", "Cervantes", "Disponible");

                txtTitulo.Text = "El Quijote";
                txtCategoria.Text = "Novela";
                txtAutor.Text = "Cervantes";
                txtEditorial.Text = "Real Academia";
                textBox6.Text = "5";
            }
            else if (cmbBuscarCategoria.SelectedIndex > 0)
            {
                dgvLibros.Rows.Add("1", "Cien Años de Soledad", cmbBuscarCategoria.Text, "G. Márquez", "Disponible");
                dgvLibros.Rows.Add("2", "Fundación", cmbBuscarCategoria.Text, "I. Asimov", "Prestado");

                LimpiarDetalles();
            }
            else
            {
                dgvLibros.Rows.Add("1", "Cien Años de Soledad", "Novela", "G. Márquez", "Disponible");
                dgvLibros.Rows.Add("2", "Fundación", "Ciencia", "I. Asimov", "Prestado");
                dgvLibros.Rows.Add("3", "Historia de Roma", "Historia", "Tito Livio", "Disponible");
                dgvLibros.Rows.Add("10", "El Quijote", "Novela", "Cervantes", "Disponible");

                LimpiarDetalles();
            }
        }

        private void LimpiarDetalles()
        {
            txtTitulo.Clear();
            txtCategoria.Clear();
            txtAutor.Clear();
            txtEditorial.Clear();
            textBox6.Clear();
        }

        private void dgvLibros_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvLibros.Rows[e.RowIndex];


                txtTitulo.Text = fila.Cells[1].Value?.ToString() ?? "";
                txtCategoria.Text = fila.Cells[2].Value?.ToString() ?? "";
                txtAutor.Text = fila.Cells[3].Value?.ToString() ?? "";

                txtEditorial.Text = "Editorial de Prueba";
                textBox6.Text = "3";
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvLibros.SelectedRows.Count > 0)
            {
                DataGridViewRow fila = dgvLibros.SelectedRows[0];


                fila.Cells[1].Value = txtTitulo.Text;
                fila.Cells[2].Value = txtCategoria.Text;
                fila.Cells[3].Value = txtAutor.Text;


                MessageBox.Show("Libro modificado correctamente.", "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                LimpiarDetalles();
            }
            else
            {
                MessageBox.Show("Por favor, selecciona un libro de la tabla primero.", "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvLibros.SelectedRows.Count > 0)
            {
                DialogResult resultado = MessageBox.Show("¿Estás seguro de que deseas eliminar este libro del catálogo?",
                                                         "Confirmar eliminación",
                                                         MessageBoxButtons.YesNo,
                                                         MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    dgvLibros.Rows.RemoveAt(dgvLibros.SelectedRows[0].Index);
                    LimpiarDetalles();

                    MessageBox.Show("Libro eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecciona un libro de la tabla primero.", "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtTitulo.Text))
            {
                int nuevoId = 1;

                foreach (DataGridViewRow fila in dgvLibros.Rows)
                {
                    if (fila.Cells[0].Value?.ToString() is string idTexto && int.TryParse(idTexto, out int idExistente))
                    {
                        if (idExistente >= nuevoId)
                        {
                            nuevoId = idExistente + 1;
                        }
                    }
                }


                dgvLibros!.Rows.Add(nuevoId.ToString(), txtTitulo.Text, txtCategoria.Text, txtAutor.Text, "Disponible");

                MessageBox.Show($"Libro ingresado con el ID: {nuevoId}", "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LimpiarDetalles();
            }
            else
            {
                MessageBox.Show("El campo Título es obligatorio para ingresar un libro.", "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void txtTitulo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("El título solo debe contener letras y espacios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }



        private void txtAutor_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAutor.Text))
            {
                MessageBox.Show("El campo Autor es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                e.Cancel = true;
            }
        }

        private void txtAutor_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("El Autor solo debe contener letras y espacios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void dgvLibros_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}