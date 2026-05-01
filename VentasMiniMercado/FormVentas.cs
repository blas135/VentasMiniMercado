using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static VentasMiniMercado.FormProductos;

namespace VentasMiniMercado
{
    public partial class FormVentas : Form
    {
        public FormVentas()
        {
            InitializeComponent();
            dataGridViewVentas.AutoGenerateColumns = false;
            CargarProductos();
            dateTimeFecha.Value = DateTime.Now; // fecha actual automática
            txtIdVenta.Text = ObtenerSiguienteId().ToString();
        }
        private int ObtenerSiguienteId()
        {
            try
            {
                SqlConnection con = Conexion.ObtenerConexion();
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(IdVenta), 0) + 1 FROM Ventas", con);
                int id = Convert.ToInt32(cmd.ExecuteScalar());
                con.Close();
                return id;
            }
            catch
            {
                return 1;
            }
        }
        private void CargarProductos()
        {
            try
            {
                SqlConnection con = Conexion.ObtenerConexion();
                con.Open();
                string query = "SELECT IdProducto, Producto, Categoria, Marca, PrecioVenta, Cantidad FROM Productos";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridviewBuscarVentas.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void ActualizarTotal()
        {
            decimal total = 0;
            foreach (DataGridViewRow r in dataGridViewVentas.Rows)
            {
                if (r.Cells["PrecioVenta"].Value != null && r.Cells["Cantidad"].Value != null)
                {
                    if (decimal.TryParse(r.Cells["PrecioVenta"].Value.ToString(), out decimal precio))
                    {
                        int cantidad = Convert.ToInt32(r.Cells["Cantidad"].Value);
                        total += precio * cantidad;
                    }
                }
            }
            lblTotal.Text = "Total: $" + total.ToString("N0");
        }

        private void AgregarProductoALista(DataGridViewRow fila)
        {
            foreach (DataGridViewRow r in dataGridViewVentas.Rows)
            {
                if (r.Cells["IdProducto"].Value != null &&
                    r.Cells["IdProducto"].Value.ToString() == fila.Cells["IdProducto"].Value.ToString())
                {
                    int cantidadActual = Convert.ToInt32(r.Cells["Cantidad"].Value);
                    int stockDisponible = Convert.ToInt32(fila.Cells["Cantidad"].Value);

                    if (cantidadActual < stockDisponible)
                    {
                        r.Cells["Cantidad"].Value = cantidadActual + 1;
                    }
                    else
                    {
                        MessageBox.Show("No hay más stock disponible");
                    }
                    ActualizarTotal();
                    return;
                }
            }

            dataGridViewVentas.Rows.Add(
              txtIdVenta.Text,                                    // IdVenta
              dateTimeFecha.Value.ToShortDateString(),            // Fecha
              fila.Cells[0].Value,                                // IdProducto
              fila.Cells[1].Value,                                // Producto
              fila.Cells[2].Value,                                // Categoria
              fila.Cells[3].Value,                                // Marca
              fila.Cells[4].Value,                                // Precioventa
              1                                                   // Cantidad
          );

            ActualizarTotal();
        }
        private void BuscarProductos()
        {
            try
            {
                string connectionString = "Server=.\\SQLEXPRESS;Database=VentasMiniMercado;Trusted_Connection=True;TrustServerCertificate=True;";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = @"SELECT IdProducto, Producto, Categoria, Marca, PrecioVenta, Cantidad 
                            FROM Productos 
                            WHERE Producto LIKE @Buscar 
                            OR IdProducto LIKE  @Buscar
                            OR Categoria LIKE @Buscar 
                            OR Marca LIKE @Buscar";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Buscar", "%" + txtBuscarProductos.Text + "%");

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dataGridviewBuscarVentas.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message);
            }
        }
        private void GuardarVenta()
        {
            string connectionString = "Server=.\\SQLEXPRESS;Database=VentasMiniMercado;Trusted_Connection=True;TrustServerCertificate=True;";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                foreach (DataGridViewRow row in dataGridViewVentas.Rows)
                {
                    if (row.IsNewRow) continue;

                    string query = @"INSERT INTO HistorialVentas 
                (Fecha, IdProducto, Producto, Categoria, Marca, PrecioVenta, Cantidad)
                VALUES (@Fecha, @IdProducto, @Producto, @Categoria, @Marca, @PrecioVenta, @Cantidad)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Fecha", DateTime.Now);
                        cmd.Parameters.AddWithValue("@IdProducto", row.Cells["IdProducto"].Value ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Producto", row.Cells["Producto"].Value ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Categoria", row.Cells["Categoria"].Value ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Marca", row.Cells["Marca"].Value ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@PrecioVenta", row.Cells[6].Value ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Cantidad", row.Cells["Cantidad"].Value ?? DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }
                    // 👇 AGREGA ESTO AQUÍ
                    string updateStock = @"UPDATE Productos 
                                   SET Cantidad = Cantidad - @Cantidad 
                                   WHERE IdProducto = @IdProducto";

                    using (SqlCommand cmdUpdate = new SqlCommand(updateStock, con))
                    {
                        cmdUpdate.Parameters.AddWithValue("@Cantidad", row.Cells["Cantidad"].Value ?? DBNull.Value);
                        cmdUpdate.Parameters.AddWithValue("@IdProducto", row.Cells["IdProducto"].Value ?? DBNull.Value);
                        cmdUpdate.ExecuteNonQuery();
                    }
                }
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (dataGridViewVentas.Rows.Count == 0)
            {
                MessageBox.Show("Agregue al menos un producto");
                return;
            }

            try
            {
                GuardarVenta();
                ExportarFacturaExcel();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void ExportarFacturaExcel()
        {
            // Configurar licencia OffPlus
            OfficeOpenXml.ExcelPackage.License.SetNonCommercialPersonal("VentasMiniMercado");

            using (var paquete = new OfficeOpenXml.ExcelPackage())
            {
                var hoja = paquete.Workbook.Worksheets.Add("Factura");

                // Encabezado
                hoja.Cells["A1"].Value = "FACTURA DE VENTA";
                hoja.Cells["A2"].Value = "Cliente: " + txtIdVenta.Text;
                hoja.Cells["A3"].Value = "Fecha: " + dateTimeFecha.Value.ToShortDateString();

                // Títulos columnas
                hoja.Cells["A5"].Value = "IdProducto";
                hoja.Cells["B5"].Value = "Producto";
                hoja.Cells["C5"].Value = "Categoria";
                hoja.Cells["D5"].Value = "Marca";
                hoja.Cells["E5"].Value = "Precio";
                hoja.Cells["F5"].Value = "Cantidad";
                hoja.Cells["G5"].Value = "Subtotal";

                // Datos
                int fila = 6;
                decimal total = 0;

                foreach (DataGridViewRow r in dataGridViewVentas.Rows)
                {
                    if (r.Cells["IdProducto"].Value == null) continue;

                    decimal precio = Convert.ToDecimal(r.Cells["PrecioVenta"].Value);
                    int cantidad = Convert.ToInt32(r.Cells["Cantidad"].Value);
                    decimal subtotal = precio * cantidad;
                    total += subtotal;

                    hoja.Cells[fila, 1].Value = r.Cells["IdProducto"].Value;
                    hoja.Cells[fila, 2].Value = r.Cells["Producto"].Value;
                    hoja.Cells[fila, 3].Value = r.Cells["Categoria"].Value;
                    hoja.Cells[fila, 4].Value = r.Cells["Marca"].Value;
                    hoja.Cells[fila, 5].Value = precio;
                    hoja.Cells[fila, 6].Value = cantidad;
                    hoja.Cells[fila, 7].Value = subtotal;
                    fila++;
                }

                // Total
                hoja.Cells[fila, 6].Value = "Total:";
                hoja.Cells[fila, 7].Value = total;

                // Guardar archivo
                SaveFileDialog dialogo = new SaveFileDialog();
                dialogo.Filter = "Excel|*.xlsx";
                dialogo.FileName = "Factura_" + txtIdVenta.Text;

                if (dialogo.ShowDialog() == DialogResult.OK)
                {
                    paquete.SaveAs(new System.IO.FileInfo(dialogo.FileName));
                    MessageBox.Show("Factura exportada correctamente");
                    dataGridViewVentas.Rows.Clear();
                    lblTotal.Text = "Total: $0";
                    LimpiarCampos();
                }
            }
        }


        private void dataGridviewBuscarVentas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dataGridviewBuscarVentas.Rows[e.RowIndex];
                txtIdVenta.Text = fila.Cells["IdProducto"].Value?.ToString();
                txtCategoria.Text = fila.Cells["Categoria"].Value?.ToString();
                txtMarca.Text = fila.Cells["Marca"].Value?.ToString();
                txtPrecioVenta.Text = fila.Cells["PrecioVenta"].Value?.ToString();
                txtCantidad.Text = fila.Cells["Cantidad"].Value?.ToString();
            }
        }

        private void FormVentas_Load(object sender, EventArgs e)
        {
            BuscarProductos();
            dateTimeFecha.Value = DateTime.Now;
            dateTimeFecha.Enabled = false;
            dataGridViewVentas.Columns.Clear();
            dataGridViewVentas.Columns.Add("IdVenta", "IdVenta");
            dataGridViewVentas.Columns.Add("Fecha", "Fecha");
            dataGridViewVentas.Columns.Add("IdProducto", "IdProducto");
            dataGridViewVentas.Columns.Add("Producto", "Producto");
            dataGridViewVentas.Columns.Add("Categoria", "Categoria");
            dataGridViewVentas.Columns.Add("Marca", "Marca");
            dataGridViewVentas.Columns.Add("PrecioVenta", "Precio Venta");
            dataGridViewVentas.Columns.Add("Cantidad", "Cantidad");

        }

        private void btnAgregarProductos_Click(object sender, EventArgs e)
        {
            if (dataGridviewBuscarVentas.CurrentRow != null)
            {
                DataGridViewRow fila = dataGridviewBuscarVentas.CurrentRow;
                AgregarProductoALista(fila);
            }
            else
            {
                MessageBox.Show("Selecciona un producto primero");
            }
        }

        private void LimpiarCampos()
        {
            txtIdVenta.Text = "";
            txtCategoria.Text = "";
            txtMarca.Text = "";
            txtPrecioVenta.Text = "";
            txtCantidad.Text = "";
        }

        private void btnSeleccionar_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            new FormHistorialVentas(dataGridViewVentas).Show();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dataGridViewVentas.CurrentRow == null || dataGridViewVentas.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Selecciona un producto para eliminar");
                return;
            }

            dataGridViewVentas.Rows.Remove(dataGridViewVentas.CurrentRow);
            ActualizarTotal();
        }

        private void btnBuscar_Click_1(object sender, EventArgs e)
        {
            BuscarProductos();
        }

        
    }
}