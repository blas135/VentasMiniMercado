namespace VentasMiniMercado
{
    partial class FormRegistrar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRegistrar));
            txtNombre = new TextBox();
            txtUsuario = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtContrasena = new TextBox();
            label4 = new Label();
            txtRepetirContrasena = new TextBox();
            btnRegistrar = new Button();
            SuspendLayout();
            // 
            // txtNombre
            // 
            txtNombre.BackColor = Color.Teal;
            txtNombre.Location = new Point(145, 90);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(100, 23);
            txtNombre.TabIndex = 0;
            // 
            // txtUsuario
            // 
            txtUsuario.BackColor = Color.Teal;
            txtUsuario.Location = new Point(145, 133);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(100, 23);
            txtUsuario.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Wide Latin", 9F);
            label1.ForeColor = Color.Teal;
            label1.Location = new Point(23, 93);
            label1.Name = "label1";
            label1.Size = new Size(90, 15);
            label1.TabIndex = 2;
            label1.Text = "Nombre";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Wide Latin", 9F);
            label2.ForeColor = Color.Teal;
            label2.Location = new Point(23, 136);
            label2.Name = "label2";
            label2.Size = new Size(90, 15);
            label2.TabIndex = 3;
            label2.Text = "Usuario";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Wide Latin", 9F);
            label3.ForeColor = Color.Teal;
            label3.Location = new Point(-1, 179);
            label3.Name = "label3";
            label3.Size = new Size(127, 15);
            label3.TabIndex = 4;
            label3.Text = "Contraseña";
            // 
            // txtContrasena
            // 
            txtContrasena.BackColor = Color.Teal;
            txtContrasena.Location = new Point(145, 176);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.Size = new Size(100, 23);
            txtContrasena.TabIndex = 5;
            txtContrasena.TextChanged += textBox3_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Wide Latin", 9F);
            label4.ForeColor = Color.Teal;
            label4.Location = new Point(-1, 220);
            label4.Name = "label4";
            label4.Size = new Size(127, 15);
            label4.TabIndex = 6;
            label4.Text = "Contraseña";
            // 
            // txtRepetirContrasena
            // 
            txtRepetirContrasena.BackColor = Color.Teal;
            txtRepetirContrasena.Location = new Point(145, 212);
            txtRepetirContrasena.Name = "txtRepetirContrasena";
            txtRepetirContrasena.Size = new Size(100, 23);
            txtRepetirContrasena.TabIndex = 7;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.CadetBlue;
            btnRegistrar.FlatAppearance.BorderColor = Color.Teal;
            btnRegistrar.FlatAppearance.BorderSize = 2;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRegistrar.Image = (Image)resources.GetObject("btnRegistrar.Image");
            btnRegistrar.ImageAlign = ContentAlignment.MiddleRight;
            btnRegistrar.Location = new Point(102, 263);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(143, 31);
            btnRegistrar.TabIndex = 42;
            btnRegistrar.Text = "Registrarse";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // FormRegistrar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 64, 64);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(325, 450);
            Controls.Add(btnRegistrar);
            Controls.Add(txtRepetirContrasena);
            Controls.Add(label4);
            Controls.Add(txtContrasena);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtUsuario);
            Controls.Add(txtNombre);
            Name = "FormRegistrar";
            Text = "FormRegistrar";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNombre;
        private TextBox txtUsuario;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtContrasena;
        private Label label4;
        private TextBox txtRepetirContrasena;
        private Button btnRegistrar;
    }
}