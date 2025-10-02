namespace CarbonEmissionOptimizationSystem
{
    partial class Frm_EmissionFactor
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_EmissionFactor));
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            Dgv_ElectricityEmissionFactors = new DataGridView();
            DiQu = new DataGridViewTextBoxColumn();
            ElecFactor = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewComboBoxColumn();
            Cms_DgvElectricityEmissionFactors = new ContextMenuStrip(components);
            Tsm_Reload = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            Tsm_Save = new ToolStripMenuItem();
            Tsm_SaveAll = new ToolStripMenuItem();
            Tsm_Reset = new ToolStripMenuItem();
            tabPage2 = new TabPage();
            Dgv_FuelEmissionFactors = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            PinZhong = new DataGridViewTextBoxColumn();
            LowEnergy = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewComboBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            FuelFactor = new DataGridViewTextBoxColumn();
            tabPage3 = new TabPage();
            richTextBox1 = new RichTextBox();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Dgv_ElectricityEmissionFactors).BeginInit();
            Cms_DgvElectricityEmissionFactors.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Dgv_FuelEmissionFactors).BeginInit();
            tabPage3.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1245, 961);
            tabControl1.TabIndex = 1;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(Dgv_ElectricityEmissionFactors);
            tabPage1.Location = new Point(8, 45);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1229, 908);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "电力排放因子";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // Dgv_ElectricityEmissionFactors
            // 
            Dgv_ElectricityEmissionFactors.AllowUserToAddRows = false;
            Dgv_ElectricityEmissionFactors.AllowUserToResizeRows = false;
            Dgv_ElectricityEmissionFactors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Dgv_ElectricityEmissionFactors.BorderStyle = BorderStyle.None;
            Dgv_ElectricityEmissionFactors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Dgv_ElectricityEmissionFactors.Columns.AddRange(new DataGridViewColumn[] { DiQu, ElecFactor, Column4 });
            Dgv_ElectricityEmissionFactors.ContextMenuStrip = Cms_DgvElectricityEmissionFactors;
            Dgv_ElectricityEmissionFactors.Dock = DockStyle.Fill;
            Dgv_ElectricityEmissionFactors.Location = new Point(3, 3);
            Dgv_ElectricityEmissionFactors.Name = "Dgv_ElectricityEmissionFactors";
            Dgv_ElectricityEmissionFactors.RowHeadersWidth = 82;
            Dgv_ElectricityEmissionFactors.Size = new Size(1223, 902);
            Dgv_ElectricityEmissionFactors.TabIndex = 0;
            Dgv_ElectricityEmissionFactors.RowsAdded += Dgv_ElectricityEmissionFactors_RowsAdded;
            Dgv_ElectricityEmissionFactors.RowsRemoved += Dgv_ElectricityEmissionFactors_RowsRemoved;
            // 
            // DiQu
            // 
            DiQu.HeaderText = "地区";
            DiQu.MinimumWidth = 10;
            DiQu.Name = "DiQu";
            DiQu.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ElecFactor
            // 
            ElecFactor.HeaderText = "因子";
            ElecFactor.MinimumWidth = 10;
            ElecFactor.Name = "ElecFactor";
            ElecFactor.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // Column4
            // 
            Column4.HeaderText = "单位";
            Column4.Items.AddRange(new object[] { "tCO2/MWh" });
            Column4.MinimumWidth = 10;
            Column4.Name = "Column4";
            Column4.Resizable = DataGridViewTriState.True;
            Column4.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // Cms_DgvElectricityEmissionFactors
            // 
            Cms_DgvElectricityEmissionFactors.ImageScalingSize = new Size(32, 32);
            Cms_DgvElectricityEmissionFactors.Items.AddRange(new ToolStripItem[] { Tsm_Reload, toolStripSeparator2, Tsm_Save, Tsm_SaveAll, Tsm_Reset });
            Cms_DgvElectricityEmissionFactors.Name = "Cms_DgvElectricityEmissionFactors";
            Cms_DgvElectricityEmissionFactors.Size = new Size(209, 162);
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
            tabPage2.Controls.Add(Dgv_FuelEmissionFactors);
            tabPage2.Location = new Point(8, 45);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1229, 908);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "燃料排放因子";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // Dgv_FuelEmissionFactors
            // 
            Dgv_FuelEmissionFactors.AllowUserToAddRows = false;
            Dgv_FuelEmissionFactors.AllowUserToResizeRows = false;
            Dgv_FuelEmissionFactors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Dgv_FuelEmissionFactors.BorderStyle = BorderStyle.None;
            Dgv_FuelEmissionFactors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Dgv_FuelEmissionFactors.Columns.AddRange(new DataGridViewColumn[] { Column1, PinZhong, LowEnergy, Column2, Column3, Column7, FuelFactor });
            Dgv_FuelEmissionFactors.ContextMenuStrip = Cms_DgvElectricityEmissionFactors;
            Dgv_FuelEmissionFactors.Dock = DockStyle.Fill;
            Dgv_FuelEmissionFactors.Location = new Point(3, 3);
            Dgv_FuelEmissionFactors.Name = "Dgv_FuelEmissionFactors";
            Dgv_FuelEmissionFactors.RowHeadersWidth = 82;
            Dgv_FuelEmissionFactors.Size = new Size(1223, 902);
            Dgv_FuelEmissionFactors.TabIndex = 0;
            Dgv_FuelEmissionFactors.RowsAdded += Dgv_FuelEmissionFactors_RowsAdded;
            Dgv_FuelEmissionFactors.RowsRemoved += Dgv_FuelEmissionFactors_RowsRemoved;
            // 
            // Column1
            // 
            Column1.HeaderText = "燃料类型";
            Column1.MinimumWidth = 10;
            Column1.Name = "Column1";
            Column1.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // PinZhong
            // 
            PinZhong.HeaderText = "燃料品种";
            PinZhong.MinimumWidth = 10;
            PinZhong.Name = "PinZhong";
            // 
            // LowEnergy
            // 
            LowEnergy.HeaderText = "低位发热量(GJ/t,GJ/m3)";
            LowEnergy.MinimumWidth = 10;
            LowEnergy.Name = "LowEnergy";
            LowEnergy.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // Column2
            // 
            Column2.HeaderText = "单位";
            Column2.Items.AddRange(new object[] { "GJ/t", "GJ/m3" });
            Column2.MinimumWidth = 10;
            Column2.Name = "Column2";
            Column2.Resizable = DataGridViewTriState.True;
            Column2.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // Column3
            // 
            Column3.HeaderText = "单位热值含碳量(tC/GJ)";
            Column3.MinimumWidth = 10;
            Column3.Name = "Column3";
            Column3.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // Column7
            // 
            Column7.HeaderText = "燃料碳氧化率(%)";
            Column7.MinimumWidth = 8;
            Column7.Name = "Column7";
            // 
            // FuelFactor
            // 
            FuelFactor.HeaderText = "因子(tCO2/GJ)";
            FuelFactor.MinimumWidth = 8;
            FuelFactor.Name = "FuelFactor";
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
            // Frm_EmissionFactor
            // 
            AutoScaleDimensions = new SizeF(14F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1245, 961);
            Controls.Add(tabControl1);
            Name = "Frm_EmissionFactor";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "排放因子数据库";
            FormClosing += Frm_EmissionFactor_FormClosing;
            Load += Frm_EmissionFactor_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)Dgv_ElectricityEmissionFactors).EndInit();
            Cms_DgvElectricityEmissionFactors.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)Dgv_FuelEmissionFactors).EndInit();
            tabPage3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private ContextMenuStrip Cms_DgvElectricityEmissionFactors;
        private ToolStripMenuItem Tsm_Save;
        private ToolStripMenuItem Tsm_Reset;
        private ToolStripMenuItem Tsm_SaveAll;
        private ToolStripMenuItem Tsm_Reload;
        private ToolStripSeparator toolStripSeparator2;
        public DataGridView Dgv_ElectricityEmissionFactors;
        public DataGridView Dgv_FuelEmissionFactors;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn PinZhong;
        private DataGridViewTextBoxColumn LowEnergy;
        private DataGridViewComboBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewTextBoxColumn FuelFactor;
        private DataGridViewTextBoxColumn DiQu;
        private DataGridViewTextBoxColumn ElecFactor;
        private DataGridViewComboBoxColumn Column4;
        private TabPage tabPage3;
        private RichTextBox richTextBox1;
    }
}