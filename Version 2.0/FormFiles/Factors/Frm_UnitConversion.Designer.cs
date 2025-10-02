namespace CarbonEmissionOptimizationSystem
{
    partial class Frm_UnitConversion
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
            Dgv_Main = new DataGridView();
            Cms_Main = new ContextMenuStrip(components);
            Tsm_Reload = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            Tsm_Save = new ToolStripMenuItem();
            Tsm_SaveAll = new ToolStripMenuItem();
            Tsm_Reset = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)Dgv_Main).BeginInit();
            Cms_Main.SuspendLayout();
            SuspendLayout();
            // 
            // Dgv_Main
            // 
            Dgv_Main.BorderStyle = BorderStyle.None;
            Dgv_Main.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Dgv_Main.ContextMenuStrip = Cms_Main;
            Dgv_Main.Dock = DockStyle.Fill;
            Dgv_Main.Location = new Point(0, 0);
            Dgv_Main.Name = "Dgv_Main";
            Dgv_Main.RowHeadersWidth = 82;
            Dgv_Main.Size = new Size(1015, 678);
            Dgv_Main.TabIndex = 0;
            // 
            // Cms_Main
            // 
            Cms_Main.ImageScalingSize = new Size(32, 32);
            Cms_Main.Items.AddRange(new ToolStripItem[] { Tsm_Reload, toolStripSeparator2, Tsm_Save, Tsm_SaveAll, Tsm_Reset });
            Cms_Main.Name = "Cms_DgvElectricityEmissionFactors";
            Cms_Main.Size = new Size(209, 162);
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
            // Frm_UnitConversion
            // 
            AutoScaleDimensions = new SizeF(14F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1015, 678);
            Controls.Add(Dgv_Main);
            Name = "Frm_UnitConversion";
            Text = "单位换算系数";
            FormClosing += Frm_UnitConversion_FormClosing;
            Load += Frm_UnitConversion_Load;
            ((System.ComponentModel.ISupportInitialize)Dgv_Main).EndInit();
            Cms_Main.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView Dgv_Main;
        private ContextMenuStrip Cms_Main;
        private ToolStripMenuItem Tsm_Reload;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem Tsm_Save;
        private ToolStripMenuItem Tsm_SaveAll;
        private ToolStripMenuItem Tsm_Reset;
    }
}