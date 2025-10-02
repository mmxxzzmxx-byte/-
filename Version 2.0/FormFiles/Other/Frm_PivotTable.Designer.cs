namespace CarbonEmissionOptimizationSystem
{
    partial class Frm_PivotTable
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
            splitContainer1 = new SplitContainer();
            tableLayoutPanel1 = new TableLayoutPanel();
            Btn_Apply = new Button();
            Btn_Reset = new Button();
            groupBox2 = new GroupBox();
            tableLayoutPanel2 = new TableLayoutPanel();
            Chk_Sum = new CheckBox();
            Dgv_Fields = new DataGridView();
            Column4 = new DataGridViewCheckBoxColumn();
            Column3 = new DataGridViewCheckBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Chk_Mean = new CheckBox();
            Chk_Count = new CheckBox();
            Dgv_Main = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            groupBox2.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Dgv_Fields).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Dgv_Main).BeginInit();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(tableLayoutPanel1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(Dgv_Main);
            splitContainer1.Size = new Size(1391, 875);
            splitContainer1.SplitterDistance = 521;
            splitContainer1.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(Btn_Apply, 1, 1);
            tableLayoutPanel1.Controls.Add(Btn_Reset, 0, 1);
            tableLayoutPanel1.Controls.Add(groupBox2, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(521, 875);
            tableLayoutPanel1.TabIndex = 4;
            // 
            // Btn_Apply
            // 
            Btn_Apply.Dock = DockStyle.Fill;
            Btn_Apply.Location = new Point(263, 798);
            Btn_Apply.Name = "Btn_Apply";
            Btn_Apply.Size = new Size(255, 74);
            Btn_Apply.TabIndex = 2;
            Btn_Apply.Text = "应用";
            Btn_Apply.UseVisualStyleBackColor = true;
            Btn_Apply.Click += Btn_Apply_Click;
            // 
            // Btn_Reset
            // 
            Btn_Reset.Dock = DockStyle.Fill;
            Btn_Reset.Location = new Point(3, 798);
            Btn_Reset.Name = "Btn_Reset";
            Btn_Reset.Size = new Size(254, 74);
            Btn_Reset.TabIndex = 3;
            Btn_Reset.Text = "重置";
            Btn_Reset.UseVisualStyleBackColor = true;
            Btn_Reset.Click += Btn_Reset_Click;
            // 
            // groupBox2
            // 
            tableLayoutPanel1.SetColumnSpan(groupBox2, 2);
            groupBox2.Controls.Add(tableLayoutPanel2);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(3, 3);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(515, 789);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "统计字段";
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 3;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333359F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333359F));
            tableLayoutPanel2.Controls.Add(Chk_Sum, 2, 1);
            tableLayoutPanel2.Controls.Add(Dgv_Fields, 0, 0);
            tableLayoutPanel2.Controls.Add(Chk_Mean, 0, 1);
            tableLayoutPanel2.Controls.Add(Chk_Count, 1, 1);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 34);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel2.Size = new Size(509, 752);
            tableLayoutPanel2.TabIndex = 4;
            // 
            // Chk_Sum
            // 
            Chk_Sum.AutoSize = true;
            Chk_Sum.Location = new Point(341, 715);
            Chk_Sum.Name = "Chk_Sum";
            Chk_Sum.Size = new Size(94, 34);
            Chk_Sum.TabIndex = 3;
            Chk_Sum.Text = "求和";
            Chk_Sum.UseVisualStyleBackColor = true;
            Chk_Sum.CheckedChanged += Chk_Sum_CheckedChanged;
            // 
            // Dgv_Fields
            // 
            Dgv_Fields.AllowUserToAddRows = false;
            Dgv_Fields.BackgroundColor = Color.White;
            Dgv_Fields.BorderStyle = BorderStyle.Fixed3D;
            Dgv_Fields.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Dgv_Fields.Columns.AddRange(new DataGridViewColumn[] { Column4, Column3, Column1, Column2 });
            tableLayoutPanel2.SetColumnSpan(Dgv_Fields, 3);
            Dgv_Fields.Dock = DockStyle.Fill;
            Dgv_Fields.Location = new Point(3, 3);
            Dgv_Fields.Name = "Dgv_Fields";
            Dgv_Fields.RowHeadersVisible = false;
            Dgv_Fields.RowHeadersWidth = 82;
            Dgv_Fields.Size = new Size(503, 706);
            Dgv_Fields.TabIndex = 0;
            Dgv_Fields.CellClick += Dgv_Fields_CellClick;
            // 
            // Column4
            // 
            Column4.Frozen = true;
            Column4.HeaderText = "";
            Column4.MinimumWidth = 10;
            Column4.Name = "Column4";
            Column4.Resizable = DataGridViewTriState.False;
            Column4.SortMode = DataGridViewColumnSortMode.Automatic;
            Column4.ToolTipText = "是否使用该字段";
            Column4.Width = 50;
            // 
            // Column3
            // 
            Column3.HeaderText = "组";
            Column3.MinimumWidth = 10;
            Column3.Name = "Column3";
            Column3.ToolTipText = "指示字段是否作为分组字段";
            Column3.Width = 50;
            // 
            // Column1
            // 
            Column1.HeaderText = "字段";
            Column1.MinimumWidth = 10;
            Column1.Name = "Column1";
            Column1.Width = 200;
            // 
            // Column2
            // 
            Column2.HeaderText = "统计";
            Column2.MinimumWidth = 10;
            Column2.Name = "Column2";
            Column2.Width = 200;
            // 
            // Chk_Mean
            // 
            Chk_Mean.AutoSize = true;
            Chk_Mean.Location = new Point(3, 715);
            Chk_Mean.Name = "Chk_Mean";
            Chk_Mean.Size = new Size(118, 34);
            Chk_Mean.TabIndex = 1;
            Chk_Mean.Text = "平均值";
            Chk_Mean.UseVisualStyleBackColor = true;
            Chk_Mean.CheckedChanged += Chk_Mean_CheckedChanged;
            // 
            // Chk_Count
            // 
            Chk_Count.AutoSize = true;
            Chk_Count.Location = new Point(172, 715);
            Chk_Count.Name = "Chk_Count";
            Chk_Count.Size = new Size(94, 34);
            Chk_Count.TabIndex = 2;
            Chk_Count.Text = "计数";
            Chk_Count.UseVisualStyleBackColor = true;
            Chk_Count.CheckedChanged += Chk_Count_CheckedChanged;
            // 
            // Dgv_Main
            // 
            Dgv_Main.AllowUserToAddRows = false;
            Dgv_Main.BackgroundColor = Color.White;
            Dgv_Main.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Dgv_Main.Dock = DockStyle.Fill;
            Dgv_Main.Location = new Point(0, 0);
            Dgv_Main.Name = "Dgv_Main";
            Dgv_Main.RowHeadersWidth = 82;
            Dgv_Main.Size = new Size(866, 875);
            Dgv_Main.TabIndex = 0;
            // 
            // Frm_PivotTable
            // 
            AutoScaleDimensions = new SizeF(14F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1391, 875);
            Controls.Add(splitContainer1);
            Name = "Frm_PivotTable";
            Text = "分组统计";
            Load += Frm_PivotTable_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Dgv_Fields).EndInit();
            ((System.ComponentModel.ISupportInitialize)Dgv_Main).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private DataGridView Dgv_Main;
        private GroupBox groupBox2;
        private DataGridView Dgv_Fields;
        private CheckBox Chk_Mean;
        private CheckBox Chk_Sum;
        private CheckBox Chk_Count;
        private Button Btn_Apply;
        private Button Btn_Reset;
        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private DataGridViewCheckBoxColumn Column4;
        private DataGridViewCheckBoxColumn Column3;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
    }
}