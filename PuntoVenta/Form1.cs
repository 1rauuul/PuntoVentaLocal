using PuntoVenta.Forms;

namespace PuntoVenta
{
    public partial class Form1 : Form
    {
        private Button btnClientes;
        private Button btnProductos;
        private Button btnVentas;
        private Button btnConsultaVentas;
        private Button btnSalir;
        private Label lblTitulo;

        public Form1()
        {
            InitializeComponent();
            PersonalizarFormulario();
        }

        private void PersonalizarFormulario()
        {
            this.Text = "Sistema Punto de Venta";
            this.Size = new Size(700, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 240, 240);

            // Título
            lblTitulo = new Label
            {
                Text = "SISTEMA DE PUNTO DE VENTA",
                Location = new Point(0, 40),
                Size = new Size(700, 50),
                Font = new Font("Arial", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 122, 204),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblTitulo);

            // Botón Clientes
            btnClientes = new Button
            {
                Text = "📋 Gestión de Clientes",
                Location = new Point(200, 130),
                Size = new Size(300, 60),
                Font = new Font("Arial", 14, FontStyle.Bold),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnClientes.FlatAppearance.BorderSize = 0;
            btnClientes.Click += BtnClientes_Click;
            this.Controls.Add(btnClientes);

            // Botón Productos
            btnProductos = new Button
            {
                Text = "📦 Gestión de Productos",
                Location = new Point(200, 210),
                Size = new Size(300, 60),
                Font = new Font("Arial", 14, FontStyle.Bold),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnProductos.FlatAppearance.BorderSize = 0;
            btnProductos.Click += BtnProductos_Click;
            this.Controls.Add(btnProductos);

            // Botón Ventas
            btnVentas = new Button
            {
                Text = "💰 Realizar Venta",
                Location = new Point(200, 290),
                Size = new Size(300, 60),
                Font = new Font("Arial", 14, FontStyle.Bold),
                BackColor = Color.FromArgb(155, 89, 182),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnVentas.FlatAppearance.BorderSize = 0;
            btnVentas.Click += BtnVentas_Click;
            this.Controls.Add(btnVentas);

            // Botón Consulta de Ventas
            btnConsultaVentas = new Button
            {
                Text = "📊 Consultar Ventas",
                Location = new Point(200, 370),
                Size = new Size(300, 60),
                Font = new Font("Arial", 14, FontStyle.Bold),
                BackColor = Color.FromArgb(243, 156, 18),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnConsultaVentas.FlatAppearance.BorderSize = 0;
            btnConsultaVentas.Click += BtnConsultaVentas_Click;
            this.Controls.Add(btnConsultaVentas);

            // Botón Salir
            btnSalir = new Button
            {
                Text = "❌ Salir",
                Location = new Point(200, 450),
                Size = new Size(300, 50),
                Font = new Font("Arial", 12, FontStyle.Bold),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSalir.FlatAppearance.BorderSize = 0;
            btnSalir.Click += (s, e) => Application.Exit();
            this.Controls.Add(btnSalir);
        }

        private void BtnClientes_Click(object? sender, EventArgs e)
        {
            var formClientes = new ClientesForm();
            formClientes.ShowDialog();
        }

        private void BtnProductos_Click(object? sender, EventArgs e)
        {
            var formProductos = new ProductosForm();
            formProductos.ShowDialog();
        }

        private void BtnVentas_Click(object? sender, EventArgs e)
        {
            var formVentas = new VentasForm();
            formVentas.ShowDialog();
        }

        private void BtnConsultaVentas_Click(object? sender, EventArgs e)
        {
            var formConsultaVentas = new ConsultaVentasForm();
            formConsultaVentas.ShowDialog();
        }
    }
}
