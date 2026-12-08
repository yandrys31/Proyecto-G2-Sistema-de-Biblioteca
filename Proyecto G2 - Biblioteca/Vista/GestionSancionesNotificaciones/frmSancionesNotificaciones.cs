using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Forms;

namespace Proyecto_G2___Yandry_Cepeda.Vista.Sanciones_y_notificaciones
{
    public partial class FrmSancionesNotificaciones : Form
    {
        // ============================================================
        // 1. CAMPOS Y ESTADO DEL FORMULARIO
        // ============================================================
        private readonly List<string[]> registros = new List<string[]>();
        private int idSeleccionado = 0;
        private int siguienteId = 1;
        private bool tablaPendienteActualizar = false;
        private bool actualizandoTexto = false;
        private bool omitirSalida = false;

        public FrmSancionesNotificaciones()
        {
            InitializeComponent();
        }

        // ============================================================
        // 2. INICIALIZACIÓN Y CIERRE
        // ============================================================
        private void Sanciones_y_notificaciones_Load(object sender, EventArgs e)
        {
            RedondeoHelper.Redondear(panel5, 15);
            RedondeoHelper.Redondear(panel1, 15);
            RedondeoHelper.Redondear(panel3, 15);
            RedondeoHelper.Redondear(panel2, 15);
            RedondeoHelper.Redondear(grpMotivoMulta, 15);
            RedondeoHelper.Redondear(btnCrear, 15);
            RedondeoHelper.Redondear(btnActualizar, 15);
            RedondeoHelper.Redondear(btnCalcular, 15);
            RedondeoHelper.Redondear(btnEliminar, 15);
            RedondeoHelper.Redondear(btnLimpiar, 15);
            RedondeoHelper.Redondear(btnCerrar, 15);

            this.AutoValidate = AutoValidate.EnableAllowFocusChange;
            btnCerrar.CausesValidation = false;
            btnLimpiar.CausesValidation = false;

            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;

            if (cboTipoGestion.Items.Count == 0)
            {
                cboTipoGestion.Items.Add("Sanción");
                cboTipoGestion.Items.Add("Notificación");
                cboTipoGestion.Items.Add("Recordatorio");
            }

            cboTipoGestion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipoGestion.SelectedIndex = 0;

            rdoMorosidad.Checked = true;
            txtDiasRetraso.Text = "0";
            txtMontoMulta.Text = "0.00";
            dtpFechaRegistro.Value = DateTime.Today;
            dtpFechaVencimiento.Value = DateTime.Today;
            txtIdSancion.Text = siguienteId.ToString();

            AplicarReglasTipo();
            ActualizarContador();
        }

        private void Sanciones_y_notificaciones_FormClosing_1(object sender, FormClosingEventArgs e)
        {
            omitirSalida = true;

            if (!string.IsNullOrWhiteSpace(txtUsuario.Text) || !string.IsNullOrWhiteSpace(txtLibro.Text))
            {
                DialogResult r = MessageBox.Show("Hay datos sin guardar. ¿Desea cerrar la ventana?",
                    "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (r == DialogResult.No)
                {
                    e.Cancel = true;
                    omitirSalida = false;
                }
            }
        }

        // ============================================================
        // 3. OPERACIONES CRUD
        // ============================================================

        // Botón CREAR (Registrar nuevo)
        private void btnCrear_Click(object sender, EventArgs e)
        {
            if (!ValidarFormulario()) return;

            string[] fila = new string[10];
            fila[0] = siguienteId.ToString();
            fila[1] = txtUsuario.Text.Trim();
            fila[2] = txtLibro.Text.Trim();
            fila[3] = cboTipoGestion.SelectedItem?.ToString() ?? "Sanción";
            fila[4] = rdoMorosidad.Checked ? "Morosidad" : "Deterioro";
            fila[5] = txtDiasRetraso.Text.Trim();
            fila[6] = txtMontoMulta.Text.Trim();
            fila[7] = dtpFechaVencimiento.Value.ToShortDateString();
            fila[8] = chkEnviarAlerta.Checked ? "Sí" : "No";
            fila[9] = chkMultaPagada.Checked ? "Sí" : "No";

            registros.Add(fila);
            siguienteId++;

            if (chkEnviarAlerta.Checked)
            {
                lstHistorialAlertas.Items.Add($"[{DateTime.Now:HH:mm}] {fila[3]}: {fila[1]} (${fila[6]})");
            }

            MostrarRegistros();
            LimpiarFormulario();

            MessageBox.Show("Registro guardado correctamente.", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Botón MODIFICAR (Actualizar registro existente)
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            // Validar que se haya seleccionado un registro de la tabla
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un registro de la tabla para poder modificarlo.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidarFormulario()) return;

            // Buscar y modificar el registro en la lista
            foreach (string[] fila in registros)
            {
                if (fila[0] == idSeleccionado.ToString())
                {
                    fila[1] = txtUsuario.Text.Trim();
                    fila[2] = txtLibro.Text.Trim();
                    fila[3] = cboTipoGestion.SelectedItem?.ToString() ?? "Sanción";
                    fila[4] = rdoMorosidad.Checked ? "Morosidad" : "Deterioro";
                    fila[5] = txtDiasRetraso.Text.Trim();
                    fila[6] = txtMontoMulta.Text.Trim();
                    fila[7] = dtpFechaVencimiento.Value.ToShortDateString();
                    fila[8] = chkEnviarAlerta.Checked ? "Sí" : "No";
                    fila[9] = chkMultaPagada.Checked ? "Sí" : "No";
                    break;
                }
            }

            if (chkEnviarAlerta.Checked)
            {
                lstHistorialAlertas.Items.Add($"[{DateTime.Now:HH:mm}] Actualizado: {txtUsuario.Text.Trim()}");
            }

            MostrarRegistros();
            LimpiarFormulario();

            MessageBox.Show("Registro modificado correctamente.", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Botón ELIMINAR (Elimina de la lista y deja pendiente actualizar la tabla)
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            DataGridViewRow? filaSeleccionada = null;

            if (dgvSanciones.CurrentRow != null && dgvSanciones.CurrentRow.Index >= 0)
            {
                filaSeleccionada = dgvSanciones.CurrentRow;
            }
            else if (dgvSanciones.SelectedRows.Count > 0)
            {
                filaSeleccionada = dgvSanciones.SelectedRows[0];
            }

            if (filaSeleccionada == null)
            {
                MessageBox.Show("Seleccione un registro de la tabla para poder eliminarlo.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string idFila = filaSeleccionada.Cells[0].Value?.ToString() ?? "";
            string nombreUsuario = filaSeleccionada.Cells[1].Value?.ToString() ?? "este registro";

            if (string.IsNullOrWhiteSpace(idFila))
            {
                MessageBox.Show("Seleccione una fila válida de la tabla.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro que quiere eliminar el registro de " + nombreUsuario + "?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                for (int i = 0; i < registros.Count; i++)
                {
                    if (registros[i][0] == idFila)
                    {
                        registros.RemoveAt(i);
                        break;
                    }
                }

                tablaPendienteActualizar = true;
                idSeleccionado = 0;
                btnEliminar.Enabled = false;
                btnActualizar.Enabled = true;

                MessageBox.Show(
                    "Registro eliminado de la memoria. Presione 'Actualizar' para reflejar el cambio en la tabla.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        // Botón BUSCAR (Filtra la tabla por nombre de usuario u otro criterio)
        private void btnBuscar_Click_1(object sender, EventArgs e)
        {
            string criterio = txtBuscar.Text.Trim();

            if (string.IsNullOrWhiteSpace(criterio))
            {
                MessageBox.Show("Debe escribir un nombre para buscar.", "Búsqueda",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBuscar.Focus();
                return;
            }

            string criterioMinuscula = criterio.ToLower();
            dgvSanciones.Rows.Clear();
            int encontrados = 0;

            foreach (string[] fila in registros)
            {
                bool coincide = fila[0].ToLower().Contains(criterioMinuscula) ||
                                fila[1].ToLower().Contains(criterioMinuscula) ||
                                fila[2].ToLower().Contains(criterioMinuscula) ||
                                fila[3].ToLower().Contains(criterioMinuscula);

                if (coincide)
                {
                    bool alerta = fila[8] == "Sí";
                    bool pagada = fila[9] == "Sí";
                    dgvSanciones.Rows.Add(fila[0], fila[1], fila[2], fila[3], fila[4], fila[5], fila[6], fila[7], alerta, pagada);
                    encontrados++;
                }
            }

            lblTotalRegistros.Text = $"Total registros: {encontrados}";

            if (encontrados == 0)
            {
                MessageBox.Show("No se encontraron registros que coincidan con la búsqueda.", "Sin resultados",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Botón LIMPIAR (Restablece los campos)
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        // Botón CALCULAR (Muestra el estado de pagos)
        private void btnCalcular_Click(object sender, EventArgs e)
        {
            CalcularMulta();

            int faltanPagar = 0;
            string listaPagados = "";

            foreach (string[] fila in registros)
            {
                string usuario = fila[1];
                string monto = fila[6];
                string pagada = fila[9];

                if (pagada == "Sí")
                {
                    listaPagados += "- " + usuario + " ($" + monto + ")\n";
                }
                else
                {
                    faltanPagar++;
                }
            }

            if (listaPagados == "")
            {
                listaPagados = "Ningún usuario ha pagado su multa todavía.";
            }

            string mensaje = "Usuarios que faltan por pagar: " + faltanPagar + "\n\n" +
                             "Usuarios que ya pagaron su multa:\n" + listaPagados;

            MessageBox.Show(mensaje, "Estado de pagos",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            omitirSalida = true;
            Close();
        }

        // ============================================================
        // 4. EVENTOS DE SELECCIÓN EN GRILLA Y LISTAS
        // ============================================================

        private void dgvSanciones_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvSanciones.Rows.Count) return;

            actualizandoTexto = true;
            DataGridViewRow fila = dgvSanciones.Rows[e.RowIndex];

            idSeleccionado = Convert.ToInt32(fila.Cells[0].Value ?? 0);
            txtIdSancion.Text = idSeleccionado.ToString();
            txtUsuario.Text = fila.Cells[1].Value?.ToString() ?? "";
            txtLibro.Text = fila.Cells[2].Value?.ToString() ?? "";
            cboTipoGestion.SelectedItem = fila.Cells[3].Value?.ToString() ?? "Sanción";

            string motivo = fila.Cells[4].Value?.ToString() ?? "Morosidad";
            rdoDeterioro.Checked = motivo == "Deterioro";
            rdoMorosidad.Checked = motivo != "Deterioro";

            txtDiasRetraso.Text = fila.Cells[5].Value?.ToString() ?? "0";
            txtMontoMulta.Text = fila.Cells[6].Value?.ToString() ?? "0.00";

            if (DateTime.TryParse(fila.Cells[7].Value?.ToString(), out DateTime fecha))
            {
                dtpFechaVencimiento.Value = fecha;
            }

            chkEnviarAlerta.Checked = Convert.ToBoolean(fila.Cells[8].Value ?? false);
            chkMultaPagada.Checked = Convert.ToBoolean(fila.Cells[9].Value ?? false);

            btnActualizar.Enabled = true;
            btnEliminar.Enabled = true;
            actualizandoTexto = false;
        }

        private void lstHistorialAlertas_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (lstHistorialAlertas.SelectedItem != null)
            {
                MessageBox.Show(lstHistorialAlertas.SelectedItem.ToString() ?? "",
                    "Detalle de alerta", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ============================================================
        // 5. VALIDACIONES POR EVENTO EN CONTROLES
        // ============================================================

        private void txtBuscar_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Convertir automáticamente a mayúsculas
        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {
            if (actualizandoTexto) return;

            actualizandoTexto = true;
            int pos = txtUsuario.SelectionStart;
            txtUsuario.Text = txtUsuario.Text.ToUpper();
            txtUsuario.SelectionStart = Math.Min(pos, txtUsuario.Text.Length);
            actualizandoTexto = false;
        }

        private void txtUsuario_Leave(object sender, EventArgs e)
        {
            if (omitirSalida || btnCerrar.Focused || btnLimpiar.Focused) return;

            string usuario = txtUsuario.Text.Trim();

            if (string.IsNullOrWhiteSpace(usuario))
            {
                MessageBox.Show("El usuario es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            char primeraLetra = usuario[0];
            if (!char.IsLetter(primeraLetra) || !char.IsUpper(primeraLetra))
            {
                MessageBox.Show("Todos los nombres de usuario deben iniciar con una letra mayúscula.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtLibro_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("No se permiten números.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtLibro_Leave(object sender, EventArgs e)
        {
            if (omitirSalida || btnCerrar.Focused || btnLimpiar.Focused) return;

            string libro = txtLibro.Text.Trim();
            if (string.IsNullOrWhiteSpace(libro))
            {
                MessageBox.Show("El libro es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (libro.Length < 3)
            {
                MessageBox.Show("El campo 'Libro' debe tener al menos 3 caracteres.", "Validación de formato",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtDiasRetraso_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtDiasRetraso_TextChanged(object sender, EventArgs e)
        {
            if (actualizandoTexto) return;

            if (string.IsNullOrWhiteSpace(txtDiasRetraso.Text))
            {
                txtMontoMulta.Text = "0.00";
                return;
            }

            if (int.TryParse(txtDiasRetraso.Text, out int dias) && dias > 365)
            {
                actualizandoTexto = true;
                txtDiasRetraso.Text = "365";
                txtDiasRetraso.SelectionStart = txtDiasRetraso.Text.Length;
                actualizandoTexto = false;
                MessageBox.Show("Máximo 365 días de retraso.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            CalcularMulta();
        }

        private void txtMontoMulta_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar) || char.IsDigit(e.KeyChar)) return;

            if ((e.KeyChar == '.' || e.KeyChar == ',') &&
                !txtMontoMulta.Text.Contains(".") && !txtMontoMulta.Text.Contains(","))
            {
                return;
            }

            e.Handled = true;
        }

        private void txtMontoMulta_Leave(object sender, EventArgs e)
        {
            if (omitirSalida || btnCerrar.Focused || btnLimpiar.Focused) return;

            decimal monto = ObtenerMontoDecimal();
            if (monto > 9999.99m) monto = 9999.99m;
            txtMontoMulta.Text = monto.ToString("0.00", CultureInfo.InvariantCulture);
        }

        private void cboTipoGestion_SelectedIndexChanged(object sender, EventArgs e)
        {
            AplicarReglasTipo();
        }

        private void rdoMorosidad_CheckedChanged_1(object sender, EventArgs e)
        {
            CalcularMulta();
        }

        private void rdoDeterioro_CheckedChanged_1(object sender, EventArgs e)
        {
            CalcularMulta();
        }

        private void chkEnviarAlerta_CheckedChanged_1(object sender, EventArgs e)
        {
            lstHistorialAlertas.Enabled = chkEnviarAlerta.Checked;
        }

        private void chkMultaPagada_CheckedChanged_1(object sender, EventArgs e)
        {
            if (actualizandoTexto) return;

            string tipo = cboTipoGestion.SelectedItem?.ToString() ?? "";
            if (chkMultaPagada.Checked && (tipo == "Recordatorio" || ObtenerMontoDecimal() <= 0m))
            {
                MessageBox.Show("No puede marcar pagada si el monto es 0.00 o es 'Recordatorio'.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                chkMultaPagada.Checked = false;
            }
        }

        private void dtpFechaVencimiento_ValueChanged(object sender, EventArgs e)
        {
            if (actualizandoTexto) return;

            int dias = 0;
            if (dtpFechaVencimiento.Value.Date < DateTime.Today)
            {
                dias = Math.Min(365, (DateTime.Today - dtpFechaVencimiento.Value.Date).Days);
            }

            actualizandoTexto = true;
            txtDiasRetraso.Text = dias.ToString();
            actualizandoTexto = false;
            CalcularMulta();
        }

        private void dtpFechaRegistro_ValueChanged(object sender, EventArgs e)
        {
            if (actualizandoTexto) return;

            int.TryParse(txtDiasRetraso.Text, out int dias);
            if (dtpFechaRegistro.Value.Date > dtpFechaVencimiento.Value.Date && dias == 0)
            {
                MessageBox.Show("La fecha de registro es posterior a la de vencimiento.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ============================================================
        // 6. MÉTODOS AUXILIARES
        // ============================================================

        private bool ValidarFormulario()
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MessageBox.Show("El usuario es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsuario.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtLibro.Text))
            {
                MessageBox.Show("El libro es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLibro.Focus();
                return false;
            }

            if (cboTipoGestion.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un tipo de gestión.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboTipoGestion.Focus();
                return false;
            }

            if (!int.TryParse(txtDiasRetraso.Text, out int dias) || dias < 0 || dias > 365)
            {
                MessageBox.Show("Los días de retraso deben estar entre 0 y 365.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiasRetraso.Focus();
                return false;
            }

            decimal monto = ObtenerMontoDecimal();
            if (monto < 0m || monto > 9999.99m)
            {
                MessageBox.Show("El monto de multa debe estar entre 0.00 y 9999.99.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMontoMulta.Focus();
                return false;
            }

            string tipo = cboTipoGestion.SelectedItem?.ToString() ?? "";

            if (chkMultaPagada.Checked && (tipo == "Recordatorio" || monto <= 0m))
            {
                MessageBox.Show("No puede marcar 'Multa pagada' si el monto es 0.00 o es 'Recordatorio'.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                chkMultaPagada.Checked = false;
                return false;
            }

            return true;
        }

        private void AplicarReglasTipo()
        {
            string tipo = cboTipoGestion.SelectedItem?.ToString() ?? "";

            if (tipo == "Recordatorio")
            {
                rdoMorosidad.Enabled = false;
                rdoDeterioro.Enabled = false;
                chkMultaPagada.Enabled = false;
                chkMultaPagada.Checked = false;
                chkEnviarAlerta.Checked = true;
                txtMontoMulta.Text = "0.00";
            }
            else if (tipo == "Notificación")
            {
                rdoMorosidad.Enabled = true;
                rdoDeterioro.Enabled = true;
                chkMultaPagada.Enabled = false;
                chkMultaPagada.Checked = false;
                chkEnviarAlerta.Checked = true;
                CalcularMulta();
            }
            else
            {
                rdoMorosidad.Enabled = true;
                rdoDeterioro.Enabled = true;
                chkMultaPagada.Enabled = true;
                CalcularMulta();
            }
        }

        private void CalcularMulta()
        {
            string tipo = cboTipoGestion.SelectedItem?.ToString() ?? "";
            int.TryParse(txtDiasRetraso.Text, out int dias);
            dias = Math.Max(0, Math.Min(365, dias));

            decimal monto = 0m;
            if (tipo == "Sanción" || tipo == "Notificación")
            {
                monto = rdoMorosidad.Checked ? dias * 1.50m : 10.00m + (dias * 1.00m);
            }

            txtMontoMulta.Text = monto.ToString("0.00", CultureInfo.InvariantCulture);
        }

        private decimal ObtenerMontoDecimal()
        {
            string limpio = txtMontoMulta.Text.Replace(',', '.');
            if (decimal.TryParse(limpio, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal monto) && monto >= 0m)
            {
                return monto;
            }
            return 0m;
        }

        private void MostrarRegistros()
        {
            dgvSanciones.Rows.Clear();

            foreach (string[] fila in registros)
            {
                bool alerta = fila[8] == "Sí";
                bool pagada = fila[9] == "Sí";
                dgvSanciones.Rows.Add(fila[0], fila[1], fila[2], fila[3], fila[4], fila[5], fila[6], fila[7], alerta, pagada);
            }

            ActualizarContador();
        }

        private void ActualizarContador()
        {
            lblTotalRegistros.Text = $"Total registros: {registros.Count}";
        }

        public void LimpiarFormulario()
        {
            omitirSalida = true;
            actualizandoTexto = true;

            idSeleccionado = 0;
            txtIdSancion.Text = siguienteId.ToString();
            txtUsuario.Clear();
            txtLibro.Clear();
            txtDiasRetraso.Text = "0";
            txtMontoMulta.Text = "0.00";
            cboTipoGestion.SelectedIndex = 0;
            rdoMorosidad.Checked = true;
            chkEnviarAlerta.Checked = true;
            chkMultaPagada.Checked = false;
            dtpFechaRegistro.Value = DateTime.Today;
            dtpFechaVencimiento.Value = DateTime.Today;

            btnActualizar.Enabled = tablaPendienteActualizar;
            btnEliminar.Enabled = false;
            dgvSanciones.ClearSelection();

            actualizandoTexto = false;
            AplicarReglasTipo();
            omitirSalida = false;
            txtUsuario.Focus();
        }

        private void grpRegistros_Enter(object sender, EventArgs e) { }
        private void dgvSanciones_CellContentClick(object sender, EventArgs e) { }
        private void dgvSanciones_CellContentClick_1(object sender, EventArgs e) { }
        private void grpAlertas_Enter(object sender, EventArgs e) { }
    }
}
