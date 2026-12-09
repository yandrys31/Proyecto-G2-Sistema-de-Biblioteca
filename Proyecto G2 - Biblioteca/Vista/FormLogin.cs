using Proyecto_G2___Yandry_Cepeda.Vistas;
using System;
using System.Windows.Forms;

namespace Proyecto_G2___Yandry_Cepeda.Vista
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        // ===================== CARGA DEL FORMULARIO =====================
        private void FormLogin_Load(object sender, EventArgs e)
        {
            txtUsuario.Focus();
            txtPassword.UseSystemPasswordChar = true;

            // Aplicar bordes redondeados a los controles principales
            RedondeoHelper.Redondear(btnIngresar, 15);
            RedondeoHelper.Redondear(pictureBox2, 8);
            RedondeoHelper.Redondear(panel1, 15);
            RedondeoHelper.Redondear(panel2, 15);
        }

        // ===================== VALIDACIONES POR EVENTOS =====================

        // Evento KeyPress: el usuario solo puede escribir letras y números
        private void txtUsuario_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;

            if (!char.IsLetterOrDigit(e.KeyChar))
            {
                e.Handled = true; // Bloquea espacios, símbolos y caracteres especiales
            }
        }

        // ===================== BOTÓN INGRESAR =====================

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            // Validación de campos obligatorios
            if (txtUsuario.Text.Trim() == "" || txtPassword.Text.Trim() == "")
            {
                MessageBox.Show("Por favor, llene todos los campos.", "Campos vacíos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validación de credenciales
            if (txtUsuario.Text == "admin" && txtPassword.Text == "admin")
            {
                FormPrincipal principal = new FormPrincipal();
                principal.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos. Inténtalo de nuevo.", "Error de inicio de sesión",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                txtPassword.Clear();
                txtUsuario.Clear();
                txtUsuario.Focus();
            }
        }

       
    }
}