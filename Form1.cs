using System;
using System.Drawing;
using System.Windows.Forms;

namespace lab12_1
{
    public partial class Form1 : Form
    {
        private PlotParameters _currentParameters;

        public Form1()
        {
            InitializeComponent();
            _currentParameters = new PlotParameters();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbPlotMode.SelectedIndex = 0;
            LoadFunctionLists();
        }

        private void LoadFunctionLists()
        {
            bool isPolar = cmbPlotMode.SelectedItem?.ToString() == "Polar coordinates";
            FunctionListManager.LoadFunctions(cmbFunc1, cmbFunc2, isPolar);
        }

        private void btnBuild_Click(object sender, EventArgs e)
        {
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

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            if (_currentParameters == null) return;

            string func1 = cmbFunc1.SelectedItem?.ToString() ?? "";
            string func2 = cmbPlotMode.SelectedItem?.ToString() == "Polar coordinates"
                ? ""
                : cmbFunc2.SelectedItem?.ToString() ?? "";

            var draw = new Draw(_currentParameters.Param, func1, func2, cmbPlotMode.SelectedItem?.ToString());
            draw.Build(_currentParameters.Start, _currentParameters.End,
                _currentParameters.NumPoints1, _currentParameters.NumPoints2,
                e.Graphics, pictureBox1.Width, pictureBox1.Height,
                func1, func2, _currentParameters.Param);
            draw.DrawPlot(e.Graphics, pictureBox1.Width, pictureBox1.Height);
        }

        private void cmbPlotMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isPolar = cmbPlotMode.SelectedItem?.ToString() == "Polar coordinates";

            UIHelper.TogglePolarModeControls(txtNgr, label5, cmbFunc2, label8, isPolar);
            LoadFunctionLists();
            pictureBox1.Invalidate();
        }
    }

    // Supporting classes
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