namespace lab12_1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnLeastSquares = new System.Windows.Forms.Button();
            this.cmbFunc2 = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cmbFunc1 = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtParam = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbPlotMode = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4_old = new System.Windows.Forms.Label();
            this.label3_old = new System.Windows.Forms.Label();
            this.label2_old = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnBuild = new System.Windows.Forms.Button();
            this.txtNgr = new System.Windows.Forms.TextBox();
            this.txtNe = new System.Windows.Forms.TextBox();
            this.txtB = new System.Windows.Forms.TextBox();
            this.txtA = new System.Windows.Forms.TextBox();
            this.label1_old = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.resultsPanel = new System.Windows.Forms.Panel();
            this.txtInitialParams = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnPlotLSQ = new System.Windows.Forms.Button();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnLoadData = new System.Windows.Forms.Button();
            this.cmbGaussianCount = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbPolyDegree = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbMethodType = new System.Windows.Forms.ComboBox();
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.XColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.YColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LimeGreen;
            this.panel1.Controls.Add(this.tabControl1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 400);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(884, 261);
            this.panel1.TabIndex = 0;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(884, 261);
            this.tabControl1.TabIndex = 20;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.btnLeastSquares);
            this.tabPage1.Controls.Add(this.cmbFunc2);
            this.tabPage1.Controls.Add(this.label8);
            this.tabPage1.Controls.Add(this.cmbFunc1);
            this.tabPage1.Controls.Add(this.label7);
            this.tabPage1.Controls.Add(this.txtParam);
            this.tabPage1.Controls.Add(this.label6);
            this.tabPage1.Controls.Add(this.cmbPlotMode);
            this.tabPage1.Controls.Add(this.label9);
            this.tabPage1.Controls.Add(this.label5);
            this.tabPage1.Controls.Add(this.label4_old);
            this.tabPage1.Controls.Add(this.label3_old);
            this.tabPage1.Controls.Add(this.label2_old);
            this.tabPage1.Controls.Add(this.btnExit);
            this.tabPage1.Controls.Add(this.btnBuild);
            this.tabPage1.Controls.Add(this.txtNgr);
            this.tabPage1.Controls.Add(this.txtNe);
            this.tabPage1.Controls.Add(this.txtB);
            this.tabPage1.Controls.Add(this.txtA);
            this.tabPage1.Controls.Add(this.label1_old);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(876, 235);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Graph Plotting";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // btnLeastSquares
            // 
            this.btnLeastSquares.Location = new System.Drawing.Point(650, 160);
            this.btnLeastSquares.Name = "btnLeastSquares";
            this.btnLeastSquares.Size = new System.Drawing.Size(100, 30);
            this.btnLeastSquares.TabIndex = 19;
            this.btnLeastSquares.Text = "Switch to LSQ";
            this.btnLeastSquares.UseVisualStyleBackColor = true;
            this.btnLeastSquares.Click += new System.EventHandler(this.btnLeastSquares_Click);
            // 
            // cmbFunc2
            // 
            this.cmbFunc2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFunc2.FormattingEnabled = true;
            this.cmbFunc2.Items.AddRange(new object[] {
            "sin(x)",
            "cos(x)",
            "sin(k*x)",
            "cos(k*x)",
            "x",
            "x^2"});
            this.cmbFunc2.Location = new System.Drawing.Point(317, 64);
            this.cmbFunc2.Name = "cmbFunc2";
            this.cmbFunc2.Size = new System.Drawing.Size(120, 21);
            this.cmbFunc2.TabIndex = 18;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(250, 68);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(60, 13);
            this.label8.TabIndex = 17;
            this.label8.Text = "Function 2:";
            // 
            // cmbFunc1
            // 
            this.cmbFunc1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFunc1.FormattingEnabled = true;
            this.cmbFunc1.Location = new System.Drawing.Point(317, 34);
            this.cmbFunc1.Name = "cmbFunc1";
            this.cmbFunc1.Size = new System.Drawing.Size(120, 21);
            this.cmbFunc1.TabIndex = 16;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(250, 38);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(60, 13);
            this.label7.TabIndex = 15;
            this.label7.Text = "Function 1:";
            // 
            // txtParam
            // 
            this.txtParam.Location = new System.Drawing.Point(40, 95);
            this.txtParam.Name = "txtParam";
            this.txtParam.Size = new System.Drawing.Size(60, 20);
            this.txtParam.TabIndex = 14;
            this.txtParam.Text = "1";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 100);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(19, 13);
            this.label6.TabIndex = 13;
            this.label6.Text = "k=";
            // 
            // cmbPlotMode
            // 
            this.cmbPlotMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPlotMode.FormattingEnabled = true;
            this.cmbPlotMode.Items.AddRange(new object[] {
            "Cartesian coordinates",
            "Polar coordinates"});
            this.cmbPlotMode.Location = new System.Drawing.Point(143, 116);
            this.cmbPlotMode.Name = "cmbPlotMode";
            this.cmbPlotMode.Size = new System.Drawing.Size(207, 21);
            this.cmbPlotMode.TabIndex = 12;
            this.cmbPlotMode.SelectedIndexChanged += new System.EventHandler(this.cmbPlotMode_SelectedIndexChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(140, 98);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(57, 13);
            this.label9.TabIndex = 11;
            this.label9.Text = "Plot mode:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(140, 68);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(30, 13);
            this.label5.TabIndex = 10;
            this.label5.Text = "Ngr=";
            // 
            // label4_old
            // 
            this.label4_old.AutoSize = true;
            this.label4_old.Location = new System.Drawing.Point(140, 38);
            this.label4_old.Name = "label4_old";
            this.label4_old.Size = new System.Drawing.Size(27, 13);
            this.label4_old.TabIndex = 9;
            this.label4_old.Text = "Ne=";
            // 
            // label3_old
            // 
            this.label3_old.AutoSize = true;
            this.label3_old.Location = new System.Drawing.Point(12, 68);
            this.label3_old.Name = "label3_old";
            this.label3_old.Size = new System.Drawing.Size(19, 13);
            this.label3_old.TabIndex = 8;
            this.label3_old.Text = "b=";
            // 
            // label2_old
            // 
            this.label2_old.AutoSize = true;
            this.label2_old.Location = new System.Drawing.Point(12, 38);
            this.label2_old.Name = "label2_old";
            this.label2_old.Size = new System.Drawing.Size(19, 13);
            this.label2_old.TabIndex = 7;
            this.label2_old.Text = "a=";
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(650, 60);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(100, 30);
            this.btnExit.TabIndex = 6;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnBuild
            // 
            this.btnBuild.Location = new System.Drawing.Point(650, 30);
            this.btnBuild.Name = "btnBuild";
            this.btnBuild.Size = new System.Drawing.Size(100, 30);
            this.btnBuild.TabIndex = 5;
            this.btnBuild.Text = "Build Graph";
            this.btnBuild.UseVisualStyleBackColor = true;
            this.btnBuild.Click += new System.EventHandler(this.btnBuild_Click);
            // 
            // txtNgr
            // 
            this.txtNgr.Location = new System.Drawing.Point(170, 65);
            this.txtNgr.Name = "txtNgr";
            this.txtNgr.Size = new System.Drawing.Size(60, 20);
            this.txtNgr.TabIndex = 4;
            this.txtNgr.Text = "50";
            // 
            // txtNe
            // 
            this.txtNe.Location = new System.Drawing.Point(170, 35);
            this.txtNe.Name = "txtNe";
            this.txtNe.Size = new System.Drawing.Size(60, 20);
            this.txtNe.TabIndex = 3;
            this.txtNe.Text = "100";
            // 
            // txtB
            // 
            this.txtB.Location = new System.Drawing.Point(40, 65);
            this.txtB.Name = "txtB";
            this.txtB.Size = new System.Drawing.Size(60, 20);
            this.txtB.TabIndex = 2;
            this.txtB.Text = "10";
            // 
            // txtA
            // 
            this.txtA.Location = new System.Drawing.Point(40, 35);
            this.txtA.Name = "txtA";
            this.txtA.Size = new System.Drawing.Size(60, 20);
            this.txtA.TabIndex = 1;
            this.txtA.Text = "0";
            // 
            // label1_old
            // 
            this.label1_old.AutoSize = true;
            this.label1_old.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label1_old.Location = new System.Drawing.Point(12, 9);
            this.label1_old.Name = "label1_old";
            this.label1_old.Size = new System.Drawing.Size(390, 15);
            this.label1_old.TabIndex = 0;
            this.label1_old.Text = "Enter the graph boundaries [a, b] and the number of points Ne and Ngr";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.resultsPanel);
            this.tabPage2.Controls.Add(this.txtInitialParams);
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Controls.Add(this.btnPlotLSQ);
            this.tabPage2.Controls.Add(this.btnCalculate);
            this.tabPage2.Controls.Add(this.btnLoadData);
            this.tabPage2.Controls.Add(this.cmbGaussianCount);
            this.tabPage2.Controls.Add(this.label3);
            this.tabPage2.Controls.Add(this.cmbPolyDegree);
            this.tabPage2.Controls.Add(this.label2);
            this.tabPage2.Controls.Add(this.label1);
            this.tabPage2.Controls.Add(this.cmbMethodType);
            this.tabPage2.Controls.Add(this.dataGridView);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(876, 235);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Least Squares";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // resultsPanel
            // 
            this.resultsPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.resultsPanel.Location = new System.Drawing.Point(530, 12);
            this.resultsPanel.Name = "resultsPanel";
            this.resultsPanel.Size = new System.Drawing.Size(340, 215);
            this.resultsPanel.TabIndex = 12;
            // 
            // txtInitialParams
            // 
            this.txtInitialParams.Location = new System.Drawing.Point(100, 197);
            this.txtInitialParams.Multiline = true;
            this.txtInitialParams.Name = "txtInitialParams";
            this.txtInitialParams.Size = new System.Drawing.Size(320, 30);
            this.txtInitialParams.TabIndex = 11;
            this.txtInitialParams.Text = "79, 0.005, 127, 38, 0.004, 103";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 200);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(90, 13);
            this.label4.TabIndex = 10;
            this.label4.Text = "Initial Parameters:";
            // 
            // btnPlotLSQ
            // 
            this.btnPlotLSQ.Enabled = false;
            this.btnPlotLSQ.Location = new System.Drawing.Point(320, 120);
            this.btnPlotLSQ.Name = "btnPlotLSQ";
            this.btnPlotLSQ.Size = new System.Drawing.Size(100, 30);
            this.btnPlotLSQ.TabIndex = 9;
            this.btnPlotLSQ.Text = "Plot Results";
            this.btnPlotLSQ.UseVisualStyleBackColor = true;
            this.btnPlotLSQ.Click += new System.EventHandler(this.btnPlotLSQ_Click);
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(320, 80);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(100, 30);
            this.btnCalculate.TabIndex = 8;
            this.btnCalculate.Text = "Calculate";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // btnLoadData
            // 
            this.btnLoadData.Location = new System.Drawing.Point(320, 40);
            this.btnLoadData.Name = "btnLoadData";
            this.btnLoadData.Size = new System.Drawing.Size(100, 30);
            this.btnLoadData.TabIndex = 7;
            this.btnLoadData.Text = "Load Example Data";
            this.btnLoadData.UseVisualStyleBackColor = true;
            this.btnLoadData.Click += new System.EventHandler(this.btnLoadData_Click);
            // 
            // cmbGaussianCount
            // 
            this.cmbGaussianCount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGaussianCount.FormattingEnabled = true;
            this.cmbGaussianCount.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5"});
            this.cmbGaussianCount.Location = new System.Drawing.Point(360, 13);
            this.cmbGaussianCount.Name = "cmbGaussianCount";
            this.cmbGaussianCount.Size = new System.Drawing.Size(60, 21);
            this.cmbGaussianCount.TabIndex = 6;
            this.cmbGaussianCount.Visible = false;
            this.cmbGaussianCount.SelectedIndexChanged += new System.EventHandler(this.cmbGaussianCount_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(250, 15);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(90, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Gaussians Count:";
            this.label3.Visible = false;
            // 
            // cmbPolyDegree
            // 
            this.cmbPolyDegree.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPolyDegree.FormattingEnabled = true;
            this.cmbPolyDegree.Items.AddRange(new object[] {
            "2",
            "3",
            "4",
            "5"});
            this.cmbPolyDegree.Location = new System.Drawing.Point(360, 12);
            this.cmbPolyDegree.Name = "cmbPolyDegree";
            this.cmbPolyDegree.Size = new System.Drawing.Size(60, 21);
            this.cmbPolyDegree.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(250, 15);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(98, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Polynomial Degree:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Method:";
            // 
            // cmbMethodType
            // 
            this.cmbMethodType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMethodType.FormattingEnabled = true;
            this.cmbMethodType.Items.AddRange(new object[] {
            "Linear LSQ (Polynomial)",
            "Nonlinear LSQ (Gaussians)"});
            this.cmbMethodType.Location = new System.Drawing.Point(80, 12);
            this.cmbMethodType.Name = "cmbMethodType";
            this.cmbMethodType.Size = new System.Drawing.Size(150, 21);
            this.cmbMethodType.TabIndex = 1;
            this.cmbMethodType.SelectedIndexChanged += new System.EventHandler(this.cmbMethodType_SelectedIndexChanged);
            // 
            // dataGridView
            // 
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.XColumn,
            this.YColumn});
            this.dataGridView.Location = new System.Drawing.Point(12, 40);
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.Size = new System.Drawing.Size(300, 150);
            this.dataGridView.TabIndex = 0;
            // 
            // XColumn
            // 
            this.XColumn.HeaderText = "X Value";
            this.XColumn.Name = "XColumn";
            // 
            // YColumn
            // 
            this.YColumn.HeaderText = "Y Value";
            this.YColumn.Name = "YColumn";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(884, 400);
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBox1_Paint);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(884, 661);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.panel1);
            this.Name = "Form1";
            this.Text = "Graphs and Least Squares Analysis";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Button btnLeastSquares;
        private System.Windows.Forms.ComboBox cmbFunc2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cmbFunc1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtParam;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmbPlotMode;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4_old;
        private System.Windows.Forms.Label label3_old;
        private System.Windows.Forms.Label label2_old;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnBuild;
        private System.Windows.Forms.TextBox txtNgr;
        private System.Windows.Forms.TextBox txtNe;
        private System.Windows.Forms.TextBox txtB;
        private System.Windows.Forms.TextBox txtA;
        private System.Windows.Forms.Label label1_old;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.ComboBox cmbMethodType;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbPolyDegree;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbGaussianCount;
        private System.Windows.Forms.Button btnLoadData;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnPlotLSQ;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtInitialParams;
        private System.Windows.Forms.Panel resultsPanel;
        private System.Windows.Forms.DataGridViewTextBoxColumn XColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn YColumn;
    }
}