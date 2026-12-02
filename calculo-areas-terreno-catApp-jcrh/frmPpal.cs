using System;
using System.Drawing;
using System.Windows.Forms;

namespace calculo_areas_terreno_catApp
{
    public partial class frmPpal : Form
    {
        public frmPpal()
        {
            InitializeComponent();

            this.IsMdiContainer = true;

            // Ajustar color de fondo del contenedor MDI
            this.BackColor = Color.WhiteSmoke;

            // Esto evita que el área MDI tape el panel
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is MdiClient)
                {
                    ctrl.BackColor = Color.White; // color del fondo MDI
                }
            }
        }

        private void formaRegularRecToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Cierra todos los formularios hijos abiertos
            foreach (Form f in this.MdiChildren)
            {
                f.Close();
            }

            // Si no existe, lo crea y muestra
            frmRectangulo fr = new frmRectangulo();
            fr.MdiParent = this;
            fr.WindowState = FormWindowState.Maximized;
            fr.Show();
        }

        private void formaRegularTriToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Cierra todos los formularios hijos abiertos
            foreach (Form f in this.MdiChildren)
            {
                f.Close();
            }

            // Si no existe, lo crea y muestra
            frmTrianguloRec fr = new frmTrianguloRec();
            fr.MdiParent = this;
            fr.WindowState = FormWindowState.Maximized;
            fr.Show();
        }

        private void formaIrregularToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Cierra todos los formularios hijos abiertos
            foreach (Form f in this.MdiChildren)
            {
                f.Close();
            }

            // Si no existe, lo crea y muestra
            frmPoligonIrregular fr = new frmPoligonIrregular();
            fr.MdiParent = this;
            fr.WindowState = FormWindowState.Maximized;
            fr.Show();
        }

        private void cerrarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmPpal_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Cierra todos los formularios hijos abiertos
            foreach (Form f in this.MdiChildren)
            {
                f.Close();
            }

            // Si no existe, lo crea y muestra
            frmRectangulo fr = new frmRectangulo();
            fr.MdiParent = this;
            fr.WindowState = FormWindowState.Maximized;
            fr.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Cierra todos los formularios hijos abiertos
            foreach (Form f in this.MdiChildren)
            {
                f.Close();
            }

            // Si no existe, lo crea y muestra
            frmTrianguloRec fr = new frmTrianguloRec();
            fr.MdiParent = this;
            fr.WindowState = FormWindowState.Maximized;
            fr.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Cierra todos los formularios hijos abiertos
            foreach (Form f in this.MdiChildren)
            {
                f.Close();
            }

            // Si no existe, lo crea y muestra
            frmPoligonIrregular fr = new frmPoligonIrregular();
            fr.MdiParent = this;
            fr.WindowState = FormWindowState.Maximized;
            fr.Show();
        }

        private void aCercaDeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAcerca frm = new frmAcerca();
            frm.ShowDialog();
        }
    }
}
