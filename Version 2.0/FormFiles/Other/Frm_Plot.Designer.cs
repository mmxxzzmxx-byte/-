namespace CarbonEmissionOptimizationSystem
{
    partial class Frm_Plot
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
            tableLayoutPanel1 = new TableLayoutPanel();
            Cmb_LabelType = new ComboBox();
            label5 = new Label();
            Cmb_Class = new ComboBox();
            label4 = new Label();
            label1 = new Label();
            Cmb_PlotType = new ComboBox();
            Cmb_XAxes = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            Cmb_YAxes = new ComboBox();
            Btn_CreatFig = new Button();
            richTextBox1 = new RichTextBox();
            label6 = new Label();
            label7 = new Label();
            Cmb_RotateXaxisLabel = new ComboBox();
            Cmb_RotateYaxisLabel = new ComboBox();
            Fplot_Main = new ScottPlot.WinForms.FormsPlot();
            splitContainer1 = new SplitContainer();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 5;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 5F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 37.4999962F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62.5F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 5F));
            tableLayoutPanel1.Controls.Add(Cmb_LabelType, 2, 5);
            tableLayoutPanel1.Controls.Add(label5, 1, 5);
            tableLayoutPanel1.Controls.Add(Cmb_Class, 2, 4);
            tableLayoutPanel1.Controls.Add(label4, 1, 4);
            tableLayoutPanel1.Controls.Add(label1, 1, 1);
            tableLayoutPanel1.Controls.Add(Cmb_PlotType, 2, 1);
            tableLayoutPanel1.Controls.Add(Cmb_XAxes, 2, 2);
            tableLayoutPanel1.Controls.Add(label2, 1, 2);
            tableLayoutPanel1.Controls.Add(label3, 1, 3);
            tableLayoutPanel1.Controls.Add(Cmb_YAxes, 2, 3);
            tableLayoutPanel1.Controls.Add(Btn_CreatFig, 1, 9);
            tableLayoutPanel1.Controls.Add(richTextBox1, 1, 6);
            tableLayoutPanel1.Controls.Add(label6, 1, 7);
            tableLayoutPanel1.Controls.Add(label7, 1, 8);
            tableLayoutPanel1.Controls.Add(Cmb_RotateXaxisLabel, 3, 7);
            tableLayoutPanel1.Controls.Add(Cmb_RotateYaxisLabel, 3, 8);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 11;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 3F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 49F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 49F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 49F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 49F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 49F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 94F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 49F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 49F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 3F));
            tableLayoutPanel1.Size = new Size(306, 698);
            tableLayoutPanel1.TabIndex = 13;
            // 
            // Cmb_LabelType
            // 
            tableLayoutPanel1.SetColumnSpan(Cmb_LabelType, 2);
            Cmb_LabelType.Dock = DockStyle.Fill;
            Cmb_LabelType.DropDownHeight = 300;
            Cmb_LabelType.DropDownStyle = ComboBoxStyle.DropDownList;
            Cmb_LabelType.FormattingEnabled = true;
            Cmb_LabelType.IntegralHeight = false;
            Cmb_LabelType.Items.AddRange(new object[] { "显示值", "显示百分比", "显示类别名称" });
            Cmb_LabelType.Location = new Point(78, 207);
            Cmb_LabelType.Name = "Cmb_LabelType";
            Cmb_LabelType.Size = new Size(219, 39);
            Cmb_LabelType.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Dock = DockStyle.Fill;
            label5.Location = new Point(8, 204);
            label5.Name = "label5";
            label5.Size = new Size(64, 49);
            label5.TabIndex = 10;
            label5.Text = "标签";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Cmb_Class
            // 
            tableLayoutPanel1.SetColumnSpan(Cmb_Class, 2);
            Cmb_Class.Dock = DockStyle.Fill;
            Cmb_Class.DropDownHeight = 300;
            Cmb_Class.DropDownStyle = ComboBoxStyle.DropDownList;
            Cmb_Class.FormattingEnabled = true;
            Cmb_Class.IntegralHeight = false;
            Cmb_Class.Location = new Point(78, 158);
            Cmb_Class.Name = "Cmb_Class";
            Cmb_Class.Size = new Size(219, 39);
            Cmb_Class.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = DockStyle.Fill;
            label4.Location = new Point(8, 155);
            label4.Name = "label4";
            label4.Size = new Size(64, 49);
            label4.TabIndex = 8;
            label4.Text = "类别";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Fill;
            label1.Location = new Point(8, 8);
            label1.Name = "label1";
            label1.Size = new Size(64, 49);
            label1.TabIndex = 0;
            label1.Text = "类型";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Cmb_PlotType
            // 
            tableLayoutPanel1.SetColumnSpan(Cmb_PlotType, 2);
            Cmb_PlotType.Dock = DockStyle.Fill;
            Cmb_PlotType.DropDownStyle = ComboBoxStyle.DropDownList;
            Cmb_PlotType.FormattingEnabled = true;
            Cmb_PlotType.Items.AddRange(new object[] { "饼状图", "环状图", "柱状图" });
            Cmb_PlotType.Location = new Point(78, 11);
            Cmb_PlotType.Name = "Cmb_PlotType";
            Cmb_PlotType.Size = new Size(219, 39);
            Cmb_PlotType.TabIndex = 1;
            Cmb_PlotType.SelectedIndexChanged += Cmb_PlotType_SelectedIndexChanged;
            // 
            // Cmb_XAxes
            // 
            tableLayoutPanel1.SetColumnSpan(Cmb_XAxes, 2);
            Cmb_XAxes.Dock = DockStyle.Fill;
            Cmb_XAxes.DropDownHeight = 300;
            Cmb_XAxes.DropDownStyle = ComboBoxStyle.DropDownList;
            Cmb_XAxes.FormattingEnabled = true;
            Cmb_XAxes.IntegralHeight = false;
            Cmb_XAxes.Location = new Point(78, 60);
            Cmb_XAxes.MaxDropDownItems = 6;
            Cmb_XAxes.Name = "Cmb_XAxes";
            Cmb_XAxes.Size = new Size(219, 39);
            Cmb_XAxes.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Fill;
            label2.Location = new Point(8, 57);
            label2.Name = "label2";
            label2.Size = new Size(64, 49);
            label2.TabIndex = 3;
            label2.Text = "X轴";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Fill;
            label3.Location = new Point(8, 106);
            label3.Name = "label3";
            label3.Size = new Size(64, 49);
            label3.TabIndex = 4;
            label3.Text = "Y轴";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Cmb_YAxes
            // 
            tableLayoutPanel1.SetColumnSpan(Cmb_YAxes, 2);
            Cmb_YAxes.Dock = DockStyle.Fill;
            Cmb_YAxes.DropDownHeight = 300;
            Cmb_YAxes.DropDownStyle = ComboBoxStyle.DropDownList;
            Cmb_YAxes.FormattingEnabled = true;
            Cmb_YAxes.IntegralHeight = false;
            Cmb_YAxes.Location = new Point(78, 109);
            Cmb_YAxes.Name = "Cmb_YAxes";
            Cmb_YAxes.Size = new Size(219, 39);
            Cmb_YAxes.TabIndex = 5;
            // 
            // Btn_CreatFig
            // 
            tableLayoutPanel1.SetColumnSpan(Btn_CreatFig, 3);
            Btn_CreatFig.Dock = DockStyle.Fill;
            Btn_CreatFig.Location = new Point(8, 612);
            Btn_CreatFig.Name = "Btn_CreatFig";
            Btn_CreatFig.Size = new Size(289, 74);
            Btn_CreatFig.TabIndex = 7;
            Btn_CreatFig.Text = "生成图表";
            Btn_CreatFig.UseVisualStyleBackColor = true;
            Btn_CreatFig.Click += Btn_CreatFig_Click;
            // 
            // richTextBox1
            // 
            tableLayoutPanel1.SetColumnSpan(richTextBox1, 3);
            richTextBox1.Dock = DockStyle.Fill;
            richTextBox1.Location = new Point(8, 256);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(289, 252);
            richTextBox1.TabIndex = 12;
            richTextBox1.Text = "若列中存在空值或非数值型要素，则无法成为Y轴";
            // 
            // label6
            // 
            label6.AutoSize = true;
            tableLayoutPanel1.SetColumnSpan(label6, 2);
            label6.Dock = DockStyle.Fill;
            label6.Location = new Point(8, 511);
            label6.Name = "label6";
            label6.Size = new Size(148, 49);
            label6.TabIndex = 13;
            label6.Text = "X轴标签旋转";
            label6.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            label7.AutoSize = true;
            tableLayoutPanel1.SetColumnSpan(label7, 2);
            label7.Dock = DockStyle.Fill;
            label7.Location = new Point(8, 560);
            label7.Name = "label7";
            label7.Size = new Size(148, 49);
            label7.TabIndex = 14;
            label7.Text = "Y轴标签旋转";
            label7.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Cmb_RotateXaxisLabel
            // 
            Cmb_RotateXaxisLabel.Dock = DockStyle.Fill;
            Cmb_RotateXaxisLabel.FormattingEnabled = true;
            Cmb_RotateXaxisLabel.Location = new Point(162, 514);
            Cmb_RotateXaxisLabel.Name = "Cmb_RotateXaxisLabel";
            Cmb_RotateXaxisLabel.Size = new Size(135, 39);
            Cmb_RotateXaxisLabel.TabIndex = 15;
            Cmb_RotateXaxisLabel.Leave += Cmb_RotateXaxisLabel_Leave;
            // 
            // Cmb_RotateYaxisLabel
            // 
            Cmb_RotateYaxisLabel.Dock = DockStyle.Fill;
            Cmb_RotateYaxisLabel.FormattingEnabled = true;
            Cmb_RotateYaxisLabel.Location = new Point(162, 563);
            Cmb_RotateYaxisLabel.Name = "Cmb_RotateYaxisLabel";
            Cmb_RotateYaxisLabel.Size = new Size(135, 39);
            Cmb_RotateYaxisLabel.TabIndex = 16;
            Cmb_RotateYaxisLabel.DragLeave += Cmb_RotateYaxisLabel_DragLeave;
            // 
            // Fplot_Main
            // 
            Fplot_Main.DisplayScale = 2F;
            Fplot_Main.Dock = DockStyle.Fill;
            Fplot_Main.Font = new Font("Microsoft YaHei UI", 16.125F);
            Fplot_Main.Location = new Point(0, 0);
            Fplot_Main.Name = "Fplot_Main";
            Fplot_Main.Size = new Size(935, 698);
            Fplot_Main.TabIndex = 1;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(Fplot_Main);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(tableLayoutPanel1);
            splitContainer1.Size = new Size(1245, 698);
            splitContainer1.SplitterDistance = 935;
            splitContainer1.TabIndex = 2;
            // 
            // Frm_Plot
            // 
            AutoScaleDimensions = new SizeF(14F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1245, 698);
            Controls.Add(splitContainer1);
            Margin = new Padding(5);
            Name = "Frm_Plot";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Frm_BarGraph";
            Load += Frm_Plot_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private ComboBox Cmb_LabelType;
        private Label label5;
        private ComboBox Cmb_Class;
        private Label label4;
        private Label label1;
        private ComboBox Cmb_PlotType;
        private ComboBox Cmb_XAxes;
        private Label label2;
        private Label label3;
        private ComboBox Cmb_YAxes;
        private Button Btn_CreatFig;
        private RichTextBox richTextBox1;
        private ScottPlot.WinForms.FormsPlot Fplot_Main;
        private SplitContainer splitContainer1;
        private Label label6;
        private Label label7;
        private ComboBox Cmb_RotateXaxisLabel;
        private ComboBox Cmb_RotateYaxisLabel;
    }
}