namespace calculo_areas_terreno_catApp
{
    partial class frmPpal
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuInicio = new System.Windows.Forms.ToolStripMenuItem();
            this.cerrarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAcciones = new System.Windows.Forms.ToolStripMenuItem();
            this.menuRegular = new System.Windows.Forms.ToolStripMenuItem();
            this.formaRegularRecToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.formaRegularTriToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.formaIrregularToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aCercaDeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.btnRectangular = new System.Windows.Forms.Button();
            this.btnTriangular = new System.Windows.Forms.Button();
            this.btnIrregular = new System.Windows.Forms.Button();
            this.lblGuiones = new System.Windows.Forms.Label();
            this.lblCatapp = new System.Windows.Forms.Label();
            this.lblUnicaes = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.panelMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuInicio,
            this.menuAcciones,
            this.aCercaDeToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1084, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuInicio
            // 
            this.menuInicio.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cerrarToolStripMenuItem});
            this.menuInicio.Name = "menuInicio";
            this.menuInicio.Size = new System.Drawing.Size(48, 20);
            this.menuInicio.Text = "Inicio";
            // 
            // cerrarToolStripMenuItem
            // 
            this.cerrarToolStripMenuItem.Name = "cerrarToolStripMenuItem";
            this.cerrarToolStripMenuItem.Size = new System.Drawing.Size(103, 22);
            this.cerrarToolStripMenuItem.Text = "Cerrar";
            this.cerrarToolStripMenuItem.Click += new System.EventHandler(this.cerrarToolStripMenuItem_Click);
            // 
            // menuAcciones
            // 
            this.menuAcciones.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuRegular,
            this.formaIrregularToolStripMenuItem});
            this.menuAcciones.Name = "menuAcciones";
            this.menuAcciones.Size = new System.Drawing.Size(67, 20);
            this.menuAcciones.Text = "Acciones";
            // 
            // menuRegular
            // 
            this.menuRegular.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.formaRegularRecToolStripMenuItem,
            this.formaRegularTriToolStripMenuItem});
            this.menuRegular.Name = "menuRegular";
            this.menuRegular.Size = new System.Drawing.Size(180, 22);
            this.menuRegular.Text = "Calcular área regular";
            // 
            // formaRegularRecToolStripMenuItem
            // 
            this.formaRegularRecToolStripMenuItem.Name = "formaRegularRecToolStripMenuItem";
            this.formaRegularRecToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.formaRegularRecToolStripMenuItem.Text = "Rectángulo";
            this.formaRegularRecToolStripMenuItem.Click += new System.EventHandler(this.formaRegularRecToolStripMenuItem_Click);
            // 
            // formaRegularTriToolStripMenuItem
            // 
            this.formaRegularTriToolStripMenuItem.Name = "formaRegularTriToolStripMenuItem";
            this.formaRegularTriToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.formaRegularTriToolStripMenuItem.Text = "Triángulo rectángulo";
            this.formaRegularTriToolStripMenuItem.Click += new System.EventHandler(this.formaRegularTriToolStripMenuItem_Click);
            // 
            // formaIrregularToolStripMenuItem
            // 
            this.formaIrregularToolStripMenuItem.Name = "formaIrregularToolStripMenuItem";
            this.formaIrregularToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.formaIrregularToolStripMenuItem.Text = "Calcular área irregular";
            this.formaIrregularToolStripMenuItem.Click += new System.EventHandler(this.formaIrregularToolStripMenuItem_Click);
            // 
            // aCercaDeToolStripMenuItem
            // 
            this.aCercaDeToolStripMenuItem.Name = "aCercaDeToolStripMenuItem";
            this.aCercaDeToolStripMenuItem.Size = new System.Drawing.Size(75, 20);
            this.aCercaDeToolStripMenuItem.Text = "A cerca de";
            this.aCercaDeToolStripMenuItem.Click += new System.EventHandler(this.aCercaDeToolStripMenuItem_Click);
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(124)))), ((int)(((byte)(168)))));
            this.panelMenu.Controls.Add(this.btnRectangular);
            this.panelMenu.Controls.Add(this.btnTriangular);
            this.panelMenu.Controls.Add(this.btnIrregular);
            this.panelMenu.Controls.Add(this.lblGuiones);
            this.panelMenu.Controls.Add(this.lblCatapp);
            this.panelMenu.Controls.Add(this.lblUnicaes);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 24);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(145, 697);
            this.panelMenu.TabIndex = 1;
            // 
            // btnRectangular
            // 
            this.btnRectangular.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(232)))), ((int)(((byte)(206)))));
            this.btnRectangular.Location = new System.Drawing.Point(12, 15);
            this.btnRectangular.Name = "btnRectangular";
            this.btnRectangular.Size = new System.Drawing.Size(120, 62);
            this.btnRectangular.TabIndex = 0;
            this.btnRectangular.Text = "Terreno\r\nRectangular";
            this.btnRectangular.UseVisualStyleBackColor = false;
            this.btnRectangular.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnTriangular
            // 
            this.btnTriangular.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(232)))), ((int)(((byte)(206)))));
            this.btnTriangular.Location = new System.Drawing.Point(12, 90);
            this.btnTriangular.Name = "btnTriangular";
            this.btnTriangular.Size = new System.Drawing.Size(120, 62);
            this.btnTriangular.TabIndex = 1;
            this.btnTriangular.Text = "Terreno\r\nTriangular";
            this.btnTriangular.UseVisualStyleBackColor = false;
            this.btnTriangular.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnIrregular
            // 
            this.btnIrregular.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(232)))), ((int)(((byte)(206)))));
            this.btnIrregular.Location = new System.Drawing.Point(12, 165);
            this.btnIrregular.Name = "btnIrregular";
            this.btnIrregular.Size = new System.Drawing.Size(120, 62);
            this.btnIrregular.TabIndex = 2;
            this.btnIrregular.Text = "Terreno\r\nIrregular";
            this.btnIrregular.UseVisualStyleBackColor = false;
            this.btnIrregular.Click += new System.EventHandler(this.button3_Click);
            // 
            // lblGuiones
            // 
            this.lblGuiones.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblGuiones.AutoSize = true;
            this.lblGuiones.ForeColor = System.Drawing.Color.White;
            this.lblGuiones.Location = new System.Drawing.Point(12, 640);
            this.lblGuiones.Name = "lblGuiones";
            this.lblGuiones.Size = new System.Drawing.Size(103, 13);
            this.lblGuiones.TabIndex = 3;
            this.lblGuiones.Text = "---------------------------";
            // 
            // lblCatapp
            // 
            this.lblCatapp.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblCatapp.AutoSize = true;
            this.lblCatapp.ForeColor = System.Drawing.Color.White;
            this.lblCatapp.Location = new System.Drawing.Point(12, 660);
            this.lblCatapp.Name = "lblCatapp";
            this.lblCatapp.Size = new System.Drawing.Size(45, 13);
            this.lblCatapp.TabIndex = 4;
            this.lblCatapp.Text = "CATApp";
            // 
            // lblUnicaes
            // 
            this.lblUnicaes.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblUnicaes.AutoSize = true;
            this.lblUnicaes.ForeColor = System.Drawing.Color.White;
            this.lblUnicaes.Location = new System.Drawing.Point(12, 680);
            this.lblUnicaes.Name = "lblUnicaes";
            this.lblUnicaes.Size = new System.Drawing.Size(52, 13);
            this.lblUnicaes.TabIndex = 5;
            this.lblUnicaes.Text = "UNICAES";
            // 
            // frmPpal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1084, 721);
            this.Controls.Add(this.panelMenu);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmPpal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cálculo de áreas terreno - CATApp";
            this.Load += new System.EventHandler(this.frmPpal_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panelMenu.ResumeLayout(false);
            this.panelMenu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuInicio;
        private System.Windows.Forms.ToolStripMenuItem cerrarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menuAcciones;
        private System.Windows.Forms.ToolStripMenuItem menuRegular;
        private System.Windows.Forms.ToolStripMenuItem formaRegularRecToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem formaRegularTriToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem formaIrregularToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aCercaDeToolStripMenuItem;
        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Button btnRectangular;
        private System.Windows.Forms.Button btnTriangular;
        private System.Windows.Forms.Button btnIrregular;
        private System.Windows.Forms.Label lblGuiones;
        private System.Windows.Forms.Label lblCatapp;
        private System.Windows.Forms.Label lblUnicaes;
    }
}
