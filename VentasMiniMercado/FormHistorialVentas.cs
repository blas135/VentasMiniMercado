using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VentasMiniMercado
{
    public partial class FormHistorialVentas : Form
    {
        public FormHistorialVentas(DataGridView dgvOrigen)
        {
            InitializeComponent();
            CargarHistorial();
        }
        private void CargarHistorial()
        {
            try
            {
                string connectionString = "Server=.\\SQLEXPRESS;Database=VentasMiniMercado;Trusted_Connection=True;TrustServerCertificate=True;";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT IdVenta, Fecha, IdProducto, Producto, Categoria, Marca, PrecioVenta, Cantidad FROM HistorialVentas ORDER BY Fecha DESC";

                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dataGridViewHistorialVentas.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar historial: " + ex.Message);
            }
        }
        public void CargarHistorialVentas(DataGridView dgvOrigen)
        {
            MessageBox.Show("Filas recibidas: " + dgvOrigen.Rows.Count);
            dataGridViewHistorialVentas.Rows.Clear();
            dataGridViewHistorialVentas.Columns.Clear();

            foreach (DataGridViewColumn col in dgvOrigen.Columns)
            {
                DataGridViewColumn nuevaCol = (DataGridViewColumn)col.Clone();
                dataGridViewHistorialVentas.Columns.Add(nuevaCol);
            }

            foreach (DataGridViewRow fila in dgvOrigen.Rows)
            {
                if (!fila.IsNewRow)
                {
                    DataGridViewRow nuevaFila = (DataGridViewRow)fila.Clone();
                    for (int i = 0; i < fila.Cells.Count; i++)
                    {
                        nuevaFila.Cells[i].Value = fila.Cells[i].Value;
                    }
                    dataGridViewHistorialVentas.Rows.Add(nuevaFila);
                }
            }
        }

        private void BuscarProductos()
        {
            try
            {
                string connectionString = "Server=.\\SQLEXPRESS;Database=VentasMiniMercado;Trusted_Connection=True;TrustServerCertificate=True;";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = @"SELECT  IdVenta, Fecha, IdProducto, Producto, Categoria, Marca, PrecioVenta, Cantidad 
                            FROM HistorialVentas
                            WHERE Producto LIKE @Buscar
                            OR IdVenta LIKE @Buscar  
                            OR Fecha LIKE @Buscar
                            OR IdProducto  LIKE @Buscar
                            OR Producto LIKE @Buscar
                            OR Categoria LIKE @Buscar 
                            OR Marca LIKE @Buscar";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Buscar", "%" + txtBuscarHistorialVentas.Text + "%");

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dataGridViewHistorialVentas.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message);
            }
        }

        private void btnHistorialVentas_Click(object sender, EventArgs e)
        {
            BuscarProductos();
        }
    }
}
