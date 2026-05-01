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
using static VentasMiniMercado.FormProductos;

namespace VentasMiniMercado
{
    public partial class FormRegistrar : Form
    {
        public FormRegistrar()
        {
            InitializeComponent();
        }
        private string conexion = "Server=.\\SQLEXPRESS;Database=VentasMiniMercado;Integrated Security=True;TrustServerCertificate=True;";

        // Método para registrar usuario
        private bool RegistrarUsuario(string nombre, string usuario, string contrasena)
        {
            using (SqlConnection con = new SqlConnection(conexion))
            {
                string query = @"INSERT INTO Usuarios (Nombre, Usuario, Contrasena, Rol) 
                             VALUES (@nombre, @usuario, @contrasena, 'Normal')";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@usuario", usuario);
                    cmd.Parameters.AddWithValue("@contrasena", contrasena);

                    try
                    {
                        con.Open();
                        cmd.ExecuteNonQuery();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message, "Error",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
            }
        }
        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // Validar que las contraseñas coincidan
            if (txtContrasena.Text != txtRepetirContrasena.Text)
            {
                MessageBox.Show("Las contraseñas no coinciden.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Llamar al método de registro
            if (RegistrarUsuario(txtNombre.Text, txtUsuario.Text, txtContrasena.Text))
            {
                MessageBox.Show("¡Usuario registrado correctamente!", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }
    }
}
