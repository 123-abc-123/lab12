using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace lab12_1
{
    public class Draw
    {
        // Function definitions
        private double f1(double x) => Math.Sin(x);
        private double f2(double x) => Math.Sin(x); // Same as f1, but you can change it

        public void Build(double al, double bl, int ne, int ngr, Graphics g, int width, int height)
        {
            const int L = 15; // Margin

            // Validate
            if (ne < 2 || ngr < 2) return;

            // Tabulate f1
            double[] xe = new double[ne];
            double[] ye = new double[ne];
            double h1 = (bl - al) / (ne - 1);
            for (int i = 0; i < ne; i++)
            {
                xe[i] = al + i * h1;
                ye[i] = f1(xe[i]);
            }

            // Tabulate f2
            double[] xg = new double[ngr];
            double[] yg = new double[ngr];
            double h2 = (bl - al) / (ngr - 1);
            for (int i = 0; i < ngr; i++)
            {
                xg[i] = al + i * h2;
                yg[i] = f2(xg[i]);
            }

            // Find global min/max for Y
            double minY = Math.Min(ye.Min(), yg.Min());
            double maxY = Math.Max(ye.Max(), yg.Max());
            double minX = al; // Since both start at al
            double maxX = bl;

            // Avoid division by zero
            if (maxX == minX) maxX = minX + 1;
            if (maxY == minY) maxY = minY + 1;

            // Scaling factors
            double kx = (width - 2 * L) / (maxX - minX);
            double ky = (height - 2 * L) / (maxY - minY); // Note: flipped for screen Y

            // Transform math (x,y) → screen (X,Y)
            Func<double, double, Point> ToScreen = (x, y) =>
            {
                int X = (int)Math.Round(L + (x - minX) * kx);
                int Y = (int)Math.Round(height - L - (y - minY) * ky); // Invert Y
                return new Point(X, Y);
            };

            // Determine axes positions
            double xAxisY = (minY <= 0 && maxY >= 0) ? 0 : minY;
            double yAxisX = (minX <= 0 && maxX >= 0) ? 0 : minX;

            // Draw grid
            Pen gridPen = new Pen(Color.LightGray) { DashStyle = DashStyle.Dot };
            for (int i = 0; i <= 10; i++)
            {
                // Vertical lines
                double xGrid = minX + i * (maxX - minX) / 10;
                Point p1 = ToScreen(xGrid, minY);
                Point p2 = ToScreen(xGrid, maxY);
                g.DrawLine(gridPen, p1, p2);

                // Horizontal lines
                double yGrid = minY + i * (maxY - minY) / 10;
                Point p3 = ToScreen(minX, yGrid);
                Point p4 = ToScreen(maxX, yGrid);
                g.DrawLine(gridPen, p3, p4);
            }

            // Draw axes
            Pen axisPen = new Pen(Color.Blue, 2);
            // X-axis
            g.DrawLine(axisPen, ToScreen(minX, xAxisY), ToScreen(maxX, xAxisY));
            // Y-axis
            g.DrawLine(axisPen, ToScreen(yAxisX, minY), ToScreen(yAxisX, maxY));

            // Labels
            Font font = new Font("Arial", 8);
            for (int i = 0; i <= 10; i++)
            {
                double xVal = minX + i * (maxX - minX) / 10;
                double yVal = minY + i * (maxY - minY) / 10;
                Point xLabelPos = ToScreen(xVal, xAxisY);
                Point yLabelPos = ToScreen(yAxisX, yVal);

                g.DrawString($"{xVal:F1}", font, Brushes.Black, xLabelPos.X - 10, xLabelPos.Y + 2);
                g.DrawString($"{yVal:F1}", font, Brushes.Black, yLabelPos.X - 20, yLabelPos.Y - 5);
            }

            // Draw f1 as red line
            Pen redPen = new Pen(Color.Red, 2);
            for (int i = 1; i < ne; i++)
            {
                g.DrawLine(redPen, ToScreen(xe[i - 1], ye[i - 1]), ToScreen(xe[i], ye[i]));
            }

            // Draw f2 as green squares
            Pen greenPen = new Pen(Color.Green, 2);
            for (int i = 0; i < ngr; i++)
            {
                Point pt = ToScreen(xg[i], yg[i]);
                g.DrawRectangle(greenPen, pt.X - 3, pt.Y - 3, 6, 6);
            }
        }
    }
}
