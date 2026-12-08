using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Proyecto_G2___Yandry_Cepeda.Vista.GestionPrestamosDevoluciones
{
    public partial class FrmGestionPrestamos : Form
    {
        public FrmGestionPrestamos()
        {
            InitializeComponent();
        }

        private void FrmGestionPrestamos_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void TxtCI_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (TxtCI.Text == "" && txtLibroPrestado.Text == "")
            {
                MessageBox.Show("No puede ingresar campos vacios");
            }
            else
            {
                MessageBox.Show("aun estamos trabajandoooo");
            }

        }

        private void TxtCI_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (TxtCI.Text == "" && txtLibroPrestado.Text == "")
            {
                MessageBox.Show("No puede ingresar campos vacios");
            }
            else
            {
                MessageBox.Show("aun estamos trabajandoooo");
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
                groupBox1.Text = "  texto temporal tipo historial \n 3333333333333333333333";
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {



        }
    }
}
