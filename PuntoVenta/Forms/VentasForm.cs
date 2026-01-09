using PuntoVenta.Data;
using PuntoVenta.Models;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace PuntoVenta.Forms
{
    public partial class VentasForm : Form
    {
        private ComboBox cmbCliente;
        private TextBox txtClave;
        private Button btnAgregar;
        private DataGridView dgvDetalle;
        private Label lblTotal;
        private Button btnGuardarVenta;
        private Button btnCancelar;
        private Button btnCerrar;
        private DataTable dtDetalle;

        public VentasForm()
        {
            InitializeComponent();
            InicializarTablaDetalle();
            CargarClientes();
        }

        private void InitializeComponent()
        {
            this.Text = "Punto de Venta";
            this.Size = new Size(1100, 750);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Panel superior para selección de cliente
            Panel panelCliente = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                Padding = new Padding(10),
                BackColor = Color.FromArgb(245, 245, 245)
            };

            Label lblCliente = new Label
            {
                Text = "Cliente:",
                Location = new Point(20, 20),
                AutoSize = true,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            cmbCliente = new ComboBox
            {
                Location = new Point(100, 17),
                Width = 400,
                Font = new Font("Arial", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            panelCliente.Controls.AddRange(new Control[] { lblCliente, cmbCliente });

            // Panel para agregar productos
            Panel panelAgregar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                Padding = new Padding(10)
            };

            Label lblClave = new Label 
            { 
                Text = "Clave del Producto:", 
                Location = new Point(20, 25), 
                AutoSize = true,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            
            txtClave = new TextBox 
            { 
                Location = new Point(180, 22), 
                Width = 200,
                Font = new Font("Arial", 10)
            };
            txtClave.KeyPress += TxtClave_KeyPress;

            btnAgregar = new Button
            {
                Text = "Agregar",
                Location = new Point(400, 20),
                Width = 120,
                Height = 35,
                Font = new Font("Arial", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnAgregar.Click += BtnAgregar_Click;

            panelAgregar.Controls.AddRange(new Control[] { lblClave, txtClave, btnAgregar });

            // DataGridView para detalles de venta
            dgvDetalle = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                Font = new Font("Arial", 9),
                RowHeadersVisible = false
            };

            dgvDetalle.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                DataPropertyName = "ClaveProducto", 
                HeaderText = "Clave", 
                Width = 120 
            });
            dgvDetalle.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                DataPropertyName = "Descripcion", 
                HeaderText = "Descripción", 
                Width = 350 
            });
            dgvDetalle.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                DataPropertyName = "Precio", 
                HeaderText = "Precio", 
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvDetalle.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                DataPropertyName = "Cantidad", 
                HeaderText = "Cantidad", 
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvDetalle.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                DataPropertyName = "Importe", 
                HeaderText = "Importe", 
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvDetalle.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                DataPropertyName = "Existencias", 
                HeaderText = "Existencias", 
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            // Botón para eliminar productos del detalle
            DataGridViewButtonColumn btnEliminar = new DataGridViewButtonColumn
            {
                HeaderText = "Eliminar",
                Text = "Eliminar",
                UseColumnTextForButtonValue = true,
                Width = 100
            };
            dgvDetalle.Columns.Add(btnEliminar);
            dgvDetalle.CellClick += DgvDetalle_CellClick;

            // Panel inferior para total y botones
            Panel panelInferior = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 120,
                Padding = new Padding(10)
            };

            lblTotal = new Label
            {
                Text = "Total: $0.00",
                Location = new Point(20, 20),
                AutoSize = true,
                Font = new Font("Arial", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 122, 204)
            };

            btnGuardarVenta = new Button
            {
                Text = "Guardar Venta",
                Location = new Point(700, 20),
                Width = 150,
                Height = 40,
                Font = new Font("Arial", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnGuardarVenta.Click += BtnGuardarVenta_Click;

            btnCancelar = new Button
            {
                Text = "Cancelar Venta",
                Location = new Point(700, 65),
                Width = 150,
                Height = 35,
                Font = new Font("Arial", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCancelar.Click += BtnCancelar_Click;

            btnCerrar = new Button
            {
                Text = "Cerrar",
                Location = new Point(860, 65),
                Width = 150,
                Height = 35,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            btnCerrar.Click += (s, e) => this.Close();

            panelInferior.Controls.AddRange(new Control[] { lblTotal, btnGuardarVenta, btnCancelar, btnCerrar });

            // Agregar controles al formulario
            this.Controls.Add(dgvDetalle);
            this.Controls.Add(panelInferior);
            this.Controls.Add(panelAgregar);
            this.Controls.Add(panelCliente);
        }

        private void CargarClientes()
        {
            using var context = new PuntoVentaContext();
            var clientes = context.Clientes
                .Select(c => new { c.Id, Texto = $"{c.Id} - {c.Nombre}" })
                .ToList();

            cmbCliente.DataSource = clientes;
            cmbCliente.DisplayMember = "Texto";
            cmbCliente.ValueMember = "Id";

            if (clientes.Count == 0)
            {
                MessageBox.Show("No hay clientes registrados. Por favor, registre al menos un cliente antes de realizar una venta.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void InicializarTablaDetalle()
        {
            dtDetalle = new DataTable();
            dtDetalle.Columns.Add("ProductoId", typeof(int));
            dtDetalle.Columns.Add("ClaveProducto", typeof(string));
            dtDetalle.Columns.Add("Descripcion", typeof(string));
            dtDetalle.Columns.Add("Precio", typeof(decimal));
            dtDetalle.Columns.Add("Cantidad", typeof(int));
            dtDetalle.Columns.Add("Importe", typeof(decimal));
            dtDetalle.Columns.Add("Existencias", typeof(int));

            dgvDetalle.DataSource = dtDetalle;
        }

        private void TxtClave_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                BtnAgregar_Click(sender, e);
            }
        }

        private void BtnAgregar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtClave.Text))
            {
                MessageBox.Show("Ingrese la clave del producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var context = new PuntoVentaContext();
            var producto = context.Productos.FirstOrDefault(p => p.Clave == txtClave.Text.Trim());

            if (producto == null)
            {
                MessageBox.Show("Producto no encontrado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtClave.Clear();
                txtClave.Focus();
                return;
            }

            if (producto.Existencias <= 0)
            {
                MessageBox.Show("El producto no tiene existencias disponibles.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtClave.Clear();
                txtClave.Focus();
                return;
            }

            // Verificar si el producto ya está en la tabla
            DataRow[] filas = dtDetalle.Select($"ProductoId = {producto.Id}");
            
            if (filas.Length > 0)
            {
                // El producto ya existe, aumentar cantidad
                int cantidadActual = (int)filas[0]["Cantidad"];
                int existenciasDisponibles = (int)filas[0]["Existencias"];

                if (cantidadActual < existenciasDisponibles)
                {
                    cantidadActual++;
                    filas[0]["Cantidad"] = cantidadActual;
                    filas[0]["Importe"] = cantidadActual * (decimal)filas[0]["Precio"];
                }
                else
                {
                    MessageBox.Show("No hay suficientes existencias para agregar más unidades.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                // Agregar nuevo producto
                DataRow nuevaFila = dtDetalle.NewRow();
                nuevaFila["ProductoId"] = producto.Id;
                nuevaFila["ClaveProducto"] = producto.Clave;
                nuevaFila["Descripcion"] = producto.Descripcion;
                nuevaFila["Precio"] = producto.Precio;
                nuevaFila["Cantidad"] = 1;
                nuevaFila["Importe"] = producto.Precio;
                nuevaFila["Existencias"] = producto.Existencias;
                dtDetalle.Rows.Add(nuevaFila);
            }

            ActualizarTotal();
            txtClave.Clear();
            txtClave.Focus();
        }

        private void DgvDetalle_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            // Verificar si se hizo clic en el botón eliminar
            if (e.RowIndex >= 0 && e.ColumnIndex == dgvDetalle.Columns.Count - 1)
            {
                dtDetalle.Rows.RemoveAt(e.RowIndex);
                ActualizarTotal();
            }
        }

        private void ActualizarTotal()
        {
            decimal total = 0;
            foreach (DataRow fila in dtDetalle.Rows)
            {
                total += (decimal)fila["Importe"];
            }
            lblTotal.Text = $"Total: {total:C2}";
        }

        private void BtnGuardarVenta_Click(object? sender, EventArgs e)
        {
            if (cmbCliente.SelectedValue == null)
            {
                MessageBox.Show("Debe seleccionar un cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtDetalle.Rows.Count == 0)
            {
                MessageBox.Show("No hay productos en la venta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var context = new PuntoVentaContext();
            using var transaction = context.Database.BeginTransaction();

            try
            {
                // Crear la venta
                var venta = new Venta
                {
                    Fecha = DateTime.Now,
                    ClienteId = (int)cmbCliente.SelectedValue,
                    Total = 0
                };

                decimal total = 0;

                // Agregar detalles y actualizar existencias
                foreach (DataRow fila in dtDetalle.Rows)
                {
                    int productoId = (int)fila["ProductoId"];
                    int cantidad = (int)fila["Cantidad"];
                    decimal precio = (decimal)fila["Precio"];
                    decimal importe = (decimal)fila["Importe"];

                    // Actualizar existencias del producto
                    var producto = context.Productos.Find(productoId);
                    if (producto != null)
                    {
                        if (producto.Existencias < cantidad)
                        {
                            MessageBox.Show($"No hay suficientes existencias del producto {producto.Clave}.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            transaction.Rollback();
                            return;
                        }

                        producto.Existencias -= cantidad;

                        // Crear detalle de venta
                        var detalle = new DetalleVenta
                        {
                            ProductoId = productoId,
                            ClaveProducto = (string)fila["ClaveProducto"],
                            Descripcion = (string)fila["Descripcion"],
                            Precio = precio,
                            Cantidad = cantidad,
                            Importe = importe
                        };

                        venta.Detalles.Add(detalle);
                        total += importe;
                    }
                }

                venta.Total = total;
                context.Ventas.Add(venta);
                context.SaveChanges();
                transaction.Commit();

                var cliente = context.Clientes.Find((int)cmbCliente.SelectedValue);
                MessageBox.Show($"Venta guardada exitosamente.\n\nCliente: {cliente?.Nombre}\nTotal: {total:C2}\nTicket No: {venta.Id}", 
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarVenta();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                MessageBox.Show($"Error al guardar la venta: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancelar_Click(object? sender, EventArgs e)
        {
            if (dtDetalle.Rows.Count > 0)
            {
                var resultado = MessageBox.Show("¿Está seguro de cancelar la venta?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resultado == DialogResult.Yes)
                {
                    LimpiarVenta();
                }
            }
        }

        private void LimpiarVenta()
        {
            dtDetalle.Clear();
            ActualizarTotal();
            txtClave.Clear();
            txtClave.Focus();
        }
    }
}



