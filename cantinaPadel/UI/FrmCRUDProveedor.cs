using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using cantinaPadel.BLL;
using cantinaPadel.Models;

namespace cantinaPadel.UI
{
    public partial class FrmCRUDProveedor : Form
    {
        private readonly LogicaPersonaRoles _logicaPersonaRoles;
        private Proveedor? _proveedorEdicion;
        private CheckBox chkEsCliente = null!;
        private CheckBox chkEsEmpleado = null!;
        private Label lblEmailCliente = null!;
        private TextBox txtEmailCliente = null!;
        private Label lblUsuarioEmpleado = null!;
        private TextBox txtUsuarioEmpleado = null!;
        private Label lblContrasenaEmpleado = null!;
        private TextBox txtContrasenaEmpleado = null!;
        private Label lblRolEmpleado = null!;
        private ComboBox cmbRolEmpleado = null!;

        // Constructor para alta de nuevo proveedor
        public FrmCRUDProveedor()
        {
            InitializeComponent();
            CargarCondicionesIva();
            ConfigurarControlesRoles();
            ConfigurarFormatoCuit();
            ConvencionCrudPersonas.Configurar(this, panelHeader, lblTitulo, btnGuardar.Parent!, btnCancelar, btnGuardar);
            panelCuerpo.Dock = DockStyle.None;
            panelCuerpo.Location = new Point(0, 48);
            panelCuerpo.Size = new Size(900, 486);
            panelCuerpo.SendToBack();
            panelHeader.BringToFront();
            _logicaPersonaRoles = new LogicaPersonaRoles();
            _proveedorEdicion = null;
            this.Text = "Nuevo Proveedor";
        }

        // Constructor para modificar proveedor existente
        public FrmCRUDProveedor(Proveedor proveedor) : this()
        {
            _proveedorEdicion = proveedor;
            this.Text = "Modificar Proveedor";
        }

        private void ConfigurarFormatoCuit()
        {
            // Se limita la longitud máxima para soportar los 11 dígitos y los 2 guiones de separación
            txtCuit.MaxLength = 13;
            txtCuit.KeyPress += txtCuit_KeyPress;
            txtCuit.TextChanged += txtCuit_TextChanged;
        }

        private void FrmCRUDProveedor_Load(object sender, EventArgs e)
        {
            // Se suscriben los eventos de botones
            btnGuardar.Click += btnGuardar_Click;
            btnCancelar.Click += btnCancelar_Click;

            if (_proveedorEdicion != null)
                CargarDatosEnFormulario();
        }

        private void ConfigurarControlesRoles()
        {
            panelCuerpo.AutoScroll = true;

            txtNombreEmpresa.KeyPress += txtNombreApellido_KeyPress;
            txtNombre.KeyPress += txtNombreApellido_KeyPress;
            txtApellido.KeyPress += txtNombreApellido_KeyPress;
            txtDni.KeyPress += txtDni_KeyPress;

            ConvencionCrudPersonas.ConfigurarCampo(lblNombreEmpresa, txtNombreEmpresa, panelCuerpo, 64, 20);
            ConvencionCrudPersonas.ConfigurarCampo(lblCuit, txtCuit, panelCuerpo, 486, 20);
            ConvencionCrudPersonas.ConfigurarCampo(lblApellido, txtApellido, panelCuerpo, 64, 72);
            ConvencionCrudPersonas.ConfigurarCampo(lblCondicionIva, cmbCondicionIva, panelCuerpo, 486, 72);
            ConvencionCrudPersonas.ConfigurarCampo(lblNombre, txtNombre, panelCuerpo, 64, 124);
            ConvencionCrudPersonas.ConfigurarCampo(lblTelefono, txtTelefono, panelCuerpo, 486, 124);
            ConvencionCrudPersonas.ConfigurarCampo(lblDni, txtDni, panelCuerpo, 64, 176);
            ConvencionCrudPersonas.ConfigurarCampo(lblDireccion, txtDireccion, panelCuerpo, 486, 176);

            chkEsCliente = new CheckBox { Text = "También es cliente", AutoSize = true };
            lblEmailCliente = new Label { Text = "Email cliente: *" };
            txtEmailCliente = new TextBox { MaxLength = 100 };

            chkEsEmpleado = new CheckBox { Text = "También es empleado", AutoSize = true };
            lblUsuarioEmpleado = new Label { Text = "Usuario: *" };
            txtUsuarioEmpleado = new TextBox { MaxLength = 50 };
            lblContrasenaEmpleado = new Label { Text = "Contraseña: *" };
            txtContrasenaEmpleado = new TextBox
            { MaxLength = 8, UseSystemPasswordChar = true };
            lblRolEmpleado = new Label { Text = "Rol: *" };
            cmbRolEmpleado = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRolEmpleado.Items.AddRange(new object[] { "Admin", "Empleado" });
            cmbRolEmpleado.SelectedIndex = 1;

            chkEsCliente.CheckedChanged += (_, _) => ActualizarVisibilidadRoles();
            chkEsEmpleado.CheckedChanged += (_, _) => ActualizarVisibilidadRoles();

            panelCuerpo.Controls.AddRange(new Control[]
            {
                chkEsCliente, lblEmailCliente, txtEmailCliente,
                chkEsEmpleado, lblUsuarioEmpleado, txtUsuarioEmpleado,
                lblContrasenaEmpleado, txtContrasenaEmpleado, lblRolEmpleado, cmbRolEmpleado
            });

            ConvencionCrudPersonas.ConfigurarCheckBox(chkEsCliente, panelCuerpo, 64, 232);
            ConvencionCrudPersonas.ConfigurarCampo(lblEmailCliente, txtEmailCliente, panelCuerpo, 64, 258);
            ConvencionCrudPersonas.ConfigurarCheckBox(chkEsEmpleado, panelCuerpo, 486, 232);
            ConvencionCrudPersonas.ConfigurarCampo(lblUsuarioEmpleado, txtUsuarioEmpleado, panelCuerpo, 486, 258);
            ConvencionCrudPersonas.ConfigurarCampo(lblContrasenaEmpleado, txtContrasenaEmpleado, panelCuerpo, 486, 310);
            ConvencionCrudPersonas.ConfigurarCampo(lblRolEmpleado, cmbRolEmpleado, panelCuerpo, 486, 362);

            ActualizarVisibilidadRoles();
        }

        private void ActualizarVisibilidadRoles()
        {
            lblDni.Text = chkEsEmpleado.Checked ? "DNI: *" : "DNI:";
            lblEmailCliente.Visible = txtEmailCliente.Visible = chkEsCliente.Checked;
            lblUsuarioEmpleado.Visible = txtUsuarioEmpleado.Visible = chkEsEmpleado.Checked;
            lblContrasenaEmpleado.Visible = txtContrasenaEmpleado.Visible = chkEsEmpleado.Checked;
            lblRolEmpleado.Visible = cmbRolEmpleado.Visible = chkEsEmpleado.Checked;
        }

        private void CargarCondicionesIva()
        {
            cmbCondicionIva.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCondicionIva.Items.Clear();
            cmbCondicionIva.Items.AddRange(Persona.CondicionesIvaValidas);
            cmbCondicionIva.SelectedIndex = -1;
        }

        // Rellena los campos cuando es una modificación
        private void CargarDatosEnFormulario()
        {
            txtNombre.Text = _proveedorEdicion!.Persona.Nombre;
            txtApellido.Text = _proveedorEdicion.Persona.Apellido;
            txtDni.Text = _proveedorEdicion.Persona.Dni ?? string.Empty;
            txtCuit.Text = _proveedorEdicion.Persona.Cuit ?? string.Empty;
            txtTelefono.Text = _proveedorEdicion.Persona.Telefono ?? string.Empty;
            txtDireccion.Text = _proveedorEdicion.Persona.Direccion ?? string.Empty;
            txtNombreEmpresa.Text = _proveedorEdicion.NombreEmpresa ?? string.Empty;

            if (!string.IsNullOrEmpty(_proveedorEdicion.Persona.CondicionIva))
                cmbCondicionIva.SelectedItem = _proveedorEdicion.Persona.CondicionIva;

            CargarRolesExistentes();
        }

        private void CargarRolesExistentes()
        {
            if (_proveedorEdicion == null) return;

            var cliente = _logicaPersonaRoles.ObtenerClientePorPersonaId(_proveedorEdicion.IdPersona);
            if (cliente != null)
            {
                chkEsCliente.Checked = true;
                txtEmailCliente.Text = cliente.Email;
            }

            var empleado = _logicaPersonaRoles.ObtenerEmpleadoPorPersonaId(_proveedorEdicion.IdPersona);
            if (empleado != null)
            {
                chkEsEmpleado.Checked = true;
                txtUsuarioEmpleado.Text = empleado.NombreUsuario;
                txtContrasenaEmpleado.Text = empleado.Contrasena;
                cmbRolEmpleado.SelectedItem = empleado.Rol;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCamposTexto())
                return;

            // Arma los objetos con los datos del formulario
            var persona = new Persona
            {
                Nombre = txtNombre.Text.Trim(),
                Apellido = txtApellido.Text.Trim(),
                Dni = txtDni.Text.Trim(),
                // Se asigna la cadena limpia sin espacios, delegando la obligatoriedad y el formato a la lógica del modelo
                Cuit = txtCuit.Text.Trim(),
                Telefono = string.IsNullOrWhiteSpace(txtTelefono.Text) ? null : txtTelefono.Text.Trim(),
                Direccion = string.IsNullOrWhiteSpace(txtDireccion.Text) ? null : txtDireccion.Text.Trim(),
                CondicionIva = cmbCondicionIva.SelectedItem?.ToString() ?? string.Empty
            };

            var proveedor = new Proveedor
            {
                NombreEmpresa = txtNombreEmpresa.Text.Trim()
            };

            Cliente? cliente = chkEsCliente.Checked
                ? new Cliente { Persona = persona, Email = txtEmailCliente.Text.Trim() }
                : null;

            Empleado? empleado = chkEsEmpleado.Checked
                ? new Empleado
                {
                    Persona = persona,
                    NombreUsuario = txtUsuarioEmpleado.Text.Trim(),
                    Contrasena = txtContrasenaEmpleado.Text.Trim(),
                    Rol = cmbRolEmpleado.SelectedItem?.ToString() ?? string.Empty,
                    Activo = true
                }
                : null;

            try
            {
                if (_proveedorEdicion != null)
                {
                    // Modificación: conserva los IDs originales
                    persona.IdPersona = _proveedorEdicion.IdPersona;
                    persona.EsProveedor = true;
                    persona.FechaAlta = _proveedorEdicion.Persona.FechaAlta;
                    persona.Activo = _proveedorEdicion.Persona.Activo;
                    proveedor.IdProveedor = _proveedorEdicion.IdProveedor;
                    proveedor.IdPersona = _proveedorEdicion.IdPersona;
                }

                _logicaPersonaRoles.GuardarRoles(persona, cliente, proveedor, empleado);

                MessageBox.Show("Proveedor guardado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool ValidarCamposTexto()
        {
            if (txtDni.Text.Any(caracter => !char.IsDigit(caracter)))
            {
                MessageBox.Show("El DNI solo puede contener números.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDni.Focus();
                return false;
            }

            return ValidarSoloLetras(txtNombreEmpresa, "El nombre de empresa")
                && ValidarSoloLetras(txtNombre, "El nombre")
                && ValidarSoloLetras(txtApellido, "El apellido");
        }

        private static bool ValidarSoloLetras(TextBox campo, string nombreCampo)
        {
            if (campo.Text.All(caracter => char.IsLetter(caracter) || char.IsWhiteSpace(caracter)))
                return true;

            MessageBox.Show($"{nombreCampo} solo puede contener letras y espacios.", "Validación",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            campo.Focus();
            return false;
        }

        private void txtNombreApellido_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            if (!char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
                e.Handled = true;
        }

        private void txtDni_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        // El teléfono solo admite números (el largo máximo lo limita MaxLength = 10 y el formato final lo valida Persona.ValidarTelefono,
        // que también cubre lo pegado con Ctrl+V, ya que KeyPress solo filtra lo tipeado)
        private void txtTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private void txtCuit_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Se descarta cualquier entrada que no corresponda a un número o a teclas de control
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private void txtCuit_TextChanged(object sender, EventArgs e)
        {
            // Se desvincula temporalmente el evento para evitar recursividad al modificar el contenido del control
            txtCuit.TextChanged -= txtCuit_TextChanged;

            // Se filtran únicamente los caracteres numéricos
            string numeros = new string(txtCuit.Text.Where(char.IsDigit).ToArray());

            if (numeros.Length > 11)
            {
                numeros = numeros.Substring(0, 11);
            }

            string cuitFormateado = "";

            if (numeros.Length > 0)
            {
                // Se incorporan los dos primeros dígitos
                cuitFormateado += numeros.Substring(0, Math.Min(2, numeros.Length));

                if (numeros.Length > 2)
                {
                    // Se inserta el primer guion seguido del bloque central de ocho dígitos
                    cuitFormateado += "-" + numeros.Substring(2, Math.Min(8, numeros.Length - 2));

                    if (numeros.Length > 10)
                    {
                        // Se agrega el segundo guion junto al dígito verificador final
                        cuitFormateado += "-" + numeros.Substring(10, 1);
                    }
                }
            }

            txtCuit.Text = cuitFormateado;
            // Se ubica la posición del cursor al final de la cadena generada
            txtCuit.SelectionStart = txtCuit.Text.Length;

            // Se reactiva la escucha del evento de cambio de texto
            txtCuit.TextChanged += txtCuit_TextChanged;
        }
    }
}
