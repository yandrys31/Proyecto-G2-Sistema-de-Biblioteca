using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Proyecto_G2___Yandry_Cepeda.Vista.GestionPrestamosDevoluciones
{
    public partial class FrmGestionPrestamos : Form
    {
        // Lista en memoria
        private List<string> listaPrestamos = new List<string>
        {
            "CI: 0912345678 - Libro: Fundamentos de Programación [PRESTADO]",
            "CI: 0987654321 - Libro: Estructuras de Datos [DEVUELTO]",
            "CI: 0922334455 - Libro: Bases de Datos [PRESTADO]"
        };

        // Variable para guardar el índice de la fila seleccionada
        private int indiceFilaSeleccionada = -1;

        public FrmGestionPrestamos()
        {
            InitializeComponent();
        }

        // ===================== MÉTODOS AUXILIARES =====================

        private void ActualizarHistorial()
        {
            dgvPrestamos.Rows.Clear();

            if (dgvPrestamos.Columns.Count == 0)
            {
                dgvPrestamos.Columns.Add("Cedula", "Cédula");
                dgvPrestamos.Columns.Add("Libro", "Libro");
                dgvPrestamos.Columns.Add("Estado", "Estado");
            }

            dgvPrestamos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPrestamos.RowHeadersVisible = false;
            dgvPrestamos.AllowUserToAddRows = false;
            dgvPrestamos.ReadOnly = true;
            dgvPrestamos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            if (listaPrestamos.Count == 0) return;

            foreach (string prestamo in listaPrestamos)
            {
                string[] partes = prestamo.Split(new string[] { " - " }, StringSplitOptions.None);
                string cedula = partes[0].Replace("CI: ", "").Trim();
                string libroConEstado = partes[1].Replace("Libro: ", "").Trim();

                string estado = "";
                int inicioCorchete = libroConEstado.IndexOf('[');
                int finCorchete = libroConEstado.IndexOf(']');

                if (inicioCorchete >= 0 && finCorchete > inicioCorchete)
                {
                    estado = libroConEstado.Substring(inicioCorchete + 1, finCorchete - inicioCorchete - 1).Trim();
                    libroConEstado = libroConEstado.Substring(0, inicioCorchete).Trim();
                }

                dgvPrestamos.Rows.Add(cedula, libroConEstado, estado);
            }
        }

        private void LimpiarCampos()
        {
            txtCedula.Clear();
            txtLibroPrestado.Clear();
            txtCedula.Focus();
            indiceFilaSeleccionada = -1;
            dgvPrestamos.ClearSelection();
        }

        private void FrmGestionPrestamos_Load(object sender, EventArgs e)
        {
            ActualizarHistorial();
        }

        // ===================== EVENTO PARA LLENAR CAMPOS AL SELECCIONAR =====================
        private void dgvPrestamos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                indiceFilaSeleccionada = e.RowIndex;

                // Obtener los datos de la fila seleccionada y ponerlos en los TextBox
                DataGridViewRow fila = dgvPrestamos.Rows[e.RowIndex];

                txtCedula.Text = fila.Cells[0].Value?.ToString() ?? "";
                txtLibroPrestado.Text = fila.Cells[1].Value?.ToString() ?? "";
            }
        }

        // ===================== VALIDACIONES POR EVENTOS =====================

        private void txtCedula_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) e.Handled = true;
        }

        private void txtCedula_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtCedula.Text) && txtCedula.Text.Length != 10)
            {
                MessageBox.Show("La cédula debe tener exactamente 10 dígitos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCedula.Focus();
            }
        }

        private void txtLibroPrestado_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar)) e.Handled = true;
        }

        private void txtLibroPrestado_Leave(object sender, EventArgs e)
        {
            txtLibroPrestado.Text = txtLibroPrestado.Text.ToUpper();
        }

        // ===================== LÓGICA DE BOTONES =====================

        // Botón REGISTRAR
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCedula.Text) || string.IsNullOrWhiteSpace(txtLibroPrestado.Text))
            {
                MessageBox.Show("No puede ingresar campos vacíos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtCedula.Text.Length != 10)
            {
                MessageBox.Show("La cédula debe tener 10 dígitos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string registro = $"CI: {txtCedula.Text.Trim()} - Libro: {txtLibroPrestado.Text.Trim().ToUpper()} [PRESTADO]";
            if (listaPrestamos.Contains(registro))
            {
                MessageBox.Show("Este libro ya está prestado a esta persona.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            listaPrestamos.Add(registro);
            MessageBox.Show("Préstamo registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ActualizarHistorial();
            LimpiarCampos();
        }

        // Botón MODIFICAR
        private void btnModificar_Click(object sender, EventArgs e)
        {
            // Validar que haya seleccionado una fila
            if (indiceFilaSeleccionada < 0 || indiceFilaSeleccionada >= listaPrestamos.Count)
            {
                MessageBox.Show("Por favor, seleccione un registro de la tabla primero para modificar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar campos vacíos
            if (string.IsNullOrWhiteSpace(txtCedula.Text) || string.IsNullOrWhiteSpace(txtLibroPrestado.Text))
            {
                MessageBox.Show("No puede ingresar campos vacíos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar longitud de cédula
            if (txtCedula.Text.Length != 10)
            {
                MessageBox.Show("La cédula debe tener 10 dígitos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Obtener el estado actual del registro seleccionado (para conservarlo)
            string registroActual = listaPrestamos[indiceFilaSeleccionada];
            string estadoActual = registroActual.Contains("[PRESTADO]") ? "PRESTADO" : "DEVUELTO";

            // Crear el nuevo registro con los datos modificados
            string nuevoRegistro = $"CI: {txtCedula.Text.Trim()} - Libro: {txtLibroPrestado.Text.Trim().ToUpper()} [{estadoActual}]";

            // Actualizar en la lista
            listaPrestamos[indiceFilaSeleccionada] = nuevoRegistro;

            MessageBox.Show("Registro modificado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ActualizarHistorial();
            LimpiarCampos();
        }

        // Botón DEVOLVER (usando el método anterior)
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            // Nota: En tu diseño original este botón era "Devolver", 
            // pero si ahora se llama "Buscar", lo dejamos así para que no de error.
            // Si necesitas la lógica de devolver, me avisas.
            ActualizarHistorial();
        }

        // Botón ELIMINAR
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvPrestamos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor, haga clic sobre una fila de la tabla para seleccionarla y luego presione 'Eliminar'.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int indice = dgvPrestamos.SelectedRows[0].Index;

            DialogResult respuesta = MessageBox.Show("¿Está seguro de eliminar este registro del historial?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                listaPrestamos.RemoveAt(indice);
                ActualizarHistorial();
                LimpiarCampos();
                MessageBox.Show("Registro eliminado del historial.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}