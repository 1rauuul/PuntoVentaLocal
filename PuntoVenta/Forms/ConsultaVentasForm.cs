using PuntoVenta.Data;
using PuntoVenta.Models;
using Microsoft.EntityFrameworkCore;

namespace PuntoVenta.Forms
{
    public partial class ConsultaVentasForm : Form
    {
        private DataGridView dgvVentas;
        private DataGridView dgvDetalles;
        private Label lblTotalVentas;
        private DateTimePicker dtpFechaInicio;
        private DateTimePicker dtpFechaFin;
        private Button btnBuscar;
        private Button btnTodas;
        private Button btnCerrar;
        private TextBox txtBuscarTicket;
        private Button btnBuscarTicket;

        public ConsultaVentasForm()
        {
            InitializeComponent();
            CargarVentas();
        }

        private void InitializeComponent()
        {
            this.Text = "Consulta de Ventas";
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Panel superior para filtros
            Panel panelFiltros = new Panel
            {
                Dock = DockStyle.Top,
                Height = 120,
                Padding = new Padding(10),
                BackColor = Color.FromArgb(245, 245, 245)
            };

            // Búsqueda por ticket
            Label lblTicket = new Label
            {
                Text = "Buscar por Ticket:",
                Location = new Point(20, 20),
                AutoSize = true,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            txtBuscarTicket = new TextBox
            {
                Location = new Point(160, 17),
                Width = 120,
                Font = new Font("Arial", 10)
            };

            btnBuscarTicket = new Button
            {
                Text = "Buscar",
                Location = new Point(290, 15),
                Width = 100,
                Height = 30,
                Font = new Font("Arial", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnBuscarTicket.Click += BtnBuscarTicket_Click;

            // Búsqueda por rango de fechas
            Label lblFechaInicio = new Label
            {
                Text = "Desde:",
                Location = new Point(420, 20),
                AutoSize = true,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            dtpFechaInicio = new DateTimePicker
            {
                Location = new Point(480, 17),
                Width = 150,
                Format = DateTimePickerFormat.Short
            };
            dtpFechaInicio.Value = DateTime.Now.AddMonths(-1);

            Label lblFechaFin = new Label
            {
                Text = "Hasta:",
                Location = new Point(650, 20),
                AutoSize = true,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            dtpFechaFin = new DateTimePicker
            {
                Location = new Point(710, 17),
                Width = 150,
                Format = DateTimePickerFormat.Short
            };

            btnBuscar = new Button
            {
                Text = "Buscar",
                Location = new Point(880, 15),
                Width = 100,
                Height = 30,
                Font = new Font("Arial", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnBuscar.Click += BtnBuscar_Click;

            btnTodas = new Button
            {
                Text = "Ver Todas",
                Location = new Point(990, 15),
                Width = 100,
                Height = 30,
                Font = new Font("Arial", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(155, 89, 182),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnTodas.Click += BtnTodas_Click;

            // Label para mostrar total
            lblTotalVentas = new Label
            {
                Text = "Total de Ventas: $0.00",
                Location = new Point(20, 60),
                AutoSize = true,
                Font = new Font("Arial", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 122, 204)
            };

            btnCerrar = new Button
            {
                Text = "Cerrar",
                Location = new Point(990, 55),
                Width = 100,
                Height = 35,
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            btnCerrar.Click += (s, e) => this.Close();

            panelFiltros.Controls.AddRange(new Control[] {
                lblTicket, txtBuscarTicket, btnBuscarTicket,
                lblFechaInicio, dtpFechaInicio, lblFechaFin, dtpFechaFin,
                btnBuscar, btnTodas, lblTotalVentas, btnCerrar
            });

            // Panel divisor para las dos grillas
            Panel panelCentral = new Panel
            {
                Dock = DockStyle.Fill
            };

            // Splitter para dividir la vista
            SplitContainer splitContainer = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 300
            };

            // DataGridView para ventas
            dgvVentas = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                Font = new Font("Arial", 9),
                BackgroundColor = Color.White
            };

            dgvVentas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                DataPropertyName = "Id",
                HeaderText = "Ticket No.",
                Width = 100
            });
            dgvVentas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Fecha",
                DataPropertyName = "Fecha",
                HeaderText = "Fecha",
                Width = 150,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
            });
            dgvVentas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ClienteNombre",
                DataPropertyName = "ClienteNombre",
                HeaderText = "Cliente",
                Width = 300
            });
            dgvVentas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Total",
                DataPropertyName = "Total",
                HeaderText = "Total",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvVentas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CantidadProductos",
                DataPropertyName = "CantidadProductos",
                HeaderText = "# Productos",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvVentas.SelectionChanged += DgvVentas_SelectionChanged;

            Label lblVentas = new Label
            {
                Text = "VENTAS REALIZADAS",
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Arial", 10, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 5, 0, 0),
                BackColor = Color.FromArgb(230, 230, 230)
            };

            splitContainer.Panel1.Controls.Add(dgvVentas);
            splitContainer.Panel1.Controls.Add(lblVentas);

            // DataGridView para detalles
            dgvDetalles = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                Font = new Font("Arial", 9),
                BackgroundColor = Color.White
            };

            dgvDetalles.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ClaveProducto",
                DataPropertyName = "ClaveProducto",
                HeaderText = "Clave",
                Width = 120
            });
            dgvDetalles.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Descripcion",
                DataPropertyName = "Descripcion",
                HeaderText = "Descripción",
                Width = 400
            });
            dgvDetalles.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Precio",
                DataPropertyName = "Precio",
                HeaderText = "Precio",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvDetalles.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Cantidad",
                DataPropertyName = "Cantidad",
                HeaderText = "Cantidad",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvDetalles.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Importe",
                DataPropertyName = "Importe",
                HeaderText = "Importe",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            Label lblDetalles = new Label
            {
                Text = "DETALLE DE LA VENTA SELECCIONADA",
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Arial", 10, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 5, 0, 0),
                BackColor = Color.FromArgb(230, 230, 230)
            };

            splitContainer.Panel2.Controls.Add(dgvDetalles);
            splitContainer.Panel2.Controls.Add(lblDetalles);

            panelCentral.Controls.Add(splitContainer);

            // Agregar controles al formulario
            this.Controls.Add(panelCentral);
            this.Controls.Add(panelFiltros);
        }

        private void CargarVentas(List<Venta>? ventas = null)
        {
            using var context = new PuntoVentaContext();

            if (ventas == null)
            {
                ventas = context.Ventas
                    .Include(v => v.Cliente)
                    .Include(v => v.Detalles)
                    .OrderByDescending(v => v.Fecha)
                    .ToList();
            }

            var ventasView = ventas.Select(v => new
            {
                v.Id,
                v.Fecha,
                ClienteNombre = v.Cliente?.Nombre ?? "Sin cliente",
                v.Total,
                CantidadProductos = v.Detalles.Sum(d => d.Cantidad)
            }).ToList();

            dgvVentas.DataSource = ventasView;

            // Calcular total de ventas
            decimal totalVentas = ventas.Sum(v => v.Total);
            lblTotalVentas.Text = $"Total de Ventas: {totalVentas:C2} ({ventas.Count} venta(s))";
        }

        private void DgvVentas_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvVentas.CurrentRow != null && dgvVentas.CurrentRow.DataBoundItem != null)
            {
                var ventaId = (int)dgvVentas.CurrentRow.Cells["Id"].Value;

                using var context = new PuntoVentaContext();
                var detalles = context.DetallesVenta
                    .Where(d => d.VentaId == ventaId)
                    .ToList();

                dgvDetalles.DataSource = detalles;
            }
        }

        private void BtnBuscar_Click(object? sender, EventArgs e)
        {
            using var context = new PuntoVentaContext();
            
            var fechaInicio = dtpFechaInicio.Value.Date;
            var fechaFin = dtpFechaFin.Value.Date.AddDays(1).AddSeconds(-1);

            var ventas = context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Detalles)
                .Where(v => v.Fecha >= fechaInicio && v.Fecha <= fechaFin)
                .OrderByDescending(v => v.Fecha)
                .ToList();

            CargarVentas(ventas);

            if (ventas.Count == 0)
            {
                MessageBox.Show("No se encontraron ventas en el rango de fechas seleccionado.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnTodas_Click(object? sender, EventArgs e)
        {
            CargarVentas();
        }

        private void BtnBuscarTicket_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscarTicket.Text))
            {
                MessageBox.Show("Ingrese un número de ticket.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtBuscarTicket.Text, out int ticketId))
            {
                MessageBox.Show("Ingrese un número de ticket válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using var context = new PuntoVentaContext();
            var venta = context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Detalles)
                .Where(v => v.Id == ticketId)
                .ToList();

            if (venta.Count == 0)
            {
                MessageBox.Show($"No se encontró el ticket #{ticketId}.", "Información",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            CargarVentas(venta);
        }
    }
}


