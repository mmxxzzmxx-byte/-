namespace CarbonEmissionOptimizationSystem
{
    partial class Frm_OptimizationAlgorithm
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
            groupBox2 = new GroupBox();
            richTextBox1 = new RichTextBox();
            btnoutput = new Button();
            btncalculate = new Button();
            label3 = new Label();
            comboBox1 = new ComboBox();
            label5 = new Label();
            dataGridView1 = new DataGridView();
            groupBox1 = new GroupBox();
            groupBox3 = new GroupBox();
            dataGridView2 = new DataGridView();
            groupBox4 = new GroupBox();
            dataGridView3 = new DataGridView();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).BeginInit();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(richTextBox1);
            groupBox2.Controls.Add(btnoutput);
            groupBox2.Controls.Add(btncalculate);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(comboBox1);
            groupBox2.Controls.Add(label5);
            groupBox2.Font = new Font("幼圆", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 134);
            groupBox2.Location = new Point(16, 13);
            groupBox2.Margin = new Padding(4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(4);
            groupBox2.Size = new Size(600, 1017);
            groupBox2.TabIndex = 19;
            groupBox2.TabStop = false;
            groupBox2.Text = "优化算法";
            // 
            // richTextBox1
            // 
            richTextBox1.Font = new Font("微软雅黑", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 134);
            richTextBox1.Location = new Point(7, 387);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(585, 623);
            richTextBox1.TabIndex = 42;
            richTextBox1.Text = "理想点法是使每个单目标的最优值作为该目标的理想值，然后建立优化目标和理想值的评价函数并进行求解，使每个目标函数值和理想值的差的平方和最小。\n\nNSGA-II算法采用了快速非支配排序算法、引进精英策略、融合拥挤度和拥挤度比较算子提高了算法的运算速度和鲁棒性。\n";
            // 
            // btnoutput
            // 
            btnoutput.Anchor = AnchorStyles.None;
            btnoutput.AutoSize = true;
            btnoutput.BackColor = Color.Gainsboro;
            btnoutput.Font = new Font("宋体", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 134);
            btnoutput.Location = new Point(462, 251);
            btnoutput.Margin = new Padding(4);
            btnoutput.Name = "btnoutput";
            btnoutput.Size = new Size(130, 68);
            btnoutput.TabIndex = 41;
            btnoutput.Text = "输出";
            btnoutput.UseVisualStyleBackColor = false;
            btnoutput.Click += btnoutput_Click;
            // 
            // btncalculate
            // 
            btncalculate.Anchor = AnchorStyles.None;
            btncalculate.AutoSize = true;
            btncalculate.BackColor = Color.Gainsboro;
            btncalculate.Font = new Font("宋体", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 134);
            btncalculate.Location = new Point(462, 175);
            btncalculate.Margin = new Padding(4);
            btncalculate.Name = "btncalculate";
            btncalculate.Size = new Size(130, 68);
            btncalculate.TabIndex = 40;
            btncalculate.Text = "计算";
            btncalculate.UseVisualStyleBackColor = false;
            btncalculate.Click += btncalculate_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.White;
            label3.Font = new Font("宋体", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label3.Location = new Point(0, 287);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(0, 24);
            label3.TabIndex = 38;
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Font = new Font("宋体", 12F, FontStyle.Bold, GraphicsUnit.Point, 134);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(159, 53);
            comboBox1.Margin = new Padding(4);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(433, 41);
            comboBox1.TabIndex = 26;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label5.Location = new Point(8, 56);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(143, 33);
            label5.TabIndex = 19;
            label5.Text = "算法选择";
            // 
            // dataGridView1
            // 
            dataGridView1.BorderStyle = BorderStyle.Fixed3D;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(3, 40);
            dataGridView1.Margin = new Padding(4);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.RowTemplate.Height = 30;
            dataGridView1.Size = new Size(661, 282);
            dataGridView1.TabIndex = 22;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dataGridView1);
            groupBox1.Location = new Point(623, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(667, 325);
            groupBox1.TabIndex = 30;
            groupBox1.TabStop = false;
            groupBox1.Text = "理想点法优化结果";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dataGridView2);
            groupBox3.Location = new Point(626, 360);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(667, 325);
            groupBox3.TabIndex = 31;
            groupBox3.TabStop = false;
            groupBox3.Text = "NSGA-II算法优化结果";
            // 
            // dataGridView2
            // 
            dataGridView2.BorderStyle = BorderStyle.Fixed3D;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Dock = DockStyle.Fill;
            dataGridView2.Location = new Point(3, 40);
            dataGridView2.Margin = new Padding(4);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 62;
            dataGridView2.RowTemplate.Height = 30;
            dataGridView2.Size = new Size(661, 282);
            dataGridView2.TabIndex = 22;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(dataGridView3);
            groupBox4.Location = new Point(626, 708);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(667, 325);
            groupBox4.TabIndex = 32;
            groupBox4.TabStop = false;
            groupBox4.Text = "最佳优化结构";
            // 
            // dataGridView3
            // 
            dataGridView3.BorderStyle = BorderStyle.Fixed3D;
            dataGridView3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView3.Dock = DockStyle.Fill;
            dataGridView3.Location = new Point(3, 40);
            dataGridView3.Margin = new Padding(4);
            dataGridView3.Name = "dataGridView3";
            dataGridView3.RowHeadersWidth = 62;
            dataGridView3.RowTemplate.Height = 30;
            dataGridView3.Size = new Size(661, 282);
            dataGridView3.TabIndex = 22;
            // 
            // Frm_OptimizationAlgorithm
            // 
            AutoScaleDimensions = new SizeF(16F, 33F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1305, 1046);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "Frm_OptimizationAlgorithm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "算法选择及优化结果";
            Load += Frm_OptimizationAlgorithm_Load;
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView3).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnoutput;
        private System.Windows.Forms.Button btncalculate;
        private RichTextBox richTextBox1;
        private GroupBox groupBox1;
        private GroupBox groupBox3;
        private DataGridView dataGridView2;
        private GroupBox groupBox4;
        private DataGridView dataGridView3;
    }
}