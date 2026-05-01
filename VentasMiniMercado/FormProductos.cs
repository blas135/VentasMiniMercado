using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Data;

namespace VentasMiniMercado
{
    public partial class FormProductos : Form
    {
        public FormProductos()
        {
            InitializeComponent();
            CargarCategorias();
            CargarProductos();
        }

        public class Conexion
        {
            public static SqlConnection ObtenerConexion()
            {
                string cadena = "Server=.\\SQLEXPRESS;Database=VentasMiniMercado;Trusted_Connection=True;TrustServerCertificate=True;";
                return new SqlConnection(cadena);
            }
        }

        private void CargarCategorias()
        {
            comboBoxCategoria.Items.Clear();
            comboBoxCategoria.Items.Add("Lácteos");
            comboBoxCategoria.Items.Add("Carnes");
            comboBoxCategoria.Items.Add("Frutas y Verduras");
            comboBoxCategoria.Items.Add("Panadería");
            comboBoxCategoria.Items.Add("Bebidas");
            comboBoxCategoria.Items.Add("Aseo");
            comboBoxCategoria.Items.Add("Granos y Cereales");
            comboBoxCategoria.Items.Add("Snacks y Dulces");
            comboBoxCategoria.Items.Add("Congelados");
            comboBoxCategoria.Items.Add("Enlatados");
            comboBoxCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void CargarProductos()
        {
            try
            {
                SqlConnection con = Conexion.ObtenerConexion();
                con.Open();
                string query = "SELECT * FROM Productos";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridviewProductos.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar: " + ex.Message);
            }
        }
        private void EliminarProducto()
        {
            if (dataGridviewProductos.CurrentRow == null || dataGridviewProductos.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Selecciona un producto para eliminar");
                return;
            }

            int idProducto = Convert.ToInt32(dataGridviewProductos.CurrentRow.Cells["IdProducto"].Value);
            string producto = dataGridviewProductos.CurrentRow.Cells["Producto"].Value.ToString();

            DialogResult confirm = MessageBox.Show($"¿Eliminar el producto '{producto}'?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    string connectionString = "Server=.\\SQLEXPRESS;Database=VentasMiniMercado;Trusted_Connection=True;TrustServerCertificate=True;";

                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        string query = "DELETE FROM Productos WHERE IdProducto = @IdProducto";

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@IdProducto", idProducto);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Producto eliminado correctamente ✅");
                    CargarProductos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void SeleccionarProducto()
        {
            if (dataGridviewProductos.CurrentRow == null || dataGridviewProductos.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Selecciona un producto");
                return;
            }

            DataGridViewRow fila = dataGridviewProductos.CurrentRow;

            txtProducto1.Text = fila.Cells["Producto"].Value?.ToString();
            txtmarca.Text = fila.Cells["Marca"].Value?.ToString();
            txtCantidad.Text = fila.Cells["Cantidad"].Value?.ToString();
            txtPrecioVenta.Text = fila.Cells["PrecioVenta"].Value?.ToString();
            txtPrecioCompra.Text = fila.Cells["PrecioCompra"].Value?.ToString();
            comboBoxCategoria.Text = fila.Cells["Categoria"].Value?.ToString();
        }
        private void ActualizarProducto()
        {
            if (dataGridviewProductos.CurrentRow == null || dataGridviewProductos.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Selecciona un producto para actualizar");
                return;
            }

            try
            {
                int idProducto = Convert.ToInt32(dataGridviewProductos.CurrentRow.Cells["IdProducto"].Value);

                string connectionString = "Server=.\\SQLEXPRESS;Database=VentasMiniMercado;Trusted_Connection=True;TrustServerCertificate=True;";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = @"UPDATE Productos SET 
                            Producto = @Producto,
                            PrecioVenta = @PrecioVenta,
                            PrecioCompra = @PrecioCompra,
                            Cantidad = @Cantidad
                            WHERE IdProducto = @IdProducto";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Producto", txtProducto1.Text);
                        cmd.Parameters.AddWithValue("@PrecioVenta", decimal.Parse(txtPrecioVenta.Text));
                        cmd.Parameters.AddWithValue("@PrecioCompra", decimal.Parse(txtPrecioCompra.Text));
                        cmd.Parameters.AddWithValue("@Cantidad", txtCantidad.Text);
                        cmd.Parameters.AddWithValue("@IdProducto", idProducto);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Producto actualizado correctamente ✅");
                CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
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
                    string query = @"SELECT IdProducto, Producto, Categoria, Marca, PrecioVenta, Cantidad 
                            FROM Productos 
                            WHERE Producto LIKE @Buscar
                            OR IdProducto LIKE @Buscar
                            OR Categoria LIKE @Buscar 
                            OR Marca LIKE @Buscar";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Buscar", "%" + txtBuscarProductos.Text + "%");

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dataGridviewProductos.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message);
            }
        }
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (comboBoxCategoria.SelectedItem == null)
            {
                MessageBox.Show("Seleccione una categoría");
                return;
            }
            try
            {
                SqlConnection con = Conexion.ObtenerConexion();
                con.Open();
                string query = "INSERT INTO Productos (Categoria, Marca, Producto, Cantidad, PrecioVenta, PrecioCompra) " +
                               "VALUES (@Categoria, @Marca, @Producto, @Cantidad, @PrecioVenta, @PrecioCompra)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Categoria", comboBoxCategoria.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@Marca", txtmarca.Text);
                cmd.Parameters.AddWithValue("@Producto", txtProducto1.Text);
                cmd.Parameters.AddWithValue("@Cantidad", int.Parse(txtCantidad.Text));
                cmd.Parameters.AddWithValue("@PrecioVenta", decimal.Parse(txtPrecioVenta.Text));
                cmd.Parameters.AddWithValue("@PrecioCompra", decimal.Parse(txtPrecioCompra.Text));
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Producto guardado correctamente");
                LimpiarCampos();
                CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtIdProducto.Text))
            {
                MessageBox.Show("Seleccione un producto para actualizar");
                return;
            }
            if (comboBoxCategoria.SelectedItem == null)
            {
                MessageBox.Show("Seleccione una categoría");
                return;
            }
            try
            {
                SqlConnection con = Conexion.ObtenerConexion();
                con.Open();
                string query = "UPDATE Productos SET Categoria=@Categoria, Marca=@Marca, Producto=@Producto, " +
                               "Cantidad=@Cantidad, PrecioVenta=@PrecioVenta, PrecioCompra=@PrecioCompra " +
                               "WHERE IdProducto=@IdProducto";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@IdProducto", int.Parse(txtIdProducto.Text));
                cmd.Parameters.AddWithValue("@Categoria", comboBoxCategoria.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@Marca", txtmarca.Text);
                cmd.Parameters.AddWithValue("@Producto", txtProducto1.Text);
                cmd.Parameters.AddWithValue("@Cantidad", int.Parse(txtCantidad.Text));
                cmd.Parameters.AddWithValue("@PrecioVenta", decimal.Parse(txtPrecioVenta.Text));
                cmd.Parameters.AddWithValue("@PrecioCompra", decimal.Parse(txtPrecioCompra.Text));
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Producto actualizado correctamente");
                LimpiarCampos();
                CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtIdProducto.Text))
            {
                MessageBox.Show("Seleccione un producto para eliminar");
                return;
            }
            DialogResult confirm = MessageBox.Show("¿Está seguro de eliminar este producto?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    SqlConnection con = Conexion.ObtenerConexion();
                    con.Open();
                    string query = "DELETE FROM Productos WHERE IdProducto=@IdProducto";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@IdProducto", int.Parse(txtIdProducto.Text));
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Producto eliminado correctamente");
                    LimpiarCampos();
                    CargarProductos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message);
                }
            }
        }


        private void dataGridviewProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dataGridviewProductos.Rows[e.RowIndex];
                txtIdProducto.Text = fila.Cells["IdProducto"].Value?.ToString();
                comboBoxCategoria.SelectedItem = fila.Cells["Categoria"].Value?.ToString();
                txtmarca.Text = fila.Cells["Marca"].Value?.ToString();
                txtProducto1.Text = fila.Cells["Producto"].Value?.ToString();
                txtCantidad.Text = fila.Cells["Cantidad"].Value?.ToString();
                txtPrecioVenta.Text = fila.Cells["PrecioVenta"].Value?.ToString();
                txtPrecioCompra.Text = fila.Cells["PrecioCompra"].Value?.ToString();
            }
        }

        private void LimpiarCampos()
        {
            txtIdProducto.Text = "";
            comboBoxCategoria.SelectedIndex = -1;
            txtmarca.Text = "";
            txtProducto1.Text = "";
            txtCantidad.Text = "";
            txtPrecioVenta.Text = "";
            txtPrecioCompra.Text = "";
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            EliminarProducto();
        }

        private void btnSeleccionar_Click(object sender, EventArgs e)
        {
            SeleccionarProducto();
        }

        private void btnActualizar_Click_1(object sender, EventArgs e)
        {
            ActualizarProducto();
        }

        private void btnBuscarProductos_Click(object sender, EventArgs e)
        {
            BuscarProductos();
        }
    }
}