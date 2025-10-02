namespace CarbonEmissionOptimizationSystem
{
    partial class Frm_PotentialEstimation
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            dataGridView2 = new DataGridView();
            formsPlot3 = new ScottPlot.WinForms.FormsPlot();
            formsPlot2 = new ScottPlot.WinForms.FormsPlot();
            formsPlot1 = new ScottPlot.WinForms.FormsPlot();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            groupBox3 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.BorderStyle = BorderStyle.Fixed3D;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(3, 34);
            dataGridView1.Margin = new Padding(5);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.RowTemplate.Height = 30;
            dataGridView1.Size = new Size(844, 463);
            dataGridView1.TabIndex = 21;
            // 
            // dataGridView2
            // 
            dataGridView2.BorderStyle = BorderStyle.Fixed3D;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Dock = DockStyle.Fill;
            dataGridView2.Location = new Point(3, 34);
            dataGridView2.Margin = new Padding(5);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 62;
            dataGridView2.RowTemplate.Height = 30;
            dataGridView2.Size = new Size(844, 463);
            dataGridView2.TabIndex = 23;
            // 
            // formsPlot3
            // 
            formsPlot3.DisplayScale = 2F;
            formsPlot3.Location = new Point(1150, 37);
            formsPlot3.Name = "formsPlot3";
            formsPlot3.Size = new Size(550, 436);
            formsPlot3.TabIndex = 27;
            // 
            // formsPlot2
            // 
            formsPlot2.DisplayScale = 2F;
            formsPlot2.Location = new Point(577, 37);
            formsPlot2.Name = "formsPlot2";
            formsPlot2.Size = new Size(550, 436);
            formsPlot2.TabIndex = 26;
            // 
            // formsPlot1
            // 
            formsPlot1.DisplayScale = 2F;
            formsPlot1.Location = new Point(6, 37);
            formsPlot1.Name = "formsPlot1";
            formsPlot1.Size = new Size(550, 436);
            formsPlot1.TabIndex = 25;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dataGridView1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(850, 500);
            groupBox1.TabIndex = 43;
            groupBox1.TabStop = false;
            groupBox1.Text = "各场景下二氧化碳排放因子";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dataGridView2);
            groupBox2.Location = new Point(868, 9);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(850, 500);
            groupBox2.TabIndex = 44;
            groupBox2.TabStop = false;
            groupBox2.Text = "规划年与各假设场景优化结果对比";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(formsPlot3);
            groupBox3.Controls.Add(formsPlot1);
            groupBox3.Controls.Add(formsPlot2);
            groupBox3.Location = new Point(12, 515);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(1706, 488);
            groupBox3.TabIndex = 45;
            groupBox3.TabStop = false;
            groupBox3.Text = "规划年与各假设场景优化结果对比-柱状图";
            // 
            // Frm_PotentialEstimation
            // 
            AutoScaleDimensions = new SizeF(14F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1728, 1011);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(5);
            MaximizeBox = false;
            Name = "Frm_PotentialEstimation";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "场景执行结果与潜力评估";
            Load += Frm_PotentialEstimation_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridView dataGridView2;
        private ScottPlot.WinForms.FormsPlot formsPlot3;
        private ScottPlot.WinForms.FormsPlot formsPlot2;
        private ScottPlot.WinForms.FormsPlot formsPlot1;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
    }
}