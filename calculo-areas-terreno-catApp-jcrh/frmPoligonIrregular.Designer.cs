namespace calculo_areas_terreno_catApp
{
    partial class frmPoligonIrregular
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.grpDatos = new System.Windows.Forms.GroupBox();
            this.tbx_coordenadas = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.lbl_area = new System.Windows.Forms.Label();
            this.grpDibujo = new System.Windows.Forms.GroupBox();
            this.panelDibujo = new System.Windows.Forms.Panel();
            this.button2 = new System.Windows.Forms.Button();
            this.grpDatos.SuspendLayout();
            this.grpDibujo.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(73)))), ((int)(((byte)(125)))));
            this.lblTitulo.Location = new System.Drawing.Point(18, 10);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(212, 20);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Terreno forma irregular";
            // 
            // grpDatos
            // 
            this.grpDatos.Controls.Add(this.tbx_coordenadas);
            this.grpDatos.Controls.Add(this.button1);
            this.grpDatos.Controls.Add(this.lbl_area);
            this.grpDatos.Location = new System.Drawing.Point(22, 45);
            this.grpDatos.Name = "grpDatos";
            this.grpDatos.Size = new System.Drawing.Size(250, 440);
            this.grpDatos.TabIndex = 1;
            this.grpDatos.TabStop = false;
            this.grpDatos.Text = "Datos";
            // 
            // tbx_coordenadas
            // 
            this.tbx_coordenadas.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbx_coordenadas.Location = new System.Drawing.Point(15, 25);
            this.tbx_coordenadas.Multiline = true;
            this.tbx_coordenadas.Name = "tbx_coordenadas";
            this.tbx_coordenadas.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tbx_coordenadas.Size = new System.Drawing.Size(215, 225);
            this.tbx_coordenadas.TabIndex = 0;
            this.tbx_coordenadas.Text = "4,2\r\n2,14\r\n4,22\r\n18,20\r\n18,2";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(170)))), ((int)(((byte)(240)))));
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(15, 270);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(215, 34);
            this.button1.TabIndex = 1;
            this.button1.Text = "Cálcular";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // lbl_area
            // 
            this.lbl_area.AutoSize = true;
            this.lbl_area.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_area.Location = new System.Drawing.Point(15, 330);
            this.lbl_area.Name = "lbl_area";
            this.lbl_area.Size = new System.Drawing.Size(61, 18);
            this.lbl_area.TabIndex = 2;
            this.lbl_area.Text = "Área: ";
            // 
            // grpDibujo
            // 
            this.grpDibujo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpDibujo.Controls.Add(this.panelDibujo);
            this.grpDibujo.Location = new System.Drawing.Point(285, 45);
            this.grpDibujo.Name = "grpDibujo";
            this.grpDibujo.Size = new System.Drawing.Size(595, 475);
            this.grpDibujo.TabIndex = 2;
            this.grpDibujo.TabStop = false;
            this.grpDibujo.Text = "Dibujo";
            // 
            // panelDibujo
            // 
            this.panelDibujo.BackColor = System.Drawing.Color.Black;
            this.panelDibujo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDibujo.Location = new System.Drawing.Point(3, 16);
            this.panelDibujo.Name = "panelDibujo";
            this.panelDibujo.Size = new System.Drawing.Size(589, 456);
            this.panelDibujo.TabIndex = 0;
            this.panelDibujo.Paint += new System.Windows.Forms.PaintEventHandler(this.panelDibujo_Paint);
            // 
            // button2
            // 
            this.button2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button2.BackColor = System.Drawing.Color.Firebrick;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(785, 530);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(95, 30);
            this.button2.TabIndex = 3;
            this.button2.Text = "Salir";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // frmPoligonIrregular
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(900, 570);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.grpDibujo);
            this.Controls.Add(this.grpDatos);
            this.Controls.Add(this.lblTitulo);
            this.Name = "frmPoligonIrregular";
            this.Text = "Terreno de forma irregular";
            this.Load += new System.EventHandler(this.frmPoligonIrregular_Load);
            this.grpDatos.ResumeLayout(false);
            this.grpDatos.PerformLayout();
            this.grpDibujo.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.GroupBox grpDatos;
        private System.Windows.Forms.TextBox tbx_coordenadas;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lbl_area;
        private System.Windows.Forms.GroupBox grpDibujo;
        private System.Windows.Forms.Panel panelDibujo;
        private System.Windows.Forms.Button button2;
    }
}
