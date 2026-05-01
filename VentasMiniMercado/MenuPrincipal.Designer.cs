namespace VentasMiniMercado
{
    partial class MenuPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MenuPrincipal));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            panel1 = new Panel();
            panel5 = new Panel();
            button5 = new Button();
            btnReportes = new Button();
            button3 = new Button();
            btnProductos = new Button();
            button1 = new Button();
            panelGrafico1 = new Panel();
            chartVentas = new System.Windows.Forms.DataVisualization.Charting.Chart();
            panelContenido = new Panel();
            lvlHoraActual = new Label();
            panel9 = new Panel();
            panelProductos = new Panel();
            lblTotalProductos = new Label();
            label2 = new Label();
            panelGananciasx = new Panel();
            lblTotalGanancias = new Label();
            PanelGanancias = new Label();
            panelVentas = new Panel();
            lblVentasTotales = new Label();
            label3 = new Label();
            panelGrafico2 = new Panel();
            chartStock = new System.Windows.Forms.DataVisualization.Charting.Chart();
            label1 = new Label();
            label5 = new Label();
            lblHora = new Label();
            panel1.SuspendLayout();
            panelGrafico1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartVentas).BeginInit();
            panelContenido.SuspendLayout();
            panelProductos.SuspendLayout();
            panelGananciasx.SuspendLayout();
            panelVentas.SuspendLayout();
            panelGrafico2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartStock).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.CadetBlue;
            panel1.Controls.Add(panel5);
            panel1.Controls.Add(button5);
            panel1.Controls.Add(btnReportes);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(btnProductos);
            panel1.Controls.Add(button1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(157, 450);
            panel1.TabIndex = 0;
            // 
            // panel5
            // 
            panel5.BackColor = Color.CadetBlue;
            panel5.BackgroundImage = (Image)resources.GetObject("panel5.BackgroundImage");
            panel5.Location = new Point(12, 3);
            panel5.Name = "panel5";
            panel5.Size = new Size(127, 131);
            panel5.TabIndex = 3;
            // 
            // button5
            // 
            button5.BackColor = Color.CadetBlue;
            button5.FlatAppearance.BorderColor = Color.Teal;
            button5.FlatAppearance.BorderSize = 3;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Image = (Image)resources.GetObject("button5.Image");
            button5.ImageAlign = ContentAlignment.BottomLeft;
            button5.Location = new Point(3, 332);
            button5.Name = "button5";
            button5.Size = new Size(151, 42);
            button5.TabIndex = 4;
            button5.Text = "Ventas";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // btnReportes
            // 
            btnReportes.BackColor = Color.CadetBlue;
            btnReportes.FlatAppearance.BorderColor = Color.Teal;
            btnReportes.FlatAppearance.BorderSize = 3;
            btnReportes.FlatStyle = FlatStyle.Flat;
            btnReportes.Image = (Image)resources.GetObject("btnReportes.Image");
            btnReportes.ImageAlign = ContentAlignment.BottomLeft;
            btnReportes.Location = new Point(3, 282);
            btnReportes.Name = "btnReportes";
            btnReportes.Size = new Size(151, 44);
            btnReportes.TabIndex = 3;
            btnReportes.Text = "Reportes";
            btnReportes.UseVisualStyleBackColor = false;
            btnReportes.Click += button4_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.CadetBlue;
            button3.FlatAppearance.BorderColor = Color.Teal;
            button3.FlatAppearance.BorderSize = 3;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Image = (Image)resources.GetObject("button3.Image");
            button3.ImageAlign = ContentAlignment.BottomLeft;
            button3.Location = new Point(0, 235);
            button3.Name = "button3";
            button3.Size = new Size(154, 41);
            button3.TabIndex = 2;
            button3.Text = "Clientes";
            button3.UseVisualStyleBackColor = false;
            // 
            // btnProductos
            // 
            btnProductos.BackColor = Color.CadetBlue;
            btnProductos.FlatAppearance.BorderColor = Color.Teal;
            btnProductos.FlatAppearance.BorderSize = 3;
            btnProductos.FlatStyle = FlatStyle.Flat;
            btnProductos.Image = (Image)resources.GetObject("btnProductos.Image");
            btnProductos.ImageAlign = ContentAlignment.BottomLeft;
            btnProductos.Location = new Point(0, 188);
            btnProductos.Name = "btnProductos";
            btnProductos.Size = new Size(154, 41);
            btnProductos.TabIndex = 1;
            btnProductos.Text = "Productos";
            btnProductos.UseVisualStyleBackColor = false;
            btnProductos.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.CadetBlue;
            button1.FlatAppearance.BorderColor = Color.Teal;
            button1.FlatAppearance.BorderSize = 3;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.ImageAlign = ContentAlignment.BottomLeft;
            button1.Location = new Point(3, 140);
            button1.Name = "button1";
            button1.Size = new Size(151, 42);
            button1.TabIndex = 0;
            button1.Text = "Dashboard";
            button1.UseVisualStyleBackColor = false;
            // 
            // panelGrafico1
            // 
            panelGrafico1.BackColor = Color.Teal;
            panelGrafico1.Controls.Add(chartVentas);
            panelGrafico1.Location = new Point(163, 124);
            panelGrafico1.Name = "panelGrafico1";
            panelGrafico1.Size = new Size(281, 326);
            panelGrafico1.TabIndex = 1;
            // 
            // chartVentas
            // 
            chartArea1.Name = "ChartArea1";
            chartVentas.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartVentas.Legends.Add(legend1);
            chartVentas.Location = new Point(3, 3);
            chartVentas.Name = "chartVentas";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartVentas.Series.Add(series1);
            chartVentas.Size = new Size(274, 320);
            chartVentas.TabIndex = 0;
            chartVentas.Text = "chart1";
            chartVentas.Click += chartVentas_Click;
            // 
            // panelContenido
            // 
            panelContenido.BackColor = Color.Teal;
            panelContenido.Controls.Add(lvlHoraActual);
            panelContenido.Controls.Add(panel9);
            panelContenido.Controls.Add(panelProductos);
            panelContenido.Controls.Add(panelGananciasx);
            panelContenido.Controls.Add(panelVentas);
            panelContenido.Location = new Point(163, 27);
            panelContenido.Name = "panelContenido";
            panelContenido.Size = new Size(570, 91);
            panelContenido.TabIndex = 2;
            // 
            // lvlHoraActual
            // 
            lvlHoraActual.AutoSize = true;
            lvlHoraActual.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lvlHoraActual.Location = new Point(290, 67);
            lvlHoraActual.Name = "lvlHoraActual";
            lvlHoraActual.Size = new Size(0, 15);
            lvlHoraActual.TabIndex = 2;
            // 
            // panel9
            // 
            panel9.BackColor = Color.CadetBlue;
            panel9.Location = new Point(436, 15);
            panel9.Name = "panel9";
            panel9.Size = new Size(130, 48);
            panel9.TabIndex = 3;
            // 
            // panelProductos
            // 
            panelProductos.BackColor = Color.CadetBlue;
            panelProductos.Controls.Add(lblTotalProductos);
            panelProductos.Controls.Add(label2);
            panelProductos.Location = new Point(290, 15);
            panelProductos.Name = "panelProductos";
            panelProductos.Size = new Size(130, 48);
            panelProductos.TabIndex = 2;
            // 
            // lblTotalProductos
            // 
            lblTotalProductos.AutoSize = true;
            lblTotalProductos.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalProductos.Location = new Point(8, 25);
            lblTotalProductos.Name = "lblTotalProductos";
            lblTotalProductos.Size = new Size(14, 15);
            lblTotalProductos.TabIndex = 1;
            lblTotalProductos.Text = "0";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Elephant", 8.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(8, 9);
            label2.Name = "label2";
            label2.Size = new Size(105, 16);
            label2.TabIndex = 0;
            label2.Text = "Total Productos";
            // 
            // panelGananciasx
            // 
            panelGananciasx.BackColor = Color.CadetBlue;
            panelGananciasx.Controls.Add(lblTotalGanancias);
            panelGananciasx.Controls.Add(PanelGanancias);
            panelGananciasx.Location = new Point(151, 15);
            panelGananciasx.Name = "panelGananciasx";
            panelGananciasx.Size = new Size(130, 48);
            panelGananciasx.TabIndex = 1;
            // 
            // lblTotalGanancias
            // 
            lblTotalGanancias.AutoSize = true;
            lblTotalGanancias.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalGanancias.Location = new Point(8, 25);
            lblTotalGanancias.Name = "lblTotalGanancias";
            lblTotalGanancias.Size = new Size(14, 15);
            lblTotalGanancias.TabIndex = 3;
            lblTotalGanancias.Text = "0";
            // 
            // PanelGanancias
            // 
            PanelGanancias.AutoSize = true;
            PanelGanancias.Font = new Font("Elephant", 8.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PanelGanancias.Location = new Point(3, 9);
            PanelGanancias.Name = "PanelGanancias";
            PanelGanancias.Size = new Size(107, 16);
            PanelGanancias.TabIndex = 2;
            PanelGanancias.Text = "Total Ganancias";
            // 
            // panelVentas
            // 
            panelVentas.BackColor = Color.CadetBlue;
            panelVentas.Controls.Add(lblVentasTotales);
            panelVentas.Controls.Add(label3);
            panelVentas.Location = new Point(3, 15);
            panelVentas.Name = "panelVentas";
            panelVentas.Size = new Size(130, 48);
            panelVentas.TabIndex = 0;
            // 
            // lblVentasTotales
            // 
            lblVentasTotales.AutoSize = true;
            lblVentasTotales.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVentasTotales.Location = new Point(6, 25);
            lblVentasTotales.Name = "lblVentasTotales";
            lblVentasTotales.Size = new Size(14, 15);
            lblVentasTotales.TabIndex = 3;
            lblVentasTotales.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Elephant", 8.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(3, 9);
            label3.Name = "label3";
            label3.Size = new Size(96, 16);
            label3.TabIndex = 2;
            label3.Text = "Ventas Totales";
            // 
            // panelGrafico2
            // 
            panelGrafico2.BackColor = Color.Teal;
            panelGrafico2.Controls.Add(chartStock);
            panelGrafico2.Location = new Point(450, 124);
            panelGrafico2.Name = "panelGrafico2";
            panelGrafico2.Size = new Size(283, 326);
            panelGrafico2.TabIndex = 3;
            // 
            // chartStock
            // 
            chartArea2.Name = "ChartArea1";
            chartStock.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            chartStock.Legends.Add(legend2);
            chartStock.Location = new Point(3, 3);
            chartStock.Name = "chartStock";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            chartStock.Series.Add(series2);
            chartStock.Size = new Size(277, 323);
            chartStock.TabIndex = 0;
            chartStock.Text = "chart1";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(0, 64, 64);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(343, 9);
            label1.Name = "label1";
            label1.Size = new Size(156, 15);
            label1.TabIndex = 4;
            label1.Text = "SISTEMA VENTAS PEQUEÑO";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Elephant", 8.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(567, 8);
            label5.Name = "label5";
            label5.Size = new Size(46, 16);
            label5.TabIndex = 4;
            label5.Text = "Hora: ";
            // 
            // lblHora
            // 
            lblHora.AutoSize = true;
            lblHora.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHora.Location = new Point(609, 9);
            lblHora.Name = "lblHora";
            lblHora.Size = new Size(14, 15);
            lblHora.TabIndex = 4;
            lblHora.Text = "0";
            // 
            // MenuPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 64, 64);
            ClientSize = new Size(741, 450);
            Controls.Add(lblHora);
            Controls.Add(label1);
            Controls.Add(panelGrafico2);
            Controls.Add(label5);
            Controls.Add(panelContenido);
            Controls.Add(panelGrafico1);
            Controls.Add(panel1);
            Name = "MenuPrincipal";
            Text = "Form1";
            WindowState = FormWindowState.Maximized;
            Activated += MenuPrincipal_Activated;
            Load += MenuPrincipal_Load;
            panel1.ResumeLayout(false);
            panelGrafico1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartVentas).EndInit();
            panelContenido.ResumeLayout(false);
            panelContenido.PerformLayout();
            panelProductos.ResumeLayout(false);
            panelProductos.PerformLayout();
            panelGananciasx.ResumeLayout(false);
            panelGananciasx.PerformLayout();
            panelVentas.ResumeLayout(false);
            panelVentas.PerformLayout();
            panelGrafico2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartStock).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Panel panelGrafico1;
        private Panel panelContenido;
        private Panel panelGrafico2;
        private Label label1;
        private Button button1;
        private Button btnProductos;
        private Button btnReportes;
        private Button button3;
        private Button button5;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartVentas;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartStock;
        private Panel panel5;
        private Panel panel9;
        private Panel panelProductos;
        private Label lblTotalProductos;
        private Label label2;
        private Panel panel7;
        private Panel panelVentas;
        private Label lblVentasTotales;
        private Label label3;
        private Label lblTotalGanancias;
        private Label PanelGanancias;
        private Label lvlHoraActual;
        private Label label5;
        private Label lblHora;
        private Panel panelGananciasx;
    }
}