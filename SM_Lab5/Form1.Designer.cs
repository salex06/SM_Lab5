namespace SM_Lab5
{
    partial class Lab5
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Lab5));
            mainLayout = new TableLayoutPanel();
            title = new Label();
            graph = new PictureBox();
            sourcePanel = new TableLayoutPanel();
            startDistribLabel = new Label();
            resetButton = new Button();
            genButton = new Button();
            startDistribTable = new DataGridView();
            solveButton = new Button();
            secondLayout = new TableLayoutPanel();
            resultsTable = new DataGridView();
            hLayout = new TableLayoutPanel();
            hLabel = new Label();
            hNumeric = new NumericUpDown();
            iterLayout = new TableLayoutPanel();
            iterCountLabel = new Label();
            iterCountNumeric = new NumericUpDown();
            picLayout = new TableLayoutPanel();
            eqSystemPicture = new PictureBox();
            pictureBox1 = new PictureBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            resCompLabel = new Label();
            resCompTable = new DataGridView();
            resChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            mainLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)graph).BeginInit();
            sourcePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)startDistribTable).BeginInit();
            secondLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)resultsTable).BeginInit();
            hLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)hNumeric).BeginInit();
            iterLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iterCountNumeric).BeginInit();
            picLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)eqSystemPicture).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)resCompTable).BeginInit();
            ((System.ComponentModel.ISupportInitialize)resChart).BeginInit();
            SuspendLayout();
            // 
            // mainLayout
            // 
            mainLayout.ColumnCount = 3;
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 19.9924374F));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 47.28751F));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32.720047F));
            mainLayout.Controls.Add(title, 0, 0);
            mainLayout.Controls.Add(graph, 0, 1);
            mainLayout.Controls.Add(sourcePanel, 1, 1);
            mainLayout.Controls.Add(secondLayout, 1, 2);
            mainLayout.Controls.Add(picLayout, 0, 2);
            mainLayout.Controls.Add(tableLayoutPanel1, 2, 1);
            mainLayout.Controls.Add(resChart, 2, 2);
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.Location = new Point(0, 0);
            mainLayout.Name = "mainLayout";
            mainLayout.RowCount = 3;
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 10.3367538F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 34.54914F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 55.1141052F));
            mainLayout.Size = new Size(1178, 607);
            mainLayout.TabIndex = 0;
            // 
            // title
            // 
            mainLayout.SetColumnSpan(title, 3);
            title.Dock = DockStyle.Fill;
            title.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            title.Location = new Point(3, 0);
            title.Name = "title";
            title.Size = new Size(1172, 62);
            title.TabIndex = 0;
            title.Text = "ЛР 5. Q-схема";
            title.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // graph
            // 
            graph.Dock = DockStyle.Fill;
            graph.Image = (Image)resources.GetObject("graph.Image");
            graph.Location = new Point(3, 65);
            graph.Name = "graph";
            graph.Size = new Size(229, 203);
            graph.SizeMode = PictureBoxSizeMode.Zoom;
            graph.TabIndex = 1;
            graph.TabStop = false;
            // 
            // sourcePanel
            // 
            sourcePanel.ColumnCount = 3;
            sourcePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            sourcePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            sourcePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            sourcePanel.Controls.Add(startDistribLabel, 0, 0);
            sourcePanel.Controls.Add(resetButton, 0, 2);
            sourcePanel.Controls.Add(genButton, 1, 2);
            sourcePanel.Controls.Add(startDistribTable, 0, 1);
            sourcePanel.Controls.Add(solveButton, 2, 2);
            sourcePanel.Dock = DockStyle.Fill;
            sourcePanel.Location = new Point(238, 65);
            sourcePanel.Name = "sourcePanel";
            sourcePanel.RowCount = 3;
            sourcePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            sourcePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            sourcePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            sourcePanel.Size = new Size(551, 203);
            sourcePanel.TabIndex = 2;
            // 
            // startDistribLabel
            // 
            sourcePanel.SetColumnSpan(startDistribLabel, 3);
            startDistribLabel.Dock = DockStyle.Fill;
            startDistribLabel.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            startDistribLabel.Location = new Point(3, 0);
            startDistribLabel.Name = "startDistribLabel";
            startDistribLabel.Size = new Size(545, 30);
            startDistribLabel.TabIndex = 0;
            startDistribLabel.Text = "Начальное распределение вероятностей";
            startDistribLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // resetButton
            // 
            resetButton.Dock = DockStyle.Fill;
            resetButton.Location = new Point(3, 124);
            resetButton.Name = "resetButton";
            resetButton.Size = new Size(175, 76);
            resetButton.TabIndex = 1;
            resetButton.Text = "Сбросить";
            resetButton.UseVisualStyleBackColor = true;
            resetButton.Click += resetButton_Click;
            // 
            // genButton
            // 
            genButton.Dock = DockStyle.Fill;
            genButton.Location = new Point(184, 124);
            genButton.Name = "genButton";
            genButton.Size = new Size(175, 76);
            genButton.TabIndex = 2;
            genButton.Text = "Сгенерировать";
            genButton.UseVisualStyleBackColor = true;
            genButton.Click += genButton_Click;
            // 
            // startDistribTable
            // 
            startDistribTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            sourcePanel.SetColumnSpan(startDistribTable, 3);
            startDistribTable.Dock = DockStyle.Fill;
            startDistribTable.Location = new Point(3, 33);
            startDistribTable.Name = "startDistribTable";
            startDistribTable.RowHeadersWidth = 62;
            startDistribTable.Size = new Size(545, 85);
            startDistribTable.TabIndex = 3;
            // 
            // solveButton
            // 
            solveButton.BackColor = Color.PaleGreen;
            solveButton.Dock = DockStyle.Fill;
            solveButton.Location = new Point(365, 124);
            solveButton.Name = "solveButton";
            solveButton.Size = new Size(183, 76);
            solveButton.TabIndex = 4;
            solveButton.Text = "Решить систему";
            solveButton.UseVisualStyleBackColor = false;
            solveButton.Click += solveButton_Click;
            // 
            // secondLayout
            // 
            secondLayout.ColumnCount = 2;
            secondLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            secondLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            secondLayout.Controls.Add(resultsTable, 0, 1);
            secondLayout.Controls.Add(hLayout, 0, 0);
            secondLayout.Controls.Add(iterLayout, 1, 0);
            secondLayout.Dock = DockStyle.Fill;
            secondLayout.Location = new Point(238, 274);
            secondLayout.Name = "secondLayout";
            secondLayout.RowCount = 2;
            secondLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            secondLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 80F));
            secondLayout.Size = new Size(551, 330);
            secondLayout.TabIndex = 4;
            // 
            // resultsTable
            // 
            resultsTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            secondLayout.SetColumnSpan(resultsTable, 2);
            resultsTable.Dock = DockStyle.Fill;
            resultsTable.Location = new Point(3, 69);
            resultsTable.Name = "resultsTable";
            resultsTable.RowHeadersWidth = 62;
            resultsTable.Size = new Size(545, 258);
            resultsTable.TabIndex = 5;
            // 
            // hLayout
            // 
            hLayout.ColumnCount = 2;
            hLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            hLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            hLayout.Controls.Add(hLabel, 0, 0);
            hLayout.Controls.Add(hNumeric, 1, 0);
            hLayout.Location = new Point(3, 3);
            hLayout.Name = "hLayout";
            hLayout.RowCount = 1;
            hLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            hLayout.Size = new Size(269, 60);
            hLayout.TabIndex = 6;
            // 
            // hLabel
            // 
            hLabel.AutoSize = true;
            hLabel.Location = new Point(3, 0);
            hLabel.Name = "hLabel";
            hLabel.Size = new Size(120, 25);
            hLabel.TabIndex = 0;
            hLabel.Text = "Размер шага:";
            // 
            // hNumeric
            // 
            hNumeric.DecimalPlaces = 3;
            hNumeric.Dock = DockStyle.Fill;
            hNumeric.Increment = new decimal(new int[] { 1, 0, 0, 196608 });
            hNumeric.Location = new Point(137, 3);
            hNumeric.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            hNumeric.Minimum = new decimal(new int[] { 1, 0, 0, 196608 });
            hNumeric.Name = "hNumeric";
            hNumeric.Size = new Size(129, 31);
            hNumeric.TabIndex = 1;
            hNumeric.Value = new decimal(new int[] { 1, 0, 0, 196608 });
            // 
            // iterLayout
            // 
            iterLayout.ColumnCount = 2;
            iterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            iterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            iterLayout.Controls.Add(iterCountLabel, 0, 0);
            iterLayout.Controls.Add(iterCountNumeric, 1, 0);
            iterLayout.Dock = DockStyle.Fill;
            iterLayout.Location = new Point(278, 3);
            iterLayout.Name = "iterLayout";
            iterLayout.RowCount = 1;
            iterLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            iterLayout.Size = new Size(270, 60);
            iterLayout.TabIndex = 7;
            // 
            // iterCountLabel
            // 
            iterCountLabel.AutoSize = true;
            iterCountLabel.Dock = DockStyle.Fill;
            iterCountLabel.Location = new Point(3, 0);
            iterCountLabel.Name = "iterCountLabel";
            iterCountLabel.Size = new Size(129, 60);
            iterCountLabel.TabIndex = 0;
            iterCountLabel.Text = "Количество итераций:";
            iterCountLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // iterCountNumeric
            // 
            iterCountNumeric.Location = new Point(138, 3);
            iterCountNumeric.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            iterCountNumeric.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            iterCountNumeric.Name = "iterCountNumeric";
            iterCountNumeric.Size = new Size(129, 31);
            iterCountNumeric.TabIndex = 1;
            iterCountNumeric.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // picLayout
            // 
            picLayout.ColumnCount = 1;
            picLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            picLayout.Controls.Add(eqSystemPicture, 0, 0);
            picLayout.Controls.Add(pictureBox1, 0, 1);
            picLayout.Dock = DockStyle.Fill;
            picLayout.Location = new Point(3, 274);
            picLayout.Name = "picLayout";
            picLayout.RowCount = 2;
            picLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            picLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            picLayout.Size = new Size(229, 330);
            picLayout.TabIndex = 5;
            // 
            // eqSystemPicture
            // 
            eqSystemPicture.Dock = DockStyle.Fill;
            eqSystemPicture.Image = (Image)resources.GetObject("eqSystemPicture.Image");
            eqSystemPicture.Location = new Point(3, 3);
            eqSystemPicture.Name = "eqSystemPicture";
            eqSystemPicture.Size = new Size(223, 159);
            eqSystemPicture.SizeMode = PictureBoxSizeMode.Zoom;
            eqSystemPicture.TabIndex = 4;
            eqSystemPicture.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(3, 168);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(223, 159);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(resCompLabel, 0, 0);
            tableLayoutPanel1.Controls.Add(resCompTable, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(795, 65);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 85F));
            tableLayoutPanel1.Size = new Size(380, 203);
            tableLayoutPanel1.TabIndex = 6;
            // 
            // resCompLabel
            // 
            resCompLabel.Dock = DockStyle.Fill;
            resCompLabel.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            resCompLabel.Location = new Point(3, 0);
            resCompLabel.Name = "resCompLabel";
            resCompLabel.Size = new Size(374, 30);
            resCompLabel.TabIndex = 0;
            resCompLabel.Text = "Сравнение результатов решения";
            resCompLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // resCompTable
            // 
            resCompTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            resCompTable.Dock = DockStyle.Fill;
            resCompTable.Location = new Point(3, 33);
            resCompTable.Name = "resCompTable";
            resCompTable.RowHeadersWidth = 62;
            resCompTable.Size = new Size(374, 167);
            resCompTable.TabIndex = 1;
            // 
            // resChart
            // 
            resChart.BackImageAlignment = System.Windows.Forms.DataVisualization.Charting.ChartImageAlignmentStyle.Center;
            resChart.Dock = DockStyle.Fill;
            resChart.Location = new Point(795, 274);
            resChart.Name = "resChart";
            resChart.Size = new Size(380, 330);
            resChart.TabIndex = 7;
            resChart.Text = "chart1";
            // 
            // Lab5
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AntiqueWhite;
            ClientSize = new Size(1178, 607);
            Controls.Add(mainLayout);
            Name = "Lab5";
            Text = "ЛР 5. МС";
            mainLayout.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)graph).EndInit();
            sourcePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)startDistribTable).EndInit();
            secondLayout.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)resultsTable).EndInit();
            hLayout.ResumeLayout(false);
            hLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)hNumeric).EndInit();
            iterLayout.ResumeLayout(false);
            iterLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)iterCountNumeric).EndInit();
            picLayout.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)eqSystemPicture).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)resCompTable).EndInit();
            ((System.ComponentModel.ISupportInitialize)resChart).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel mainLayout;
        private Label title;
        private PictureBox graph;
        private TableLayoutPanel sourcePanel;
        private Label startDistribLabel;
        private Button resetButton;
        private Button genButton;
        private DataGridView startDistribTable;
        private Button solveButton;
        private TableLayoutPanel secondLayout;
        private DataGridView resultsTable;
        private TableLayoutPanel hLayout;
        private Label hLabel;
        private NumericUpDown hNumeric;
        private TableLayoutPanel iterLayout;
        private Label iterCountLabel;
        private NumericUpDown iterCountNumeric;
        private TableLayoutPanel picLayout;
        private PictureBox eqSystemPicture;
        private PictureBox pictureBox1;
        private TableLayoutPanel tableLayoutPanel1;
        private Label resCompLabel;
        private DataGridView resCompTable;
        private System.Windows.Forms.DataVisualization.Charting.Chart resChart;
    }
}
