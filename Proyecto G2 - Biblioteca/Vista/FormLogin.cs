using Proyecto_G2___Yandry_Cepeda.Vistas;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Proyecto_G2___Yandry_Cepeda.Vista
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();

        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            // Enfocar el primer campo al abrir
            txtUsuario.Focus();

            // Ocultar la contraseña (Propiedad configurada por código)
            txtPassword.UseSystemPasswordChar = true;

            // Redondear controles
            RedondeoHelper.Redondear(btnIngresar, 15);
            RedondeoHelper.Redondear(pictureBox2, 8);
            RedondeoHelper.Redondear(panel1, 15);
            RedondeoHelper.Redondear(panel2, 15);
        }




        // VALIDACIONES POR EVENTOS

        // 1. txtUsuario: Permitir solo letras y números (sin espacios)
        private void txtUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;

            if (!char.IsLetterOrDigit(e.KeyChar))
            {
                e.Handled = true; // Bloquea espacios y símbolos
            }
        }

        // 2. txtPassword: Validar longitud mínima mientras se escribe (opcional)
        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            // Si quieres que la contraseña tenga un mínimo de 3 caracteres
            // se puede controlar aquí. Por ahora solo limpia errores visuales si los hubiera.
        }




        // BOTÓN INGRESAR

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            // Validar que los campos no estén vacíos
            if (txtUsuario.Text.Trim() == "" || txtPassword.Text.Trim() == "")
            {
                MessageBox.Show("Por favor, llene todos los campos.", "Campos vacíos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar credenciales
            if (txtUsuario.Text == "admin" && txtPassword.Text == "admin")
            {
                FormPrincipal principal = new FormPrincipal();
                principal.Show();

                this.Hide(); // Ocultar el formulario de login

            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos. Inténtalo de nuevo.", "Error de inicio de sesión",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Limpiar campos y volver a enfocar
                txtPassword.Clear();
                txtUsuario.Clear();
                txtUsuario.Focus();
            }

            
        }



        private void txtUsuario_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;

            // Bloquea cualquier cosa que no sea letra o número
            if (!char.IsLetterOrDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }


        private void pnlHeader_Paint(object sender, PaintEventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void pnlContenedor_Paint(object sender, PaintEventArgs e) { }
        private void label8_Click(object sender, EventArgs e) { }

       
        }
    }
