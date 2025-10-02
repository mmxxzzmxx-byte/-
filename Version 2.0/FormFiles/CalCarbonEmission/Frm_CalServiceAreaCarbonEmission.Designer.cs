namespace CarbonEmissionOptimizationSystem
{
    partial class Frm_CalServiceAreaCarbonEmission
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
            FacilityType = new DataGridViewTextBoxColumn();
            EnergyType = new DataGridViewComboBoxColumn();
            City = new DataGridViewComboBoxColumn();
            Number = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewComboBoxColumn();
            CarbonEmission = new DataGridViewTextBoxColumn();
            StatusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Dgv_Main).BeginInit();
            SuspendLayout();
            // 
            // StatusStrip1
            // 
            StatusStrip1.ImageScalingSize = new Size(32, 32);
            StatusStrip1.Items.AddRange(new ToolStripItem[] { Tssl_Desc });
            StatusStrip1.Location = new Point(0, 532);
            StatusStrip1.Name = "StatusStrip1";
            StatusStrip1.Padding = new Padding(1, 0, 11, 0);
            StatusStrip1.Size = new Size(1237, 32);
            StatusStrip1.TabIndex = 2;
            StatusStrip1.Text = "如果下拉框找不到想要的值，请在因子管理中添加";
            // 
            // Tssl_Desc
            // 
            Tssl_Desc.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 134);
            Tssl_Desc.ForeColor = Color.FromArgb(192, 0, 0);
            Tssl_Desc.Name = "Tssl_Desc";
            Tssl_Desc.Size = new Size(498, 25);
            Tssl_Desc.Text = "注意：如果下拉框找不到想要的值，请在【参数管理】中添加";
            // 
            // Dgv_Main
            // 
            Dgv_Main.BorderStyle = BorderStyle.Fixed3D;
            Dgv_Main.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Dgv_Main.Columns.AddRange(new DataGridViewColumn[] { Date, FacilityType, EnergyType, City, Number, Column1, CarbonEmission });
            Dgv_Main.Dock = DockStyle.Fill;
            Dgv_Main.Location = new Point(0, 0);
            Dgv_Main.Margin = new Padding(2, 2, 2, 2);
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
            Dgv_Main.Size = new Size(1237, 532);
            Dgv_Main.TabIndex = 3;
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
            FacilityType.Frozen = true;
            FacilityType.HeaderText = "设施类型";
            FacilityType.MinimumWidth = 8;
            FacilityType.Name = "FacilityType";
            FacilityType.Resizable = DataGridViewTriState.True;
            FacilityType.ToolTipText = "选择设施类型";
            FacilityType.Width = 180;
            // 
            // EnergyType
            // 
            EnergyType.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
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
            CarbonEmission.Width = 170;
            // 
            // Frm_CalServiceAreaCarbonEmission
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1237, 564);
            Controls.Add(Dgv_Main);
            Controls.Add(StatusStrip1);
            Margin = new Padding(2, 2, 2, 2);
            Name = "Frm_CalServiceAreaCarbonEmission";
            Text = "服务区碳排放测算模块";
            FormClosing += Frm_CalServiceAreaCarbonEmission_FormClosing;
            Load += Frm_CalCarbonEmission_Load;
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
        private DataGridViewTextBoxColumn FacilityType;
        private DataGridViewComboBoxColumn EnergyType;
        private DataGridViewComboBoxColumn City;
        private DataGridViewTextBoxColumn Number;
        private DataGridViewComboBoxColumn Column1;
        private DataGridViewTextBoxColumn CarbonEmission;
    }
}