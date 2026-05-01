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
    public partial class FormUsuarios : Form
    {
        public FormUsuarios()
        {
            InitializeComponent();
        }
        private string conexion = "Server=.\\SQLEXPRESS;Database=VentasMiniMercado;Integrated Security=True;TrustServerCertificate=True;";

        // ✅ CAMBIO: ahora retorna el Rol en vez de bool
        private string ValidarUsuario(string usuario, string contrasena)
        {
            using (SqlConnection con = new SqlConnection(conexion))
            {
                string query = @"SELECT Rol FROM Usuarios 
                             WHERE Usuario = @usuario AND Contrasena = @contrasena";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@usuario", usuario);
                    cmd.Parameters.AddWithValue("@contrasena", contrasena);

                    try
                    {
                        con.Open();
                        object resultado = cmd.ExecuteScalar();
                        return resultado != null ? resultado.ToString() : null;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message, "Error",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return null;
                    }
                }
            }
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUsuario.Text) || string.IsNullOrEmpty(txtContrasena.Text))
            {
                MessageBox.Show("Ingresa usuario y contraseña.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ✅ CAMBIO: recibe el rol y lo pasa al MenuPrincipal
            string rol = ValidarUsuario(txtUsuario.Text, txtContrasena.Text);

            if (rol != null)
            {
                MenuPrincipal menu = new MenuPrincipal(rol); // ✅ pasa el rol
                menu.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            FormRegistrar formRegistrar = new FormRegistrar();
            formRegistrar.Show();
        }
    }
}
