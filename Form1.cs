using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace lab12_1
{
    public partial class Form1 : Form
    {
        private PlotParameters _currentParameters;
        private double[] xData, yData, fittedY;
        private double[] _fullExampleX, _fullExampleY;
        private bool _showLSQPlot = false;

        private double[] _polynomialCoefficients;
        private double[] _gaussianParameters;
        private int _currentDegree;
        private int _currentGaussianCount;

        private double _polyXMean = 0;
        private double _polyXStd = 1;


        private double _polyXMin;
        private double _polyXMax;
        private double _polyXRange;

        public Form1()
        {
            InitializeComponent();
            _currentParameters = new PlotParameters();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbPlotMode.SelectedIndex = 0;
            LoadFunctionLists();

            // Initialize Least Squares tab
            cmbMethodType.SelectedIndex = 0;
            cmbPolyDegree.SelectedIndex = 0;
            cmbGaussianCount.SelectedIndex = 1;
            UpdateMethodVisibility();
            LoadExampleData();
        }

        private void LoadFunctionLists()
        {
            bool isPolar = cmbPlotMode.SelectedItem?.ToString() == "Polar coordinates";
            FunctionListManager.LoadFunctions(cmbFunc1, cmbFunc2, isPolar);
        }

        private void btnBuild_Click(object sender, EventArgs e)
        {
            _showLSQPlot = false;
            if (!InputValidator.TryParseInputs(txtA.Text, txtB.Text, txtNe.Text, txtNgr.Text, txtParam.Text,
                cmbPlotMode.SelectedItem?.ToString(), out _currentParameters))
            {
                MessageBox.Show("The boundaries or parameters were entered incorrectly.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            pictureBox1.Invalidate();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you really want to exit?", "Exit",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Close();
            }
        }

        private void btnLeastSquares_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage2;
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            if (_showLSQPlot)
            {
                DrawLSQPlot(e.Graphics);
            }
            else
            {
                DrawGraphPlot(e.Graphics);
            }
        }

        private void DrawGraphPlot(Graphics graphics)
        {
            if (_currentParameters == null) return;

            string func1 = cmbFunc1.SelectedItem?.ToString() ?? "";
            string func2 = cmbPlotMode.SelectedItem?.ToString() == "Polar coordinates"
                ? ""
                : cmbFunc2.SelectedItem?.ToString() ?? "";

            var draw = new Draw(_currentParameters.Param, func1, func2, cmbPlotMode.SelectedItem?.ToString());
            draw.Build(_currentParameters.Start, _currentParameters.End,
                _currentParameters.NumPoints1, _currentParameters.NumPoints2,
                graphics, pictureBox1.Width, pictureBox1.Height,
                func1, func2, _currentParameters.Param);
            draw.DrawPlot(graphics, pictureBox1.Width, pictureBox1.Height);
        }

        private void DrawLSQPlot(Graphics graphics)
        {
            if (xData == null || fittedY == null) return;

            graphics.Clear(Color.White);
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int width = pictureBox1.Width;
            int height = pictureBox1.Height;
            int margin = 40;

            double minX = xData.Min();
            double maxX = xData.Max();
            double minY = Math.Min(yData.Min(), fittedY.Min());
            double maxY = Math.Max(yData.Max(), fittedY.Max());

            double yRange = maxY - minY;
            minY -= yRange * 0.1;
            maxY += yRange * 0.1;

            Func<double, float> transformX = x => margin + (float)((x - minX) / (maxX - minX) * (width - 2 * margin));
            Func<double, float> transformY = y => height - margin - (float)((y - minY) / (maxY - minY) * (height - 2 * margin));

            // Draw axes
            using (Pen axisPen = new Pen(Color.Black, 1))
            {
                graphics.DrawLine(axisPen, margin, height - margin, width - margin, height - margin);
                graphics.DrawLine(axisPen, margin, margin, margin, height - margin);
            }

            // Draw original data points
            using (Brush pointBrush = new SolidBrush(Color.Blue))
            {
                for (int i = 0; i < xData.Length; i++)
                {
                    float x = transformX(xData[i]);
                    float y = transformY(yData[i]);
                    graphics.FillEllipse(pointBrush, x - 3, y - 3, 6, 6);
                }
            }

            // Draw fitted curve using stored parameters
            using (Pen fitPen = new Pen(Color.Red, 2))
            {
                int plotPoints = 1000;
                double[] plotX = new double[plotPoints];
                double[] plotY = new double[plotPoints];

                for (int i = 0; i < plotPoints; i++)
                {
                    plotX[i] = minX + i * (maxX - minX) / (plotPoints - 1);
                }

                if (cmbMethodType.SelectedIndex == 0 && _polynomialCoefficients != null)
                {
                    // Use stored polynomial coefficients
                    for (int i = 0; i < plotPoints; i++)
                    {
                        plotY[i] = EvaluatePolynomial(plotX[i], _polynomialCoefficients);
                    }
                }
                else if (_gaussianParameters != null)
                {
                    // Use stored Gaussian parameters
                    for (int i = 0; i < plotPoints; i++)
                    {
                        plotY[i] = CalculateGaussianValue(plotX[i], _gaussianParameters, _currentGaussianCount);
                    }
                }

                for (int i = 1; i < plotPoints; i++)
                {
                    float x1 = transformX(plotX[i - 1]);
                    float y1 = transformY(plotY[i - 1]);
                    float x2 = transformX(plotX[i]);
                    float y2 = transformY(plotY[i]);
                    graphics.DrawLine(fitPen, x1, y1, x2, y2);
                }
            }

            // Draw legend
            graphics.DrawString("Original Data", new Font("Arial", 8), Brushes.Blue, width - 120, margin);
            graphics.DrawString("Fitted Curve", new Font("Arial", 8), Brushes.Red, width - 120, margin + 15);

            string method = cmbMethodType.SelectedIndex == 0 ?
                $"Polynomial Degree {_currentDegree}" :
                $"{_currentGaussianCount} Gaussians";
            graphics.DrawString($"Least Squares Fit: {method}", new Font("Arial", 10, FontStyle.Bold),
                Brushes.Black, width / 2 - 100, 10);
        }


        private void cmbPlotMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isPolar = cmbPlotMode.SelectedItem?.ToString() == "Polar coordinates";

            UIHelper.TogglePolarModeControls(txtNgr, label5, cmbFunc2, label8, isPolar);
            LoadFunctionLists();
            pictureBox1.Invalidate();
        }

        // Least Squares Methods
        private void cmbMethodType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateMethodVisibility();
        }

        private void UpdateMethodVisibility()
        {
            bool isLinear = cmbMethodType.SelectedIndex == 0;

            label2.Visible = isLinear;
            cmbPolyDegree.Visible = isLinear;
            label3.Visible = !isLinear;
            cmbGaussianCount.Visible = !isLinear;
        }

        private void btnLoadData_Click(object sender, EventArgs e)
        {
            LoadExampleData();
        }

        private void LoadExampleData()
        {
            _fullExampleX = new double[] {
        8.51602E+01, 8.735245E+01, 8.929174E+01, 9.114671E+01, 9.274874E+01,
        9.401349E+01, 9.544688E+01, 9.578415E+01, 9.738617E+01, 9.806071E+01,
        9.881956E+01, 1.0008432E+02, 1.0160202E+02, 1.039629E+02, 1.0581788E+02,
        1.0834739E+02, 1.118887E+02, 1.1416526E+02, 1.1585160E+02, 1.1661046E+02,
        1.1770658E+02, 1.1956155E+02, 1.2082631E+02, 1.2158516E+02, 1.2352445E+02,
        1.2546374E+02, 1.2698145E+02, 1.2917369E+02, 1.3102867E+02, 1.3229342E+02,
        1.3465430E+02, 1.3591906E+02, 1.3844857E+02, 1.4072513E+02, 1.4401349E+02,
        1.4721754E+02, 1.5286678E+02, 1.5868465E+02, 1.6627319E+02, 1.7841484E+02,
        1.8701518E+02, 1.9915683E+02, 2.1576728E+02, 2.3473862E+02, 2.6087690E+02,
        2.9519393E+02
    };

            _fullExampleY = new double[] {
        2.409070E+00, 3.448280E+00, 5.999060E+00, 9.541800E+00, 1.388758E+01,
        1.761927E+01, 2.281530E+01, 2.678318E+01, 3.278224E+01, 3.684459E+01,
        3.930090E+01, 4.034010E+01, 4.100142E+01, 4.095418E+01, 4.038734E+01,
        4.152102E+01, 4.633916E+01, 5.040151E+01, 5.592820E+01, 6.079358E+01,
        6.447803E+01, 7.482286E+01, 7.789325E+01, 7.987718E+01, 8.134152E+01,
        8.049126E+01, 7.817667E+01, 7.057156E+01, 6.017950E+01, 4.657534E+01,
        3.401039E+01, 2.616911E+01, 1.880019E+01, 1.341521E+01, 8.786020E+00,
        6.188000E+00, 4.251300E+00, 3.070380E+00, 2.786960E+00, 2.172890E+00,
        1.700520E+00, 1.794990E+00, 1.747760E+00, 1.653280E+00, 1.417100E+00,
        1.322630E+00
    };

            dataGridView.Rows.Clear();
            for (int i = 0; i < _fullExampleX.Length; i++)
            {
                dataGridView.Rows.Add(_fullExampleX[i].ToString("F6"), _fullExampleY[i].ToString("F6"));
            }

            // Set the full dataset arrays
            xData = _fullExampleX;
            yData = _fullExampleY;

            // Set reasonable initial parameters for the full dataset
            UpdateParameterExamples();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            CalculateFit();
        }


        private double EvaluatePolynomial(double x, double[] coefficients)
        {
            double scaledX = (x - _polyXMean) / _polyXStd;
            double result = 0;
            double power = 1;

            // Use Horner's method for more stable polynomial evaluation
            for (int i = coefficients.Length - 1; i >= 0; i--)
            {
                result = result * scaledX + coefficients[i];
            }

            return result;
        }
        /*        private double EvaluatePolynomial(double x, double[] coefficients)
                {
                    // Convert x to [-1, 1] interval
                    double z = 2 * (x - _polyXMin) / _polyXRange - 1;

                    // Evaluate using Legendre polynomials
                    double result = 0;
                    int degree = coefficients.Length - 1;

                    if (degree >= 0) result += coefficients[0];
                    if (degree >= 1) result += coefficients[1] * z;
                    if (degree >= 2) result += coefficients[2] * (3 * z * z - 1) / 2;
                    if (degree >= 3) result += coefficients[3] * (5 * z * z * z - 3 * z) / 2;
                    if (degree >= 4) result += coefficients[4] * (35 * z * z * z * z - 30 * z * z + 3) / 8;
                    if (degree >= 5) result += coefficients[5] * (63 * z * z * z * z * z - 70 * z * z * z + 15 * z) / 8;

                    return result;
                }*/


        // Add this right after EvaluatePolynomial
        private double[] EvaluatePolynomialArray(double[] x, double[] coefficients)
        {
            double[] result = new double[x.Length];
            for (int i = 0; i < x.Length; i++)
            {
                result[i] = EvaluatePolynomial(x[i], coefficients);
            }
            return result;
        }

        private void CalculateFit()
        {
            try
            {
                var dataPoints = new List<(double x, double y)>();
                foreach (DataGridViewRow row in dataGridView.Rows)
                {
                    if (row.IsNewRow) continue;
                    if (double.TryParse(row.Cells[0].Value?.ToString(), out double x) &&
                        double.TryParse(row.Cells[1].Value?.ToString(), out double y))
                    {
                        dataPoints.Add((x, y));
                    }
                }

                if (dataPoints.Count < 2)
                {
                    MessageBox.Show("Not enough valid data points.");
                    return;
                }

                xData = dataPoints.Select(p => p.x).ToArray();
                yData = dataPoints.Select(p => p.y).ToArray();

                if (cmbMethodType.SelectedIndex == 0)
                {
                    // Polynomial fitting - use the improved version
                    _currentDegree = int.Parse(cmbPolyDegree.SelectedItem.ToString());

                    if (dataPoints.Count <= _currentDegree)
                    {
                        MessageBox.Show($"For polynomial degree {_currentDegree}, you need at least {_currentDegree + 1} data points.",
                            "Insufficient Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    try
                    {
                        _polynomialCoefficients = FitPolynomial(xData, yData, _currentDegree);
                        fittedY = EvaluatePolynomialArray(xData, _polynomialCoefficients);
                        DisplayPolynomialResults(_currentDegree);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Polynomial fitting failed: {ex.Message}\n\nTry using a lower polynomial degree.",
                            "Fitting Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                else
                {
                    // Gaussian fitting - use gradient descent for stability
                    _currentGaussianCount = int.Parse(cmbGaussianCount.SelectedItem.ToString());
                    double[] initialParams = ParseInitialParameters(_currentGaussianCount);

                    _gaussianParameters = FitGaussiansGradientDescent(xData, yData, _currentGaussianCount, initialParams);
                    fittedY = CalculateGaussianValues(xData, _gaussianParameters, _currentGaussianCount);
                    DisplayGaussianResults(_currentGaussianCount);
                }

                btnPlotLSQ.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in calculation: {ex.Message}",
                    "Calculation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // FIXED POLYNOMIAL LEAST SQUARES METHODS
        private double[] FitPolynomial(double[] x, double[] y, int degree)
        {
            if (degree <= 2)
                return FitPolynomialWithQR(x, y, degree);
            else
                return FitPolynomialWithRidge(x, y, degree);
        }




        private double[] FitPolynomialWithQR(double[] x, double[] y, int degree)
        {
            int n = x.Length;
            if (n <= degree)
            {
                throw new ArgumentException($"Number of data points ({n}) must be greater than polynomial degree ({degree})");
            }

            // Scale and center the data
            double xMean = x.Average();
            double xStd = Math.Sqrt(x.Select(xi => Math.Pow(xi - xMean, 2)).Average());
            if (xStd < 1e-12) xStd = 1.0;

            _polyXMean = xMean;
            _polyXStd = xStd;

            // Build scaled Vandermonde matrix
            double[,] A = new double[n, degree + 1];
            for (int i = 0; i < n; i++)
            {
                double xs = (x[i] - xMean) / xStd;
                double xp = 1.0;
                for (int j = 0; j <= degree; j++)
                {
                    A[i, j] = xp;
                    xp *= xs;
                }
            }

            // Solve using QR decomposition (Modified Gram-Schmidt)
            return SolveWithQR(A, y);
        }

        private double[] FitPolynomialWithRidge(double[] x, double[] y, int degree)
        {
            int n = x.Length;
            if (n <= degree)
            {
                throw new ArgumentException($"Number of data points ({n}) must be greater than polynomial degree ({degree})");
            }

            // Scale and center the data
            double xMean = x.Average();
            double xStd = Math.Sqrt(x.Select(xi => Math.Pow(xi - xMean, 2)).Average());
            if (xStd < 1e-12) xStd = 1.0;

            _polyXMean = xMean;
            _polyXStd = xStd;

            // Build scaled Vandermonde matrix
            double[,] A = new double[n, degree + 1];
            for (int i = 0; i < n; i++)
            {
                double xs = (x[i] - xMean) / xStd;
                double xp = 1.0;
                for (int j = 0; j <= degree; j++)
                {
                    A[i, j] = xp;
                    xp *= xs;
                }
            }

            int cols = degree + 1;

            // Compute ATA = A^T * A
            double[,] ATA = new double[cols, cols];
            for (int i = 0; i < cols; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    double sum = 0;
                    for (int k = 0; k < n; k++)
                    {
                        sum += A[k, i] * A[k, j];
                    }
                    ATA[i, j] = sum;
                }
            }

            // Compute ATy = A^T * y
            double[] ATy = new double[cols];
            for (int i = 0; i < cols; i++)
            {
                double sum = 0;
                for (int k = 0; k < n; k++)
                {
                    sum += A[k, i] * y[k];
                }
                ATy[i] = sum;
            }

            // Adaptive regularization strength
            double lambda = 1e-8 * ATA[0, 0]; // Scale to matrix magnitude

            // Add regularization: ATA + lambda * I
            for (int i = 0; i < cols; i++)
            {
                ATA[i, i] += lambda;
            }

            try
            {
                // Cholesky decomposition
                double[,] L = CholeskyDecompose(ATA, cols);

                // Solve L * z = ATy
                double[] z = SolveLower(L, ATy, cols);

                // Solve L^T * c = z
                return SolveUpperFromLower(L, z, cols);
            }
            catch
            {
                // Fallback to QR if Cholesky fails
                return SolveWithQR(A, y);
            }
        }

        private double[,] CholeskyDecompose(double[,] matrix, int n)
        {
            double[,] L = new double[n, n];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j <= i; j++)
                {
                    double sum = matrix[i, j];
                    for (int k = 0; k < j; k++)
                    {
                        sum -= L[i, k] * L[j, k];
                    }
                    if (i == j)
                    {
                        if (sum < 1e-14)
                            throw new InvalidOperationException("Matrix not positive definite");
                        L[i, j] = Math.Sqrt(sum);
                    }
                    else
                    {
                        L[i, j] = sum / L[j, j];
                    }
                }
            }
            return L;
        }

        private double[] SolveLower(double[,] L, double[] b, int n)
        {
            double[] x = new double[n];
            for (int i = 0; i < n; i++)
            {
                double sum = b[i];
                for (int j = 0; j < i; j++)
                {
                    sum -= L[i, j] * x[j];
                }
                if (Math.Abs(L[i, i]) < 1e-14)
                    throw new InvalidOperationException("Singular matrix in forward substitution");
                x[i] = sum / L[i, i];
            }
            return x;
        }

        private double[] SolveUpperFromLower(double[,] L, double[] b, int n)
        {
            double[] x = new double[n];
            for (int i = n - 1; i >= 0; i--)
            {
                double sum = b[i];
                for (int j = i + 1; j < n; j++)
                {
                    sum -= L[j, i] * x[j]; // L^T[i,j] = L[j,i]
                }
                if (Math.Abs(L[i, i]) < 1e-14)
                    throw new InvalidOperationException("Singular matrix in backward substitution");
                x[i] = sum / L[i, i];
            }
            return x;
        }

        private double[] SolveWithQR(double[,] A, double[] y)
        {
            int m = A.GetLength(0); // rows
            int n = A.GetLength(1); // cols (degree + 1)

            // Copy A and y to avoid modifying originals
            double[,] Q = new double[m, n];
            double[,] R = new double[n, n];
            double[] b = (double[])y.Clone();

            // Initialize Q with A
            for (int i = 0; i < m; i++)
                for (int j = 0; j < n; j++)
                    Q[i, j] = A[i, j];

            // Modified Gram-Schmidt
            for (int k = 0; k < n; k++)
            {
                // Compute norm of k-th column
                double norm = 0;
                for (int i = 0; i < m; i++)
                    norm += Q[i, k] * Q[i, k];
                norm = Math.Sqrt(norm);

                if (norm < 1e-14)
                    throw new InvalidOperationException("Matrix is rank-deficient");

                R[k, k] = norm;

                // Normalize k-th column of Q
                for (int i = 0; i < m; i++)
                    Q[i, k] /= norm;

                // Orthogonalize remaining columns against k-th
                for (int j = k + 1; j < n; j++)
                {
                    double dot = 0;
                    for (int i = 0; i < m; i++)
                        dot += Q[i, k] * Q[i, j];
                    R[k, j] = dot;
                    for (int i = 0; i < m; i++)
                        Q[i, j] -= dot * Q[i, k];
                }
            }

            // Compute Q^T * b
            double[] Qtb = new double[n];
            for (int i = 0; i < n; i++)
            {
                double sum = 0;
                for (int j = 0; j < m; j++)
                    sum += Q[j, i] * b[j];
                Qtb[i] = sum;
            }

            // Back-substitution to solve R * x = Qtb
            double[] x = new double[n];
            for (int i = n - 1; i >= 0; i--)
            {
                double sum = Qtb[i];
                for (int j = i + 1; j < n; j++)
                    sum -= R[i, j] * x[j];
                if (Math.Abs(R[i, i]) < 1e-14)
                    throw new InvalidOperationException("Singular system in back-substitution");
                x[i] = sum / R[i, i];
            }

            return x;
        }





        // IMPROVED GRADIENT DESCENT IMPLEMENTATION
        private double[] FitGaussiansGradientDescent(double[] x, double[] y, int gaussianCount, double[] initialParams)
        {
            int maxIterations = 2000;
            double learningRate = 0.0001;
            double momentum = 0.9;

            double[] parameters = (double[])initialParams.Clone();
            double[] previousGradient = new double[parameters.Length];
            double bestError = CalculateError(x, y, parameters, gaussianCount);
            double[] bestParameters = (double[])parameters.Clone();

            int noImprovementCount = 0;
            const int maxNoImprovement = 100;

            for (int iter = 0; iter < maxIterations; iter++)
            {
                // Calculate gradient
                double[] gradient = CalculateGradient(x, y, parameters, gaussianCount);

                // Apply momentum and update parameters
                for (int i = 0; i < parameters.Length; i++)
                {
                    previousGradient[i] = momentum * previousGradient[i] + learningRate * gradient[i];
                    parameters[i] -= previousGradient[i];
                }

                // Apply constraints
                ApplyParameterConstraints(parameters, x);

                // Calculate new error
                double currentError = CalculateError(x, y, parameters, gaussianCount);

                // Adaptive learning rate
                if (currentError < bestError)
                {
                    // Error decreased - keep these parameters
                    bestError = currentError;
                    bestParameters = (double[])parameters.Clone();
                    noImprovementCount = 0;

                    // Slightly increase learning rate if we're making good progress
                    if (iter % 100 == 0)
                        learningRate = Math.Min(learningRate * 1.05, 0.001);
                }
                else
                {
                    // Error increased - revert to best parameters and decrease learning rate
                    parameters = (double[])bestParameters.Clone();
                    learningRate *= 0.7;
                    noImprovementCount++;

                    // Reset momentum when we decrease learning rate significantly
                    if (learningRate < 1e-8)
                        Array.Clear(previousGradient, 0, previousGradient.Length);
                }

                // Check convergence
                if (noImprovementCount >= maxNoImprovement || learningRate < 1e-10)
                    break;
            }

            return bestParameters;
        }

        private double[] CalculateGradient(double[] x, double[] y, double[] parameters, int gaussianCount)
        {
            int m = gaussianCount * 3;
            double[] gradient = new double[m];
            int n = x.Length;

            for (int dataIdx = 0; dataIdx < n; dataIdx++)
            {
                double xi = x[dataIdx];
                double yi = y[dataIdx];
                double modelValue = CalculateGaussianValue(xi, parameters, gaussianCount);
                double error = modelValue - yi;

                for (int g = 0; g < gaussianCount; g++)
                {
                    int baseIdx = g * 3;
                    double k1 = parameters[baseIdx];
                    double k2 = Math.Max(parameters[baseIdx + 1], 1e-6); // Prevent division by zero
                    double k3 = parameters[baseIdx + 2];

                    double diff = xi - k3;
                    double k2Squared = k2 * k2;
                    double exponent = -(diff * diff) / k2Squared;

                    // Clamp exponent to prevent overflow
                    exponent = Math.Max(Math.Min(exponent, 100), -100);

                    double expTerm = Math.Exp(exponent);
                    double gaussianValue = k1 * expTerm;

                    // Calculate partial derivatives with gradient clipping
                    double dE_dk1 = 2 * error * expTerm;
                    double dE_dk2 = 2 * error * k1 * expTerm * (2 * diff * diff) / (k2 * k2Squared);
                    double dE_dk3 = 2 * error * k1 * expTerm * (2 * diff) / k2Squared;

                    // Add to gradient with clipping to prevent exploding gradients
                    gradient[baseIdx] += ClipGradient(dE_dk1, 1000);
                    gradient[baseIdx + 1] += ClipGradient(dE_dk2, 1000);
                    gradient[baseIdx + 2] += ClipGradient(dE_dk3, 1000);
                }
            }

            // Normalize gradient by number of data points
            for (int i = 0; i < gradient.Length; i++)
            {
                gradient[i] /= n;
            }

            return gradient;
        }

        private double ClipGradient(double gradient, double maxValue)
        {
            if (double.IsNaN(gradient) || double.IsInfinity(gradient))
                return 0;

            return Math.Max(Math.Min(gradient, maxValue), -maxValue);
        }

        private void ApplyParameterConstraints(double[] parameters, double[] xData)
        {
            if (xData == null || xData.Length == 0) return;

            double xMin = xData.Min();
            double xMax = xData.Max();
            double yMax = yData.Max();
            double xRange = xMax - xMin;

            for (int i = 0; i < parameters.Length; i += 3)
            {
                // k1 (amplitude) - positive, reasonable range based on data
                parameters[i] = Math.Max(0.1, Math.Min(parameters[i], yMax * 2));

                // k2 (sigma) - positive, reasonable range (0.5% to 50% of data range)
                double minSigma = xRange * 0.005;
                double maxSigma = xRange * 0.5;
                parameters[i + 1] = Math.Max(minSigma, Math.Min(parameters[i + 1], maxSigma));

                // k3 (mean) - within reasonable range of data ± 50% range
                double margin = xRange * 0.5;
                parameters[i + 2] = Math.Max(xMin - margin, Math.Min(parameters[i + 2], xMax + margin));

                // Ensure parameters are valid numbers
                if (double.IsNaN(parameters[i]) || double.IsInfinity(parameters[i]))
                    parameters[i] = 1.0;
                if (double.IsNaN(parameters[i + 1]) || double.IsInfinity(parameters[i + 1]))
                    parameters[i + 1] = xRange * 0.1;
                if (double.IsNaN(parameters[i + 2]) || double.IsInfinity(parameters[i + 2]))
                    parameters[i + 2] = xMin + xRange * 0.5;
            }
        }

        private double CalculateError(double[] x, double[] y, double[] parameters, int gaussianCount)
        {
            try
            {
                double[] fitted = CalculateGaussianValues(x, parameters, gaussianCount);
                double sumSquaredError = 0;

                for (int i = 0; i < x.Length; i++)
                {
                    double error = y[i] - fitted[i];
                    sumSquaredError += error * error;
                }

                return sumSquaredError;
            }
            catch
            {
                return double.MaxValue;
            }
        }

        private double CalculateGaussianValue(double x, double[] parameters, int gaussianCount)
        {
            double result = 0;
            for (int g = 0; g < gaussianCount; g++)
            {
                int baseIndex = g * 3;
                double k1 = parameters[baseIndex];     // Amplitude (A)
                double k2 = parameters[baseIndex + 1]; // Sigma (σ)
                double k3 = parameters[baseIndex + 2]; // Mean (μ)

                // Gaussian function: A * exp(-(x - μ)² / (2σ²))
                double diff = x - k3;
                result += k1 * Math.Exp(-(diff * diff) / (2 * k2 * k2));
            }
            return result;
        }

        private double[] CalculateGaussianValues(double[] x, double[] parameters, int gaussianCount)
        {
            double[] result = new double[x.Length];
            for (int i = 0; i < x.Length; i++)
            {
                result[i] = CalculateGaussianValue(x[i], parameters, gaussianCount);
            }
            return result;
        }

        // Polynomial fitting methods


        private void btnPlotLSQ_Click(object sender, EventArgs e)
        {
            _showLSQPlot = true;
            pictureBox1.Invalidate();
        }

        // Parameter parsing and generation
        private double[] ParseInitialParameters(int gaussianCount)
        {
            string input = txtInitialParams.Text.Trim();

            string[] parts = input.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length != gaussianCount * 3)
            {
                MessageBox.Show(
                    $"For {gaussianCount} Gaussians, expected {gaussianCount * 3} parameters " +
                    $"(3 per Gaussian: amplitude, sigma, mean).\n\n" +
                    $"Using automatically generated parameters instead.",
                    "Parameter Count Mismatch",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return GenerateDefaultParameters(gaussianCount);
            }

            try
            {
                return parts.Select(p => double.Parse(p.Trim())).ToArray();
            }
            catch (FormatException)
            {
                MessageBox.Show(
                    "Invalid parameter format. Please enter numbers only, separated by commas.\n" +
                    "Using automatically generated parameters instead.",
                    "Invalid Parameter Format",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return GenerateDefaultParameters(gaussianCount);
            }
        }

        private double[] GenerateDefaultParameters(int gaussianCount)
        {
            if (xData == null || yData == null || xData.Length == 0)
            {
                double[] fallback = new double[gaussianCount * 3];
                for (int i = 0; i < gaussianCount; i++)
                {
                    int baseIndex = i * 3;
                    fallback[baseIndex] = 20.0;
                    fallback[baseIndex + 1] = 5.0;
                    fallback[baseIndex + 2] = 80.0 + i * 10.0;
                }
                return fallback;
            }

            double[] defaultParams = new double[gaussianCount * 3];
            double xMin = xData.Min();
            double xMax = xData.Max();
            double yMax = yData.Max();
            double xRange = xMax - xMin;

            // Simple peak detection
            List<(double x, double y)> peaks = new List<(double x, double y)>();

            for (int i = 1; i < yData.Length - 1; i++)
            {
                if (yData[i] > yData[i - 1] && yData[i] > yData[i + 1] && yData[i] > yMax * 0.1)
                {
                    peaks.Add((xData[i], yData[i]));
                }
            }

            // Sort peaks by height (descending)
            peaks = peaks.OrderByDescending(p => p.y).ToList();

            for (int i = 0; i < gaussianCount; i++)
            {
                int baseIndex = i * 3;

                if (i < peaks.Count)
                {
                    // Use detected peak
                    defaultParams[baseIndex] = peaks[i].y * 0.8;
                    defaultParams[baseIndex + 1] = xRange * 0.05;
                    defaultParams[baseIndex + 2] = peaks[i].x;
                }
                else
                {
                    // Evenly distribute remaining Gaussians
                    double segment = xRange / (gaussianCount - peaks.Count);
                    double position = xMin + (i - peaks.Count + 0.5) * segment;

                    defaultParams[baseIndex] = yMax * 0.3;
                    defaultParams[baseIndex + 1] = segment * 0.2;
                    defaultParams[baseIndex + 2] = position;
                }
            }

            return defaultParams;
        }

        // Results display
        private void DisplayPolynomialResults(int degree)
        {
            resultsPanel.Controls.Clear();

            double ssRes = CalculateSumOfSquares(yData, fittedY);
            double ssTot = CalculateTotalSumOfSquares(yData);
            double rSquared = 1 - (ssRes / ssTot);

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Polynomial Fit (Degree {degree})");
            sb.AppendLine($"R² = {rSquared:F6}");
            sb.AppendLine($"SSR = {ssRes:E4}");
            sb.AppendLine();
            sb.AppendLine("Coefficients:");
            for (int i = 0; i < _polynomialCoefficients.Length; i++)
            {
                sb.AppendLine($"  a{i} = {_polynomialCoefficients[i]:E6}");
            }

            var label = new Label
            {
                Text = sb.ToString(),
                Location = new Point(10, 10),
                Size = new Size(320, 200),
                Font = new Font("Courier New", 8)
            };

            resultsPanel.Controls.Add(label);
        }

        private void DisplayGaussianResults(int gaussianCount)
        {
            resultsPanel.Controls.Clear();

            double rSquared = CalculateRSquared(yData, fittedY);
            double ssRes = CalculateSumOfSquares(yData, fittedY);

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Gaussian Fit ({gaussianCount} Gaussians)");
            sb.AppendLine($"R² = {rSquared:F6}");
            sb.AppendLine($"SSR = {ssRes:E4}");
            sb.AppendLine();
            sb.AppendLine("Parameters:");
            for (int g = 0; g < gaussianCount; g++)
            {
                int baseIndex = g * 3;
                sb.AppendLine($"Gaussian {g + 1}:");
                sb.AppendLine($"  A = {_gaussianParameters[baseIndex]:F4}");
                sb.AppendLine($"  σ = {_gaussianParameters[baseIndex + 1]:F4}");
                sb.AppendLine($"  μ = {_gaussianParameters[baseIndex + 2]:F4}");
            }

            var label = new Label
            {
                Text = sb.ToString(),
                Location = new Point(10, 10),
                Size = new Size(320, 200),
                Font = new Font("Courier New", 8)
            };

            resultsPanel.Controls.Add(label);
        }

        private double CalculateRSquared(double[] observed, double[] predicted)
        {
            if (observed.Length != predicted.Length)
                return 0;

            double meanObserved = observed.Average();
            double ssTot = 0;
            double ssRes = 0;

            for (int i = 0; i < observed.Length; i++)
            {
                ssTot += Math.Pow(observed[i] - meanObserved, 2);
                ssRes += Math.Pow(observed[i] - predicted[i], 2);
            }

            if (Math.Abs(ssTot) < 1e-10)
                return 1.0;

            return 1 - (ssRes / ssTot);
        }


        private void cmbGaussianCount_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateParameterExamples();
        }

        private void UpdateParameterExamples()
        {
            int gaussianCount = int.Parse(cmbGaussianCount.SelectedItem.ToString());

            switch (gaussianCount)
            {
                case 1:
                    txtInitialParams.Text = "20, 10, 100";
                    break;
                case 2:
                    txtInitialParams.Text = "20, 10, 90, 15, 15, 120";
                    break;
                case 3:
                    txtInitialParams.Text = "15, 8, 85, 18, 12, 110, 12, 15, 140";
                    break;
                case 4:
                    txtInitialParams.Text = "12, 6, 80, 15, 10, 105, 10, 12, 125, 8, 15, 150";
                    break;
                case 5:
                    txtInitialParams.Text = "10, 5, 75, 12, 8, 95, 8, 10, 115, 7, 12, 135, 5, 15, 160";
                    break;
            }
        }

        private double CalculateSumOfSquares(double[] observed, double[] predicted)
        {
            double sum = 0;
            for (int i = 0; i < observed.Length; i++)
            {
                double residual = observed[i] - predicted[i];
                sum += residual * residual;
            }
            return sum;
        }

        private double CalculateTotalSumOfSquares(double[] observed)
        {
            double mean = observed.Average();
            double sum = 0;
            foreach (double value in observed)
            {
                double deviation = value - mean;
                sum += deviation * deviation;
            }
            return sum;
        }
    }

    // Supporting classes (unchanged)
    public class PlotParameters
    {
        public double Start { get; set; }
        public double End { get; set; }
        public int NumPoints1 { get; set; }
        public int NumPoints2 { get; set; }
        public double Param { get; set; }
    }

    public static class InputValidator
    {
        public static bool TryParseInputs(string startText, string endText, string points1Text,
            string points2Text, string paramText, string plotMode, out PlotParameters parameters)
        {
            parameters = new PlotParameters();

            if (!double.TryParse(startText, out double start) ||
                !double.TryParse(endText, out double end) ||
                !int.TryParse(points1Text, out int points1) ||
                !double.TryParse(paramText, out double param))
            {
                return false;
            }

            bool isPolar = plotMode == "Polar coordinates";
            int points2 = isPolar ? points1 : (int.TryParse(points2Text, out int p2) ? p2 : 0);

            if (points1 <= 1 || points2 <= 1)
            {
                MessageBox.Show("The number of points must be greater than 1.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            parameters.Start = start;
            parameters.End = end;
            parameters.NumPoints1 = points1;
            parameters.NumPoints2 = points2;
            parameters.Param = param;

            return true;
        }
    }

    public static class FunctionListManager
    {
        private static readonly string[] CartesianFunctions = new[]
        {
            "sin(x)", "cos(x)", "sin(k*x)", "cos(k*x)", "x", "x^2"
        };

        private static readonly string[] PolarFunctions = new[]
        {
            "Cardioid: r = 1 - cos(θ)",
            "Rose: r = cos(kθ)",
            "Spiral: r = kθ",
            "Lemniscate: r = sqrt(|cos(2θ)|)"
        };

        public static void LoadFunctions(ComboBox combo1, ComboBox combo2, bool isPolar)
        {
            combo1.Items.Clear();
            combo2.Items.Clear();

            if (isPolar)
            {
                combo1.Items.AddRange(PolarFunctions);
            }
            else
            {
                combo1.Items.AddRange(CartesianFunctions);
                combo2.Items.AddRange(CartesianFunctions);
            }

            combo1.SelectedIndex = 0;
            if (!isPolar) combo2.SelectedIndex = 0;
        }
    }

    public static class UIHelper
    {
        public static void TogglePolarModeControls(Control pointsControl, Control pointsLabel,
            Control func2Combo, Control func2Label, bool isPolar)
        {
            pointsControl.Visible = !isPolar;
            pointsLabel.Visible = !isPolar;
            func2Combo.Visible = !isPolar;
            func2Label.Visible = !isPolar;
        }
    }
}