namespace VentasMiniMercado
{
    partial class FormVentas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormVentas));
            dataGridViewVentas = new DataGridView();
            sdds = new Panel();
            lblTotal = new Label();
            btnSeleccionar = new Button();
            btnEliminar = new Button();
            btnAgregarProductos = new Button();
            btnGuardar = new Button();
            btnBuscar = new Button();
            txtBuscarProductos = new TextBox();
            dataGridviewBuscarVentas = new DataGridView();
            panel1 = new Panel();
            txtMarca = new TextBox();
            label1 = new Label();
            txtCategoria = new TextBox();
            label7 = new Label();
            dateTimeFecha = new DateTimePicker();
            txtsubtotal = new TextBox();
            txtPrecioVenta = new TextBox();
            label6 = new Label();
            label5 = new Label();
            txtCantidad = new TextBox();
            label4 = new Label();
            txtProducto = new TextBox();
            label3 = new Label();
            label2 = new Label();
            idVenta = new Label();
            txtIdVenta = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridViewVentas).BeginInit();
            sdds.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridviewBuscarVentas).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewVentas
            // 
            dataGridViewVentas.BackgroundColor = Color.Teal;
            dataGridViewVentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewVentas.Location = new Point(258, 218);
            dataGridViewVentas.Name = "dataGridViewVentas";
            dataGridViewVentas.Size = new Size(551, 206);
            dataGridViewVentas.TabIndex = 27;
            // 
            // sdds
            // 
            sdds.BackColor = Color.Teal;
            sdds.Controls.Add(lblTotal);
            sdds.Location = new Point(258, 436);
            sdds.Name = "sdds";
            sdds.Size = new Size(551, 44);
            sdds.TabIndex = 26;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Wide Latin", 12F, FontStyle.Bold);
            lblTotal.Location = new Point(3, 13);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(138, 19);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "Total: $0";
            // 
            // btnSeleccionar
            // 
            btnSeleccionar.BackColor = Color.CadetBlue;
            btnSeleccionar.FlatAppearance.BorderColor = Color.Teal;
            btnSeleccionar.FlatAppearance.BorderSize = 2;
            btnSeleccionar.FlatStyle = FlatStyle.Flat;
            btnSeleccionar.Image = (Image)resources.GetObject("btnSeleccionar.Image");
            btnSeleccionar.ImageAlign = ContentAlignment.MiddleRight;
            btnSeleccionar.Location = new Point(704, 500);
            btnSeleccionar.Name = "btnSeleccionar";
            btnSeleccionar.Size = new Size(105, 31);
            btnSeleccionar.TabIndex = 25;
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
            btnEliminar.Location = new Point(514, 500);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(136, 31);
            btnEliminar.TabIndex = 24;
            btnEliminar.Text = "Eliminar Producto";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnAgregarProductos
            // 
            btnAgregarProductos.BackColor = Color.CadetBlue;
            btnAgregarProductos.FlatAppearance.BorderColor = Color.Teal;
            btnAgregarProductos.FlatAppearance.BorderSize = 2;
            btnAgregarProductos.FlatStyle = FlatStyle.Flat;
            btnAgregarProductos.Image = (Image)resources.GetObject("btnAgregarProductos.Image");
            btnAgregarProductos.ImageAlign = ContentAlignment.MiddleRight;
            btnAgregarProductos.Location = new Point(355, 500);
            btnAgregarProductos.Name = "btnAgregarProductos";
            btnAgregarProductos.Size = new Size(144, 31);
            btnAgregarProductos.TabIndex = 23;
            btnAgregarProductos.Text = "Agregar Producto";
            btnAgregarProductos.UseVisualStyleBackColor = false;
            btnAgregarProductos.Click += btnAgregarProductos_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.CadetBlue;
            btnGuardar.FlatAppearance.BorderColor = Color.Teal;
            btnGuardar.FlatAppearance.BorderSize = 2;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Image = (Image)resources.GetObject("btnGuardar.Image");
            btnGuardar.ImageAlign = ContentAlignment.MiddleRight;
            btnGuardar.Location = new Point(258, 500);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(80, 31);
            btnGuardar.TabIndex = 22;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += BtnGuardar_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.CadetBlue;
            btnBuscar.FlatAppearance.BorderColor = Color.Teal;
            btnBuscar.FlatAppearance.BorderSize = 2;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.Image = (Image)resources.GetObject("btnBuscar.Image");
            btnBuscar.ImageAlign = ContentAlignment.MiddleRight;
            btnBuscar.Location = new Point(734, 41);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 31);
            btnBuscar.TabIndex = 21;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click_1;
            // 
            // txtBuscarProductos
            // 
            txtBuscarProductos.Location = new Point(268, 46);
            txtBuscarProductos.Name = "txtBuscarProductos";
            txtBuscarProductos.Size = new Size(460, 23);
            txtBuscarProductos.TabIndex = 20;
            // 
            // dataGridviewBuscarVentas
            // 
            dataGridviewBuscarVentas.BackgroundColor = Color.Teal;
            dataGridviewBuscarVentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridviewBuscarVentas.Location = new Point(258, 80);
            dataGridviewBuscarVentas.Name = "dataGridviewBuscarVentas";
            dataGridviewBuscarVentas.Size = new Size(551, 132);
            dataGridviewBuscarVentas.TabIndex = 19;
            dataGridviewBuscarVentas.CellClick += dataGridviewBuscarVentas_CellClick;
            // 
            // panel1
            // 
            panel1.BackColor = Color.CadetBlue;
            panel1.Controls.Add(txtMarca);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtCategoria);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(dateTimeFecha);
            panel1.Controls.Add(txtsubtotal);
            panel1.Controls.Add(txtPrecioVenta);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(txtCantidad);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(txtProducto);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(idVenta);
            panel1.Controls.Add(txtIdVenta);
            panel1.Location = new Point(8, -2);
            panel1.Name = "panel1";
            panel1.Size = new Size(200, 490);
            panel1.TabIndex = 18;
            // 
            // txtMarca
            // 
            txtMarca.Location = new Point(85, 161);
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new Size(103, 23);
            txtMarca.TabIndex = 21;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 161);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 20;
            label1.Text = "Marca";
            // 
            // txtCategoria
            // 
            txtCategoria.Location = new Point(85, 131);
            txtCategoria.Name = "txtCategoria";
            txtCategoria.Size = new Size(103, 23);
            txtCategoria.TabIndex = 19;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(3, 134);
            label7.Name = "label7";
            label7.Size = new Size(58, 15);
            label7.TabIndex = 18;
            label7.Text = "Categoria";
            // 
            // dateTimeFecha
            // 
            dateTimeFecha.Location = new Point(63, 94);
            dateTimeFecha.Name = "dateTimeFecha";
            dateTimeFecha.Size = new Size(125, 23);
            dateTimeFecha.TabIndex = 16;
    
            // 
            // txtsubtotal
            // 
            txtsubtotal.Location = new Point(85, 279);
            txtsubtotal.Name = "txtsubtotal";
            txtsubtotal.Size = new Size(103, 23);
            txtsubtotal.TabIndex = 17;
            // 
            // txtPrecioVenta
            // 
            txtPrecioVenta.Location = new Point(85, 250);
            txtPrecioVenta.Name = "txtPrecioVenta";
            txtPrecioVenta.Size = new Size(103, 23);
            txtPrecioVenta.TabIndex = 16;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(-3, 253);
            label6.Name = "label6";
            label6.Size = new Size(43, 15);
            label6.TabIndex = 15;
            label6.Text = "Precio ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(0, 282);
            label5.Name = "label5";
            label5.Size = new Size(50, 15);
            label5.TabIndex = 14;
            label5.Text = "subtotal";
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(85, 221);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(103, 23);
            txtCantidad.TabIndex = 13;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(3, 221);
            label4.Name = "label4";
            label4.Size = new Size(55, 15);
            label4.TabIndex = 12;
            label4.Text = "Cantidad";
            // 
            // txtProducto
            // 
            txtProducto.Location = new Point(85, 191);
            txtProducto.Name = "txtProducto";
            txtProducto.Size = new Size(103, 23);
            txtProducto.TabIndex = 11;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(3, 194);
            label3.Name = "label3";
            label3.Size = new Size(56, 15);
            label3.TabIndex = 10;
            label3.Text = "Producto";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(0, 97);
            label2.Name = "label2";
            label2.Size = new Size(38, 15);
            label2.TabIndex = 9;
            label2.Text = "Fecha";
            // 
            // idVenta
            // 
            idVenta.AutoSize = true;
            idVenta.Location = new Point(3, 68);
            idVenta.Name = "idVenta";
            idVenta.Size = new Size(46, 15);
            idVenta.TabIndex = 7;
            idVenta.Text = "IdVenta";
            // 
            // txtIdVenta
            // 
            txtIdVenta.Location = new Point(85, 65);
            txtIdVenta.Name = "txtIdVenta";
            txtIdVenta.Size = new Size(103, 23);
            txtIdVenta.TabIndex = 4;
            // 
            // FormVentas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 64, 64);
            ClientSize = new Size(821, 537);
            Controls.Add(dataGridViewVentas);
            Controls.Add(sdds);
            Controls.Add(btnSeleccionar);
            Controls.Add(btnEliminar);
            Controls.Add(btnAgregarProductos);
            Controls.Add(btnGuardar);
            Controls.Add(btnBuscar);
            Controls.Add(txtBuscarProductos);
            Controls.Add(dataGridviewBuscarVentas);
            Controls.Add(panel1);
            Name = "FormVentas";
            Text = "Form1";
            Load += FormVentas_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewVentas).EndInit();
            sdds.ResumeLayout(false);
            sdds.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridviewBuscarVentas).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewVentas;
        private Panel sdds;
        private Label lblTotal;
        private Button btnSeleccionar;
        private Button btnEliminar;
        private Button btnAgregarProductos;
        private Button btnGuardar;
        private Button btnBuscar;
        private TextBox txtBuscarProductos;
        private DataGridView dataGridviewBuscarVentas;
        private Panel panel1;
        private DateTimePicker dateTimeFecha;
        private TextBox txtsubtotal;
        private TextBox txtPrecioVenta;
        private Label label6;
        private Label label5;
        private TextBox txtCantidad;
        private Label label4;
        private TextBox txtProducto;
        private Label label3;
        private Label label2;
        private Label idVenta;
        private TextBox txtIdVenta;
        private TextBox txtMarca;
        private Label label1;
        private TextBox txtCategoria;
        private Label label7;
    }
}