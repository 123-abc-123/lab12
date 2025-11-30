using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace lab12_1
{
    public partial class Form1 : Form
    {
        double al = 0;
        double bl = 0;
        int ne = 0;
        int ngr = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnBuild_Click(object sender, EventArgs e)
        {
            try
            {
                al = Convert.ToDouble(txtA.Text);
                bl = Convert.ToDouble(txtB.Text);
                ne = Convert.ToInt32(txtNe.Text);
                ngr = Convert.ToInt32(txtNgr.Text);

                if (ne <= 1 || ngr <= 1)
                {
                    MessageBox.Show("Кількість точок має бути більше 1.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Recompute and trigger repaint
                pictureBox1.Invalidate(); // Triggers Paint event
            }
            catch (Exception)
            {
                MessageBox.Show("Межі задано не правильно", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtA.Text = "";
                txtB.Text = "";
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Дійсно бажаєте вийти?", "Вихід", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Close();
            }

        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            Draw draw = new Draw();
            draw.Build(al, bl, ne, ngr, e.Graphics, pictureBox1.Width, pictureBox1.Height);
        }
    }
}
