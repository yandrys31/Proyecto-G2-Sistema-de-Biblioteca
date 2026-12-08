using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Proyecto_G2___Yandry_Cepeda.Vista.GestionPrestamosDevoluciones
{
    public partial class FrmGestionPrestamos : Form
    {
        // Lista en memoria para simular la base de datos
        private List<string> listaPrestamos = new List<string>
        {
            "CI: 0912345678 - Libro: Fundamentos de Programación [PRESTADO]",
            "CI: 0987654321 - Libro: Estructuras de Datos [DEVUELTO]",
            "CI: 0922334455 - Libro: Bases de Datos [PRESTADO]"
        };

        public FrmGestionPrestamos()
        {
            InitializeComponent();
        }

        // ===================== MÉTODOS AUXILIARES =====================
        private void ActualizarHistorial()
        {
            if (listaPrestamos.Count == 0)
            {
                groupBox1.Text = "Sin movimientos";
                return;
            }
            groupBox1.Text = string.Join(" | ", listaPrestamos);
        }

        private void LimpiarCampos()
        {
            txtCedula.Clear();
            txtLibroPrestado.Clear();
            txtCedula.Focus();
        }

        private void FrmGestionPrestamos_Load(object sender, EventArgs e)
        {
            ActualizarHistorial();
        }

        // ===================== VALIDACIONES POR EVENTOS =====================

        // 1. Solo números en la Cédula
        private void txtCedula_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // 2. Validar longitud exacta de la cédula al salir del campo
        private void txtCedula_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtCedula.Text) && txtCedula.Text.Length != 10)
            {
                MessageBox.Show("La cédula debe tener exactamente 10 dígitos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCedula.Focus();
            }
        }

        // 3. Bloquear símbolos raros en el nombre del libro
        private void txtLibroPrestado_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // 4. Convertir a mayúsculas el nombre del libro al salir del campo
        private void txtLibroPrestado_Leave(object sender, EventArgs e)
        {

            txtLibroPrestado.Text = txtLibroPrestado.Text.ToUpper();
        }

        // ===================== LÓGICA DE BOTONES =====================

        // Botón PRESTAR
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCedula.Text) || string.IsNullOrWhiteSpace(txtLibroPrestado.Text))
            {
                MessageBox.Show("No puede ingresar campos vacíos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtCedula.Text.Length != 10)
            {
                MessageBox.Show("La cédula debe tener 10 dígitos para registrar el préstamo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string registro = $"CI: {txtCedula.Text.Trim()} - Libro: {txtLibroPrestado.Text.Trim()} [PRESTADO]";
            listaPrestamos.Add(registro);

            MessageBox.Show("Préstamo registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ActualizarHistorial();
            LimpiarCampos();
        }

        // Botón DEVOLVER
        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCedula.Text) || string.IsNullOrWhiteSpace(txtLibroPrestado.Text))
            {
                MessageBox.Show("No puede ingresar campos vacíos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ciBuscada = txtCedula.Text.Trim();
            string libroBuscado = txtLibroPrestado.Text.Trim();

            int index = listaPrestamos.FindIndex(x =>
                x.Contains($"CI: {ciBuscada}") &&
                x.Contains($"Libro: {libroBuscado}") &&
                x.Contains("[PRESTADO]")
            );

            if (index != -1)
            {
                string registroDevuelto = $"CI: {ciBuscada} - Libro: {libroBuscado} [DEVUELTO]";
                listaPrestamos.RemoveAt(index);
                listaPrestamos.Add(registroDevuelto);

                MessageBox.Show("Devolución registrada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ActualizarHistorial();
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show("No se encontró un préstamo activo con esos datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Botón ELIMINAR (Ahora sí borra el registro de la lista)
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCedula.Text) || string.IsNullOrWhiteSpace(txtLibroPrestado.Text))
            {
                MessageBox.Show("Ingrese la cédula y el libro para eliminar el registro.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ciBuscada = txtCedula.Text.Trim();
            string libroBuscado = txtLibroPrestado.Text.Trim();

            int index = listaPrestamos.FindIndex(x =>
                x.Contains($"CI: {ciBuscada}") &&
                x.Contains($"Libro: {libroBuscado}")
            );

            if (index != -1)
            {
                DialogResult respuesta = MessageBox.Show("¿Está seguro de eliminar este registro del historial?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    listaPrestamos.RemoveAt(index);
                    MessageBox.Show("Registro eliminado del historial.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ActualizarHistorial();
                    LimpiarCampos();
                }
            }
            else
            {
                MessageBox.Show("No se encontró ningún registro con esos datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Botón HISTORIAL
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            ActualizarHistorial();
        }

        
   
    
    }
}