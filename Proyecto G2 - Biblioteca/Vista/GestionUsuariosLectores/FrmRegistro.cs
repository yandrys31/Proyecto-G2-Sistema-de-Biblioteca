using System;
using System.ComponentModel;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Proyecto_G2___Yandry_Cepeda.Vista.GestionUsuariosLectores
{
    public partial class FrmRegistro : Form
    {
        public FrmRegistro()
        {
            InitializeComponent();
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

        // ===================== VALIDACIONES DE TECLADO (KeyPress) =====================

        // 1. Solo letras y espacios en Nombre Completo
        private void txtNombreCompleto_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("El nombre solo debe contener letras y espacios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // 2. Solo números en Documento
        private void txtDocumento_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("El documento solo debe contener números.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // 3. Solo números en Teléfono
        private void txtTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("El teléfono solo debe contener números.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // 4. Alfanumérico sin espacios en Usuario
        private void txtUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("El usuario solo debe contener letras y números (sin espacios).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ===================== VALIDACIONES DE TEXTO (TextChanged) =====================

        // 5. Convertir Usuario a minúsculas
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

        // ===================== VALIDACIONES DE SALIDA (Validating) =====================

        // 6. Validar Nombre Completo (Obligatorio)
        private void txtNombreCompleto_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreCompleto.Text))
            {
                MessageBox.Show("El nombre completo es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
        }

        // 7. Validar Documento (Obligatorio y mínimo 10 dígitos)
        private void txtDocumento_Validating_1(object sender, CancelEventArgs e)
        {
            string doc = txtDocumento.Text.Trim();
            if (string.IsNullOrWhiteSpace(doc))
            {
                MessageBox.Show("El documento es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
            else if (doc.Length < 10)
            {
                MessageBox.Show("Ingrese un documento válido (mínimo 10 dígitos).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
        }

        // 8. Validar Teléfono (Obligatorio y entre 7 y 10 dígitos)
        private void TxtTelefono_Validating(object sender, CancelEventArgs e)
        {
            string tel = txtTelefono.Text.Trim();
            if (string.IsNullOrWhiteSpace(tel))
            {
                MessageBox.Show("El teléfono es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
            else if (tel.Length < 7 || tel.Length > 10)
            {
                MessageBox.Show("Ingrese un teléfono válido (7 a 10 dígitos).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
        }

        // 9. Validar Correo (Obligatorio y formato Regex)
        private void txtCorreo_Validating_1(object sender, CancelEventArgs e)
        {
            string correo = txtCorreo.Text.Trim();
            string patron = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            if (string.IsNullOrWhiteSpace(correo))
            {
                MessageBox.Show("El correo electrónico es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
            else if (!Regex.IsMatch(correo, patron))
            {
                MessageBox.Show("Ingrese un correo electrónico válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
        }

        // 10. Validar Usuario (Obligatorio)
        private void txtUsuario_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MessageBox.Show("El nombre de usuario es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
        }

        // 11. Validar Tipo de Registro (Obligatorio)
        private void cmbTipoRegistro_Validating(object sender, CancelEventArgs e)
        {
            if (cmbTipoRegistro.SelectedIndex <= 0)
            {
                MessageBox.Show("Seleccione un tipo de registro.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
        }

        // 12. Validar Rol (Obligatorio)
        private void cmbRol_Validating(object sender, CancelEventArgs e)
        {
            if (cmbRol.SelectedIndex <= 0)
            {
                MessageBox.Show("Seleccione un rol.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
        }

        // 13. Validar Estado del Lector (Obligatorio)
        private void txtEstadoLector_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEstadoLector.Text))
            {
                MessageBox.Show("El estado inicial del lector es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
        }

        // ===================== VALIDACIONES DE SELECCIÓN (SelectedIndexChanged) =====================

        // 14. Tipo de Registro: Habilitar/Deshabilitar credencial y validar compatibilidad
        private void cmbTipoRegistro_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            bool esInterno = cmbTipoRegistro.Text.Trim().ToLower().Contains("interno");
            txtCodigoCredencial.Enabled = !esInterno;
            dtpFechaEmision.Enabled = !esInterno;

            if (esInterno)
            {
                txtCodigoCredencial.Clear();
            }

            ValidarCompatibilidadRol();
        }

        // 15. Rol: Validar compatibilidad con el tipo de registro
        private void CmbRol_SelectedIndexChanged(object sender, EventArgs e)
        {
            ValidarCompatibilidadRol();
        }

        // Método auxiliar para validar que un "interno" no sea "lector"
        private void ValidarCompatibilidadRol()
        {
            if (cmbTipoRegistro.SelectedIndex <= 0 || cmbRol.SelectedIndex <= 0) return;

            bool tipoEsInterno = cmbTipoRegistro.Text.Trim().ToLower().Contains("interno");
            bool rolEsLector = cmbRol.Text.Trim().ToLower().Contains("lector");

            if (tipoEsInterno && rolEsLector)
            {
                MessageBox.Show("Un registro interno no es compatible con el rol de lector.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbRol.SelectedIndex = 0;
            }
        }

        // ===================== BOTÓN REGISTRAR =====================

        // 16. Validar todo el formulario antes de registrar
        private void btnRegistrar_Click_1(object sender, EventArgs e)
        {
            ValidarCompatibilidadRol();

            if (!this.ValidateChildren())
            {
                MessageBox.Show("Revise los campos marcados antes de continuar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Todas las validaciones del formulario son correctas.", "Validación exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
