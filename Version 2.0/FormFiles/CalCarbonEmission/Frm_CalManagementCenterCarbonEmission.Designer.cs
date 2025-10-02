namespace CarbonEmissionOptimizationSystem
{
    partial class Frm_CalManagementCenterCarbonEmission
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
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            StatusStrip1 = new StatusStrip();
            Dgv_Main = new DataGridView();
            Date = new DataGridViewTextBoxColumn();
            FacilityType = new DataGridViewComboBoxColumn();
            EnergyType = new DataGridViewComboBoxColumn();
            City = new DataGridViewComboBoxColumn();
            Number = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewComboBoxColumn();
            CarbonEmission = new DataGridViewTextBoxColumn();
            Tssl_Desc = new ToolStripStatusLabel();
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
            StatusStrip1.Size = new Size(1574, 41);
            StatusStrip1.TabIndex = 0;
            StatusStrip1.Text = "如果下拉框找不到想要的值，请在因子管理中添加";
            // 
            // Dgv_Main
            // 
            Dgv_Main.BorderStyle = BorderStyle.Fixed3D;
            Dgv_Main.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Dgv_Main.Columns.AddRange(new DataGridViewColumn[] { Date, FacilityType, EnergyType, City, Number, Column1, CarbonEmission });
            Dgv_Main.Dock = DockStyle.Fill;
            Dgv_Main.Location = new Point(0, 0);
            Dgv_Main.Name = "Dgv_Main";
            Dgv_Main.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(192, 255, 192);
            dataGridViewCellStyle5.Font = new Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle5.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            Dgv_Main.RowHeadersDefaultCellStyle = dataGridViewCellStyle5;
            Dgv_Main.RowHeadersWidth = 82;
            Dgv_Main.Size = new Size(1574, 688);
            Dgv_Main.TabIndex = 4;
            // 
            // Date
            // 
            Date.Frozen = true;
            Date.HeaderText = "日期";
            Date.MinimumWidth = 10;
            Date.Name = "Date";
            Date.Width = 200;
            // 
            // FacilityType
            // 
            FacilityType.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            FacilityType.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
            FacilityType.Frozen = true;
            FacilityType.HeaderText = "设施类型";
            FacilityType.MinimumWidth = 8;
            FacilityType.Name = "FacilityType";
            FacilityType.SortMode = DataGridViewColumnSortMode.Automatic;
            FacilityType.ToolTipText = "选择设施类型";
            FacilityType.Width = 180;
            // 
            // EnergyType
            // 
            EnergyType.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            EnergyType.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
            EnergyType.Frozen = true;
            EnergyType.HeaderText = "能源类型";
            EnergyType.MinimumWidth = 10;
            EnergyType.Name = "EnergyType";
            EnergyType.Resizable = DataGridViewTriState.True;
            EnergyType.SortMode = DataGridViewColumnSortMode.Automatic;
            EnergyType.ToolTipText = "选择能源类型";
            EnergyType.Width = 180;
            // 
            // City
            // 
            City.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            City.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
            City.Frozen = true;
            City.HeaderText = "所在区域";
            City.MinimumWidth = 10;
            City.Name = "City";
            City.Resizable = DataGridViewTriState.True;
            City.SortMode = DataGridViewColumnSortMode.Automatic;
            City.ToolTipText = "选择测算所在城市";
            City.Width = 180;
            // 
            // Number
            // 
            Number.HeaderText = "使用量";
            Number.MinimumWidth = 10;
            Number.Name = "Number";
            Number.Resizable = DataGridViewTriState.True;
            Number.ToolTipText = "用电量(MWh)/用水量(t)/车流量(万辆)等";
            Number.Width = 200;
            // 
            // Column1
            // 
            Column1.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
            Column1.HeaderText = "单位";
            Column1.MinimumWidth = 10;
            Column1.Name = "Column1";
            Column1.Resizable = DataGridViewTriState.True;
            Column1.SortMode = DataGridViewColumnSortMode.Automatic;
            Column1.Width = 150;
            // 
            // CarbonEmission
            // 
            CarbonEmission.HeaderText = "排放量(t)";
            CarbonEmission.MinimumWidth = 10;
            CarbonEmission.Name = "CarbonEmission";
            CarbonEmission.Width = 200;
            // 
            // Tssl_Desc
            // 
            Tssl_Desc.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 134);
            Tssl_Desc.ForeColor = Color.FromArgb(192, 0, 0);
            Tssl_Desc.Name = "Tssl_Desc";
            Tssl_Desc.Size = new Size(662, 31);
            Tssl_Desc.Text = "注意：如果下拉框找不到想要的值，请在【参数管理】中添加";
            // 
            // Frm_CalManagementCenterCarbonEmission
            // 
            AutoScaleDimensions = new SizeF(14F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1574, 729);
            Controls.Add(Dgv_Main);
            Controls.Add(StatusStrip1);
            Name = "Frm_CalManagementCenterCarbonEmission";
            Text = "管理中心碳排放量测算";
            FormClosing += Frm_CalManagementCenterCarbonEmission_FormClosing;
            Load += Frm_CalManagementCenterCarbonEmission_Load;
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
        private DataGridViewComboBoxColumn FacilityType;
        private DataGridViewComboBoxColumn EnergyType;
        private DataGridViewComboBoxColumn City;
        private DataGridViewTextBoxColumn Number;
        private DataGridViewComboBoxColumn Column1;
        private DataGridViewTextBoxColumn CarbonEmission;
    }
}