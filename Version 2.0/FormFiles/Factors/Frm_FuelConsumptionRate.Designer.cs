namespace CarbonEmissionOptimizationSystem
{
    partial class Frm_FuelConsumptionRate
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_FuelConsumptionRate));
            Cms_dgvTruckFuelConsumptionRate = new TabControl();
            tabPage1 = new TabPage();
            Dgv_CarFuelConsumptionRate = new DataGridView();
            CarType = new DataGridViewTextBoxColumn();
            CarEnergyType = new DataGridViewTextBoxColumn();
            CarKwh = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewComboBoxColumn();
            Cms_DgvCarFuelConsumptionRate = new ContextMenuStrip(components);
            Tsm_Reload = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            Tsm_Save = new ToolStripMenuItem();
            Tsm_SaveAll = new ToolStripMenuItem();
            Tsm_Reset = new ToolStripMenuItem();
            tabPage2 = new TabPage();
            Dgv_TruckFuelConsumptionRate = new DataGridView();
            TruckType = new DataGridViewTextBoxColumn();
            TruckEnergyType = new DataGridViewTextBoxColumn();
            TruckKwh = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewComboBoxColumn();
            tabPage3 = new TabPage();
            richTextBox1 = new RichTextBox();
            Cms_dgvTruckFuelConsumptionRate.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Dgv_CarFuelConsumptionRate).BeginInit();
            Cms_DgvCarFuelConsumptionRate.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Dgv_TruckFuelConsumptionRate).BeginInit();
            tabPage3.SuspendLayout();
            SuspendLayout();
            // 
            // Cms_dgvTruckFuelConsumptionRate
            // 
            Cms_dgvTruckFuelConsumptionRate.Controls.Add(tabPage1);
            Cms_dgvTruckFuelConsumptionRate.Controls.Add(tabPage2);
            Cms_dgvTruckFuelConsumptionRate.Controls.Add(tabPage3);
            Cms_dgvTruckFuelConsumptionRate.Dock = DockStyle.Fill;
            Cms_dgvTruckFuelConsumptionRate.Location = new Point(0, 0);
            Cms_dgvTruckFuelConsumptionRate.Name = "Cms_dgvTruckFuelConsumptionRate";
            Cms_dgvTruckFuelConsumptionRate.SelectedIndex = 0;
            Cms_dgvTruckFuelConsumptionRate.Size = new Size(1245, 961);
            Cms_dgvTruckFuelConsumptionRate.TabIndex = 2;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(Dgv_CarFuelConsumptionRate);
            tabPage1.Location = new Point(8, 45);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1229, 908);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "客车";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // Dgv_CarFuelConsumptionRate
            // 
            Dgv_CarFuelConsumptionRate.AllowUserToAddRows = false;
            Dgv_CarFuelConsumptionRate.AllowUserToResizeRows = false;
            Dgv_CarFuelConsumptionRate.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Dgv_CarFuelConsumptionRate.BorderStyle = BorderStyle.None;
            Dgv_CarFuelConsumptionRate.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Dgv_CarFuelConsumptionRate.Columns.AddRange(new DataGridViewColumn[] { CarType, CarEnergyType, CarKwh, Column2 });
            Dgv_CarFuelConsumptionRate.ContextMenuStrip = Cms_DgvCarFuelConsumptionRate;
            Dgv_CarFuelConsumptionRate.Dock = DockStyle.Fill;
            Dgv_CarFuelConsumptionRate.Location = new Point(3, 3);
            Dgv_CarFuelConsumptionRate.Name = "Dgv_CarFuelConsumptionRate";
            Dgv_CarFuelConsumptionRate.RowHeadersWidth = 82;
            Dgv_CarFuelConsumptionRate.Size = new Size(1223, 902);
            Dgv_CarFuelConsumptionRate.TabIndex = 0;
            Dgv_CarFuelConsumptionRate.RowsAdded += Dgv_CarFuelConsumptionRate_RowsAdded;
            Dgv_CarFuelConsumptionRate.RowsRemoved += Dgv_CarFuelConsumptionRate_RowsRemoved;
            // 
            // CarType
            // 
            CarType.HeaderText = "车辆类型";
            CarType.MinimumWidth = 10;
            CarType.Name = "CarType";
            CarType.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // CarEnergyType
            // 
            CarEnergyType.HeaderText = "能源类型";
            CarEnergyType.MinimumWidth = 10;
            CarEnergyType.Name = "CarEnergyType";
            CarEnergyType.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // CarKwh
            // 
            CarKwh.HeaderText = "百公里能耗";
            CarKwh.MinimumWidth = 8;
            CarKwh.Name = "CarKwh";
            // 
            // Column2
            // 
            Column2.HeaderText = "单位";
            Column2.Items.AddRange(new object[] { "t/100km", "m3/100km", "kwh/100km" });
            Column2.MinimumWidth = 10;
            Column2.Name = "Column2";
            Column2.Resizable = DataGridViewTriState.True;
            Column2.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // Cms_DgvCarFuelConsumptionRate
            // 
            Cms_DgvCarFuelConsumptionRate.ImageScalingSize = new Size(32, 32);
            Cms_DgvCarFuelConsumptionRate.Items.AddRange(new ToolStripItem[] { Tsm_Reload, toolStripSeparator2, Tsm_Save, Tsm_SaveAll, Tsm_Reset });
            Cms_DgvCarFuelConsumptionRate.Name = "Cms_DgvElectricityEmissionFactors";
            Cms_DgvCarFuelConsumptionRate.Size = new Size(209, 162);
            // 
            // Tsm_Reload
            // 
            Tsm_Reload.Name = "Tsm_Reload";
            Tsm_Reload.Size = new Size(208, 38);
            Tsm_Reload.Text = "重新加载";
            Tsm_Reload.Click += Tsm_Reload_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(205, 6);
            // 
            // Tsm_Save
            // 
            Tsm_Save.Name = "Tsm_Save";
            Tsm_Save.Size = new Size(208, 38);
            Tsm_Save.Text = "保存当前表";
            Tsm_Save.Click += Tsm_Save_Click;
            // 
            // Tsm_SaveAll
            // 
            Tsm_SaveAll.Name = "Tsm_SaveAll";
            Tsm_SaveAll.Size = new Size(208, 38);
            Tsm_SaveAll.Text = "保存全部表";
            Tsm_SaveAll.Click += Tsm_SaveAll_Click;
            // 
            // Tsm_Reset
            // 
            Tsm_Reset.Name = "Tsm_Reset";
            Tsm_Reset.Size = new Size(208, 38);
            Tsm_Reset.Text = "恢复默认值";
            Tsm_Reset.Click += Tsm_Reset_Click;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(Dgv_TruckFuelConsumptionRate);
            tabPage2.Location = new Point(8, 45);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1229, 908);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "货车";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // Dgv_TruckFuelConsumptionRate
            // 
            Dgv_TruckFuelConsumptionRate.AllowUserToAddRows = false;
            Dgv_TruckFuelConsumptionRate.AllowUserToResizeRows = false;
            Dgv_TruckFuelConsumptionRate.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Dgv_TruckFuelConsumptionRate.BorderStyle = BorderStyle.None;
            Dgv_TruckFuelConsumptionRate.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Dgv_TruckFuelConsumptionRate.Columns.AddRange(new DataGridViewColumn[] { TruckType, TruckEnergyType, TruckKwh, Column1 });
            Dgv_TruckFuelConsumptionRate.ContextMenuStrip = Cms_DgvCarFuelConsumptionRate;
            Dgv_TruckFuelConsumptionRate.Dock = DockStyle.Fill;
            Dgv_TruckFuelConsumptionRate.Location = new Point(3, 3);
            Dgv_TruckFuelConsumptionRate.Name = "Dgv_TruckFuelConsumptionRate";
            Dgv_TruckFuelConsumptionRate.RowHeadersWidth = 82;
            Dgv_TruckFuelConsumptionRate.Size = new Size(1223, 902);
            Dgv_TruckFuelConsumptionRate.TabIndex = 0;
            Dgv_TruckFuelConsumptionRate.RowsAdded += Dgv_TruckFuelConsumptionRate_RowsAdded;
            Dgv_TruckFuelConsumptionRate.RowsRemoved += Dgv_TruckFuelConsumptionRate_RowsRemoved;
            // 
            // TruckType
            // 
            TruckType.HeaderText = "车辆类型";
            TruckType.MinimumWidth = 10;
            TruckType.Name = "TruckType";
            TruckType.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // TruckEnergyType
            // 
            TruckEnergyType.HeaderText = "能源类型";
            TruckEnergyType.MinimumWidth = 10;
            TruckEnergyType.Name = "TruckEnergyType";
            // 
            // TruckKwh
            // 
            TruckKwh.HeaderText = "百公里能耗";
            TruckKwh.MinimumWidth = 10;
            TruckKwh.Name = "TruckKwh";
            TruckKwh.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // Column1
            // 
            Column1.HeaderText = "单位";
            Column1.Items.AddRange(new object[] { "t/100km", "m3/100km", "kwh/100km" });
            Column1.MinimumWidth = 10;
            Column1.Name = "Column1";
            Column1.Resizable = DataGridViewTriState.True;
            Column1.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(richTextBox1);
            tabPage3.Location = new Point(8, 45);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(1229, 908);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "说明";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // richTextBox1
            // 
            richTextBox1.Dock = DockStyle.Fill;
            richTextBox1.Location = new Point(3, 3);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(1223, 902);
            richTextBox1.TabIndex = 0;
            richTextBox1.Text = resources.GetString("richTextBox1.Text");
            // 
            // Frm_FuelConsumptionRate
            // 
            AutoScaleDimensions = new SizeF(14F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1245, 961);
            Controls.Add(Cms_dgvTruckFuelConsumptionRate);
            Name = "Frm_FuelConsumptionRate";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "百公里能耗";
            FormClosing += Frm_FuelConsumptionRate_FormClosing;
            Load += Frm_FuelConsumptionRate_Load;
            Cms_dgvTruckFuelConsumptionRate.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)Dgv_CarFuelConsumptionRate).EndInit();
            Cms_DgvCarFuelConsumptionRate.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)Dgv_TruckFuelConsumptionRate).EndInit();
            tabPage3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl Cms_dgvTruckFuelConsumptionRate;
        private TabPage tabPage1;
        public DataGridView Dgv_CarFuelConsumptionRate;
        private TabPage tabPage2;
        public DataGridView Dgv_TruckFuelConsumptionRate;
        private ToolStripMenuItem Tsm_Reload;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem Tsm_Save;
        private ToolStripMenuItem Tsm_SaveAll;
        private ToolStripMenuItem Tsm_Reset;
        private DataGridViewTextBoxColumn CarType;
        private DataGridViewTextBoxColumn CarEnergyType;
        private DataGridViewTextBoxColumn CarKwh;
        private DataGridViewComboBoxColumn Column2;
        private DataGridViewTextBoxColumn TruckType;
        private DataGridViewTextBoxColumn TruckEnergyType;
        private DataGridViewTextBoxColumn TruckKwh;
        private DataGridViewComboBoxColumn Column1;
        private ContextMenuStrip Cms_DgvCarFuelConsumptionRate;
        private TabPage tabPage3;
        private RichTextBox richTextBox1;
    }
}