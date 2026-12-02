using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calculo_areas_terreno_catApp
{
    public partial class frmAcerca : Form
    {
        public frmAcerca()
        {
            InitializeComponent();
        }

        private void frmAcerca_Load(object sender, EventArgs e)
        {
            try
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                using (Stream stream = asm.GetManifestResourceStream("calculo_areas_terreno_catApp.logo.png"))
                {
                    if (stream != null)
                    {
                        pictureBox1.Image = Image.FromStream(stream);
                    }
                }
            }
            catch
            {
                // Si el recurso no está disponible se muestra el formulario sin el logo.
            }
        }
    }
}
