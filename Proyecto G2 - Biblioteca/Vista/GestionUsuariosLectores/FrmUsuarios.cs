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

        // Colores de pestaña activa (celeste) e inactiva (blanco / crema suave)
        private readonly Color _colorActivoCeleste = ColorTranslator.FromHtml("#DCE4EE");
        private readonly Color _colorInactivoBlanco = Color.White; // o ColorTranslator.FromHtml("#F6F1E7")

        public FrmUsuarios()
        {
            InitializeComponent();
            errorProvider1.ContainerControl = this;

            // Asegurar que los botones superiores siempre estén disponibles
            btnUsuariosLectores.Enabled = true;
            btnRolesAccesos.Enabled = true;
        }

        private void FrmRegistro_Load(object sender, EventArgs e)
        {
            CargarFiltros();
            CargarDatosPrueba();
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

            // Siempre disponibles
            btnUsuariosLectores.Enabled = true;
            btnRolesAccesos.Enabled = true;

            // Inicia en "Usuarios y lectores"
            MostrarPanel(true);
        }

        private void AplicarFiltrosDirectorio()
        {
            string texto = txtBuscarDirectorio.Text.Trim().ToLower();
            string rolSeleccionado = cmbFiltroRol.SelectedItem?.ToString() ?? "Todos los roles";
            string estadoSeleccionado = cmbFiltroEstado.SelectedItem?.ToString() ?? "Todos";

            foreach (DataGridViewRow fila in dgvDirectorio.Rows)
            {
                if (fila.IsNewRow) continue;

                string nombreId = fila.Cells[0].Value?.ToString().ToLower() ?? "";
                string correoUsuario = fila.Cells[1].Value?.ToString().ToLower() ?? "";
                string tipo = fila.Cells[2].Value?.ToString().ToLower() ?? "";
                string rol = fila.Cells[3].Value?.ToString() ?? "";
                string credencial = fila.Cells[4].Value?.ToString().ToLower() ?? "";
                string estado = fila.Cells[5].Value?.ToString() ?? "";

                bool coincideTexto = string.IsNullOrWhiteSpace(texto)
                    || nombreId.Contains(texto)
                    || correoUsuario.Contains(texto)
                    || tipo.Contains(texto)
                    || rol.ToLower().Contains(texto)
                    || credencial.Contains(texto)
                    || estado.ToLower().Contains(texto);

                bool coincideRol = rolSeleccionado == "Todos los roles"
                    || string.Equals(rol, rolSeleccionado, StringComparison.OrdinalIgnoreCase);

                bool coincideEstado = estadoSeleccionado == "Todos"
                    || string.Equals(estado, estadoSeleccionado, StringComparison.OrdinalIgnoreCase);

                fila.Visible = coincideTexto && coincideRol && coincideEstado;
            }
        }

        // ===================== NAVEGACIÓN ENTRE VISTAS =====================

        private void MostrarPanel(bool mostrarUsuarios)
        {
            // Los dos botones de arriba siempre disponibles para cambiar de vista
            btnUsuariosLectores.Enabled = true;
            btnRolesAccesos.Enabled = true;

            pnlVistaUsuarios.Visible = mostrarUsuarios;
            pnlVistaRoles.Visible = !mostrarUsuarios;

            if (mostrarUsuarios)
            {
                pnlVistaUsuarios.BringToFront();
                btnUsuariosLectores.BackColor = _colorActivoCeleste;
                btnRolesAccesos.BackColor = _colorInactivoBlanco;
            }
            else
            {
                pnlVistaRoles.BringToFront();
                btnRolesAccesos.BackColor = _colorActivoCeleste;
                btnUsuariosLectores.BackColor = _colorInactivoBlanco;
            }

            errorProvider1.Clear();
        }
        private void CargarDatosPrueba()
        {
            // --- Datos de prueba para Directorio ---
            if (dgvDirectorio.Columns.Count == 0)
            {
                dgvDirectorio.Columns.Add("NombreID", "Nombre completo / ID");
                dgvDirectorio.Columns.Add("CorreoUsuario", "Correo / Usuario");
                dgvDirectorio.Columns.Add("Tipo", "Tipo");
                dgvDirectorio.Columns.Add("Rol", "Rol");
                dgvDirectorio.Columns.Add("Credencial", "Credencial");
                dgvDirectorio.Columns.Add("Estado", "Estado");
            }
            dgvDirectorio.Rows.Clear();

            string[] nombres = { "Ana Lucia Perez (0912345678)", "Carlos Mendoza (0923456789)", "Valeria Soto (0934567890)", "Mateo Vera (0945678901)" };
            string[] usuarios = { "ana.perez / aperez01", "cmendoza / cmendoza", "valeria.soto / vsoto", "mateo.vera / mvera" };
            string[] tipos = { "Lector externo", "Usuario interno", "Lector externo", "Lector externo" };
            string[] roles = { "Lector", "Bibliotecario", "Lector", "Lector" };
            string[] estados = { "Activo", "Activo", "Suspendido", "Activo" };

            Random rnd = new Random();
            for (int i = 0; i < nombres.Length; i++)
            {
                string credencial = tipos[i].ToLower().Contains("interno")
                    ? "No aplica"
                    : $"CRD-20261208-{rnd.Next(1000, 9999)}";

                dgvDirectorio.Rows.Add(
                    nombres[i],
                    usuarios[i],
                    tipos[i],
                    roles[i],
                    credencial,
                    estados[i]
                );
            }

            // --- Datos de prueba para Permisos por rol ---
            if (dgvPermisosRol.Columns.Count == 0)
            {
                dgvPermisosRol.Columns.Add("FuncionSistema", "Funcion del sistema");
                dgvPermisosRol.Columns.Add("Administrador", "Administrador");
                dgvPermisosRol.Columns.Add("Bibliotecario", "Bibliotecario");
                dgvPermisosRol.Columns.Add("Lector", "Lector");
            }
            dgvPermisosRol.Rows.Clear();

            dgvPermisosRol.Rows.Add("Gestionar usuarios y lectores", "Sí", "Sí", "No");
            dgvPermisosRol.Rows.Add("Emitir y suspender credenciales", "Sí", "Sí", "No");
            dgvPermisosRol.Rows.Add("Configurar roles y permisos", "Sí", "No", "No");
            dgvPermisosRol.Rows.Add("Consultar catálogo y préstamos", "Sí", "Sí", "Sí");
            CargarPermisosPorRol();
        }
        private void CargarPermisosPorRol()
        {
            if (dgvPermisosRol.Columns.Count == 0)
            {
                dgvPermisosRol.Columns.Add("FuncionSistema", "Funcion del sistema");
                dgvPermisosRol.Columns.Add("Administrador", "Administrador");
                dgvPermisosRol.Columns.Add("Bibliotecario", "Bibliotecario");
                dgvPermisosRol.Columns.Add("Lector", "Lector");
            }

            dgvPermisosRol.Rows.Clear();
            dgvPermisosRol.ReadOnly = true;
            dgvPermisosRol.AllowUserToAddRows = false;
            dgvPermisosRol.SelectionMode = DataGridViewSelectionMode.CellSelect;

            dgvPermisosRol.Rows.Add("Usuarios internos y asignación de roles", "Gestionar", "—", "—");
            dgvPermisosRol.Rows.Add("Registro y actualización de lectores", "Gestionar", "Gestionar", "—");
            dgvPermisosRol.Rows.Add("Estado del lector y credenciales", "Gestionar", "Gestionar", "Consultar lo propio");
            dgvPermisosRol.Rows.Add("Catálogo de la biblioteca", "Consultar", "Consultar", "Consultar");
            dgvPermisosRol.Rows.Add("Libros, préstamos y devoluciones", "Gestionar", "Gestionar", "Consultar lo propio");
            dgvPermisosRol.Rows.Add("Sanciones, notificaciones y reportes", "Gestionar", "Gestionar", "Consultar lo propio");

            ActualizarEstilosPermisos();
        }
        private void ActualizarEstilosPermisos()
        {
            foreach (DataGridViewRow fila in dgvPermisosRol.Rows)
            {
                for (int col = 1; col <= 3; col++)
                {
                    string valor = fila.Cells[col].Value?.ToString() ?? "—";
                    if (valor == "—")
                    {
                        fila.Cells[col].Style.ForeColor = Color.Gray;
                        fila.Cells[col].Style.Font = new Font(dgvPermisosRol.Font, FontStyle.Regular);
                    }
                    else
                    {
                        fila.Cells[col].Style.ForeColor = ColorTranslator.FromHtml("#1B6B50");
                        fila.Cells[col].Style.Font = new Font(dgvPermisosRol.Font, FontStyle.Bold);
                    }
                }
            }
        }

        private string SiguientePermiso(string actual, bool esLector)
        {
            if (esLector)
            {
                return actual switch
                {
                    "—" => "Consultar",
                    "Consultar" => "Consultar lo propio",
                    _ => "—"
                };
            }

            return actual switch
            {
                "—" => "Consultar",
                "Consultar" => "Consultar lo propio",
                "Consultar lo propio" => "Gestionar",
                _ => "—"
            };
        }

        private void CargarFiltros()
        {
            cmbFiltroRol.Items.Clear();
            cmbFiltroRol.Items.Add("Todos los roles");
            cmbFiltroRol.Items.Add("Administrador");
            cmbFiltroRol.Items.Add("Bibliotecario");
            cmbFiltroRol.Items.Add("Lector");
            cmbFiltroRol.SelectedIndex = 0;

            cmbFiltroEstado.Items.Clear();
            cmbFiltroEstado.Items.Add("Todos");
            cmbFiltroEstado.Items.Add("Activo");
            cmbFiltroEstado.Items.Add("Suspendido");
            cmbFiltroEstado.Items.Add("Inactivo");
            cmbFiltroEstado.SelectedIndex = 0;
        }
        private void BtnUsuariosLectores_Click(object? sender, EventArgs e)
        {
            MostrarPanel(true);
        }

        private void BtnRolesAccesos_Click(object? sender, EventArgs e)
        {
            MostrarPanel(false);
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            MostrarPanel(true);
        }

        private void btnRoles_Click(object sender, EventArgs e)
        {
            MostrarPanel(false);
        }

        // ===================== VALIDACIONES Y ADVERTENCIAS =====================

        private bool HayFilaDirectorioSeleccionada()
        {
            if (dgvDirectorio.CurrentRow == null || dgvDirectorio.SelectedRows.Count == 0)
            {
                errorProvider1.SetError(dgvDirectorio, "Seleccione un usuario o lector en el directorio.");
                MessageBox.Show(
                    "Debe seleccionar un registro en el directorio antes de continuar.",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return false;
            }

            errorProvider1.SetError(dgvDirectorio, "");
            return true;
        }

        private void TxtBuscarDirectorio_TextChanged(object? sender, EventArgs e)
        {
            if (txtBuscarDirectorio.Text.Length > 100)
            {
                errorProvider1.SetError(txtBuscarDirectorio, "El texto de búsqueda no puede superar los 100 caracteres.");
            }
            else
            {
                errorProvider1.SetError(txtBuscarDirectorio, "");
            }

            AplicarFiltrosDirectorio();
            dgvDirectorio.ClearSelection();
            dgvDirectorio.CurrentCell = null;
        }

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
            AplicarFiltrosDirectorio();
            dgvDirectorio.ClearSelection();
            dgvDirectorio.CurrentCell = null;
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
            AplicarFiltrosDirectorio();
        }

        private void DgvDirectorio_SelectionChanged(object? sender, EventArgs e)
        {
            bool hayFila = dgvDirectorio.CurrentRow != null && dgvDirectorio.SelectedRows.Count > 0;
            if (hayFila)
            {
                errorProvider1.SetError(dgvDirectorio, "");
            }
        }

        private void dgvDirectorio_SelectionChanged_1(object sender, EventArgs e)
        {
            bool hayFila = dgvDirectorio.CurrentRow != null && dgvDirectorio.SelectedRows.Count > 0;
            if (hayFila)
            {
                errorProvider1.SetError(dgvDirectorio, "");
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
        }

        private void BtnAccionFila_Click(object? sender, EventArgs e)
        {
            if (!HayFilaDirectorioSeleccionada())
                return;

            MessageBox.Show(
                "Registro seleccionado válido (sin base de datos aún).",
                "Validación",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (!HayFilaDirectorioSeleccionada())
                return;

            DataGridViewRow fila = dgvDirectorio.CurrentRow!;
            string nombreActual = fila.Cells[0].Value?.ToString() ?? "";
            string rolActual = fila.Cells[3].Value?.ToString() ?? "Lector";
            string estadoActual = fila.Cells[5].Value?.ToString() ?? "Activo";

            using (Form modalEditar = new Form())
            {
                modalEditar.Text = "Modificar usuario / lector";
                modalEditar.Size = new Size(360, 220);
                modalEditar.StartPosition = FormStartPosition.CenterParent;
                modalEditar.FormBorderStyle = FormBorderStyle.FixedDialog;
                modalEditar.MaximizeBox = false;
                modalEditar.MinimizeBox = false;

                Label lblNombre = new Label
                {
                    Text = $"Registro: {nombreActual}",
                    Location = new Point(16, 15),
                    Size = new Size(320, 22),
                    Font = new Font(Font, FontStyle.Bold)
                };

                Label lblRol = new Label { Text = "Rol:", Location = new Point(16, 48), Size = new Size(80, 20) };
                ComboBox cmbRolEdit = new ComboBox
                {
                    Location = new Point(110, 45),
                    Size = new Size(215, 25),
                    DropDownStyle = ComboBoxStyle.DropDownList
                };
                cmbRolEdit.Items.AddRange(new object[] { "Administrador", "Bibliotecario", "Lector" });
                cmbRolEdit.SelectedItem = cmbRolEdit.Items.Contains(rolActual) ? rolActual : "Lector";

                Label lblEstado = new Label { Text = "Estado:", Location = new Point(16, 85), Size = new Size(80, 20) };
                ComboBox cmbEstadoEdit = new ComboBox
                {
                    Location = new Point(110, 82),
                    Size = new Size(215, 25),
                    DropDownStyle = ComboBoxStyle.DropDownList
                };
                cmbEstadoEdit.Items.AddRange(new object[] { "Activo", "Suspendido", "Inactivo" });
                cmbEstadoEdit.SelectedItem = cmbEstadoEdit.Items.Contains(estadoActual) ? estadoActual : "Activo";

                Button btnGuardar = new Button
                {
                    Text = "Guardar",
                    DialogResult = DialogResult.OK,
                    Location = new Point(145, 130),
                    Size = new Size(85, 32)
                };

                Button btnCancelar = new Button
                {
                    Text = "Cancelar",
                    DialogResult = DialogResult.Cancel,
                    Location = new Point(240, 130),
                    Size = new Size(85, 32)
                };

                modalEditar.Controls.AddRange(new Control[] { lblNombre, lblRol, cmbRolEdit, lblEstado, cmbEstadoEdit, btnGuardar, btnCancelar });
                modalEditar.AcceptButton = btnGuardar;
                modalEditar.CancelButton = btnCancelar;

                if (modalEditar.ShowDialog(this) == DialogResult.OK)
                {
                    fila.Cells[3].Value = cmbRolEdit.SelectedItem?.ToString() ?? rolActual;
                    fila.Cells[5].Value = cmbEstadoEdit.SelectedItem?.ToString() ?? estadoActual;

                    AplicarFiltrosDirectorio();

                    MessageBox.Show(
                        "Cambios aplicados en la tabla (sin base de datos aún).",
                        "Modificar",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!HayFilaDirectorioSeleccionada())
                return;

            DataGridViewRow fila = dgvDirectorio.CurrentRow!;
            string nombre = fila.Cells[0].Value?.ToString() ?? "este registro";

            DialogResult resp = MessageBox.Show(
                $"¿Seguro que deseas eliminar a '{nombre}' del directorio?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (resp == DialogResult.Yes)
            {
                dgvDirectorio.Rows.Remove(fila);
                dgvDirectorio.ClearSelection();
                dgvDirectorio.CurrentCell = null;

                MessageBox.Show(
                    "Registro eliminado de la tabla (sin base de datos aún).",
                    "Eliminar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void DgvPermisosRol_SelectionChanged(object? sender, EventArgs e)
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

        private void dgvPermisosRol_SelectionChanged_1(object sender, EventArgs e)
        {
        }

        // ===================== EVENTOS CONSERVADOS DEL DISEÑADOR =====================

        private void label7_Click(object sender, EventArgs e)
        {
        }

        private void label9_Click(object sender, EventArgs e)
        {
        }

        private void pnlVistaUsuarios_Paint(object sender, PaintEventArgs e)
        {
        }

        private void btnRegistrar_Click_1(object sender, EventArgs e)
        {

            using (FrmRegistro ventanaRegistro = new FrmRegistro())
            {
                ventanaRegistro.StartPosition = FormStartPosition.CenterParent;
                ventanaRegistro.ShowDialog(this);
            }

            // Opcional: vuelve a aplicar filtros por si refrescas datos
            AplicarFiltrosDirectorio();
        }

        private void dgvPermisosRol_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex <= 0)
                return;

            if (e.ColumnIndex == 1)
            {
                errorProvider1.SetError(dgvPermisosRol, "Los permisos de Administrador son fijos para conservar el control del sistema.");
                MessageBox.Show(
                    "El rol Administrador tiene control total predefinido y no puede modificarse.",
                    "Acceso protegido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            errorProvider1.SetError(dgvPermisosRol, "");

            DataGridViewCell celda = dgvPermisosRol.Rows[e.RowIndex].Cells[e.ColumnIndex];
            string permisoActual = celda.Value?.ToString() ?? "—";
            bool esLector = (e.ColumnIndex == 3);

            celda.Value = SiguientePermiso(permisoActual, esLector);
            ActualizarEstilosPermisos();
        }

        private void pnlContenedor_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}