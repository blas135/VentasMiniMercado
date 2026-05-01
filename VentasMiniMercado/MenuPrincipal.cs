using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;
using VentasMiniMercado;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;
namespace VentasMiniMercado

{
    public partial class MenuPrincipal : Form
    {
        private string _rol;
        public MenuPrincipal(string rol)
        {
            InitializeComponent();
            _rol = rol;
            this.Resize += new EventHandler(MenuPrincipal_Resize);
        }
        private void MenuPrincipal_Resize(object sender, EventArgs e)
        {
            AjustarLayout();
        }
        private void AjustarLayout()
        {
            int menuAncho = 155;
            int areaAncho = this.ClientSize.Width - menuAncho;

            // Ajustar panelContenido para todos
            panelContenido.Width = areaAncho;

            if (_rol == "Normal")
            {
                // Solo para Normal ajustamos posiciones
                panelGrafico2.Left = 155;
                panelGrafico2.Width = areaAncho;
                panelGrafico2.Height = 300;
                chartStock.Width = areaAncho - 10;
                chartStock.Height = 280;

                panelProductos.Location = new Point(
                    (panelContenido.Width - panelProductos.Width) / 2,
                    panelProductos.Location.Y
                );
            }
            // Admin no se toca nada, queda en su posición original
        }
        private void IniciarReloj()
        {
            Timer reloj = new Timer();
            reloj.Interval = 1000;
            reloj.Tick += (s, e) => lblHora.Text = DateTime.Now.ToString("dd/MM/yyyy  hh:mm:ss tt");
            reloj.Start();
        }
        private void CargarVentasTotales()
        {
            try
            {
                string connectionString = "Server=.\\SQLEXPRESS;Database=VentasMiniMercado;Trusted_Connection=True;TrustServerCertificate=True;";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT SUM(PrecioVenta * Cantidad) FROM HistorialVentas";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        object result = cmd.ExecuteScalar();
                        lblVentasTotales.Text = result != DBNull.Value ?
                            Convert.ToDecimal(result).ToString("C") : "0";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void CargarGanancias()
        {
            try
            {
                string connectionString = "Server=.\\SQLEXPRESS;Database=VentasMiniMercado;Trusted_Connection=True;TrustServerCertificate=True;";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = @"SELECT SUM((hv.PrecioVenta - p.PrecioCompra) * hv.Cantidad) 
                            FROM HistorialVentas hv
                            INNER JOIN Productos p ON hv.IdProducto = p.IdProducto";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        object result = cmd.ExecuteScalar();
                        lblTotalGanancias.Text = result != DBNull.Value ?
                            Convert.ToDecimal(result).ToString("C") : "$0";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void CargarTotalProductos()
        {
            try
            {
                string connectionString = "Server=.\\SQLEXPRESS;Database=VentasMiniMercado;Trusted_Connection=True;TrustServerCertificate=True;";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT SUM(Cantidad) FROM Productos";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        object result = cmd.ExecuteScalar();
                        lblTotalProductos.Text = result != DBNull.Value ? result.ToString() : "0";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void GraficarStock()
        {
            var datos = new Dictionary<string, int>();

            try
            {
                string connectionString = "Server=.\\SQLEXPRESS;Database=VentasMiniMercado;Trusted_Connection=True;TrustServerCertificate=True;";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT Categoria, SUM(Cantidad) as Total FROM Productos GROUP BY Categoria";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            datos[reader["Categoria"].ToString()] = Convert.ToInt32(reader["Total"]);
                        }
                    }
                }

                chartStock.Series.Clear();
                chartStock.ChartAreas.Clear();
                chartStock.Legends.Clear();
                chartStock.Titles.Clear();

                var area = new System.Windows.Forms.DataVisualization.Charting.ChartArea("Area1");
                chartStock.ChartAreas.Add(area);

                var serie = new System.Windows.Forms.DataVisualization.Charting.Series("Stock");
                serie.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
                serie.IsValueShownAsLabel = true;
                serie.Label = "#VALX\n#VAL";

                foreach (var item in datos)
                {
                    serie.Points.AddXY(item.Key, item.Value);
                }

                var legend = new System.Windows.Forms.DataVisualization.Charting.Legend("Leyenda");
                chartStock.Legends.Add(legend);
                serie.Legend = "Leyenda";
                serie.IsVisibleInLegend = true;

                chartStock.BackColor = Color.Transparent;
                chartStock.ChartAreas[0].BackColor = Color.Transparent;
                chartStock.Legends[0].BackColor = Color.Transparent;

                chartStock.Series.Add(serie);
                chartStock.Titles.Add("Stock por Categoría");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al graficar stock: " + ex.Message);
            }
        }
        private void GraficarCategorias()
        {
            var datos = new Dictionary<string, int>();

            try
            {
                string connectionString = "Server=.\\SQLEXPRESS;Database=VentasMiniMercado;Trusted_Connection=True;TrustServerCertificate=True;";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT Categoria, SUM(Cantidad) as Total FROM HistorialVentas GROUP BY Categoria";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            datos[reader["Categoria"].ToString()] = Convert.ToInt32(reader["Total"]);
                        }
                    }
                }

                chartVentas.Series.Clear();
                chartVentas.ChartAreas.Clear();
                chartVentas.Legends.Clear();
                chartVentas.Titles.Clear();

                var area = new System.Windows.Forms.DataVisualization.Charting.ChartArea("Area1");
                chartVentas.ChartAreas.Add(area);

                var serie = new System.Windows.Forms.DataVisualization.Charting.Series("Ventas");
                serie.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
                serie.IsValueShownAsLabel = true;
                serie.Label = "#VALX\n#VAL";

                foreach (var item in datos)
                {
                    serie.Points.AddXY(item.Key, item.Value);
                }

                var legend = new System.Windows.Forms.DataVisualization.Charting.Legend("Leyenda");
                chartVentas.Legends.Add(legend);
                serie.Legend = "Leyenda";
                serie.IsVisibleInLegend = true;
                chartVentas.BackColor = Color.Transparent;        
                chartVentas.ChartAreas[0].BackColor = Color.Transparent; 
                chartVentas.Legends[0].BackColor = Color.Transparent;

                chartVentas.Series.Add(serie);
                chartVentas.Titles.Add("Cantidad vendida por Categoría");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al graficar: " + ex.Message);
            }
        }
        private void ConfigurarVistaPorRol()
        {
            if (_rol == "Normal")
            {
                btnReportes.Visible = false;
                btnProductos.Visible = false;
                panelVentas.Visible = false;
                panelGananciasx.Visible = false;
                panel9.Visible = false;
                chartVentas.Visible = false;


                // Centrar panelProductos
                panelProductos.Location = new Point(
                    (panelContenido.Width - panelProductos.Width) / 2,
                    panelProductos.Location.Y
                );

                // Ampliar chartStock para que ocupe todo el espacio disponible
                panelGrafico1.Visible = false;
                panelGrafico2.Left = 0;
                panelGrafico2.Width = panelGrafico2.Parent.Width;
                panelGrafico2.Height = 300; // 👈 altura fija
                chartStock.Width = panelGrafico2.Width - 10;
                chartStock.Height = 280; // 👈 altura fija
            }
        }
        private void MenuPrincipal_Load(object sender, EventArgs e)
        {

            
            IniciarReloj();
            GraficarCategorias();
            GraficarStock();
            CargarTotalProductos();
            CargarVentasTotales();
            CargarGanancias();
            ConfigurarVistaPorRol();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            new FormHistorialVentas(null).Show();


        }

        private void button5_Click(object sender, EventArgs e)
        {
            FormVentas frmVentas = new FormVentas();
            frmVentas.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormProductos frmProductos = new FormProductos();
            frmProductos.Show();
        }

        private void MenuPrincipal_Activated(object sender, EventArgs e)
        {
            GraficarCategorias();
            GraficarStock();
            CargarTotalProductos();
            CargarVentasTotales();
            CargarGanancias();
        }

        private void chartVentas_Click(object sender, EventArgs e)
        {

        }
    }
}