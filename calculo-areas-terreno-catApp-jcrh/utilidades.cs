using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace calculo_areas_terreno_catApp
{
    internal static class utilidades
    {
        public static void DibujarPlanoCartesiano(Graphics g, float escala, float offsetX, float offsetY, int ancho, int alto, float minX, float maxX, float minY, float maxY)
        {
            g.Clear(Color.Black);
            Pen cuadricula = new Pen(Color.FromArgb(40, Color.White), 1);
            Pen eje = new Pen(Color.White, 2);
            Font fuente = new Font("Consolas", 8);
            Brush brocha = Brushes.White;

            // Dibujar cuadrícula solo en el rango de puntos
            for (float x = (float)Math.Floor(minX); x <= (float)Math.Ceiling(maxX); x++)
            {
                float px = offsetX + x * escala;
                g.DrawLine(cuadricula, px, 0, px, alto);
            }

            for (float y = (float)Math.Floor(minY); y <= (float)Math.Ceiling(maxY); y++)
            {
                float py = offsetY - y * escala;
                g.DrawLine(cuadricula, 0, py, ancho, py);
            }

            // Ejes
            g.DrawLine(eje, 0, offsetY, ancho, offsetY);
            g.DrawLine(eje, offsetX, 0, offsetX, alto);

            // Etiquetas (solo dentro del rango)
            for (int i = (int)Math.Floor(minX); i <= (int)Math.Ceiling(maxX); i++)
            {
                float px = offsetX + i * escala;
                g.DrawString(i.ToString(), fuente, brocha, px - 5, offsetY + 5);
            }

            for (int i = (int)Math.Floor(minY); i <= (int)Math.Ceiling(maxY); i++)
            {
                float py = offsetY - i * escala;
                g.DrawString(i.ToString(), fuente, brocha, offsetX + 5, py - 10);
            }
        }
    }
}
