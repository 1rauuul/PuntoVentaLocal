using PuntoVenta.Data;
using PuntoVenta.Models;
using Microsoft.EntityFrameworkCore;

namespace PuntoVenta.Forms
{
    public partial class ClientesForm : Form
    {
        private TextBox txtNombre;
        private TextBox txtTelefono;
        private TextBox txtDireccion;
        private DataGridView dgvClientes;
        private Button btnGuardar;
        private Button btnNuevo;
        private Button btnEliminar;
        private Button btnCerrar;
        private int? clienteIdSeleccionado = null;

        public ClientesForm()
        {
            InitializeComponent();
            CargarClientes();
        }

        private void InitializeComponent()
        {
            this.Text = "Gestión de Clientes";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Panel superior para el formulario
            Panel panelForm = new Panel
            {
                Dock = DockStyle.Top,
                Height = 150,
                Padding = new Padding(10)
            };

            // Labels y TextBoxes
            Label lblNombre = new Label { Text = "Nombre:", Location = new Point(20, 20), AutoSize = true };
            txtNombre = new TextBox { Location = new Point(120, 17), Width = 300 };

            Label lblTelefono = new Label { Text = "Teléfono:", Location = new Point(20, 55), AutoSize = true };
            txtTelefono = new TextBox { Location = new Point(120, 52), Width = 200 };

            Label lblDireccion = new Label { Text = "Dirección:", Location = new Point(20, 90), AutoSize = true };
            txtDireccion = new TextBox { Location = new Point(120, 87), Width = 400 };

            // Botones
            btnGuardar = new Button
            {
                Text = "Guardar",
                Location = new Point(550, 17),
                Width = 100,
                Height = 30
            };
            btnGuardar.Click += BtnGuardar_Click;

            btnNuevo = new Button
            {
                Text = "Nuevo",
                Location = new Point(550, 52),
                Width = 100,
                Height = 30
            };
            btnNuevo.Click += BtnNuevo_Click;

            btnEliminar = new Button
            {
                Text = "Eliminar",
                Location = new Point(550, 87),
                Width = 100,
                Height = 30
            };
            btnEliminar.Click += BtnEliminar_Click;

            btnCerrar = new Button
            {
                Text = "Cerrar",
                Location = new Point(660, 87),
                Width = 100,
                Height = 30
            };
            btnCerrar.Click += (s, e) => this.Close();

            // Agregar controles al panel
            panelForm.Controls.AddRange(new Control[] {
                lblNombre, txtNombre,
                lblTelefono, txtTelefono,
                lblDireccion, txtDireccion,
                btnGuardar, btnNuevo, btnEliminar, btnCerrar
            });

            // DataGridView
            dgvClientes = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                ReadOnly = true
            };

            dgvClientes.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "ID", Width = 50 });
            dgvClientes.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Nombre", HeaderText = "Nombre", Width = 250 });
            dgvClientes.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Telefono", HeaderText = "Teléfono", Width = 150 });
            dgvClientes.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Direccion", HeaderText = "Dirección", Width = 350 });

            dgvClientes.SelectionChanged += DgvClientes_SelectionChanged;

            // Agregar controles al formulario
            this.Controls.Add(dgvClientes);
            this.Controls.Add(panelForm);
        }

        private void CargarClientes()
        {
            using var context = new PuntoVentaContext();
            var clientes = context.Clientes.ToList();
            dgvClientes.DataSource = clientes;
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es obligatorio.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using var context = new PuntoVentaContext();

            if (clienteIdSeleccionado == null)
            {
                // Crear nuevo cliente
                var nuevoCliente = new Cliente
                {
                    Nombre = txtNombre.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Direccion = txtDireccion.Text.Trim()
                };
                context.Clientes.Add(nuevoCliente);
            }
            else
            {
                // Actualizar cliente existente
                var cliente = context.Clientes.Find(clienteIdSeleccionado);
                if (cliente != null)
                {
                    cliente.Nombre = txtNombre.Text.Trim();
                    cliente.Telefono = txtTelefono.Text.Trim();
                    cliente.Direccion = txtDireccion.Text.Trim();
                }
            }

            context.SaveChanges();
            MessageBox.Show("Cliente guardado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimpiarCampos();
            CargarClientes();
        }

        private void BtnNuevo_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (clienteIdSeleccionado == null)
            {
                MessageBox.Show("Seleccione un cliente para eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var resultado = MessageBox.Show("¿Está seguro de eliminar este cliente?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultado == DialogResult.Yes)
            {
                using var context = new PuntoVentaContext();
                var cliente = context.Clientes.Find(clienteIdSeleccionado);
                if (cliente != null)
                {
                    context.Clientes.Remove(cliente);
                    context.SaveChanges();
                    MessageBox.Show("Cliente eliminado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                    CargarClientes();
                }
            }
        }

        private void DgvClientes_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow != null)
            {
                var cliente = (Cliente)dgvClientes.CurrentRow.DataBoundItem;
                clienteIdSeleccionado = cliente.Id;
                txtNombre.Text = cliente.Nombre;
                txtTelefono.Text = cliente.Telefono;
                txtDireccion.Text = cliente.Direccion;
            }
        }

        private void LimpiarCampos()
        {
            clienteIdSeleccionado = null;
            txtNombre.Clear();
            txtTelefono.Clear();
            txtDireccion.Clear();
        }
    }
}





