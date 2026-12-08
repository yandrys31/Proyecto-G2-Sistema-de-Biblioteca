using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Proyecto_G2___Yandry_Cepeda.Vista.GestionUsuariosLectores
{
    public partial class FrmUsuarios : Form
    {
        private readonly ErrorProvider errorProvider1 = new ErrorProvider();
        public FrmUsuarios()
        {
            InitializeComponent();
            ConfigurarValidaciones();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void pnlVistaUsuarios_Paint(object sender, PaintEventArgs e)
        {


        }

        private void FrmRegistro_Load(object sender, EventArgs e)
        {
            RedondeoHelper.Redondear(panel12, 15);
            RedondeoHelper.Redondear(panel1, 15);
            RedondeoHelper.Redondear(panel2, 15);
            RedondeoHelper.Redondear(panel4, 15);
            RedondeoHelper.Redondear(panel5, 15);
            RedondeoHelper.Redondear(panel9, 15);
            RedondeoHelper.Redondear(cmbFiltroRol, 15);
            RedondeoHelper.Redondear(cmbFiltroEstado, 15);
            RedondeoHelper.Redondear(panel11, 15);
            RedondeoHelper.Redondear(btnRegistrar, 15);
            RedondeoHelper.Redondear(btnModificar, 15);
            RedondeoHelper.Redondear(btnEliminar, 15);


            MostrarPanel(true);
        }
        private void MostrarPanel(bool mostrarUsuarios)
        {
            pnlVistaUsuarios.Visible = mostrarUsuarios;
            pnlVistaRoles.Visible = !mostrarUsuarios;

            if (mostrarUsuarios)
                pnlVistaUsuarios.BringToFront();
            else
                pnlVistaRoles.BringToFront();


            btnUsuariosLectores.BackColor = mostrarUsuarios
                ? ColorTranslator.FromHtml("#DCE4EE")
                : ColorTranslator.FromHtml("#F6F1E7");

            btnRolesAccesos.BackColor = !mostrarUsuarios
                ? ColorTranslator.FromHtml("#DCE4EE")
                : ColorTranslator.FromHtml("#F6F1E7");
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            MostrarPanel(true);
        }

        private void btnRoles_Click(object sender, EventArgs e)
        {
            MostrarPanel(false);
        }
        private void ConfigurarValidaciones()
        {
            // Navegación entre vistas
            btnUsuariosLectores.Click += BtnUsuariosLectores_Click;
            btnRolesAccesos.Click += BtnRolesAccesos_Click;

            // Búsqueda y filtros
            txtBuscarDirectorio.TextChanged += TxtBuscarDirectorio_TextChanged;
            cmbFiltroRol.SelectedIndexChanged += Filtro_SelectedIndexChanged;
            cmbFiltroEstado.SelectedIndexChanged += Filtro_SelectedIndexChanged;

            // Selección en el directorio y acciones Modificar / Eliminar
            dgvDirectorio.SelectionChanged += DgvDirectorio_SelectionChanged;
            btnModificar.Click += BtnAccionFila_Click;
            btnEliminar.Click += BtnAccionFila_Click;

            // Tabla de permisos por rol (vista Roles y accesos)
            dgvDirectorio.SelectionChanged += DgvPermisosRol_SelectionChanged;
        }

        // 1. Cambiar entre "Usuarios y lectores" y "Roles y accesos"
        private void BtnUsuariosLectores_Click(object? sender, EventArgs e)
        {
            btnUsuariosLectores.Enabled = false;
            btnRolesAccesos.Enabled = true;
            errorProvider1.SetError(btnRolesAccesos, "");
        }

        private void BtnRolesAccesos_Click(object? sender, EventArgs e)
        {
            btnRolesAccesos.Enabled = false;
            btnUsuariosLectores.Enabled = true;
        }

        // 2. Validar filtro de búsqueda al escribir
        private void TxtBuscarDirectorio_TextChanged(object? sender, EventArgs e)
        {
            if (txtBuscarDirectorio.Text.Length > 100)
            {
                errorProvider1.SetError(txtBuscarDirectorio, "El texto de búsqueda es demasiado largo.");
            }
            else
            {
                errorProvider1.SetError(txtBuscarDirectorio, "");
            }
        }

        // 3. Validar selección en combos de filtro ("Rol" y "Estado del lector")
        private void Filtro_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (sender is ComboBox cmb)
            {
                if (cmb.SelectedIndex < 0)
                {
                    errorProvider1.SetError(cmb, "Seleccione una opción válida del filtro.");
                }
                else
                {
                    errorProvider1.SetError(cmb, "");
                }
            }
        }

        // 4. Habilitar o deshabilitar Modificar / Eliminar según si hay fila seleccionada
        private void DgvDirectorio_SelectionChanged(object? sender, EventArgs e)
        {
            bool hayFilaSeleccionada = dgvDirectorio.CurrentRow != null && dgvDirectorio.SelectedRows.Count > 0;
            btnModificar.Enabled = hayFilaSeleccionada;
            btnEliminar.Enabled = hayFilaSeleccionada;

            if (hayFilaSeleccionada)
            {
                errorProvider1.SetError(dgvDirectorio, "");
            }
        }

        // 5. Validar que exista un registro seleccionado antes de Modificar o Eliminar
        private void BtnAccionFila_Click(object? sender, EventArgs e)
        {
            if (dgvDirectorio.CurrentRow == null || dgvDirectorio.SelectedRows.Count == 0)
            {
                errorProvider1.SetError(dgvDirectorio, "Seleccione un usuario o lector en el directorio.");
                MessageBox.Show("Debe seleccionar un registro de la tabla antes de continuar.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            errorProvider1.SetError(dgvDirectorio, "");
        }

        // 6. Validar selección en la tabla de "Permisos por rol"
        private void DgvPermisosRol_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvDirectorio.CurrentRow == null)
            {
                errorProvider1.SetError(dgvDirectorio, "Seleccione una función del sistema para revisar sus permisos.");
            }
            else
            {
                errorProvider1.SetError(dgvDirectorio, "");
                errorProvider1.SetError(dgvDirectorio, "");
            }
        }

        private void cmbFiltroRol_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFiltroRol.SelectedIndex < 0)
            {
                errorProvider1.SetError(cmbFiltroRol, "Seleccione una opción válida del filtro.");
            }
            else
            {
                errorProvider1.SetError(cmbFiltroRol, "");
            }
        }

        private void cmbFiltroEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFiltroEstado.SelectedIndex < 0)
            {
                errorProvider1.SetError(cmbFiltroEstado, "Seleccione una opción válida del filtro.");
            }
            else
            {
                errorProvider1.SetError(cmbFiltroEstado, "");
            }
        }

        private void dgvDirectorio_SelectionChanged_1(object sender, EventArgs e)
        {
            bool hayFilaSeleccionada = dgvDirectorio.CurrentRow != null && dgvDirectorio.SelectedRows.Count > 0;
            btnModificar.Enabled = hayFilaSeleccionada;
            btnEliminar.Enabled = hayFilaSeleccionada;

            if (hayFilaSeleccionada)
            {
                errorProvider1.SetError(dgvDirectorio, "");
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvDirectorio.CurrentRow == null || dgvDirectorio.SelectedRows.Count == 0)
            {
                errorProvider1.SetError(dgvDirectorio, "Seleccione un usuario o lector en el directorio.");
                MessageBox.Show("Debe seleccionar un registro de la tabla antes de continuar.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            errorProvider1.SetError(dgvDirectorio, "");
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvDirectorio.CurrentRow == null || dgvDirectorio.SelectedRows.Count == 0)
            {
                errorProvider1.SetError(dgvDirectorio, "Seleccione un usuario o lector en el directorio.");
                MessageBox.Show("Debe seleccionar un registro de la tabla antes de continuar.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            errorProvider1.SetError(dgvDirectorio, "");
        }

        private void dgvPermisosRol_SelectionChanged_1(object sender, EventArgs e)
        {
            if (dgvPermisosRol.CurrentRow == null)
            {
                errorProvider1.SetError(dgvPermisosRol, "Seleccione una función del sistema para revisar sus permisos.");
            }
            else
            {
                errorProvider1.SetError(dgvPermisosRol, "");
            }
        }
    }
}

