using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Proyecto_G2___Yandry_Cepeda.Vista.GestionPrestamosDevoluciones
{
    public partial class FrmGestionPrestamos : Form
    {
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
        private void ActualizarHistorial()
        {
            if (listaPrestamos.Count == 0)
            {
                groupBox1.Text = "Sin movimientos";
                return;
            }
            // Une todos los elementos separados por " | " en una sola línea
            groupBox1.Text = string.Join(" | ", listaPrestamos);
        }


        private void FrmGestionPrestamos_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void TxtCI_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtCI.Text) || string.IsNullOrWhiteSpace(txtLibroPrestado.Text))
            {
                MessageBox.Show("No puede ingresar campos vacíos");
                return;
            }

            string registro = $"CI: {TxtCI.Text} - Libro: {txtLibroPrestado.Text} [PRESTADO]";
            listaPrestamos.Add(registro);

            MessageBox.Show("Préstamo simulado y guardado en la lista.");
            ActualizarHistorial();
        }

        private void TxtCI_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtCI.Text) || string.IsNullOrWhiteSpace(txtLibroPrestado.Text))
            {
                MessageBox.Show("No puede ingresar campos vacíos");
                return;
            }

            // Busca un préstamo activo con esa cédula y ese libro
            string registroBuscado = $"CI: {TxtCI.Text} - Libro: {txtLibroPrestado.Text} [PRESTADO]";

            if (listaPrestamos.Contains(registroBuscado))
            {
                listaPrestamos.Remove(registroBuscado);
                listaPrestamos.Add($"CI: {TxtCI.Text} - Libro: {txtLibroPrestado.Text} [DEVUELTO]");
                MessageBox.Show("Devolución simulada correctamente.");
                ActualizarHistorial();
            }
            else
            {
                MessageBox.Show("No se encontró ese préstamo activo en la lista.");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            TxtCI.Text = "";
            txtLibroPrestado.Text = "";

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (TxtCI.Text == "" && txtLibroPrestado.Text == "")
            {
                MessageBox.Show("No puede ingresar campos vacios");
            }
            else
            {
                ActualizarHistorial();
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {



        }
    }
}
