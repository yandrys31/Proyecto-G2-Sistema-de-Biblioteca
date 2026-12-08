using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Proyecto_G2___Yandry_Cepeda.Vista.GestionUsuariosLectores
{
    public partial class FrmRegistro : Form

    {
        private readonly ErrorProvider errorProvider1 = new ErrorProvider();
        public FrmRegistro()
        {
            InitializeComponent();
            ConfigurarValidaciones();
        }

        private void FrmRegistro_Load(object sender, EventArgs e)
        {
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
            RedondeoHelper.Redondear(btnLimpiar, 15);
        }
        private void ConfigurarValidaciones()
        {
            // Solo letras y espacios en Nombre completo
            txtNombreCompleto.KeyPress += TxtSoloLetrasEspacios_KeyPress;
            txtNombreCompleto.Validating += TxtObligatorio_Validating;

            // Solo números en Cédula / documento y Teléfono
            txtDocumento.KeyPress += TxtSoloNumeros_KeyPress;
            txtDocumento.Validating += TxtDocumento_Validating;

            txtTelefono.KeyPress += TxtSoloNumeros_KeyPress;
            txtTelefono.Validating += TxtTelefono_Validating;

            // Formato de correo y obligatorio
            txtCorreo.Validating += TxtCorreo_Validating;

            // Nombre de usuario: alfanumérico, sin espacios y en minúsculas
            txtUsuario.KeyPress += TxtAlfanumericoSinEspacios_KeyPress;
            txtUsuario.TextChanged += TxtUsuario_TextChanged;
            txtUsuario.Validating += TxtObligatorio_Validating;

            // Selección obligatoria de listas y compatibilidad Tipo de registro <-> Rol
            cmbTipoRegistro.SelectedIndexChanged += CmbTipoRegistro_SelectedIndexChanged;
            cmbTipoRegistro.Validating += CmbObligatorio_Validating;

            cmbRol.SelectedIndexChanged += CmbRol_SelectedIndexChanged;
            cmbRol.Validating += CmbObligatorio_Validating;

            // Estado inicial del lector obligatorio
            txtEstadoLector.Validating += TxtObligatorio_Validating;

            // Validación general al intentar registrar
            btnRegistrar.Click += BtnRegistrar_Click;
        }

        // 1. Solo letras y espacios
        private void TxtSoloLetrasEspacios_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // 2. Solo números
        private void TxtSoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        // 3. Alfanumérico sin espacios para usuario
        private void TxtAlfanumericoSinEspacios_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Convertir usuario automáticamente a minúsculas
        private void TxtUsuario_TextChanged(object sender, EventArgs e)
        {
            int pos = txtUsuario.SelectionStart;
            string minusculas = txtUsuario.Text.ToLower();
            if (txtUsuario.Text != minusculas)
            {
                txtUsuario.Text = minusculas;
                txtUsuario.SelectionStart = pos;
            }
        }

        // 4. Campos obligatorios (TextBox)
        private void TxtObligatorio_Validating(object sender, CancelEventArgs e)
        {
            TextBox txt = (TextBox)sender;
            if (string.IsNullOrWhiteSpace(txt.Text))
            {
                errorProvider1.SetError(txt, "Este campo es obligatorio.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txt, "");
            }
        }

        // Validar cédula/documento (ejemplo: 10 dígitos; ajústalo si aceptas pasaporte)
        private void TxtDocumento_Validating(object sender, CancelEventArgs e)
        {
            string doc = txtDocumento.Text.Trim();
            if (string.IsNullOrWhiteSpace(doc))
            {
                errorProvider1.SetError(txtDocumento, "El documento es obligatorio.");
                e.Cancel = true;
            }
            else if (doc.Length < 10)
            {
                errorProvider1.SetError(txtDocumento, "Ingrese un documento válido (mínimo 10 dígitos).");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtDocumento, "");
            }
        }

        // Validar teléfono (ej. entre 7 y 10 dígitos)
        private void TxtTelefono_Validating(object sender, CancelEventArgs e)
        {
            string tel = txtTelefono.Text.Trim();
            if (string.IsNullOrWhiteSpace(tel))
            {
                errorProvider1.SetError(txtTelefono, "El teléfono es obligatorio.");
                e.Cancel = true;
            }
            else if (tel.Length < 7 || tel.Length > 10)
            {
                errorProvider1.SetError(txtTelefono, "Ingrese un teléfono válido (7 a 10 dígitos).");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtTelefono, "");
            }
        }

        // 5. Validar formato de correo electrónico
        private void TxtCorreo_Validating(object sender, CancelEventArgs e)
        {
            string correo = txtCorreo.Text.Trim();
            string patron = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            if (string.IsNullOrWhiteSpace(correo))
            {
                errorProvider1.SetError(txtCorreo, "El correo electrónico es obligatorio.");
                e.Cancel = true;
            }
            else if (!Regex.IsMatch(correo, patron))
            {
                errorProvider1.SetError(txtCorreo, "Ingrese un correo electrónico válido.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtCorreo, "");
            }
        }

        // 6. Validar selección de ComboBox
        private void CmbObligatorio_Validating(object sender, CancelEventArgs e)
        {
            ComboBox cmb = (ComboBox)sender;
            if (cmb.SelectedIndex <= 0) // Asumiendo índice 0 = "Seleccionar una opcion"
            {
                errorProvider1.SetError(cmb, "Debe seleccionar una opción.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(cmb, "");
            }
        }

        // 7. Habilitar/deshabilitar credencial según tipo de registro ("No se emite para usuarios internos")
        private void CmbTipoRegistro_SelectedIndexChanged(object sender, EventArgs e)
        {
            string tipo = cmbTipoRegistro.Text.Trim().ToLower();
            bool esInterno = tipo.Contains("interno");

            txtCodigoCredencial.Enabled = !esInterno;
            dtpFechaEmision.Enabled = !esInterno;

            if (esInterno)
            {
                txtCodigoCredencial.Clear();
                errorProvider1.SetError(txtCodigoCredencial, "");
                errorProvider1.SetError(dtpFechaEmision, "");
            }

            ValidarCompatibilidadRol();
        }

        private void CmbRol_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTipoRegistro.SelectedIndex > 0 && cmbRol.SelectedIndex > 0)
            {
                bool incompatible = cmbTipoRegistro.Text.Trim().ToLower().Contains("interno") &&
                                    cmbRol.Text.Trim().ToLower().Contains("lector");
                errorProvider1.SetError(cmbRol, incompatible ? "Un registro interno no es compatible con el rol de lector." : "");
            }
        }

        private void ValidarCompatibilidadRol()
        {
            if (cmbTipoRegistro.SelectedIndex <= 0 || cmbRol.SelectedIndex <= 0)
            {
                errorProvider1.SetError(cmbRol, "");
                return;
            }

            string tipo = cmbTipoRegistro.Text.Trim().ToLower();
            string rol = cmbRol.Text.Trim().ToLower();

            bool tipoEsInterno = tipo.Contains("interno");
            bool rolEsLector = rol.Contains("lector");

            if (tipoEsInterno && rolEsLector)
            {
                errorProvider1.SetError(cmbRol, "Un registro interno no es compatible con el rol de lector.");
            }
            else
            {
                errorProvider1.SetError(cmbRol, "");
            }
        }

        // 8. Disparar validaciones al hacer clic en + Registrar
        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            ValidarCompatibilidadRol();

            if (!this.ValidateChildren())
            {
                MessageBox.Show("Revise los campos marcados antes de continuar.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Todas las validaciones del formulario son correctas.", "Validación exitosa",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtNombreCompleto_TextChanged(object sender, EventArgs e)
        {



        }

        private void txtNombreCompleto_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtNombreCompleto_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreCompleto.Text))
            {
                errorProvider1.SetError(txtNombreCompleto, "El nombre completo es obligatorio.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtNombreCompleto, "");
            }
        }

        private void txtDocumento_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtDocumento_Validating_1(object sender, CancelEventArgs e)
        {
            string doc = txtDocumento.Text.Trim();
            if (string.IsNullOrWhiteSpace(doc))
            {
                errorProvider1.SetError(txtDocumento, "El documento es obligatorio.");
                e.Cancel = true;
            }
            else if (doc.Length < 10)
            {
                errorProvider1.SetError(txtDocumento, "Ingrese un documento válido (mínimo 10 dígitos).");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtDocumento, "");
            }
        }

        private void txtCorreo_Validating_1(object sender, CancelEventArgs e)
        {
            string correo = txtCorreo.Text.Trim();
            string patron = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            if (string.IsNullOrWhiteSpace(correo))
            {
                errorProvider1.SetError(txtCorreo, "El correo electrónico es obligatorio.");
                e.Cancel = true;
            }
            else if (!Regex.IsMatch(correo, patron))
            {
                errorProvider1.SetError(txtCorreo, "Ingrese un correo electrónico válido.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtCorreo, "");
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

        private void txtUsuario_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                errorProvider1.SetError(txtUsuario, "El nombre de usuario es obligatorio.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtUsuario, "");
            }
        }

        private void cmbTipoRegistro_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            bool esInterno = cmbTipoRegistro.Text.Trim().ToLower().Contains("interno");
            txtCodigoCredencial.Enabled = !esInterno;
            dtpFechaEmision.Enabled = !esInterno;

            if (esInterno)
            {
                txtCodigoCredencial.Clear();
                errorProvider1.SetError(txtCodigoCredencial, "");
            }

            if (cmbTipoRegistro.SelectedIndex > 0 && cmbRol.SelectedIndex > 0)
            {
                bool incompatible = esInterno && cmbRol.Text.Trim().ToLower().Contains("lector");
                errorProvider1.SetError(cmbRol, incompatible ? "Un registro interno no es compatible con el rol de lector." : "");
            }
        }

        private void cmbTipoRegistro_Validating(object sender, CancelEventArgs e)
        {
            if (cmbTipoRegistro.SelectedIndex <= 0)
            {
                errorProvider1.SetError(cmbTipoRegistro, "Seleccione un tipo de registro.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(cmbTipoRegistro, "");
            }
        }

        private void cmbRol_Validating(object sender, CancelEventArgs e)
        {
            if (cmbRol.SelectedIndex <= 0)
            {
                errorProvider1.SetError(cmbRol, "Seleccione un rol.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(cmbRol, "");
            }
        }

        private void txtEstadoLector_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEstadoLector.Text))
            {
                errorProvider1.SetError(txtEstadoLector, "El estado inicial del lector es obligatorio.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtEstadoLector, "");
            }
        }

        private void btnRegistrar_Click_1(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Revise los campos marcados antes de continuar.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Validaciones correctas.", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
