namespace VentasMiniMercado
{
    partial class FormUsuarios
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormUsuarios));
            btnEntrar = new Button();
            txtContrasena = new TextBox();
            panel1 = new Panel();
            txtUsuario = new TextBox();
            label1 = new Label();
            label2 = new Label();
            btnRegistrar = new Button();
            SuspendLayout();
            // 
            // btnEntrar
            // 
            btnEntrar.BackColor = Color.CadetBlue;
            btnEntrar.FlatAppearance.BorderColor = Color.Teal;
            btnEntrar.FlatAppearance.BorderSize = 2;
            btnEntrar.FlatStyle = FlatStyle.Flat;
            btnEntrar.Font = new Font("Arial Narrow", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEntrar.ForeColor = SystemColors.ActiveCaptionText;
            btnEntrar.Image = (Image)resources.GetObject("btnEntrar.Image");
            btnEntrar.ImageAlign = ContentAlignment.MiddleRight;
            btnEntrar.Location = new Point(751, 252);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(86, 29);
            btnEntrar.TabIndex = 36;
            btnEntrar.Text = "Entrar";
            btnEntrar.UseVisualStyleBackColor = false;
            btnEntrar.Click += btnEntrar_Click;
            // 
            // txtContrasena
            // 
            txtContrasena.BackColor = Color.Teal;
            txtContrasena.Location = new Point(735, 211);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.Size = new Size(114, 21);
            txtContrasena.TabIndex = 37;
            // 
            // panel1
            // 
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Location = new Point(1, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(506, 424);
            panel1.TabIndex = 0;
            // 
            // txtUsuario
            // 
            txtUsuario.BackColor = Color.Teal;
            txtUsuario.Location = new Point(735, 173);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(114, 21);
            txtUsuario.TabIndex = 38;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Wide Latin", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Teal;
            label1.Location = new Point(623, 173);
            label1.Name = "label1";
            label1.Size = new Size(90, 15);
            label1.TabIndex = 39;
            label1.Text = "Usuario";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Wide Latin", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Teal;
            label2.Location = new Point(602, 213);
            label2.Name = "label2";
            label2.Size = new Size(127, 15);
            label2.TabIndex = 40;
            label2.Text = "Contraseña";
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
            btnRegistrar.Location = new Point(744, 287);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(105, 31);
            btnRegistrar.TabIndex = 41;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // FormUsuarios
            // 
            AutoScaleDimensions = new SizeF(8F, 14F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 64, 64);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(903, 412);
            Controls.Add(btnRegistrar);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtUsuario);
            Controls.Add(txtContrasena);
            Controls.Add(btnEntrar);
            Controls.Add(panel1);
            Font = new Font("Cooper Black", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "FormUsuarios";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnEntrar;
        private TextBox txtContrasena;
        private Panel panel1;
        private TextBox txtUsuario;
        private Label label1;
        private Label label2;
        private Button btnRegistrar;
    }
}