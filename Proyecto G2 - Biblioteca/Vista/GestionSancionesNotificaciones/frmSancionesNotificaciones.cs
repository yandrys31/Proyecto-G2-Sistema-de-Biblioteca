using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Forms;

namespace Proyecto_G2___Yandry_Cepeda.Vista.Sanciones_y_notificaciones
{
    public partial class frmSancionesNotificaciones : Form
    {
        // ============================================================
        // 1. CAMPOS Y ESTADO DEL FORMULARIO
        // ============================================================

        // Lista en memoria para almacenar los registros de sanciones, notificaciones y recordatorios
        // Cada fila tiene 10 posiciones:
        // [0] ID, [1] Usuario, [2] Libro, [3] Tipo, [4] Motivo,
        // [5] Días retraso, [6] Monto multa, [7] Fecha vencimiento, [8] Alerta ("Sí"/"No"), [9] Pagada ("Sí"/"No")
        private readonly List<string[]> registros = new List<string[]>();

        // Identificador del registro seleccionado actualmente en la tabla (0 = ninguno)
        private int idSeleccionado = 0;

        // Correlativo autoincremental para asignar el próximo ID
        private int siguienteId = 1;

        // Indica si se eliminó un registro de la lista y falta actualizar la tabla
        private bool tablaPendienteActualizar = false;

        // Evita bucles recursivos cuando se modifica un TextBox por código
        private bool actualizandoTexto = false;

        // Evita disparar validaciones de salida al limpiar campos o cerrar el formulario
        private bool omitirSalida = false;

        // ============================================================
        // 2. CONSTRUCTOR
        // ============================================================

        public frmSancionesNotificaciones()
        {
            InitializeComponent();
        }

        // ============================================================
        // 3. INICIALIZACIÓN Y CIERRE DEL FORMULARIO
        // ============================================================

        // Configura valores iniciales, listas, fechas, estado de botones y reglas al cargar la vista
        private void Sanciones_y_notificaciones_Load(object sender, EventArgs e)
        {
            RedondeoHelper.Redondear(panel5, 15);
            RedondeoHelper.Redondear(panel1, 15);
            RedondeoHelper.Redondear(panel3, 15);
            RedondeoHelper.Redondear(panel2, 15);
            RedondeoHelper.Redondear(panel3, 15);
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

            // Al iniciar, Actualizar y Eliminar están deshabilitados hasta que ocurra una acción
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

        // Solicita confirmación antes de cerrar si existen datos ingresados sin guardar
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
        // 4. OPERACIONES CRUD Y BOTONES DE ACCIÓN
        // ============================================================

        // Valida y agrega un nuevo registro a la lista, grilla e historial de alertas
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

        // Actualiza la tabla para quitar usuarios eliminados o guarda cambios de un registro seleccionado
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            // Si hay un registro seleccionado para editar, primero validamos y guardamos sus datos
            if (idSeleccionado != 0)
            {
                if (!ValidarFormulario()) return;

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

                tablaPendienteActualizar = false;
                MostrarRegistros();
                LimpiarFormulario();

                MessageBox.Show("Tabla y registro actualizados correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Si no se está editando un registro, refresca la tabla para que ya no salga el usuario eliminado
            tablaPendienteActualizar = false;
            MostrarRegistros();
            btnActualizar.Enabled = false;

            MessageBox.Show("La tabla se ha actualizado.", "Actualizar",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Pregunta si está seguro de eliminar al usuario seleccionado; lo quita de memoria pero lo deja visible en la tabla hasta pulsar Actualizar
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            DataGridViewRow filaSeleccionada = null;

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
                MessageBox.Show("Seleccione un usuario de la tabla para poder eliminarlo.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string idFila = filaSeleccionada.Cells[0].Value?.ToString() ?? "";
            string nombreUsuario = filaSeleccionada.Cells[1].Value?.ToString() ?? "este usuario";

            if (string.IsNullOrWhiteSpace(idFila))
            {
                MessageBox.Show("Seleccione una fila válida de la tabla.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro que quiere eliminar a este usuario (" + nombreUsuario + ")?",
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
                    "Usuario eliminado. Aún aparecerá en la tabla hasta que presiones el botón 'Actualizar'.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }


        }


        // Filtra los registros en la tabla por ID, usuario, libro o tipo de gestión (o muestra todos si está vacío)
        private void btnBuscar_Click_1(object sender, EventArgs e)
        {
            string criterio = txtBuscar.Text.Trim();

            if (string.IsNullOrWhiteSpace(criterio))
            {
                MessageBox.Show("Debe escribir un nombre para buscar al usuario.", "Búsqueda",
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

        // Restablece los campos del formulario a su estado inicial
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        // Calcula el monto actual y muestra un mensaje con cuántos usuarios faltan por pagar y cuáles ya pagaron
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

        // Cierra la ventana omitiendo validaciones de salida en los campos
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            omitirSalida = true;
            Close();
        }

        // ============================================================
        // 5. EVENTOS DE SELECCIÓN EN GRILLA Y LISTAS
        // ============================================================

        // Carga los datos de la fila clickeada y habilita el botón Eliminar (y Actualizar)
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

        // Muestra el detalle del elemento seleccionado en el historial de alertas
        private void lstHistorialAlertas_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (lstHistorialAlertas.SelectedItem != null)
            {
                MessageBox.Show(lstHistorialAlertas.SelectedItem.ToString() ?? "",
                    "Detalle de alerta", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ============================================================
        // 6. VALIDACIONES POR EVENTO EN CONTROLES
        // ============================================================

        // Buscar: solo permite caracteres alfanuméricos, espacios y teclas de control
        private void txtBuscar_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Usuario: solo permite letras, espacios y teclas de control
        private void txtUsuario_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Usuario: convierte automáticamente a mayúsculas manteniendo el cursor
        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {

        }

        // Usuario: avisa si queda vacío al perder el foco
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

        // Libro: solo permite caracteres alfanuméricos, espacios y teclas de control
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

        // Libro: valida obligatoriedad y longitud mínima de 3 caracteres al salir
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

        // Días de retraso: solo permite dígitos y teclas de control
        private void txtDiasRetraso_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Días de retraso: aplica tope máximo de 365 y recalcula el monto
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

        // Monto multa: permite números y un único separador decimal (. o ,)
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

        // Monto multa: limita a 9999.99 y formatea a dos decimales al salir
        private void txtMontoMulta_Leave(object sender, EventArgs e)
        {
            if (omitirSalida || btnCerrar.Focused || btnLimpiar.Focused) return;

            decimal monto = ObtenerMontoDecimal();
            if (monto > 9999.99m) monto = 9999.99m;
            txtMontoMulta.Text = monto.ToString("0.00", CultureInfo.InvariantCulture);
        }

        // Tipo de gestión: ajusta controles habilitados/deshabilitados y cálculos
        private void cboTipoGestion_SelectedIndexChanged(object sender, EventArgs e)
        {
            AplicarReglasTipo();
        }

        // Recalcula la multa al cambiar entre Morosidad y Deterioro
        private void rdoMorosidad_CheckedChanged_1(object sender, EventArgs e)
        {
            CalcularMulta();
        }

        private void rdoDeterioro_CheckedChanged_1(object sender, EventArgs e)
        {
            CalcularMulta();
        }

        // Habilita o deshabilita el historial de alertas según chkEnviarAlerta
        private void chkEnviarAlerta_CheckedChanged_1(object sender, EventArgs e)
        {
            lstHistorialAlertas.Enabled = chkEnviarAlerta.Checked;
        }

        // Impide marcar multa como pagada si es Recordatorio o el monto es 0.00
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

        // Calcula automáticamente los días vencidos según la fecha de vencimiento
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

        // Advierte si la fecha de registro es posterior a la de vencimiento sin retraso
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
        // 7. MÉTODOS AUXILIARES (VALIDACIÓN, CÁLCULO Y VISTA)
        // ============================================================

        // Valida todos los campos obligatorios, rangos y estados antes de guardar o actualizar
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

        // Aplica reglas de habilitación y monto según Sanción, Notificación o Recordatorio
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

        // Calcula el monto de multa según tipo de gestión, días de retraso y motivo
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

        // Convierte el texto del monto a decimal de forma segura
        private decimal ObtenerMontoDecimal()
        {
            string limpio = txtMontoMulta.Text.Replace(',', '.');
            if (decimal.TryParse(limpio, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal monto) && monto >= 0m)
            {
                return monto;
            }
            return 0m;
        }

        // Refresca las filas del DataGridView y actualiza el contador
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

        // Actualiza la etiqueta con el total de registros cargados
        private void ActualizarContador()
        {
            lblTotalRegistros.Text = $"Total registros: {registros.Count}";
        }

        // Limpia los controles y devuelve el formulario a su estado inicial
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

        private void grpRegistros_Enter(object sender, EventArgs e)
        {
        }

        private void dgvSanciones_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dgvSanciones_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void grpAlertas_Enter(object sender, EventArgs e)
        {
        }

       
    }
}





































