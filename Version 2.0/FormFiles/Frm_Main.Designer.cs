namespace CarbonEmissionOptimizationSystem
{
    partial class Frm_Main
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Main));
            menuStrip1 = new MenuStrip();
            Tsml_File = new ToolStripMenuItem();
            Tsml_FileNew = new ToolStripMenuItem();
            Tsml_FileOpen = new ToolStripMenuItem();
            Tsml_Exit = new ToolStripMenuItem();
            Tsml_ParameterManage = new ToolStripMenuItem();
            Tsml_EmissionCoefficient = new ToolStripMenuItem();
            Tsml_FuelConsumptionRate = new ToolStripMenuItem();
            toolStripSeparator6 = new ToolStripSeparator();
            Tsml_UnitConversion = new ToolStripMenuItem();
            Tsml_CarbonEmissionCalculation = new ToolStripMenuItem();
            Tsml_CalServiceAreaCarbonEmission = new ToolStripMenuItem();
            Tsml_TollStationCarbonCalculation = new ToolStripMenuItem();
            Tsml_ManagementCenterCarbonCalculation = new ToolStripMenuItem();
            Tsml_UserManage = new ToolStripMenuItem();
            Tsml_Help = new ToolStripMenuItem();
            Tsml_SpecificationModel = new ToolStripMenuItem();
            Tsml_About = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            Tssl_RowCount = new ToolStripStatusLabel();
            Tssl_ColCount = new ToolStripStatusLabel();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            Tssl_UserInfo = new ToolStripStatusLabel();
            Tssl_UserRole = new ToolStripStatusLabel();
            Tssl_LoginTime = new ToolStripStatusLabel();
            toolStrip1 = new ToolStrip();
            Tsb_New = new ToolStripButton();
            Tsb_Copy = new ToolStripButton();
            Tsb_Paste = new ToolStripButton();
            Tsb_Cut = new ToolStripButton();
            Tsb_Delete = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            Tsb_UpLoad = new ToolStripButton();
            Tsb_Save = new ToolStripButton();
            Tsb_SaveAll = new ToolStripButton();
            toolStripSeparator3 = new ToolStripSeparator();
            Tsb_AddRow = new ToolStripButton();
            Tsb_DeleteRow = new ToolStripButton();
            Tsb_Ascending = new ToolStripButton();
            Tsb_Descending = new ToolStripButton();
            toolStripSeparator2 = new ToolStripSeparator();
            Tsb_Cal = new ToolStripButton();
            Tsb_Visualize = new ToolStripButton();
            Tsb_Forecast = new ToolStripButton();
            Tsb_Logout = new ToolStripButton();
            toolStripSeparator5 = new ToolStripSeparator();
            Tsb_Statistic = new ToolStripButton();
            Tsb_GroupData = new ToolStripButton();
            OpenFile1 = new OpenFileDialog();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Font = new Font("微软雅黑", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 134);
            menuStrip1.ImageScalingSize = new Size(32, 32);
            menuStrip1.Items.AddRange(new ToolStripItem[] { Tsml_File, Tsml_ParameterManage, Tsml_CarbonEmissionCalculation, Tsml_UserManage, Tsml_Help });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(5, 2, 0, 2);
            menuStrip1.Size = new Size(1614, 36);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // Tsml_File
            // 
            Tsml_File.DropDownItems.AddRange(new ToolStripItem[] { Tsml_FileNew, Tsml_FileOpen, Tsml_Exit });
            Tsml_File.Name = "Tsml_File";
            Tsml_File.Size = new Size(70, 32);
            Tsml_File.Text = "文件";
            // 
            // Tsml_FileNew
            // 
            Tsml_FileNew.Name = "Tsml_FileNew";
            Tsml_FileNew.Size = new Size(156, 36);
            Tsml_FileNew.Text = "新建";
            Tsml_FileNew.Click += Tsml_FileNew_Click;
            // 
            // Tsml_FileOpen
            // 
            Tsml_FileOpen.Name = "Tsml_FileOpen";
            Tsml_FileOpen.Size = new Size(156, 36);
            Tsml_FileOpen.Text = "打开";
            Tsml_FileOpen.Click += Tsml_FileOpen_Click;
            // 
            // Tsml_Exit
            // 
            Tsml_Exit.Name = "Tsml_Exit";
            Tsml_Exit.Size = new Size(156, 36);
            Tsml_Exit.Text = "退出";
            Tsml_Exit.Click += Tsml_Exit_Click;
            // 
            // Tsml_ParameterManage
            // 
            Tsml_ParameterManage.DropDownItems.AddRange(new ToolStripItem[] { Tsml_EmissionCoefficient, Tsml_FuelConsumptionRate, toolStripSeparator6, Tsml_UnitConversion });
            Tsml_ParameterManage.Name = "Tsml_ParameterManage";
            Tsml_ParameterManage.Size = new Size(112, 32);
            Tsml_ParameterManage.Text = "参数管理";
            // 
            // Tsml_EmissionCoefficient
            // 
            Tsml_EmissionCoefficient.Name = "Tsml_EmissionCoefficient";
            Tsml_EmissionCoefficient.Size = new Size(219, 36);
            Tsml_EmissionCoefficient.Text = "排放因子";
            Tsml_EmissionCoefficient.Click += Tsml_EmissionCoefficient_Click;
            // 
            // Tsml_FuelConsumptionRate
            // 
            Tsml_FuelConsumptionRate.Name = "Tsml_FuelConsumptionRate";
            Tsml_FuelConsumptionRate.Size = new Size(219, 36);
            Tsml_FuelConsumptionRate.Text = "百公里能耗";
            Tsml_FuelConsumptionRate.Click += Tsml_FuelConsumptionRate_Click;
            // 
            // toolStripSeparator6
            // 
            toolStripSeparator6.Name = "toolStripSeparator6";
            toolStripSeparator6.Size = new Size(216, 6);
            // 
            // Tsml_UnitConversion
            // 
            Tsml_UnitConversion.Name = "Tsml_UnitConversion";
            Tsml_UnitConversion.Size = new Size(219, 36);
            Tsml_UnitConversion.Text = "换算系数";
            Tsml_UnitConversion.Click += Tsml_UnitConversion_Click;
            // 
            // Tsml_CarbonEmissionCalculation
            // 
            Tsml_CarbonEmissionCalculation.DropDownItems.AddRange(new ToolStripItem[] { Tsml_CalServiceAreaCarbonEmission, Tsml_TollStationCarbonCalculation, Tsml_ManagementCenterCarbonCalculation });
            Tsml_CarbonEmissionCalculation.Name = "Tsml_CarbonEmissionCalculation";
            Tsml_CarbonEmissionCalculation.Size = new Size(133, 32);
            Tsml_CarbonEmissionCalculation.Text = "碳排放测算";
            // 
            // Tsml_CalServiceAreaCarbonEmission
            // 
            Tsml_CalServiceAreaCarbonEmission.Name = "Tsml_CalServiceAreaCarbonEmission";
            Tsml_CalServiceAreaCarbonEmission.Size = new Size(324, 36);
            Tsml_CalServiceAreaCarbonEmission.Text = "服务区碳排放量测算";
            Tsml_CalServiceAreaCarbonEmission.Click += Tsml_CalServiceAreaCarbonEmission_Click;
            // 
            // Tsml_TollStationCarbonCalculation
            // 
            Tsml_TollStationCarbonCalculation.Name = "Tsml_TollStationCarbonCalculation";
            Tsml_TollStationCarbonCalculation.Size = new Size(324, 36);
            Tsml_TollStationCarbonCalculation.Text = "收费站碳排放量测算";
            Tsml_TollStationCarbonCalculation.Click += Tsml_TollStationCarbonCalculation_Click_1;
            // 
            // Tsml_ManagementCenterCarbonCalculation
            // 
            Tsml_ManagementCenterCarbonCalculation.Name = "Tsml_ManagementCenterCarbonCalculation";
            Tsml_ManagementCenterCarbonCalculation.Size = new Size(324, 36);
            Tsml_ManagementCenterCarbonCalculation.Text = "管理中心碳排放量测算";
            Tsml_ManagementCenterCarbonCalculation.Click += Tsml_ManagementCenterCarbonCalculation_Click;
            // 
            // Tsml_UserManage
            // 
            Tsml_UserManage.Name = "Tsml_UserManage";
            Tsml_UserManage.Size = new Size(112, 32);
            Tsml_UserManage.Text = "用户管理";
            Tsml_UserManage.Click += Tsml_UserManage_Click;
            // 
            // Tsml_Help
            // 
            Tsml_Help.DropDownItems.AddRange(new ToolStripItem[] { Tsml_SpecificationModel, Tsml_About });
            Tsml_Help.Name = "Tsml_Help";
            Tsml_Help.Size = new Size(70, 32);
            Tsml_Help.Text = "帮助";
            // 
            // Tsml_SpecificationModel
            // 
            Tsml_SpecificationModel.Name = "Tsml_SpecificationModel";
            Tsml_SpecificationModel.Size = new Size(198, 36);
            Tsml_SpecificationModel.Text = "模型介绍";
            Tsml_SpecificationModel.Click += Tsml_SpecificationModel_Click;
            // 
            // Tsml_About
            // 
            Tsml_About.Name = "Tsml_About";
            Tsml_About.Size = new Size(198, 36);
            Tsml_About.Text = "关于软件";
            Tsml_About.Click += Tsml_About_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.Font = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 134);
            statusStrip1.ImageScalingSize = new Size(32, 32);
            statusStrip1.Items.AddRange(new ToolStripItem[] { Tssl_RowCount, Tssl_ColCount, toolStripStatusLabel1, Tssl_UserInfo, Tssl_UserRole, Tssl_LoginTime });
            statusStrip1.Location = new Point(0, 834);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Padding = new Padding(1, 0, 11, 0);
            statusStrip1.Size = new Size(1614, 39);
            statusStrip1.TabIndex = 1;
            statusStrip1.Text = "statusStrip1";
            // 
            // Tssl_RowCount
            // 
            Tssl_RowCount.BorderSides = ToolStripStatusLabelBorderSides.Right;
            Tssl_RowCount.Name = "Tssl_RowCount";
            Tssl_RowCount.Size = new Size(63, 32);
            Tssl_RowCount.Text = "行数:";
            // 
            // Tssl_ColCount
            // 
            Tssl_ColCount.Name = "Tssl_ColCount";
            Tssl_ColCount.Size = new Size(59, 32);
            Tssl_ColCount.Text = "列数:";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(1247, 32);
            toolStripStatusLabel1.Spring = true;
            // 
            // Tssl_UserInfo
            // 
            Tssl_UserInfo.BorderSides = ToolStripStatusLabelBorderSides.Right;
            Tssl_UserInfo.Name = "Tssl_UserInfo";
            Tssl_UserInfo.Size = new Size(79, 32);
            Tssl_UserInfo.Text = "用户名";
            // 
            // Tssl_UserRole
            // 
            Tssl_UserRole.BorderSides = ToolStripStatusLabelBorderSides.Right;
            Tssl_UserRole.Name = "Tssl_UserRole";
            Tssl_UserRole.Size = new Size(58, 32);
            Tssl_UserRole.Text = "角色";
            // 
            // Tssl_LoginTime
            // 
            Tssl_LoginTime.Name = "Tssl_LoginTime";
            Tssl_LoginTime.Size = new Size(96, 32);
            Tssl_LoginTime.Text = "登录时间";
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(32, 32);
            toolStrip1.Items.AddRange(new ToolStripItem[] { Tsb_New, Tsb_Copy, Tsb_Paste, Tsb_Cut, Tsb_Delete, toolStripSeparator1, Tsb_UpLoad, Tsb_Save, Tsb_SaveAll, toolStripSeparator3, Tsb_AddRow, Tsb_DeleteRow, Tsb_Ascending, Tsb_Descending, toolStripSeparator2, Tsb_Cal, Tsb_Visualize, Tsb_Forecast, Tsb_Logout, toolStripSeparator5, Tsb_Statistic, Tsb_GroupData });
            toolStrip1.Location = new Point(0, 36);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.RenderMode = ToolStripRenderMode.System;
            toolStrip1.Size = new Size(1614, 59);
            toolStrip1.TabIndex = 2;
            toolStrip1.Text = "toolStrip1";
            // 
            // Tsb_New
            // 
            Tsb_New.DisplayStyle = ToolStripItemDisplayStyle.Image;
            Tsb_New.Image = (Image)resources.GetObject("Tsb_New.Image");
            Tsb_New.ImageScaling = ToolStripItemImageScaling.None;
            Tsb_New.ImageTransparentColor = Color.Magenta;
            Tsb_New.Margin = new Padding(3, 2, 3, 4);
            Tsb_New.Name = "Tsb_New";
            Tsb_New.Size = new Size(52, 53);
            Tsb_New.Text = "新建";
            Tsb_New.Click += Tsb_New_Click;
            // 
            // Tsb_Copy
            // 
            Tsb_Copy.DisplayStyle = ToolStripItemDisplayStyle.Image;
            Tsb_Copy.Image = (Image)resources.GetObject("Tsb_Copy.Image");
            Tsb_Copy.ImageScaling = ToolStripItemImageScaling.None;
            Tsb_Copy.ImageTransparentColor = Color.Magenta;
            Tsb_Copy.Margin = new Padding(3, 2, 3, 4);
            Tsb_Copy.Name = "Tsb_Copy";
            Tsb_Copy.Size = new Size(52, 53);
            Tsb_Copy.Text = "复制";
            Tsb_Copy.Click += Tsb_Copy_Click;
            // 
            // Tsb_Paste
            // 
            Tsb_Paste.DisplayStyle = ToolStripItemDisplayStyle.Image;
            Tsb_Paste.Image = (Image)resources.GetObject("Tsb_Paste.Image");
            Tsb_Paste.ImageScaling = ToolStripItemImageScaling.None;
            Tsb_Paste.ImageTransparentColor = Color.Magenta;
            Tsb_Paste.Margin = new Padding(3, 2, 3, 4);
            Tsb_Paste.Name = "Tsb_Paste";
            Tsb_Paste.Size = new Size(52, 53);
            Tsb_Paste.Text = "粘贴";
            Tsb_Paste.Click += Tsb_Paste_Click;
            // 
            // Tsb_Cut
            // 
            Tsb_Cut.DisplayStyle = ToolStripItemDisplayStyle.Image;
            Tsb_Cut.Image = (Image)resources.GetObject("Tsb_Cut.Image");
            Tsb_Cut.ImageScaling = ToolStripItemImageScaling.None;
            Tsb_Cut.ImageTransparentColor = Color.Magenta;
            Tsb_Cut.Margin = new Padding(3, 2, 3, 4);
            Tsb_Cut.Name = "Tsb_Cut";
            Tsb_Cut.Padding = new Padding(3, 0, 3, 0);
            Tsb_Cut.Size = new Size(58, 53);
            Tsb_Cut.Text = "剪切";
            Tsb_Cut.Click += Tsb_Cut_Click;
            // 
            // Tsb_Delete
            // 
            Tsb_Delete.DisplayStyle = ToolStripItemDisplayStyle.Image;
            Tsb_Delete.Image = (Image)resources.GetObject("Tsb_Delete.Image");
            Tsb_Delete.ImageScaling = ToolStripItemImageScaling.None;
            Tsb_Delete.ImageTransparentColor = Color.Magenta;
            Tsb_Delete.Margin = new Padding(3, 2, 3, 4);
            Tsb_Delete.Name = "Tsb_Delete";
            Tsb_Delete.Padding = new Padding(3, 0, 3, 0);
            Tsb_Delete.Size = new Size(58, 53);
            Tsb_Delete.Text = "删除";
            Tsb_Delete.Click += Tsb_Delete_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 59);
            // 
            // Tsb_UpLoad
            // 
            Tsb_UpLoad.DisplayStyle = ToolStripItemDisplayStyle.Image;
            Tsb_UpLoad.Image = (Image)resources.GetObject("Tsb_UpLoad.Image");
            Tsb_UpLoad.ImageScaling = ToolStripItemImageScaling.None;
            Tsb_UpLoad.ImageTransparentColor = Color.Magenta;
            Tsb_UpLoad.Margin = new Padding(3, 2, 3, 4);
            Tsb_UpLoad.Name = "Tsb_UpLoad";
            Tsb_UpLoad.Size = new Size(52, 53);
            Tsb_UpLoad.Text = "上传";
            Tsb_UpLoad.Click += Tsb_UpLoad_Click;
            // 
            // Tsb_Save
            // 
            Tsb_Save.DisplayStyle = ToolStripItemDisplayStyle.Image;
            Tsb_Save.Image = (Image)resources.GetObject("Tsb_Save.Image");
            Tsb_Save.ImageScaling = ToolStripItemImageScaling.None;
            Tsb_Save.ImageTransparentColor = Color.Magenta;
            Tsb_Save.Margin = new Padding(3, 2, 3, 4);
            Tsb_Save.Name = "Tsb_Save";
            Tsb_Save.Size = new Size(52, 53);
            Tsb_Save.Text = "保存";
            Tsb_Save.Click += Tsb_Save_Click;
            // 
            // Tsb_SaveAll
            // 
            Tsb_SaveAll.DisplayStyle = ToolStripItemDisplayStyle.Image;
            Tsb_SaveAll.Image = (Image)resources.GetObject("Tsb_SaveAll.Image");
            Tsb_SaveAll.ImageScaling = ToolStripItemImageScaling.None;
            Tsb_SaveAll.ImageTransparentColor = Color.Magenta;
            Tsb_SaveAll.Margin = new Padding(3, 2, 3, 4);
            Tsb_SaveAll.Name = "Tsb_SaveAll";
            Tsb_SaveAll.Padding = new Padding(3, 0, 3, 0);
            Tsb_SaveAll.Size = new Size(59, 53);
            Tsb_SaveAll.Text = "全部保存";
            Tsb_SaveAll.Click += Tsb_SaveAll_Click;
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(6, 59);
            // 
            // Tsb_AddRow
            // 
            Tsb_AddRow.DisplayStyle = ToolStripItemDisplayStyle.Image;
            Tsb_AddRow.Image = (Image)resources.GetObject("Tsb_AddRow.Image");
            Tsb_AddRow.ImageScaling = ToolStripItemImageScaling.None;
            Tsb_AddRow.ImageTransparentColor = Color.Magenta;
            Tsb_AddRow.Margin = new Padding(3, 2, 3, 4);
            Tsb_AddRow.Name = "Tsb_AddRow";
            Tsb_AddRow.Padding = new Padding(3, 0, 3, 0);
            Tsb_AddRow.Size = new Size(58, 53);
            Tsb_AddRow.Text = "添加行";
            Tsb_AddRow.Click += Tsb_AddRow_Click;
            // 
            // Tsb_DeleteRow
            // 
            Tsb_DeleteRow.DisplayStyle = ToolStripItemDisplayStyle.Image;
            Tsb_DeleteRow.Image = (Image)resources.GetObject("Tsb_DeleteRow.Image");
            Tsb_DeleteRow.ImageScaling = ToolStripItemImageScaling.None;
            Tsb_DeleteRow.ImageTransparentColor = Color.Magenta;
            Tsb_DeleteRow.Margin = new Padding(3, 2, 3, 4);
            Tsb_DeleteRow.Name = "Tsb_DeleteRow";
            Tsb_DeleteRow.Padding = new Padding(3, 0, 3, 0);
            Tsb_DeleteRow.Size = new Size(58, 53);
            Tsb_DeleteRow.Text = "删除行";
            Tsb_DeleteRow.Click += Tsb_DeleteRow_Click;
            // 
            // Tsb_Ascending
            // 
            Tsb_Ascending.DisplayStyle = ToolStripItemDisplayStyle.Image;
            Tsb_Ascending.Image = (Image)resources.GetObject("Tsb_Ascending.Image");
            Tsb_Ascending.ImageScaling = ToolStripItemImageScaling.None;
            Tsb_Ascending.ImageTransparentColor = Color.Magenta;
            Tsb_Ascending.Margin = new Padding(3, 2, 3, 4);
            Tsb_Ascending.Name = "Tsb_Ascending";
            Tsb_Ascending.Padding = new Padding(3, 0, 3, 0);
            Tsb_Ascending.Size = new Size(58, 53);
            Tsb_Ascending.Text = "升序";
            Tsb_Ascending.Click += Tsb_Ascending_Click;
            // 
            // Tsb_Descending
            // 
            Tsb_Descending.DisplayStyle = ToolStripItemDisplayStyle.Image;
            Tsb_Descending.Image = (Image)resources.GetObject("Tsb_Descending.Image");
            Tsb_Descending.ImageScaling = ToolStripItemImageScaling.None;
            Tsb_Descending.ImageTransparentColor = Color.Magenta;
            Tsb_Descending.Margin = new Padding(3, 2, 3, 4);
            Tsb_Descending.Name = "Tsb_Descending";
            Tsb_Descending.Padding = new Padding(3, 0, 3, 0);
            Tsb_Descending.Size = new Size(58, 53);
            Tsb_Descending.Text = "降序";
            Tsb_Descending.Click += Tsb_Descending_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(6, 59);
            // 
            // Tsb_Cal
            // 
            Tsb_Cal.DisplayStyle = ToolStripItemDisplayStyle.Image;
            Tsb_Cal.Image = (Image)resources.GetObject("Tsb_Cal.Image");
            Tsb_Cal.ImageScaling = ToolStripItemImageScaling.None;
            Tsb_Cal.ImageTransparentColor = Color.Magenta;
            Tsb_Cal.Margin = new Padding(3, 2, 3, 4);
            Tsb_Cal.Name = "Tsb_Cal";
            Tsb_Cal.Size = new Size(52, 53);
            Tsb_Cal.Text = "计算碳排放";
            Tsb_Cal.Click += Tsb_Cal_Click;
            // 
            // Tsb_Visualize
            // 
            Tsb_Visualize.DisplayStyle = ToolStripItemDisplayStyle.Image;
            Tsb_Visualize.Image = (Image)resources.GetObject("Tsb_Visualize.Image");
            Tsb_Visualize.ImageScaling = ToolStripItemImageScaling.None;
            Tsb_Visualize.ImageTransparentColor = Color.Magenta;
            Tsb_Visualize.Margin = new Padding(3, 2, 3, 4);
            Tsb_Visualize.Name = "Tsb_Visualize";
            Tsb_Visualize.Padding = new Padding(3, 0, 3, 0);
            Tsb_Visualize.Size = new Size(58, 53);
            Tsb_Visualize.Text = "可视化";
            Tsb_Visualize.Click += Tsb_Visualize_Click;
            // 
            // Tsb_Forecast
            // 
            Tsb_Forecast.DisplayStyle = ToolStripItemDisplayStyle.Image;
            Tsb_Forecast.Enabled = false;
            Tsb_Forecast.Image = (Image)resources.GetObject("Tsb_Forecast.Image");
            Tsb_Forecast.ImageScaling = ToolStripItemImageScaling.None;
            Tsb_Forecast.ImageTransparentColor = Color.Magenta;
            Tsb_Forecast.Margin = new Padding(3, 2, 3, 4);
            Tsb_Forecast.Name = "Tsb_Forecast";
            Tsb_Forecast.Padding = new Padding(3, 0, 3, 0);
            Tsb_Forecast.Size = new Size(58, 53);
            Tsb_Forecast.Text = "预测";
            Tsb_Forecast.Click += Tsb_Forecast_Click;
            // 
            // Tsb_Logout
            // 
            Tsb_Logout.Alignment = ToolStripItemAlignment.Right;
            Tsb_Logout.DisplayStyle = ToolStripItemDisplayStyle.Image;
            Tsb_Logout.Image = (Image)resources.GetObject("Tsb_Logout.Image");
            Tsb_Logout.ImageScaling = ToolStripItemImageScaling.None;
            Tsb_Logout.ImageTransparentColor = Color.Magenta;
            Tsb_Logout.Margin = new Padding(3, 2, 3, 4);
            Tsb_Logout.Name = "Tsb_Logout";
            Tsb_Logout.Size = new Size(52, 53);
            Tsb_Logout.Text = "退出登录";
            Tsb_Logout.Click += Tsb_Logout_Click;
            // 
            // toolStripSeparator5
            // 
            toolStripSeparator5.Margin = new Padding(3, 0, 3, 0);
            toolStripSeparator5.Name = "toolStripSeparator5";
            toolStripSeparator5.Padding = new Padding(3, 0, 3, 0);
            toolStripSeparator5.Size = new Size(6, 59);
            // 
            // Tsb_Statistic
            // 
            Tsb_Statistic.DisplayStyle = ToolStripItemDisplayStyle.Image;
            Tsb_Statistic.Image = (Image)resources.GetObject("Tsb_Statistic.Image");
            Tsb_Statistic.ImageScaling = ToolStripItemImageScaling.None;
            Tsb_Statistic.ImageTransparentColor = Color.Magenta;
            Tsb_Statistic.Margin = new Padding(3, 2, 3, 4);
            Tsb_Statistic.Name = "Tsb_Statistic";
            Tsb_Statistic.Padding = new Padding(3, 0, 3, 0);
            Tsb_Statistic.Size = new Size(58, 53);
            Tsb_Statistic.Text = "快速统计";
            Tsb_Statistic.Click += Tsb_Statistic_Click;
            // 
            // Tsb_GroupData
            // 
            Tsb_GroupData.DisplayStyle = ToolStripItemDisplayStyle.Image;
            Tsb_GroupData.Image = (Image)resources.GetObject("Tsb_GroupData.Image");
            Tsb_GroupData.ImageScaling = ToolStripItemImageScaling.None;
            Tsb_GroupData.ImageTransparentColor = Color.Magenta;
            Tsb_GroupData.Name = "Tsb_GroupData";
            Tsb_GroupData.Size = new Size(52, 54);
            Tsb_GroupData.Text = "分组统计";
            Tsb_GroupData.Click += Tsb_GroupData_Click;
            // 
            // OpenFile1
            // 
            OpenFile1.FileName = "openFileDialog1";
            // 
            // Frm_Main
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1614, 873);
            Controls.Add(toolStrip1);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Margin = new Padding(2, 2, 2, 2);
            Name = "Frm_Main";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "高速公路运营期管理服务设施碳排放计算软件";
            FormClosing += Frm_Main_FormClosing;
            Load += Frm_Main_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem Tsml_File;
        private ToolStripMenuItem Tsml_ParameterManage;
        private StatusStrip statusStrip1;
        private ToolStrip toolStrip1;
        private ToolStripStatusLabel Tssl_UserInfo;
        private ToolStripStatusLabel Tssl_UserRole;
        private ToolStripStatusLabel Tssl_LoginTime;
        private ToolStripMenuItem Tsml_FileNew;
        private ToolStripMenuItem Tsml_FileOpen;
        private ToolStripMenuItem Tsml_Exit;
        private ToolStripMenuItem Tsml_CarbonEmissionCalculation;
        private ToolStripMenuItem Tsml_UserManage;
        private ToolStripMenuItem Tsml_EmissionCoefficient;
        private ToolStripButton Tsb_New;
        private ToolStripButton Tsb_Logout;
        private ToolStripMenuItem Tsml_Help;
        private ToolStripMenuItem Tsml_SpecificationModel;
        private ToolStripMenuItem Tsml_About;
        private ToolStripButton Tsb_Save;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton Tsb_UpLoad;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripButton Tsb_Cal;
        private ToolStripMenuItem Tsml_CalServiceAreaCarbonEmission;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripButton Tsb_Copy;
        private ToolStripButton Tsb_Paste;
        private ToolStripMenuItem Tsml_FuelConsumptionRate;
        private OpenFileDialog OpenFile1;
        private ToolStripMenuItem Tsml_TollStationCarbonCalculation;
        private ToolStripMenuItem Tsml_ManagementCenterCarbonCalculation;
        private ToolStripButton Tsb_AddRow;
        private ToolStripButton Tsb_DeleteRow;
        private ToolStripButton Tsb_Visualize;
        private ToolStripButton Tsb_Forecast;
        private ToolStripButton Tsb_Ascending;
        private ToolStripButton Tsb_Descending;
        private ToolStripButton Tsb_SaveAll;
        private ToolStripButton Tsb_Cut;
        private ToolStripButton Tsb_Delete;
        private ToolStripButton Tsb_Statistic;
        private ToolStripSeparator toolStripSeparator5;
        private ToolStripButton Tsb_GroupData;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel Tssl_RowCount;
        private ToolStripStatusLabel Tssl_ColCount;
        private ToolStripSeparator toolStripSeparator6;
        private ToolStripMenuItem Tsml_UnitConversion;
    }
}