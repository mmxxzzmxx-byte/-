namespace CarbonEmissionOptimizationSystem
{
    partial class Frm_CarbonEmissionVisualization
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            button1 = new Button();
            Dgv_fwq = new DataGridView();
            FacilityTypecsv = new DataGridViewTextBoxColumn();
            EnergyTypecsv = new DataGridViewTextBoxColumn();
            Citycsv = new DataGridViewTextBoxColumn();
            EmissionFactorcsv = new DataGridViewTextBoxColumn();
            Numbercsv = new DataGridViewTextBoxColumn();
            AverageAnnualDrivingMileagecsv = new DataGridViewTextBoxColumn();
            EnergyConsumptioncsv = new DataGridViewTextBoxColumn();
            CarbonEmissioncsv = new DataGridViewTextBoxColumn();
            Dgv_sfz = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
            Dgv_glzx = new DataGridView();
            dataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn10 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn11 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn12 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn13 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn14 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn15 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn16 = new DataGridViewTextBoxColumn();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            formsPlotfwq = new ScottPlot.WinForms.FormsPlot();
            formsPlotsfz = new ScottPlot.WinForms.FormsPlot();
            formsPlotglzx = new ScottPlot.WinForms.FormsPlot();
            ((System.ComponentModel.ISupportInitialize)Dgv_fwq).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Dgv_sfz).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Dgv_glzx).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 134);
            label1.Location = new Point(15, 15);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(210, 42);
            label1.TabIndex = 1;
            label1.Text = "服务区数据：";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 134);
            label2.Location = new Point(15, 392);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(210, 42);
            label2.TabIndex = 2;
            label2.Text = "收费站数据：";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 134);
            label3.Location = new Point(15, 769);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(242, 42);
            label3.TabIndex = 3;
            label3.Text = "管理中心数据：";
            // 
            // button1
            // 
            button1.Location = new Point(947, 17);
            button1.Margin = new Padding(4);
            button1.Name = "button1";
            button1.Size = new Size(143, 44);
            button1.TabIndex = 4;
            button1.Text = "导入数据";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Dgv_fwq
            // 
            Dgv_fwq.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Dgv_fwq.BorderStyle = BorderStyle.Fixed3D;
            Dgv_fwq.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Dgv_fwq.Columns.AddRange(new DataGridViewColumn[] { FacilityTypecsv, EnergyTypecsv, Citycsv, EmissionFactorcsv, Numbercsv, AverageAnnualDrivingMileagecsv, EnergyConsumptioncsv, CarbonEmissioncsv });
            Dgv_fwq.Location = new Point(15, 67);
            Dgv_fwq.Name = "Dgv_fwq";
            Dgv_fwq.RowHeadersWidth = 82;
            Dgv_fwq.Size = new Size(1228, 300);
            Dgv_fwq.TabIndex = 5;
            // 
            // FacilityTypecsv
            // 
            FacilityTypecsv.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            FacilityTypecsv.Frozen = true;
            FacilityTypecsv.HeaderText = "设施类型";
            FacilityTypecsv.MinimumWidth = 8;
            FacilityTypecsv.Name = "FacilityTypecsv";
            FacilityTypecsv.Resizable = DataGridViewTriState.True;
            FacilityTypecsv.ToolTipText = "选择设施类型";
            FacilityTypecsv.Width = 137;
            // 
            // EnergyTypecsv
            // 
            EnergyTypecsv.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            EnergyTypecsv.Frozen = true;
            EnergyTypecsv.HeaderText = "能源类型";
            EnergyTypecsv.MinimumWidth = 10;
            EnergyTypecsv.Name = "EnergyTypecsv";
            EnergyTypecsv.Resizable = DataGridViewTriState.True;
            EnergyTypecsv.ToolTipText = "选择能源类型";
            EnergyTypecsv.Width = 137;
            // 
            // Citycsv
            // 
            Citycsv.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            Citycsv.Frozen = true;
            Citycsv.HeaderText = "所在城市";
            Citycsv.MinimumWidth = 10;
            Citycsv.Name = "Citycsv";
            Citycsv.Resizable = DataGridViewTriState.True;
            Citycsv.ToolTipText = "选择测算所在城市";
            Citycsv.Width = 137;
            // 
            // EmissionFactorcsv
            // 
            EmissionFactorcsv.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            EmissionFactorcsv.HeaderText = "碳排放系数(tCO2/MWh tCO2/GJ)";
            EmissionFactorcsv.MinimumWidth = 20;
            EmissionFactorcsv.Name = "EmissionFactorcsv";
            EmissionFactorcsv.Resizable = DataGridViewTriState.True;
            EmissionFactorcsv.Width = 136;
            // 
            // Numbercsv
            // 
            Numbercsv.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            Numbercsv.HeaderText = "用电量(MWh)/用水量(t)/车流量(万辆)等";
            Numbercsv.MinimumWidth = 10;
            Numbercsv.Name = "Numbercsv";
            Numbercsv.Resizable = DataGridViewTriState.True;
            Numbercsv.Width = 137;
            // 
            // AverageAnnualDrivingMileagecsv
            // 
            AverageAnnualDrivingMileagecsv.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            AverageAnnualDrivingMileagecsv.HeaderText = "年均里程";
            AverageAnnualDrivingMileagecsv.MinimumWidth = 10;
            AverageAnnualDrivingMileagecsv.Name = "AverageAnnualDrivingMileagecsv";
            AverageAnnualDrivingMileagecsv.Width = 136;
            // 
            // EnergyConsumptioncsv
            // 
            EnergyConsumptioncsv.HeaderText = "百公里能耗";
            EnergyConsumptioncsv.MinimumWidth = 10;
            EnergyConsumptioncsv.Name = "EnergyConsumptioncsv";
            // 
            // CarbonEmissioncsv
            // 
            CarbonEmissioncsv.HeaderText = "排放量";
            CarbonEmissioncsv.MinimumWidth = 10;
            CarbonEmissioncsv.Name = "CarbonEmissioncsv";
            CarbonEmissioncsv.ReadOnly = true;
            // 
            // Dgv_sfz
            // 
            Dgv_sfz.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Dgv_sfz.BorderStyle = BorderStyle.Fixed3D;
            Dgv_sfz.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Dgv_sfz.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5, dataGridViewTextBoxColumn6, dataGridViewTextBoxColumn7, dataGridViewTextBoxColumn8 });
            Dgv_sfz.Location = new Point(15, 444);
            Dgv_sfz.Name = "Dgv_sfz";
            Dgv_sfz.RowHeadersWidth = 82;
            Dgv_sfz.Size = new Size(1228, 298);
            Dgv_sfz.TabIndex = 6;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn1.Frozen = true;
            dataGridViewTextBoxColumn1.HeaderText = "设施类型";
            dataGridViewTextBoxColumn1.MinimumWidth = 8;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.Resizable = DataGridViewTriState.True;
            dataGridViewTextBoxColumn1.ToolTipText = "选择设施类型";
            dataGridViewTextBoxColumn1.Width = 137;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn2.Frozen = true;
            dataGridViewTextBoxColumn2.HeaderText = "能源类型";
            dataGridViewTextBoxColumn2.MinimumWidth = 10;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.Resizable = DataGridViewTriState.True;
            dataGridViewTextBoxColumn2.ToolTipText = "选择能源类型";
            dataGridViewTextBoxColumn2.Width = 137;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn3.Frozen = true;
            dataGridViewTextBoxColumn3.HeaderText = "所在城市";
            dataGridViewTextBoxColumn3.MinimumWidth = 10;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.Resizable = DataGridViewTriState.True;
            dataGridViewTextBoxColumn3.ToolTipText = "选择测算所在城市";
            dataGridViewTextBoxColumn3.Width = 137;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn4.HeaderText = "碳排放系数(tCO2/MWh tCO2/GJ)";
            dataGridViewTextBoxColumn4.MinimumWidth = 20;
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.Resizable = DataGridViewTriState.True;
            dataGridViewTextBoxColumn4.Width = 136;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn5.HeaderText = "用电量(MWh)/用水量(t)/车流量(万辆)等";
            dataGridViewTextBoxColumn5.MinimumWidth = 10;
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.Resizable = DataGridViewTriState.True;
            dataGridViewTextBoxColumn5.Width = 137;
            // 
            // dataGridViewTextBoxColumn6
            // 
            dataGridViewTextBoxColumn6.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn6.HeaderText = "年均里程";
            dataGridViewTextBoxColumn6.MinimumWidth = 10;
            dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            dataGridViewTextBoxColumn6.Width = 136;
            // 
            // dataGridViewTextBoxColumn7
            // 
            dataGridViewTextBoxColumn7.HeaderText = "百公里能耗";
            dataGridViewTextBoxColumn7.MinimumWidth = 10;
            dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            // 
            // dataGridViewTextBoxColumn8
            // 
            dataGridViewTextBoxColumn8.HeaderText = "排放量";
            dataGridViewTextBoxColumn8.MinimumWidth = 10;
            dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            dataGridViewTextBoxColumn8.ReadOnly = true;
            // 
            // Dgv_glzx
            // 
            Dgv_glzx.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Dgv_glzx.BorderStyle = BorderStyle.Fixed3D;
            Dgv_glzx.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Dgv_glzx.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn9, dataGridViewTextBoxColumn10, dataGridViewTextBoxColumn11, dataGridViewTextBoxColumn12, dataGridViewTextBoxColumn13, dataGridViewTextBoxColumn14, dataGridViewTextBoxColumn15, dataGridViewTextBoxColumn16 });
            Dgv_glzx.Location = new Point(13, 816);
            Dgv_glzx.Name = "Dgv_glzx";
            Dgv_glzx.RowHeadersWidth = 82;
            Dgv_glzx.Size = new Size(1228, 300);
            Dgv_glzx.TabIndex = 7;
            // 
            // dataGridViewTextBoxColumn9
            // 
            dataGridViewTextBoxColumn9.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn9.Frozen = true;
            dataGridViewTextBoxColumn9.HeaderText = "设施类型";
            dataGridViewTextBoxColumn9.MinimumWidth = 8;
            dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            dataGridViewTextBoxColumn9.Resizable = DataGridViewTriState.True;
            dataGridViewTextBoxColumn9.ToolTipText = "选择设施类型";
            dataGridViewTextBoxColumn9.Width = 137;
            // 
            // dataGridViewTextBoxColumn10
            // 
            dataGridViewTextBoxColumn10.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn10.Frozen = true;
            dataGridViewTextBoxColumn10.HeaderText = "能源类型";
            dataGridViewTextBoxColumn10.MinimumWidth = 10;
            dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            dataGridViewTextBoxColumn10.Resizable = DataGridViewTriState.True;
            dataGridViewTextBoxColumn10.ToolTipText = "选择能源类型";
            dataGridViewTextBoxColumn10.Width = 137;
            // 
            // dataGridViewTextBoxColumn11
            // 
            dataGridViewTextBoxColumn11.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn11.Frozen = true;
            dataGridViewTextBoxColumn11.HeaderText = "所在城市";
            dataGridViewTextBoxColumn11.MinimumWidth = 10;
            dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            dataGridViewTextBoxColumn11.Resizable = DataGridViewTriState.True;
            dataGridViewTextBoxColumn11.ToolTipText = "选择测算所在城市";
            dataGridViewTextBoxColumn11.Width = 137;
            // 
            // dataGridViewTextBoxColumn12
            // 
            dataGridViewTextBoxColumn12.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn12.HeaderText = "碳排放系数(tCO2/MWh tCO2/GJ)";
            dataGridViewTextBoxColumn12.MinimumWidth = 20;
            dataGridViewTextBoxColumn12.Name = "dataGridViewTextBoxColumn12";
            dataGridViewTextBoxColumn12.Resizable = DataGridViewTriState.True;
            dataGridViewTextBoxColumn12.Width = 136;
            // 
            // dataGridViewTextBoxColumn13
            // 
            dataGridViewTextBoxColumn13.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn13.HeaderText = "用电量(MWh)/用水量(t)/车流量(万辆)等";
            dataGridViewTextBoxColumn13.MinimumWidth = 10;
            dataGridViewTextBoxColumn13.Name = "dataGridViewTextBoxColumn13";
            dataGridViewTextBoxColumn13.Resizable = DataGridViewTriState.True;
            dataGridViewTextBoxColumn13.Width = 137;
            // 
            // dataGridViewTextBoxColumn14
            // 
            dataGridViewTextBoxColumn14.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn14.HeaderText = "年均里程";
            dataGridViewTextBoxColumn14.MinimumWidth = 10;
            dataGridViewTextBoxColumn14.Name = "dataGridViewTextBoxColumn14";
            dataGridViewTextBoxColumn14.Width = 136;
            // 
            // dataGridViewTextBoxColumn15
            // 
            dataGridViewTextBoxColumn15.HeaderText = "百公里能耗";
            dataGridViewTextBoxColumn15.MinimumWidth = 10;
            dataGridViewTextBoxColumn15.Name = "dataGridViewTextBoxColumn15";
            // 
            // dataGridViewTextBoxColumn16
            // 
            dataGridViewTextBoxColumn16.HeaderText = "排放量";
            dataGridViewTextBoxColumn16.MinimumWidth = 10;
            dataGridViewTextBoxColumn16.Name = "dataGridViewTextBoxColumn16";
            dataGridViewTextBoxColumn16.ReadOnly = true;
            // 
            // button2
            // 
            button2.Location = new Point(947, 394);
            button2.Margin = new Padding(4);
            button2.Name = "button2";
            button2.Size = new Size(143, 44);
            button2.TabIndex = 8;
            button2.Text = "导入数据";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(947, 771);
            button3.Margin = new Padding(4);
            button3.Name = "button3";
            button3.Size = new Size(143, 44);
            button3.TabIndex = 9;
            button3.Text = "导入数据";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(1100, 16);
            button4.Margin = new Padding(4);
            button4.Name = "button4";
            button4.Size = new Size(143, 44);
            button4.TabIndex = 10;
            button4.Text = "柱状图";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Location = new Point(1098, 394);
            button5.Margin = new Padding(4);
            button5.Name = "button5";
            button5.Size = new Size(143, 44);
            button5.TabIndex = 11;
            button5.Text = "柱状图";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.Location = new Point(1098, 771);
            button6.Margin = new Padding(4);
            button6.Name = "button6";
            button6.Size = new Size(143, 44);
            button6.TabIndex = 12;
            button6.Text = "柱状图";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // formsPlotfwq
            // 
            formsPlotfwq.DisplayScale = 1.5F;
            formsPlotfwq.Location = new Point(1286, 67);
            formsPlotfwq.Margin = new Padding(4);
            formsPlotfwq.Name = "formsPlotfwq";
            formsPlotfwq.Size = new Size(881, 300);
            formsPlotfwq.TabIndex = 13;
            // 
            // formsPlotsfz
            // 
            formsPlotsfz.DisplayScale = 1.5F;
            formsPlotsfz.Location = new Point(1286, 442);
            formsPlotsfz.Margin = new Padding(4);
            formsPlotsfz.Name = "formsPlotsfz";
            formsPlotsfz.Size = new Size(881, 300);
            formsPlotsfz.TabIndex = 14;
            // 
            // formsPlotglzx
            // 
            formsPlotglzx.DisplayScale = 1.5F;
            formsPlotglzx.Location = new Point(1286, 816);
            formsPlotglzx.Margin = new Padding(4);
            formsPlotglzx.Name = "formsPlotglzx";
            formsPlotglzx.Size = new Size(881, 300);
            formsPlotglzx.TabIndex = 15;
            // 
            // Frm_CarbonEmissionVisualization
            // 
            AutoScaleDimensions = new SizeF(14F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2192, 1127);
            Controls.Add(formsPlotglzx);
            Controls.Add(formsPlotsfz);
            Controls.Add(formsPlotfwq);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(Dgv_glzx);
            Controls.Add(Dgv_sfz);
            Controls.Add(Dgv_fwq);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "Frm_CarbonEmissionVisualization";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "碳排放数据可视化";
            Load += Frm_SceneSettings_Load;
            ((System.ComponentModel.ISupportInitialize)Dgv_fwq).EndInit();
            ((System.ComponentModel.ISupportInitialize)Dgv_sfz).EndInit();
            ((System.ComponentModel.ISupportInitialize)Dgv_glzx).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Label label2;
        private Label label3;
        private Button button1;
        private DataGridView Dgv_fwq;
        private DataGridViewTextBoxColumn FacilityTypecsv;
        private DataGridViewTextBoxColumn EnergyTypecsv;
        private DataGridViewTextBoxColumn Citycsv;
        private DataGridViewTextBoxColumn EmissionFactorcsv;
        private DataGridViewTextBoxColumn Numbercsv;
        private DataGridViewTextBoxColumn AverageAnnualDrivingMileagecsv;
        private DataGridViewTextBoxColumn EnergyConsumptioncsv;
        private DataGridViewTextBoxColumn CarbonEmissioncsv;
        private DataGridView Dgv_sfz;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private DataGridView Dgv_glzx;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn12;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn13;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn14;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn15;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn16;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private ScottPlot.WinForms.FormsPlot formsPlotfwq;
        private ScottPlot.WinForms.FormsPlot formsPlotsfz;
        private ScottPlot.WinForms.FormsPlot formsPlotglzx;
    }
}