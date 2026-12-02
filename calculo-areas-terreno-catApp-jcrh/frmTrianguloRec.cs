using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calculo_areas_terreno_catApp
{
    public partial class frmTrianguloRec : Form
    {
        public frmTrianguloRec()
        {
            InitializeComponent();
        }

        private List<PointF> vertices = new List<PointF>();

        private void frmTrianguloRec_Load(object sender, EventArgs e)
        {

        }

        private void panelDibujo_Paint(object sender, PaintEventArgs e)
        {
            if (vertices.Count < 2) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Calcular límites
            float minX = vertices.Min(v => v.X);
            float maxX = vertices.Max(v => v.X);
            float minY = vertices.Min(v => v.Y);
            float maxY = vertices.Max(v => v.Y);

            float margen = 40;
            float anchoDisponible = panelDibujo.Width - 2 * margen;
            float altoDisponible = panelDibujo.Height - 2 * margen;

            float rangoX = maxX - minX;
            float rangoY = maxY - minY;

            if (rangoX == 0) rangoX = 1;
            if (rangoY == 0) rangoY = 1;

            float escala = Math.Min(anchoDisponible / rangoX, altoDisponible / rangoY);

            float offsetX = margen + (0 - minX) * escala;
            float offsetY = panelDibujo.Height - (margen + (0 - minY) * escala);

            // Dibujar plano cartesiano dinámico
            utilidades.DibujarPlanoCartesiano(g, escala, offsetX, offsetY, panelDibujo.Width, panelDibujo.Height, minX, maxX, minY, maxY);

            // Convertir puntos
            PointF[] puntos = vertices.Select(v =>
                new PointF(offsetX + v.X * escala, offsetY - v.Y * escala)).ToArray();

            // Polígono
            Pen lapiz = new Pen(Color.Blue, 2);
            Brush relleno = new SolidBrush(Color.FromArgb(100, Color.LightBlue));
            g.FillPolygon(relleno, puntos);
            g.DrawPolygon(lapiz, puntos);

            // Etiquetas
            Font fuente = new Font("Arial", 9, FontStyle.Bold);
            Brush brochaTexto = Brushes.White;
            for (int i = 0; i < puntos.Length; i++)
            {
                string etiqueta = $"P{i + 1}";
                g.DrawString(etiqueta, fuente, brochaTexto, puntos[i].X + 5, puntos[i].Y - 15);
                g.FillEllipse(Brushes.Red, puntos[i].X - 3, puntos[i].Y - 3, 6, 6);
            }
        }

        private double CalcularArea(double _base, double _altura)
        {
            double area = 0;
            area = (_base * _altura) / 2;

            return Math.Round(Math.Abs(area), 2);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string baseVal = tbx_base.Text;
            string alturaVal = tbx_altura.Text;

            if (!string.IsNullOrEmpty(baseVal) && !string.IsNullOrEmpty(alturaVal))
            {

                double area = CalcularArea(Convert.ToDouble(baseVal), Convert.ToDouble(alturaVal));
                lbl_area.Text = $"Área: {area} m²";

                vertices.Clear();

                float x = float.Parse("0");
                float y = float.Parse("0");
                vertices.Add(new PointF(x, y));

                float x2 = float.Parse(baseVal);
                float y2 = float.Parse("0");
                vertices.Add(new PointF(x2, y2));

                float x3 = float.Parse(baseVal);
                float y3 = float.Parse(alturaVal);
                vertices.Add(new PointF(x3, y3));

                float x4 = float.Parse("0");
                float y4 = float.Parse("0");
                vertices.Add(new PointF(x4, y4));

                // Redibujar el panel
                panelDibujo.Invalidate();
            }
            else
            {
                MessageBox.Show("Favor ingresar todos los datos requerido", "Notificación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Dispose();
            this.Close();
        }
    }
}
