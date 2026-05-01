namespace VentasMiniMercado
{
    partial class FormClientes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormClientes));
            btnSeleccionar = new Button();
            btnEliminar = new Button();
            btnActualizar = new Button();
            btnGuardar = new Button();
            btnBuscar = new Button();
            txtBuscarProductos = new TextBox();
            dataGridviewClientes = new DataGridView();
            panel1 = new Panel();
            
            label4 = new Label();
            
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            idProducto = new Label();
            
            
            txtNombre = new TextBox();
            txtTelefono1 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridviewClientes).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnSeleccionar
            // 
            btnSeleccionar.BackColor = Color.CadetBlue;
            btnSeleccionar.FlatAppearance.BorderColor = Color.Teal;
            btnSeleccionar.FlatAppearance.BorderSize = 2;
            btnSeleccionar.FlatStyle = FlatStyle.Flat;
            btnSeleccionar.Image = (Image)resources.GetObject("btnSeleccionar.Image");
            btnSeleccionar.ImageAlign = ContentAlignment.MiddleRight;
            btnSeleccionar.Location = new Point(672, 416);
            btnSeleccionar.Name = "btnSeleccionar";
            btnSeleccionar.Size = new Size(105, 31);
            btnSeleccionar.TabIndex = 15;
            btnSeleccionar.Text = "Seleccionar";
            btnSeleccionar.UseVisualStyleBackColor = false;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.CadetBlue;
            btnEliminar.FlatAppearance.BorderColor = Color.Teal;
            btnEliminar.FlatAppearance.BorderSize = 2;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Image = (Image)resources.GetObject("btnEliminar.Image");
            btnEliminar.ImageAlign = ContentAlignment.MiddleRight;
            btnEliminar.Location = new Point(427, 416);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(80, 31);
            btnEliminar.TabIndex = 14;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.CadetBlue;
            btnActualizar.FlatAppearance.BorderColor = Color.Teal;
            btnActualizar.FlatAppearance.BorderSize = 2;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Image = (Image)resources.GetObject("btnActualizar.Image");
            btnActualizar.ImageAlign = ContentAlignment.MiddleRight;
            btnActualizar.Location = new Point(322, 416);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(87, 31);
            btnActualizar.TabIndex = 13;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.CadetBlue;
            btnGuardar.FlatAppearance.BorderColor = Color.Teal;
            btnGuardar.FlatAppearance.BorderSize = 2;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Image = (Image)resources.GetObject("btnGuardar.Image");
            btnGuardar.ImageAlign = ContentAlignment.MiddleRight;
            btnGuardar.Location = new Point(226, 416);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(80, 31);
            btnGuardar.TabIndex = 12;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.CadetBlue;
            btnBuscar.FlatAppearance.BorderColor = Color.Teal;
            btnBuscar.FlatAppearance.BorderSize = 2;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.Image = (Image)resources.GetObject("btnBuscar.Image");
            btnBuscar.ImageAlign = ContentAlignment.MiddleRight;
            btnBuscar.Location = new Point(702, 12);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 31);
            btnBuscar.TabIndex = 11;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            // 
            // txtBuscarProductos
            // 
            txtBuscarProductos.Location = new Point(236, 17);
            txtBuscarProductos.Name = "txtBuscarProductos";
            txtBuscarProductos.Size = new Size(460, 23);
            txtBuscarProductos.TabIndex = 10;
            // 
            // dataGridviewClientes
            // 
            dataGridviewClientes.BackgroundColor = Color.Teal;
            dataGridviewClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridviewClientes.Location = new Point(226, 51);
            dataGridviewClientes.Name = "dataGridviewClientes";
            dataGridviewClientes.RowTemplate.Height = 25;
            dataGridviewClientes.Size = new Size(551, 347);
            dataGridviewClientes.TabIndex = 9;
            // 
            // panel1
            // 
            panel1.BackColor = Color.CadetBlue;
            panel1.Controls.Add(txtTelefono1);
            
            panel1.Controls.Add(label4);
            
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(idProducto);
            
            
            panel1.Controls.Add(txtNombre);
            panel1.Location = new Point(2, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(200, 463);
            panel1.TabIndex = 8;
            // 
            // txtDireccion
            // 
            
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(0, 239);
            label4.Name = "label4";
            label4.Size = new Size(57, 15);
            label4.TabIndex = 12;
            label4.Text = "Direccion";
            // 
            // txtTelefono
            // 
            
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(0, 195);
            label3.Name = "label3";
            label3.Size = new Size(53, 15);
            label3.TabIndex = 10;
            label3.Text = "Telefono";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(0, 109);
            label2.Name = "label2";
            label2.Size = new Size(51, 15);
            label2.TabIndex = 9;
            label2.Text = "Apellido";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 155);
            label1.Name = "label1";
            label1.Size = new Size(44, 15);
            label1.TabIndex = 8;
            label1.Text = "Cedula";
            // 
            // idProducto
            // 
            idProducto.AutoSize = true;
            idProducto.Location = new Point(3, 68);
            idProducto.Name = "idProducto";
            idProducto.Size = new Size(51, 15);
            idProducto.TabIndex = 7;
            idProducto.Text = "Nombre";
            // 
            // txtCedula
            // 
           
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(85, 68);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(103, 23);
            txtNombre.TabIndex = 4;
            // 
            // txtTelefono1
            // 
            txtTelefono1.Location = new Point(85, 195);
            txtTelefono1.Name = "txtTelefono1";
            txtTelefono1.Size = new Size(103, 23);
            txtTelefono1.TabIndex = 14;
            // 
            // FormClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 64, 64);
            ClientSize = new Size(800, 487);
            Controls.Add(btnSeleccionar);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnGuardar);
            Controls.Add(btnBuscar);
            Controls.Add(txtBuscarProductos);
            Controls.Add(dataGridviewClientes);
            Controls.Add(panel1);
            ForeColor = SystemColors.ControlText;
            Name = "FormClientes";
            Text = "FormClientes";
            ((System.ComponentModel.ISupportInitialize)dataGridviewClientes).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSeleccionar;
        private Button btnEliminar;
        private Button btnActualizar;
        private Button btnGuardar;
        private Button btnBuscar;
        private TextBox txtBuscarProductos;
        private DataGridView dataGridviewClientes;
        private Panel panel1;
        private TextBox txtPrecioVenta;
        private TextBox txtPrecioCompra;
        private Label label6;
        private Label label5;
        private TextBox txtCantidad;
        private Label label4;
        private TextBox txtPrecio;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label idProducto;
        private TextBox txtMarca;
        private TextBox txtCategoria;
        private TextBox txtNombre;
        private TextBox txtTelefono1;
    }
}