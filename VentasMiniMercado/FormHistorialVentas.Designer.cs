namespace VentasMiniMercado
{
    partial class FormHistorialVentas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormHistorialVentas));
            btnHistorialVentas = new Button();
            txtBuscarHistorialVentas = new TextBox();
            dataGridViewHistorialVentas = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridViewHistorialVentas).BeginInit();
            SuspendLayout();
            // 
            // btnHistorialVentas
            // 
            btnHistorialVentas.BackColor = Color.CadetBlue;
            btnHistorialVentas.FlatAppearance.BorderColor = Color.Teal;
            btnHistorialVentas.FlatAppearance.BorderSize = 2;
            btnHistorialVentas.FlatStyle = FlatStyle.Flat;
            btnHistorialVentas.Image = (Image)resources.GetObject("btnHistorialVentas.Image");
            btnHistorialVentas.ImageAlign = ContentAlignment.MiddleRight;
            btnHistorialVentas.Location = new Point(479, 8);
            btnHistorialVentas.Name = "btnHistorialVentas";
            btnHistorialVentas.Size = new Size(75, 31);
            btnHistorialVentas.TabIndex = 35;
            btnHistorialVentas.Text = "Buscar";
            btnHistorialVentas.UseVisualStyleBackColor = false;
            btnHistorialVentas.Click += btnHistorialVentas_Click;
            // 
            // txtBuscarHistorialVentas
            // 
            txtBuscarHistorialVentas.Location = new Point(13, 13);
            txtBuscarHistorialVentas.Name = "txtBuscarHistorialVentas";
            txtBuscarHistorialVentas.Size = new Size(460, 23);
            txtBuscarHistorialVentas.TabIndex = 34;
            // 
            // dataGridViewHistorialVentas
            // 
            dataGridViewHistorialVentas.BackgroundColor = Color.Teal;
            dataGridViewHistorialVentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewHistorialVentas.Location = new Point(3, 45);
            dataGridViewHistorialVentas.Name = "dataGridViewHistorialVentas";
            dataGridViewHistorialVentas.Size = new Size(551, 318);
            dataGridViewHistorialVentas.TabIndex = 33;
            // 
            // FormHistorialVentas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 64, 64);
            ClientSize = new Size(580, 392);
            Controls.Add(btnHistorialVentas);
            Controls.Add(txtBuscarHistorialVentas);
            Controls.Add(dataGridViewHistorialVentas);
            Name = "FormHistorialVentas";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridViewHistorialVentas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnHistorialVentas;
        private TextBox txtBuscarHistorialVentas;
        private DataGridView dataGridViewHistorialVentas;
    }
}