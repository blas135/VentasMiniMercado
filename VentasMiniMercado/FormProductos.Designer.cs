namespace VentasMiniMercado
{
    partial class FormProductos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormProductos));
            panel1 = new Panel();
            label7 = new Label();
            comboBoxCategoria = new ComboBox();
            txtmarca = new TextBox();
            txtPrecioCompra = new TextBox();
            txtPrecioVenta = new TextBox();
            txtCantidad = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label2 = new Label();
            label1 = new Label();
            idVenta = new Label();
            txtProducto1 = new TextBox();
            txtIdProducto = new TextBox();
            btnSeleccionar = new Button();
            btnEliminar = new Button();
            btnActualizar = new Button();
            btnGuardar = new Button();
            btnBuscarProductos = new Button();
            txtBuscarProductos = new TextBox();
            dataGridviewProductos = new DataGridView();
            label8 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridviewProductos).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.CadetBlue;
            panel1.Controls.Add(label7);
            panel1.Controls.Add(comboBoxCategoria);
            panel1.Controls.Add(txtmarca);
            panel1.Controls.Add(txtPrecioCompra);
            panel1.Controls.Add(txtPrecioVenta);
            panel1.Controls.Add(txtCantidad);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(idVenta);
            panel1.Controls.Add(txtProducto1);
            panel1.Controls.Add(txtIdProducto);
            panel1.Location = new Point(0, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(200, 465);
            panel1.TabIndex = 19;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(2, 159);
            label7.Name = "label7";
            label7.Size = new Size(56, 15);
            label7.TabIndex = 21;
            label7.Text = "Producto";
            // 
            // comboBoxCategoria
            // 
            comboBoxCategoria.FormattingEnabled = true;
            comboBoxCategoria.Items.AddRange(new object[] { "Lácteos", "Carnes", "Frutas y Verduras", "Panadería", "Bebidas", "Aseo", "Granos y Cereales", "Snacks y Dulces", "Congelados", "Enlatados" });
            comboBoxCategoria.Location = new Point(81, 97);
            comboBoxCategoria.Name = "comboBoxCategoria";
            comboBoxCategoria.Size = new Size(121, 23);
            comboBoxCategoria.TabIndex = 20;
            // 
            // txtmarca
            // 
            txtmarca.Location = new Point(84, 126);
            txtmarca.Name = "txtmarca";
            txtmarca.Size = new Size(100, 23);
            txtmarca.TabIndex = 19;
            // 
            // txtPrecioCompra
            // 
            txtPrecioCompra.Location = new Point(84, 273);
            txtPrecioCompra.Name = "txtPrecioCompra";
            txtPrecioCompra.Size = new Size(100, 23);
            txtPrecioCompra.TabIndex = 18;
            // 
            // txtPrecioVenta
            // 
            txtPrecioVenta.Location = new Point(84, 236);
            txtPrecioVenta.Name = "txtPrecioVenta";
            txtPrecioVenta.Size = new Size(103, 23);
            txtPrecioVenta.TabIndex = 17;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(84, 197);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(103, 23);
            txtCantidad.TabIndex = 16;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(-5, 276);
            label6.Name = "label6";
            label6.Size = new Size(86, 15);
            label6.TabIndex = 15;
            label6.Text = "Precio Compra";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(1, 244);
            label5.Name = "label5";
            label5.Size = new Size(72, 15);
            label5.TabIndex = 14;
            label5.Text = "Precio Venta";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(-5, 197);
            label4.Name = "label4";
            label4.Size = new Size(55, 15);
            label4.TabIndex = 12;
            label4.Text = "Cantidad";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(0, 97);
            label2.Name = "label2";
            label2.Size = new Size(58, 15);
            label2.TabIndex = 9;
            label2.Text = "Categoria";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 126);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 8;
            label1.Text = "Marca";
            // 
            // idVenta
            // 
            idVenta.AutoSize = true;
            idVenta.Location = new Point(3, 68);
            idVenta.Name = "idVenta";
            idVenta.Size = new Size(66, 15);
            idVenta.TabIndex = 7;
            idVenta.Text = "IdProducto";
            // 
            // txtProducto1
            // 
            txtProducto1.Location = new Point(84, 159);
            txtProducto1.Name = "txtProducto1";
            txtProducto1.Size = new Size(103, 23);
            txtProducto1.TabIndex = 6;
            // 
            // txtIdProducto
            // 
            txtIdProducto.Location = new Point(85, 65);
            txtIdProducto.Name = "txtIdProducto";
            txtIdProducto.Size = new Size(103, 23);
            txtIdProducto.TabIndex = 4;
            // 
            // btnSeleccionar
            // 
            btnSeleccionar.BackColor = Color.CadetBlue;
            btnSeleccionar.FlatAppearance.BorderColor = Color.Teal;
            btnSeleccionar.FlatAppearance.BorderSize = 2;
            btnSeleccionar.FlatStyle = FlatStyle.Flat;
            btnSeleccionar.Image = (Image)resources.GetObject("btnSeleccionar.Image");
            btnSeleccionar.ImageAlign = ContentAlignment.MiddleRight;
            btnSeleccionar.Location = new Point(683, 435);
            btnSeleccionar.Name = "btnSeleccionar";
            btnSeleccionar.Size = new Size(105, 31);
            btnSeleccionar.TabIndex = 29;
            btnSeleccionar.Text = "Seleccionar";
            btnSeleccionar.UseVisualStyleBackColor = false;
            btnSeleccionar.Click += btnSeleccionar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.CadetBlue;
            btnEliminar.FlatAppearance.BorderColor = Color.Teal;
            btnEliminar.FlatAppearance.BorderSize = 2;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Image = (Image)resources.GetObject("btnEliminar.Image");
            btnEliminar.ImageAlign = ContentAlignment.MiddleRight;
            btnEliminar.Location = new Point(500, 435);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(121, 31);
            btnEliminar.TabIndex = 28;
            btnEliminar.Text = "Eliminar ";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click_1;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.CadetBlue;
            btnActualizar.FlatAppearance.BorderColor = Color.Teal;
            btnActualizar.FlatAppearance.BorderSize = 2;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Image = (Image)resources.GetObject("btnActualizar.Image");
            btnActualizar.ImageAlign = ContentAlignment.MiddleRight;
            btnActualizar.Location = new Point(325, 435);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(105, 31);
            btnActualizar.TabIndex = 27;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click_1;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.CadetBlue;
            btnGuardar.FlatAppearance.BorderColor = Color.Teal;
            btnGuardar.FlatAppearance.BorderSize = 2;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Image = (Image)resources.GetObject("btnGuardar.Image");
            btnGuardar.ImageAlign = ContentAlignment.MiddleRight;
            btnGuardar.Location = new Point(226, 435);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(80, 31);
            btnGuardar.TabIndex = 26;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnBuscarProductos
            // 
            btnBuscarProductos.BackColor = Color.CadetBlue;
            btnBuscarProductos.FlatAppearance.BorderColor = Color.Teal;
            btnBuscarProductos.FlatAppearance.BorderSize = 2;
            btnBuscarProductos.FlatStyle = FlatStyle.Flat;
            btnBuscarProductos.Image = (Image)resources.GetObject("btnBuscarProductos.Image");
            btnBuscarProductos.ImageAlign = ContentAlignment.MiddleRight;
            btnBuscarProductos.Location = new Point(713, 58);
            btnBuscarProductos.Name = "btnBuscarProductos";
            btnBuscarProductos.Size = new Size(75, 31);
            btnBuscarProductos.TabIndex = 32;
            btnBuscarProductos.Text = "Buscar";
            btnBuscarProductos.UseVisualStyleBackColor = false;
            btnBuscarProductos.Click += btnBuscarProductos_Click;
            // 
            // txtBuscarProductos
            // 
            txtBuscarProductos.Location = new Point(247, 63);
            txtBuscarProductos.Name = "txtBuscarProductos";
            txtBuscarProductos.Size = new Size(460, 23);
            txtBuscarProductos.TabIndex = 31;
            // 
            // dataGridviewProductos
            // 
            dataGridviewProductos.BackgroundColor = Color.Teal;
            dataGridviewProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridviewProductos.Location = new Point(237, 97);
            dataGridviewProductos.Name = "dataGridviewProductos";
            dataGridviewProductos.Size = new Size(551, 318);
            dataGridviewProductos.TabIndex = 30;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Arial Rounded MT Bold", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.CadetBlue;
            label8.Location = new Point(389, 20);
            label8.Name = "label8";
            label8.Size = new Size(308, 24);
            label8.TabIndex = 33;
            label8.Text = "Registre Productos Entrantes";
            // 
            // FormProductos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 64, 64);
            ClientSize = new Size(800, 480);
            Controls.Add(label8);
            Controls.Add(btnBuscarProductos);
            Controls.Add(txtBuscarProductos);
            Controls.Add(dataGridviewProductos);
            Controls.Add(btnSeleccionar);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnGuardar);
            Controls.Add(panel1);
            Name = "FormProductos";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridviewProductos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private DateTimePicker dateTimePicker1;
        private TextBox txtPrecioVenta;
        private TextBox txtCantidad;
        private Label label6;
        private Label label5;
        private Label label4;
        private TextBox txtProducto;
        private Label label2;
        private Label label1;
        private Label idVenta;
        private TextBox txtProducto1;
        private TextBox txtIdProducto;
        private Button btnSeleccionar;
        private Button btnEliminar;
        private Button btnActualizar;
        private Button btnGuardar;
        private Button btnBuscarProductos;
        private TextBox txtBuscarProductos;
        private DataGridView dataGridviewProductos;
        private TextBox txtPrecioCompra;
        private TextBox txtmarca;
        private ComboBox comboBox1;
        private Label label7;
        private ComboBox comboBoxCategoria;
        private Label label8;
    }
}