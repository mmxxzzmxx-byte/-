namespace CarbonEmissionOptimizationSystem
{
    partial class Frm_StatisticResult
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
            Dgv_Main = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)Dgv_Main).BeginInit();
            SuspendLayout();
            // 
            // Dgv_Main
            // 
            Dgv_Main.AllowUserToAddRows = false;
            Dgv_Main.BackgroundColor = Color.White;
            Dgv_Main.BorderStyle = BorderStyle.Fixed3D;
            Dgv_Main.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Dgv_Main.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6, Column7 });
            Dgv_Main.Dock = DockStyle.Fill;
            Dgv_Main.Location = new Point(0, 0);
            Dgv_Main.Name = "Dgv_Main";
            Dgv_Main.RowHeadersWidth = 82;
            Dgv_Main.Size = new Size(1240, 631);
            Dgv_Main.TabIndex = 0;
            // 
            // Column1
            // 
            Column1.HeaderText = "字段";
            Column1.MinimumWidth = 10;
            Column1.Name = "Column1";
            Column1.Width = 220;
            // 
            // Column2
            // 
            Column2.HeaderText = "计数";
            Column2.MinimumWidth = 10;
            Column2.Name = "Column2";
            Column2.Width = 148;
            // 
            // Column3
            // 
            Column3.HeaderText = "总和";
            Column3.MinimumWidth = 10;
            Column3.Name = "Column3";
            Column3.Width = 148;
            // 
            // Column4
            // 
            Column4.HeaderText = "最小值";
            Column4.MinimumWidth = 10;
            Column4.Name = "Column4";
            Column4.Width = 147;
            // 
            // Column5
            // 
            Column5.HeaderText = "最大值";
            Column5.MinimumWidth = 10;
            Column5.Name = "Column5";
            Column5.Width = 148;
            // 
            // Column6
            // 
            Column6.HeaderText = "平均值";
            Column6.MinimumWidth = 10;
            Column6.Name = "Column6";
            Column6.Width = 148;
            // 
            // Column7
            // 
            Column7.HeaderText = "标准差";
            Column7.MinimumWidth = 10;
            Column7.Name = "Column7";
            Column7.Width = 148;
            // 
            // Frm_StatisticResult
            // 
            AutoScaleDimensions = new SizeF(14F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1240, 631);
            Controls.Add(Dgv_Main);
            Name = "Frm_StatisticResult";
            Text = "统计结果";
            Load += Frm_StatisticResult_Load;
            ((System.ComponentModel.ISupportInitialize)Dgv_Main).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView Dgv_Main;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
    }
}