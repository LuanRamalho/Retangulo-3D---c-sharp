using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Retangulo3D
{
    public class MainForm : Form
    {
        public MainForm()
        {
            this.Text = "Desenho Paralelepípedo 3D Ciano";
            this.Size = new Size(500, 400);
            
            // ALTERAÇÃO 1: Fundo da interface Preto
            this.BackColor = Color.Black; 
            
            this.Paint += new PaintEventHandler(Draw3DRectangle);
            this.DoubleBuffered = true; // Evita flickering
        }

        private void Draw3DRectangle(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Configurações do retângulo
            int largura = 200;
            int altura = 120;
            int profundidade = 80;
            
            // Ponto de origem (frente inferior esquerda), ajustado para o fundo preto
            Point origin = new Point(100, 250);

            // Cálculo dos pontos (Projeção Cavaleira a 45 graus)
            float offset = profundidade * 0.7f; 
            
            // Face frontal
            Point F1 = new Point(origin.X, origin.Y - altura);          // Superior Esquerda
            Point F2 = new Point(origin.X + largura, origin.Y - altura); // Superior Direita
            Point F3 = new Point(origin.X + largura, origin.Y);          // Inferior Direita
            Point F4 = origin;                                           // Inferior Esquerda

            // Face traseira (deslocada)
            Point B1 = new Point((int)(F1.X + offset), (int)(F1.Y - offset));
            Point B2 = new Point((int)(F2.X + offset), (int)(F2.Y - offset));
            Point B3 = new Point((int)(F3.X + offset), (int)(F3.Y - offset));
            Point B4 = new Point((int)(F4.X + offset), (int)(F4.Y - offset));

            // ALTERAÇÃO 2: Cores e Canetas atualizadas
            // Mantendo o preenchimento azul semitransparente da imagem original
            Color azulPreenchimento = Color.FromArgb(100, 100, 100, 250);
            
            // Bordas Ciano
            Pen penSolida = new Pen(Color.Cyan, 2);
            Pen penTracejada = new Pen(Color.Cyan, 2) { DashStyle = DashStyle.Dash };

            // 1. Desenhar Preenchimento
            g.FillPolygon(new SolidBrush(azulPreenchimento), new Point[] { F1, F2, F3, F4 }); // Frente
            g.FillPolygon(new SolidBrush(azulPreenchimento), new Point[] { F2, B2, B3, F3 }); // Lado
            g.FillPolygon(new SolidBrush(azulPreenchimento), new Point[] { F1, B1, B2, F2 }); // Topo

            // 2. Desenhar Linhas Traseiras Ocultas (Ciano Tracejado)
            g.DrawLine(penTracejada, B4, B1);
            g.DrawLine(penTracejada, B4, B3);
            g.DrawLine(penTracejada, B4, F4);

            // 3. Desenhar Linhas Visíveis da Frente e Conectores (Ciano Sólido)
            // Face Frontal
            g.DrawRectangle(penSolida, F1.X, F1.Y, largura, altura);
            
            // Conectores e Bordas Traseiras Visíveis
            g.DrawLine(penSolida, F1, B1);
            g.DrawLine(penSolida, F2, B2);
            g.DrawLine(penSolida, F3, B3);
            g.DrawLine(penSolida, B1, B2);
            g.DrawLine(penSolida, B2, B3);
        }
    }
}