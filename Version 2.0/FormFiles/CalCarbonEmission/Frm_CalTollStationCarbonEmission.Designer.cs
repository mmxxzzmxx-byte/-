namespace CarbonEmissionOptimizationSystem
{
    partial class Frm_CalTollStationCarbonEmission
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            StatusStrip1 = new StatusStrip();
            Tssl_Desc = new ToolStripStatusLabel();
            Dgv_Main = new DataGridView();
            Date = new DataGridViewTextBoxColumn();
            Class = new DataGridViewComboBoxColumn();
            dataGridViewComboBoxColumn1 = new DataGridViewComboBoxColumn();
            dataGridViewComboBoxColumn2 = new DataGridViewComboBoxColumn();
            dataGridViewComboBoxColumn3 = new DataGridViewComboBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            StatusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Dgv_Main).BeginInit();
            SuspendLayout();
            // 
            // StatusStrip1
            // 
            StatusStrip1.ImageScalingSize = new Size(32, 32);
            StatusStrip1.Items.AddRange(new ToolStripItem[] { Tssl_Desc });
            StatusStrip1.Location = new Point(0, 688);
            StatusStrip1.Name = "StatusStrip1";
            StatusStrip1.Size = new Size(1737, 41);
            StatusStrip1.TabIndex = 6;
            StatusStrip1.Text = "如果下拉框找不到想要的值，请在因子管理中添加";
            // 
            // Tssl_Desc
            // 
            Tssl_Desc.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 134);
            Tssl_Desc.ForeColor = Color.FromArgb(192, 0, 0);
            Tssl_Desc.Name = "Tssl_Desc";
            Tssl_Desc.Size = new Size(662, 31);
            Tssl_Desc.Text = "注意：如果下拉框找不到想要的值，请在【参数管理】中添加";
            // 
            // Dgv_Main
            // 
            Dgv_Main.BorderStyle = BorderStyle.Fixed3D;
            Dgv_Main.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Dgv_Main.Columns.AddRange(new DataGridViewColumn[] { Date, Class, dataGridViewComboBoxColumn1, dataGridViewComboBoxColumn2, dataGridViewComboBoxColumn3, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn5 });
            Dgv_Main.Dock = DockStyle.Fill;
            Dgv_Main.Location = new Point(0, 0);
            Dgv_Main.Name = "Dgv_Main";
            Dgv_Main.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(192, 255, 192);
            dataGridViewCellStyle1.Font = new Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            Dgv_Main.RowHeadersDefaultCellStyle = dataGridViewCellStyle1;
            Dgv_Main.RowHeadersWidth = 82;
            Dgv_Main.Size = new Size(1737, 688);
            Dgv_Main.TabIndex = 7;
            // 
            // Date
            // 
            Date.Frozen = true;
            Date.HeaderText = "日期";
            Date.MinimumWidth = 10;
            Date.Name = "Date";
            Date.Width = 200;
            // 
            // Class
            // 
            Class.Frozen = true;
            Class.HeaderText = "车辆类别";
            Class.MinimumWidth = 10;
            Class.Name = "Class";
            Class.Resizable = DataGridViewTriState.True;
            Class.SortMode = DataGridViewColumnSortMode.Automatic;
            Class.Width = 200;
            // 
            // dataGridViewComboBoxColumn1
            // 
            dataGridViewComboBoxColumn1.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewComboBoxColumn1.Frozen = true;
            dataGridViewComboBoxColumn1.HeaderText = "车辆类型";
            dataGridViewComboBoxColumn1.MinimumWidth = 8;
            dataGridViewComboBoxColumn1.Name = "dataGridViewComboBoxColumn1";
            dataGridViewComboBoxColumn1.SortMode = DataGridViewColumnSortMode.Automatic;
            dataGridViewComboBoxColumn1.Width = 180;
            // 
            // dataGridViewComboBoxColumn2
            // 
            dataGridViewComboBoxColumn2.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewComboBoxColumn2.Frozen = true;
            dataGridViewComboBoxColumn2.HeaderText = "燃料类型";
            dataGridViewComboBoxColumn2.MinimumWidth = 10;
            dataGridViewComboBoxColumn2.Name = "dataGridViewComboBoxColumn2";
            dataGridViewComboBoxColumn2.Resizable = DataGridViewTriState.True;
            dataGridViewComboBoxColumn2.SortMode = DataGridViewColumnSortMode.Automatic;
            dataGridViewComboBoxColumn2.Width = 180;
            // 
            // dataGridViewComboBoxColumn3
            // 
            dataGridViewComboBoxColumn3.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewComboBoxColumn3.Frozen = true;
            dataGridViewComboBoxColumn3.HeaderText = "所在区域";
            dataGridViewComboBoxColumn3.MinimumWidth = 10;
            dataGridViewComboBoxColumn3.Name = "dataGridViewComboBoxColumn3";
            dataGridViewComboBoxColumn3.Resizable = DataGridViewTriState.True;
            dataGridViewComboBoxColumn3.SortMode = DataGridViewColumnSortMode.Automatic;
            dataGridViewComboBoxColumn3.ToolTipText = "选择测算所在城市";
            dataGridViewComboBoxColumn3.Width = 180;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "车辆数(辆)";
            dataGridViewTextBoxColumn2.MinimumWidth = 10;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.Resizable = DataGridViewTriState.True;
            dataGridViewTextBoxColumn2.ToolTipText = "辆";
            dataGridViewTextBoxColumn2.Width = 200;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "车均里程(km)";
            dataGridViewTextBoxColumn3.MinimumWidth = 10;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.Width = 220;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.HeaderText = "排放量(t)";
            dataGridViewTextBoxColumn5.MinimumWidth = 10;
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.Width = 200;
            // 
            // Frm_CalTollStationCarbonEmission
            // 
            AutoScaleDimensions = new SizeF(14F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1737, 729);
            Controls.Add(Dgv_Main);
            Controls.Add(StatusStrip1);
            Name = "Frm_CalTollStationCarbonEmission";
            Text = "收费站碳排放测算模块";
            FormClosing += Frm_CalTollStationCarbonEmission_FormClosing;
            Load += Frm_CalTollStationCarbonEmission_Load;
            StatusStrip1.ResumeLayout(false);
            StatusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Dgv_Main).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private StatusStrip StatusStrip1;
        private ToolStripStatusLabel Tssl_Desc;
        private DataGridView Dgv_Main;
        private DataGridViewTextBoxColumn Date;
        private DataGridViewComboBoxColumn Class;
        private DataGridViewComboBoxColumn dataGridViewComboBoxColumn1;
        private DataGridViewComboBoxColumn dataGridViewComboBoxColumn2;
        private DataGridViewComboBoxColumn dataGridViewComboBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
    }
}