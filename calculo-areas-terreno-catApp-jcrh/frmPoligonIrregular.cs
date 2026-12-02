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
    public partial class frmPoligonIrregular : Form
    {
        public frmPoligonIrregular()
        {
            InitializeComponent();
        }

        private List<PointF> vertices = new List<PointF>();

        private void frmPoligonIrregular_Load(object sender, EventArgs e)
        {
            tbx_coordenadas.SelectAll();    // Selecciona todo el texto del TextBox
            tbx_coordenadas.Focus(); // foco
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Limpiar lista de vértices
                vertices.Clear();

                // Leer coordenadas del TextBox
                var lineas = tbx_coordenadas.Lines;

                foreach (var linea in lineas)
                {
                    if (!string.IsNullOrWhiteSpace(linea))
                    {
                        var partes = linea.Split(',');

                        float x = float.Parse(partes[0].Trim());
                        float y = float.Parse(partes[1].Trim());

                        vertices.Add(new PointF(x, y));
                    }
                }

                // Redibujar el panel
                panelDibujo.Invalidate();

                // Calcular área y perímetro
                double area = CalcularArea(vertices);

                lbl_area.Text = $"Área: {area:F2} m²";

            }
            catch
            {
                MessageBox.Show("Error en el formato de coordenadas. Use: x,y (una por línea).");
            }
        }

        // Fórmula del zapatero (Shoelace formula)
        private double CalcularArea(List<PointF> pts)
        {
            double area = 0;
            int j = pts.Count - 1;

            for (int i = 0; i < pts.Count; i++)
            {
                area += (pts[j].X + pts[i].X) * (pts[j].Y - pts[i].Y);

                j = i;
            }

            return Math.Abs(area / 2.0);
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

        private void button2_Click(object sender, EventArgs e)
        {
            this.Dispose();
            this.Close();
        }
    }
}
