using System;
using System.ComponentModel;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Proyecto_G2___Yandry_Cepeda.Vista.GestionUsuariosLectores
{
    public partial class FrmRegistro : Form
    {
        private bool _limpiando = false;


        public FrmRegistro()
        {
            InitializeComponent();
        }

        private void FrmRegistro_Load(object sender, EventArgs e)
        {
            txtCodigoCredencial.ReadOnly = true;
            ActualizarEstadoCredencial();
            CargarCombos();
            ConfigurarFechaEmisionHoy();

            RedondeoHelper.Redondear(panel1, 15);
            RedondeoHelper.Redondear(panel2, 15);
            RedondeoHelper.Redondear(panel4, 15);
            RedondeoHelper.Redondear(panel5, 15);
            RedondeoHelper.Redondear(panel6, 15);
            RedondeoHelper.Redondear(panel7, 15);
            RedondeoHelper.Redondear(panel8, 15);
            RedondeoHelper.Redondear(panel9, 15);
            RedondeoHelper.Redondear(panel10, 15);
            RedondeoHelper.Redondear(panel11, 15);
            RedondeoHelper.Redondear(panel12, 15);
            RedondeoHelper.Redondear(panel13, 15);
            RedondeoHelper.Redondear(panel14, 15);
            RedondeoHelper.Redondear(panel15, 15);

            RedondeoHelper.Redondear(btnRegistrar, 15);
            RedondeoHelper.Redondear(BtnConsultar, 15);
            RedondeoHelper.Redondear(btnModificar, 15);
            RedondeoHelper.Redondear(btnEliminar, 15);
            RedondeoHelper.Redondear(btnLimpiar, 15);
        }

        // ===================== VALIDACIONES CENTRALIZADAS =====================
        private readonly Random _randomCredencial = new Random();

        private string GenerarCodigoCredencial()
        {
            int numero = _randomCredencial.Next(1000, 9999);
            return $"CRD-{DateTime.Today:yyyyMMdd}-{numero}";
        }

        private void ActualizarEstadoCredencial()
        {
            bool esInterno = cmbTipoRegistro.Text.Trim().ToLower().Contains("interno");
            bool tieneTipoValido = cmbTipoRegistro.SelectedIndex > 0;

            txtCodigoCredencial.ReadOnly = true;

            if (!tieneTipoValido || esInterno)
            {
                txtCodigoCredencial.Clear();
                txtCodigoCredencial.Enabled = false;
                dtpFechaEmision.Enabled = false;
            }
            else
            {
                txtCodigoCredencial.Enabled = true;
                dtpFechaEmision.Enabled = true;

                if (string.IsNullOrWhiteSpace(txtCodigoCredencial.Text))
                {
                    txtCodigoCredencial.Text = GenerarCodigoCredencial();
                }
            }
        }
        private bool ValidarCamposObligatorios()
        {
            if (string.IsNullOrWhiteSpace(txtNombreCompleto.Text))
            {
                MostrarAdvertencia("El campo 'Nombre completo' es obligatorio.", txtNombreCompleto);
                return false;
            }

            string doc = txtDocumento.Text.Trim();
            if (string.IsNullOrWhiteSpace(doc))
            {
                MostrarAdvertencia("El campo 'Cédula / documento' es obligatorio.", txtDocumento);
                return false;
            }
            if (doc.Length < 10)
            {
                MostrarAdvertencia("El 'Cédula / documento' debe tener al menos 10 dígitos.", txtDocumento);
                return false;
            }

            string correo = txtCorreo.Text.Trim();
            if (string.IsNullOrWhiteSpace(correo))
            {
                MostrarAdvertencia("El campo 'Correo electrónico' es obligatorio.", txtCorreo);
                return false;
            }
            if (!Regex.IsMatch(correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MostrarAdvertencia("Ingresa un correo electrónico válido.", txtCorreo);
                return false;
            }

            string tel = txtTelefono.Text.Trim();
            if (string.IsNullOrWhiteSpace(tel))
            {
                MostrarAdvertencia("El campo 'Teléfono' es obligatorio.", txtTelefono);
                return false;
            }
            if (tel.Length < 7 || tel.Length > 10)
            {
                MostrarAdvertencia("El 'Teléfono' debe tener entre 7 y 10 dígitos.", txtTelefono);
                return false;
            }

            if (cmbTipoRegistro.SelectedIndex <= 0 || string.IsNullOrWhiteSpace(cmbTipoRegistro.Text))
            {
                MostrarAdvertencia("Debes seleccionar un 'Tipo de registro'.", cmbTipoRegistro);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MostrarAdvertencia("El campo 'Nombre de usuario' es obligatorio.", txtUsuario);
                return false;
            }

            if (cmbRol.SelectedIndex <= 0 || string.IsNullOrWhiteSpace(cmbRol.Text))
            {
                MostrarAdvertencia("Debes seleccionar un 'Rol'.", cmbRol);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEstadoInicial.Text))
            {
                MostrarAdvertencia("El campo 'Estado inicial del lector' es obligatorio.", txtEstadoInicial);
                return false;
            }

            return true;
        }

        private bool ValidarReglasDeNegocio()
        {
            string tipoRegistro = cmbTipoRegistro.Text.Trim().ToLower();
            string rol = cmbRol.Text.Trim().ToLower();
            bool tieneCredencial = !string.IsNullOrWhiteSpace(txtCodigoCredencial.Text);

            if (tipoRegistro.Contains("interno") && rol.Contains("lector"))
            {
                MostrarAdvertencia(
                    "El tipo de registro 'Interno' no es compatible con el rol 'Lector'.",
                    cmbRol
                );
                return false;
            }

            if ((tipoRegistro.Contains("lector") || tipoRegistro.Contains("externo")) &&
                (rol.Contains("admin") || rol.Contains("interno")))
            {
                MostrarAdvertencia(
                    "El tipo de registro seleccionado no es compatible con ese rol.",
                    cmbRol
                );
                return false;
            }

            if (tipoRegistro.Contains("interno") && tieneCredencial)
            {
                MostrarAdvertencia(
                    "No se emite credencial de biblioteca para usuarios internos. Deja el código vacío.",
                    txtCodigoCredencial
                );
                return false;
            }
            bool requiereCredencial = cmbTipoRegistro.SelectedIndex > 0 &&
                           !cmbTipoRegistro.Text.Trim().ToLower().Contains("interno");

            if (requiereCredencial && dtpFechaEmision.Value.Date != DateTime.Today)
            {
                MostrarAdvertencia(
                    "La fecha de emisión de la credencial solo puede ser la fecha actual.",
                    dtpFechaEmision
                );
                return false;
            }
            return true;
            
        }
        private void CargarCombos()
        {
            _limpiando = true;
            try
            {
                // Opciones para Tipo de registro
                cmbTipoRegistro.Items.Clear();
                cmbTipoRegistro.Items.Add("Seleccionar una opcion");
                cmbTipoRegistro.Items.Add("Lector externo");
                cmbTipoRegistro.Items.Add("Usuario interno");
                cmbTipoRegistro.SelectedIndex = 0;

                // Opciones para Rol
                cmbRol.Items.Clear();
                cmbRol.Items.Add("Seleccionar una opcion");
                cmbRol.Items.Add("Lector");
                cmbRol.Items.Add("Bibliotecario");
                cmbRol.Items.Add("Administrador");
                cmbRol.SelectedIndex = 0;
            }
            finally
            {
                _limpiando = false;
            }
        }
        private void MostrarAdvertencia(string mensaje, Control? controlEnfocar = null)
        {
            MessageBox.Show(
                mensaje,
                "Advertencia",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
            controlEnfocar?.Focus();
        }

        // ===================== VALIDACIONES DE TECLADO (KeyPress) =====================

        private void txtNombreCompleto_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtDocumento_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // ===================== TEXTO Y SELECCIÓN =====================

        private void TxtUsuario_TextChanged(object sender, EventArgs e)
        {
            if (_limpiando) return;

            int pos = txtUsuario.SelectionStart;
            string minusculas = txtUsuario.Text.ToLower();
            if (txtUsuario.Text != minusculas)
            {
                txtUsuario.Text = minusculas;
                txtUsuario.SelectionStart = Math.Min(pos, txtUsuario.Text.Length);
            }
        }
        private void ConfigurarFechaEmisionHoy()
        {
            DateTime hoy = DateTime.Today;
            dtpFechaEmision.MinDate = hoy;
            dtpFechaEmision.MaxDate = hoy;
            dtpFechaEmision.Value = hoy;
        }
        private void cmbTipoRegistro_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (_limpiando) return;

            ActualizarEstadoCredencial();
            ValidarCompatibilidadRol();

            if (_limpiando) return;

            bool esInterno = cmbTipoRegistro.Text.Trim().ToLower().Contains("interno");
            txtCodigoCredencial.Enabled = !esInterno;
            dtpFechaEmision.Enabled = !esInterno;

            if (esInterno)
            {
                txtCodigoCredencial.Clear();
            }

            ValidarCompatibilidadRol();
        }

        private void CmbRol_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_limpiando) return;
            ValidarCompatibilidadRol();
        }

        private void ValidarCompatibilidadRol()
        {
            if (cmbTipoRegistro.SelectedIndex <= 0 || cmbRol.SelectedIndex <= 0) return;

            bool tipoEsInterno = cmbTipoRegistro.Text.Trim().ToLower().Contains("interno");
            bool rolEsLector = cmbRol.Text.Trim().ToLower().Contains("lector");

            if (tipoEsInterno && rolEsLector)
            {
                MessageBox.Show(
                    "Un registro interno no es compatible con el rol de lector.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                cmbRol.SelectedIndex = 0;
            }
        }

        // ===================== BOTONES CRUD Y LIMPIAR =====================

        private void btnRegistrar_Click_1(object sender, EventArgs e)
        {
            if (!ValidarCamposObligatorios() || !ValidarReglasDeNegocio())
                return;

            MessageBox.Show(
                "Todo validado correctamente (sin guardar en base de datos aún).",
                "Registrar",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void BtnConsultar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDocumento.Text) && string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MostrarAdvertencia(
                    "Ingresa 'Cédula / documento' o 'Nombre de usuario' para consultar.",
                    txtDocumento
                );
                return;
            }

            MessageBox.Show(
                "Criterio de consulta válido (sin base de datos aún).",
                "Consultar",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDocumento.Text))
            {
                MostrarAdvertencia(
                    "Indica la 'Cédula / documento' del registro a modificar.",
                    txtDocumento
                );
                return;
            }

            if (!ValidarCamposObligatorios() || !ValidarReglasDeNegocio())
                return;

            DialogResult resp = MessageBox.Show(
                "¿Deseas modificar este registro?",
                "Confirmar modificación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resp == DialogResult.Yes)
            {
                MessageBox.Show(
                    "Modificación validada (sin guardar en base de datos aún).",
                    "Modificar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDocumento.Text) && string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MostrarAdvertencia(
                    "Ingresa 'Cédula / documento' o 'Nombre de usuario' antes de eliminar.",
                    txtDocumento
                );
                return;
            }

            DialogResult resp = MessageBox.Show(
                "¿Estás segura de que deseas eliminar este registro?",
                "Advertencia",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (resp == DialogResult.Yes)
            {
                MessageBox.Show(
                    "Eliminación confirmada (sin base de datos aún).",
                    "Eliminar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            _limpiando = true;
            try
            {
                LimpiarControles(this);
                if (cmbTipoRegistro.Items.Count > 0) cmbTipoRegistro.SelectedIndex = 0;
                if (cmbRol.Items.Count > 0) cmbRol.SelectedIndex = 0;
                txtCodigoCredencial.Enabled = true;
                dtpFechaEmision.Enabled = true;
                dtpFechaEmision.Value = DateTime.Today;
                txtNombreCompleto.Focus();
            }
            finally
            {
                _limpiando = false;
            }
        }

        private void LimpiarControles(Control contenedor)
        {
            foreach (Control ctrl in contenedor.Controls)
            {
                if (ctrl is TextBox tb)
                    tb.Clear();

                if (ctrl.HasChildren)
                    LimpiarControles(ctrl);
            }
        }
        private void txtNombreCompleto_Validating(object sender, CancelEventArgs e)
        {
        }

        private void txtDocumento_Validating_1(object sender, CancelEventArgs e)
        {
        }

        private void TxtTelefono_Validating(object sender, CancelEventArgs e)
        {
        }

        private void txtCorreo_Validating_1(object sender, CancelEventArgs e)
        {
        }

        private void txtUsuario_Validating(object sender, CancelEventArgs e)
        {
        }

        private void cmbTipoRegistro_Validating(object sender, CancelEventArgs e)
        {
        }

        private void cmbRol_Validating(object sender, CancelEventArgs e)
        {
        }

        private void txtEstadoLector_Validating(object sender, CancelEventArgs e)
        {
        }
        private void pictureBox5_Click(object sender, EventArgs e)
        {
        }
    }
}