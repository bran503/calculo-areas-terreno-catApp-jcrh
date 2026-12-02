namespace calculo_areas_terreno_catApp
{
    partial class frmRectangulo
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
            this.lblAncho = new System.Windows.Forms.Label();
            this.tbx_ancho = new System.Windows.Forms.TextBox();
            this.lblLargo = new System.Windows.Forms.Label();
            this.tbx_largo = new System.Windows.Forms.TextBox();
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
            this.lblTitulo.Size = new System.Drawing.Size(165, 20);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Terreno Rectangular";
            // 
            // grpDatos
            // 
            this.grpDatos.Controls.Add(this.lblAncho);
            this.grpDatos.Controls.Add(this.tbx_ancho);
            this.grpDatos.Controls.Add(this.lblLargo);
            this.grpDatos.Controls.Add(this.tbx_largo);
            this.grpDatos.Controls.Add(this.button1);
            this.grpDatos.Controls.Add(this.lbl_area);
            this.grpDatos.Location = new System.Drawing.Point(22, 45);
            this.grpDatos.Name = "grpDatos";
            this.grpDatos.Size = new System.Drawing.Size(250, 440);
            this.grpDatos.TabIndex = 1;
            this.grpDatos.TabStop = false;
            this.grpDatos.Text = "Datos";
            // 
            // lblAncho
            // 
            this.lblAncho.AutoSize = true;
            this.lblAncho.Location = new System.Drawing.Point(15, 30);
            this.lblAncho.Name = "lblAncho";
            this.lblAncho.Size = new System.Drawing.Size(38, 13);
            this.lblAncho.TabIndex = 0;
            this.lblAncho.Text = "Ancho";
            // 
            // tbx_ancho
            // 
            this.tbx_ancho.Location = new System.Drawing.Point(15, 50);
            this.tbx_ancho.Name = "tbx_ancho";
            this.tbx_ancho.Size = new System.Drawing.Size(215, 20);
            this.tbx_ancho.TabIndex = 1;
            // 
            // lblLargo
            // 
            this.lblLargo.AutoSize = true;
            this.lblLargo.Location = new System.Drawing.Point(15, 95);
            this.lblLargo.Name = "lblLargo";
            this.lblLargo.Size = new System.Drawing.Size(34, 13);
            this.lblLargo.TabIndex = 2;
            this.lblLargo.Text = "Largo";
            // 
            // tbx_largo
            // 
            this.tbx_largo.Location = new System.Drawing.Point(15, 115);
            this.tbx_largo.Name = "tbx_largo";
            this.tbx_largo.Size = new System.Drawing.Size(215, 20);
            this.tbx_largo.TabIndex = 3;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(170)))), ((int)(((byte)(240)))));
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(15, 165);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(215, 34);
            this.button1.TabIndex = 4;
            this.button1.Text = "Cálcular";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // lbl_area
            // 
            this.lbl_area.AutoSize = true;
            this.lbl_area.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_area.Location = new System.Drawing.Point(15, 225);
            this.lbl_area.Name = "lbl_area";
            this.lbl_area.Size = new System.Drawing.Size(61, 18);
            this.lbl_area.TabIndex = 5;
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
            // frmRectangulo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(900, 570);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.grpDibujo);
            this.Controls.Add(this.grpDatos);
            this.Controls.Add(this.lblTitulo);
            this.Name = "frmRectangulo";
            this.Text = "Área de terreno rectangular";
            this.Load += new System.EventHandler(this.frmRectangulo_Load);
            this.grpDatos.ResumeLayout(false);
            this.grpDatos.PerformLayout();
            this.grpDibujo.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.GroupBox grpDatos;
        private System.Windows.Forms.Label lblAncho;
        private System.Windows.Forms.TextBox tbx_ancho;
        private System.Windows.Forms.Label lblLargo;
        private System.Windows.Forms.TextBox tbx_largo;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lbl_area;
        private System.Windows.Forms.GroupBox grpDibujo;
        private System.Windows.Forms.Panel panelDibujo;
        private System.Windows.Forms.Button button2;
    }
}
