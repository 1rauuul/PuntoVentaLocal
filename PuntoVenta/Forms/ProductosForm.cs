using PuntoVenta.Data;
using PuntoVenta.Models;
using Microsoft.EntityFrameworkCore;

namespace PuntoVenta.Forms
{
    public partial class ProductosForm : Form
    {
        private TextBox txtClave;
        private TextBox txtDescripcion;
        private TextBox txtPrecio;
        private TextBox txtExistencias;
        private DataGridView dgvProductos;
        private Button btnGuardar;
        private Button btnNuevo;
        private Button btnEliminar;
        private Button btnCerrar;
        private int? productoIdSeleccionado = null;

        public ProductosForm()
        {
            InitializeComponent();
            CargarProductos();
        }

        private void InitializeComponent()
        {
            this.Text = "Gestión de Productos";
            this.Size = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Panel superior para el formulario
            Panel panelForm = new Panel
            {
                Dock = DockStyle.Top,
                Height = 150,
                Padding = new Padding(10)
            };

            // Labels y TextBoxes
            Label lblClave = new Label { Text = "Clave:", Location = new Point(20, 20), AutoSize = true };
            txtClave = new TextBox { Location = new Point(120, 17), Width = 150 };

            Label lblDescripcion = new Label { Text = "Descripción:", Location = new Point(20, 55), AutoSize = true };
            txtDescripcion = new TextBox { Location = new Point(120, 52), Width = 400 };

            Label lblPrecio = new Label { Text = "Precio:", Location = new Point(20, 90), AutoSize = true };
            txtPrecio = new TextBox { Location = new Point(120, 87), Width = 150 };

            Label lblExistencias = new Label { Text = "Existencias:", Location = new Point(300, 90), AutoSize = true };
            txtExistencias = new TextBox { Location = new Point(380, 87), Width = 100 };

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
                lblClave, txtClave,
                lblDescripcion, txtDescripcion,
                lblPrecio, txtPrecio,
                lblExistencias, txtExistencias,
                btnGuardar, btnNuevo, btnEliminar, btnCerrar
            });

            // DataGridView
            dgvProductos = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                ReadOnly = true
            };

            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "ID", Width = 50 });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Clave", HeaderText = "Clave", Width = 150 });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Descripcion", HeaderText = "Descripción", Width = 350 });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                DataPropertyName = "Precio", 
                HeaderText = "Precio", 
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
            });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Existencias", HeaderText = "Existencias", Width = 100 });

            dgvProductos.SelectionChanged += DgvProductos_SelectionChanged;

            // Agregar controles al formulario
            this.Controls.Add(dgvProductos);
            this.Controls.Add(panelForm);
        }

        private void CargarProductos()
        {
            using var context = new PuntoVentaContext();
            var productos = context.Productos.ToList();
            dgvProductos.DataSource = productos;
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtClave.Text))
            {
                MessageBox.Show("La clave es obligatoria.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                MessageBox.Show("La descripción es obligatoria.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || precio < 0)
            {
                MessageBox.Show("Ingrese un precio válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(txtExistencias.Text, out int existencias) || existencias < 0)
            {
                MessageBox.Show("Ingrese existencias válidas.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using var context = new PuntoVentaContext();

            if (productoIdSeleccionado == null)
            {
                // Verificar que la clave no exista
                if (context.Productos.Any(p => p.Clave == txtClave.Text.Trim()))
                {
                    MessageBox.Show("Ya existe un producto con esa clave.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Crear nuevo producto
                var nuevoProducto = new Producto
                {
                    Clave = txtClave.Text.Trim(),
                    Descripcion = txtDescripcion.Text.Trim(),
                    Precio = precio,
                    Existencias = existencias
                };
                context.Productos.Add(nuevoProducto);
            }
            else
            {
                // Actualizar producto existente
                var producto = context.Productos.Find(productoIdSeleccionado);
                if (producto != null)
                {
                    // Verificar que la clave no exista en otro producto
                    if (context.Productos.Any(p => p.Clave == txtClave.Text.Trim() && p.Id != productoIdSeleccionado))
                    {
                        MessageBox.Show("Ya existe otro producto con esa clave.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    producto.Clave = txtClave.Text.Trim();
                    producto.Descripcion = txtDescripcion.Text.Trim();
                    producto.Precio = precio;
                    producto.Existencias = existencias;
                }
            }

            context.SaveChanges();
            MessageBox.Show("Producto guardado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimpiarCampos();
            CargarProductos();
        }

        private void BtnNuevo_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (productoIdSeleccionado == null)
            {
                MessageBox.Show("Seleccione un producto para eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var resultado = MessageBox.Show("¿Está seguro de eliminar este producto?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultado == DialogResult.Yes)
            {
                using var context = new PuntoVentaContext();
                var producto = context.Productos.Find(productoIdSeleccionado);
                if (producto != null)
                {
                    context.Productos.Remove(producto);
                    context.SaveChanges();
                    MessageBox.Show("Producto eliminado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                    CargarProductos();
                }
            }
        }

        private void DgvProductos_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow != null)
            {
                var producto = (Producto)dgvProductos.CurrentRow.DataBoundItem;
                productoIdSeleccionado = producto.Id;
                txtClave.Text = producto.Clave;
                txtDescripcion.Text = producto.Descripcion;
                txtPrecio.Text = producto.Precio.ToString("F2");
                txtExistencias.Text = producto.Existencias.ToString();
            }
        }

        private void LimpiarCampos()
        {
            productoIdSeleccionado = null;
            txtClave.Clear();
            txtDescripcion.Clear();
            txtPrecio.Clear();
            txtExistencias.Clear();
            txtClave.Focus();
        }
    }
}





