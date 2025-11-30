using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;

namespace lab12_1
{
    // Interfaces for Open/Closed Principle
    public interface IPlotStrategy
    {
        void Build(double start, double end, int numPoints1, int numPoints2,
            Graphics graphics, int width, int height, string func1Name, string func2Name, double param);
        void Draw(Graphics graphics, int width, int height);
    }

    public interface IGridRenderer
    {
        void Draw(Graphics graphics, int width, int height, params object[] parameters);
    }

    // Base classes
    public abstract class BasePlotStrategy : IPlotStrategy
    {
        protected readonly double _param;
        protected readonly string _func1Name;
        protected readonly string _func2Name;

        protected BasePlotStrategy(double param, string func1Name, string func2Name)
        {
            _param = param;
            _func1Name = func1Name;
            _func2Name = func2Name;
        }

        public abstract void Build(double start, double end, int numPoints1, int numPoints2,
            Graphics graphics, int width, int height, string func1Name, string func2Name, double param);
        public abstract void Draw(Graphics graphics, int width, int height);
    }

    public abstract class BaseGridRenderer : IGridRenderer
    {
        protected readonly Graphics _graphics;
        protected readonly Pen _gridPen;
        protected readonly Font _labelFont;
        protected readonly Brush _labelBrush;

        protected BaseGridRenderer(Graphics graphics)
        {
            _graphics = graphics;
            _gridPen = new Pen(Color.LightGray, 1) { DashStyle = DashStyle.Dot };
            _labelFont = new Font("Arial", 8);
            _labelBrush = Brushes.Black;
        }

        public abstract void Draw(Graphics graphics, int width, int height, params object[] parameters);
    }

    // Plot Strategy Implementations
    public class PolarPlotStrategy : BasePlotStrategy
    {
        private double[] _theta;
        private double[] _radii;
        private double _maxRadius;

        public PolarPlotStrategy(double param, string func1Name, string func2Name)
            : base(param, func1Name, func2Name) { }

        public override void Build(double start, double end, int numPoints1, int numPoints2,
            Graphics graphics, int width, int height, string func1Name, string func2Name, double param)
        {
            if (numPoints1 < 2) return;

            var evaluator = new PolarFunctionEvaluator(_param, _func1Name);
            var points = PointGenerator.GeneratePolarPoints(start, end, numPoints1, evaluator);
            _theta = points.theta;
            _radii = points.radii;
            _maxRadius = _radii.Select(Math.Abs).DefaultIfEmpty(1).Max();
        }

        public override void Draw(Graphics graphics, int width, int height)
        {
            if (_theta == null || _radii == null) return;

            var gridRenderer = new PolarGridRenderer(graphics);
            gridRenderer.Draw(graphics, width, height, _maxRadius);
            DrawPolarCurve(_theta, _radii, _maxRadius, graphics, width, height);
        }

        private void DrawPolarCurve(double[] theta, double[] radii, double maxRadius,
            Graphics graphics, int width, int height)
        {
            var pen = new Pen(Color.Red, 2);

            for (int i = 1; i < theta.Length; i++)
            {
                var point1 = CoordinateTransformer.TransformPolar(theta[i - 1], radii[i - 1], maxRadius, width, height);
                var point2 = CoordinateTransformer.TransformPolar(theta[i], radii[i], maxRadius, width, height);
                graphics.DrawLine(pen, point1, point2);
            }
        }
    }

    public class CartesianPlotStrategy : BasePlotStrategy
    {
        private double[] _x1, _y1, _x2, _y2;
        private double _minX, _maxX, _minY, _maxY;
        private const int MARGIN = 20;

        public CartesianPlotStrategy(double param, string func1Name, string func2Name)
            : base(param, func1Name, func2Name) { }

        public override void Build(double start, double end, int numPoints1, int numPoints2,
            Graphics graphics, int width, int height, string func1Name, string func2Name, double param)
        {
            if (numPoints1 < 2 || numPoints2 < 1) return;

            var evaluator1 = new CartesianFunctionEvaluator(_param, _func1Name);
            var evaluator2 = new CartesianFunctionEvaluator(_param, _func2Name);

            var points1 = PointGenerator.GenerateCartesianPoints(start, end, numPoints1, evaluator1);
            var points2 = PointGenerator.GenerateCartesianPoints(start, end, numPoints2, evaluator2);

            _x1 = points1.x;
            _y1 = points1.y;
            _x2 = points2.x;
            _y2 = points2.y;
            _minX = start;
            _maxX = end;

            var bounds = BoundsCalculator.CalculateYBounds(_y1, _y2);
            _minY = bounds.minY;
            _maxY = bounds.maxY;
        }

        public override void Draw(Graphics graphics, int width, int height)
        {
            if (_x1 == null || _y1 == null || _x2 == null || _y2 == null) return;

            var gridRenderer = new CartesianGridRenderer(graphics);
            gridRenderer.Draw(graphics, width, height, _minX, _maxX, _minY, _maxY, MARGIN);

            DrawCartesianCurve(_x1, _y1, graphics, width, height, new Pen(Color.Red, 2), false);
            DrawCartesianCurve(_x2, _y2, graphics, width, height, new Pen(Color.Green, 2), true);
        }

        private void DrawCartesianCurve(double[] x, double[] y, Graphics graphics,
            int width, int height, Pen pen, bool drawPoints)
        {
            if (drawPoints)
            {
                // Draw points for second function
                for (int i = 0; i < x.Length; i++)
                {
                    var point = CoordinateTransformer.TransformCartesian(x[i], y[i], _minX, _maxX, _minY, _maxY,
                        width, height, MARGIN);
                    graphics.DrawRectangle(pen, point.X - 3, point.Y - 3, 6, 6);
                }
            }
            else
            {
                // Draw lines for first function
                for (int i = 1; i < x.Length; i++)
                {
                    var point1 = CoordinateTransformer.TransformCartesian(x[i - 1], y[i - 1], _minX, _maxX, _minY, _maxY,
                        width, height, MARGIN);
                    var point2 = CoordinateTransformer.TransformCartesian(x[i], y[i], _minX, _maxX, _minY, _maxY,
                        width, height, MARGIN);
                    graphics.DrawLine(pen, point1, point2);
                }
            }
        }
    }

    // Grid Renderer Implementations with Corrected Axes
    public class CartesianGridRenderer : BaseGridRenderer
    {
        public CartesianGridRenderer(Graphics graphics) : base(graphics) { }

        public override void Draw(Graphics graphics, int width, int height, params object[] parameters)
        {
            if (parameters.Length < 5) return;

            double minX = (double)parameters[0];
            double maxX = (double)parameters[1];
            double minY = (double)parameters[2];
            double maxY = (double)parameters[3];
            int margin = (int)parameters[4];

            // Draw grid lines first
            for (int i = 0; i <= 10; i++)
            {
                var x = minX + i * (maxX - minX) / 10;
                var y = minY + i * (maxY - minY) / 10;

                // Vertical lines
                var startV = CoordinateTransformer.TransformCartesian(x, minY, minX, maxX, minY, maxY, width, height, margin);
                var endV = CoordinateTransformer.TransformCartesian(x, maxY, minX, maxX, minY, maxY, width, height, margin);
                _graphics.DrawLine(_gridPen, startV, endV);

                // Horizontal lines
                var startH = CoordinateTransformer.TransformCartesian(minX, y, minX, maxX, minY, maxY, width, height, margin);
                var endH = CoordinateTransformer.TransformCartesian(maxX, y, minX, maxX, minY, maxY, width, height, margin);
                _graphics.DrawLine(_gridPen, startH, endH);
            }

            // Draw axes with thicker black lines (ON TOP of grid)
            var axisPen = new Pen(Color.Black, 2);

            // X-axis
            var xAxisStart = CoordinateTransformer.TransformCartesian(minX, 0, minX, maxX, minY, maxY, width, height, margin);
            var xAxisEnd = CoordinateTransformer.TransformCartesian(maxX, 0, minX, maxX, minY, maxY, width, height, margin);
            _graphics.DrawLine(axisPen, xAxisStart, xAxisEnd);

            // Y-axis
            var yAxisStart = CoordinateTransformer.TransformCartesian(0, minY, minX, maxX, minY, maxY, width, height, margin);
            var yAxisEnd = CoordinateTransformer.TransformCartesian(0, maxY, minX, maxX, minY, maxY, width, height, margin);
            _graphics.DrawLine(axisPen, yAxisStart, yAxisEnd);

            // Draw axis markings and labels
            DrawAxisMarkings(minX, maxX, minY, maxY, width, height, margin);
        }

        private void DrawAxisMarkings(double minX, double maxX, double minY, double maxY, int width, int height, int margin)
        {
            var markingPen = new Pen(Color.Black, 2);
            var labelFont = new Font("Arial", 8);
            var labelBrush = Brushes.Black;

            // X-axis markings
            for (int i = 0; i <= 10; i++)
            {
                double xValue = minX + i * (maxX - minX) / 10;
                var xPoint = CoordinateTransformer.TransformCartesian(xValue, 0, minX, maxX, minY, maxY, width, height, margin);

                // Draw tick mark
                _graphics.DrawLine(markingPen, xPoint.X, xPoint.Y - 5, xPoint.X, xPoint.Y + 5);

                // Draw label
                string label = xValue.ToString("F1");
                var labelSize = _graphics.MeasureString(label, labelFont);
                _graphics.DrawString(label, labelFont, labelBrush,
                    xPoint.X - labelSize.Width / 2, xPoint.Y + 8);
            }

            // Y-axis markings
            for (int i = 0; i <= 10; i++)
            {
                double yValue = minY + i * (maxY - minY) / 10;
                var yPoint = CoordinateTransformer.TransformCartesian(0, yValue, minX, maxX, minY, maxY, width, height, margin);

                // Draw tick mark
                _graphics.DrawLine(markingPen, yPoint.X - 5, yPoint.Y, yPoint.X + 5, yPoint.Y);

                // Draw label
                string label = yValue.ToString("F1");
                var labelSize = _graphics.MeasureString(label, labelFont);
                _graphics.DrawString(label, labelFont, labelBrush,
                    yPoint.X - labelSize.Width - 5, yPoint.Y - labelSize.Height / 2);
            }

            // Draw origin label (0,0)
            var originPoint = CoordinateTransformer.TransformCartesian(0, 0, minX, maxX, minY, maxY, width, height, margin);
            _graphics.DrawString("0", labelFont, labelBrush, originPoint.X - 12, originPoint.Y + 5);
        }
    }

    public class PolarGridRenderer : BaseGridRenderer
    {
        public PolarGridRenderer(Graphics graphics) : base(graphics) { }

        public override void Draw(Graphics graphics, int width, int height, params object[] parameters)
        {
            if (parameters.Length < 1) return;

            double maxRadius = (double)parameters[0];
            double scale = Math.Min(width, height) / 2.0 / maxRadius * 0.85;
            var center = new Point(width / 2, height / 2);

            // Draw concentric circles with labels (NO AXES - just grid)
            for (int i = 1; i <= 5; i++)
            {
                float radius = (float)(maxRadius * scale * i / 5);
                _graphics.DrawEllipse(_gridPen, center.X - radius, center.Y - radius, 2 * radius, 2 * radius);

                // Draw radius labels on the positive x-axis
                double radiusValue = maxRadius * i / 5;
                string label = radiusValue.ToString("F1");
                var labelSize = _graphics.MeasureString(label, _labelFont);
                _graphics.DrawString(label, _labelFont, _labelBrush,
                    center.X + radius - labelSize.Width / 2, center.Y + 5);
            }

            // Draw radial lines with angle labels (NO THICK AXES - just grid lines)
            for (int i = 0; i < 12; i++)
            {
                double angle = i * Math.PI / 6;
                var endPoint = CoordinateTransformer.TransformPolar(angle, maxRadius, maxRadius, width, height);
                _graphics.DrawLine(_gridPen, center, endPoint);

                // Draw angle labels
                DrawAngleLabel(angle, maxRadius, width, height, i);
            }
        }

        private void DrawAngleLabel(double angle, double maxRadius, int width, int height, int index)
        {
            var center = new Point(width / 2, height / 2);
            double labelRadius = maxRadius * Math.Min(width, height) / 2.0 / maxRadius * 0.85 + 20;

            int degrees = (int)(angle * 180 / Math.PI);
            string label = $"{degrees}°";

            double x = center.X + labelRadius * Math.Cos(angle);
            double y = center.Y - labelRadius * Math.Sin(angle);

            var labelSize = _graphics.MeasureString(label, _labelFont);
            _graphics.DrawString(label, _labelFont, _labelBrush,
                (float)(x - labelSize.Width / 2), (float)(y - labelSize.Height / 2));
        }
    }

    // Simplified Draw Class (Facade)
    public class Draw
    {
        private readonly IPlotStrategy _plotStrategy;

        public Draw(double param, string func1, string func2, string plotMode)
        {
            _plotStrategy = plotMode == "Polar coordinates"
                ? (IPlotStrategy)new PolarPlotStrategy(param, func1, func2)
                : new CartesianPlotStrategy(param, func1, func2);
        }

        public void Build(double start, double end, int numPoints1, int numPoints2,
            Graphics graphics, int width, int height, string func1Name, string func2Name, double param)
        {
            _plotStrategy.Build(start, end, numPoints1, numPoints2, graphics, width, height, func1Name, func2Name, param);
        }

        public void DrawPlot(Graphics graphics, int width, int height)
        {
            _plotStrategy.Draw(graphics, width, height);
        }
    }

    // Original supporting classes (unchanged)
    public interface IFunctionEvaluator
    {
        double Evaluate(double input);
    }

    public class CartesianFunctionEvaluator : IFunctionEvaluator
    {
        private readonly double _k;
        private readonly string _function;

        public CartesianFunctionEvaluator(double param, string function)
        {
            _k = param;
            _function = function;
        }

        public double Evaluate(double x)
        {
            switch (_function)
            {
                case "sin(x)": return Math.Sin(x);
                case "cos(x)": return Math.Cos(x);
                case "sin(k*x)": return Math.Sin(_k * x);
                case "cos(k*x)": return Math.Cos(_k * x);
                case "x": return x;
                case "x^2": return x * x;
                default: return 0;
            }
        }
    }

    public class PolarFunctionEvaluator : IFunctionEvaluator
    {
        private readonly double _k;
        private readonly string _function;

        public PolarFunctionEvaluator(double param, string function)
        {
            _k = param;
            _function = function;
        }

        public double Evaluate(double theta)
        {
            switch (_function)
            {
                case "Cardioid: r = 1 - cos(θ)": return 1 - Math.Cos(theta);
                case "Rose: r = cos(kθ)": return Math.Cos(_k * theta);
                case "Spiral: r = kθ": return _k * theta;
                case "Lemniscate: r = sqrt(|cos(2θ)|)": return Math.Sqrt(Math.Abs(Math.Cos(2 * theta)));
                default: return 0;
            }
        }
    }

    public class CoordinateTransformer
    {
        public static Point TransformCartesian(double x, double y,
            double minX, double maxX, double minY, double maxY,
            int width, int height, int margin)
        {
            double kx = (width - 2 * margin) / (maxX - minX);
            double ky = (height - 2 * margin) / (maxY - minY);

            return new Point(
                (int)(margin + (x - minX) * kx),
                (int)(height - margin - (y - minY) * ky)
            );
        }

        public static Point TransformPolar(double theta, double radius,
            double maxRadius, int width, int height)
        {
            double scale = Math.Min(width, height) / 2.0 / maxRadius * 0.85;
            double x = radius * Math.Cos(theta);
            double y = radius * Math.Sin(theta);

            return new Point(
                (int)(width / 2 + x * scale),
                (int)(height / 2 - y * scale)
            );
        }
    }

    public class PointGenerator
    {
        public static (double[] x, double[] y) GenerateCartesianPoints(double start, double end, int count, IFunctionEvaluator evaluator)
        {
            double[] x = new double[count];
            double[] y = new double[count];

            double step = (end - start) / (count - 1);

            for (int i = 0; i < count; i++)
            {
                x[i] = start + i * step;
                y[i] = evaluator.Evaluate(x[i]);
            }

            return (x, y);
        }

        public static (double[] theta, double[] radii) GeneratePolarPoints(double start, double end, int count, IFunctionEvaluator evaluator)
        {
            double[] theta = new double[count];
            double[] radii = new double[count];

            double step = (end - start) / (count - 1);

            for (int i = 0; i < count; i++)
            {
                theta[i] = start + i * step;
                radii[i] = evaluator.Evaluate(theta[i]);
            }

            return (theta, radii);
        }
    }

    public class BoundsCalculator
    {
        public static (double minY, double maxY) CalculateYBounds(double[] y1, double[] y2)
        {
            double minY1 = y1.Min();
            double maxY1 = y1.Max();
            double minY2 = y2.Min();
            double maxY2 = y2.Max();

            double minY = Math.Min(minY1, minY2);
            double maxY = Math.Max(maxY1, maxY2);

            if (minY == maxY)
            {
                maxY += 1;
            }

            return (minY, maxY);
        }
    }
}