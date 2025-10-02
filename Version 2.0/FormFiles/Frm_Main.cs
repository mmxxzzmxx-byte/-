using CarbonEmissionOptimizationSystem.Methods;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Aspose.Cells;
using Timer = System.Windows.Forms.Timer;

namespace CarbonEmissionOptimizationSystem
{
    public partial class Frm_Main : Form
    {
        // 或者使用定时器定期更新
        private Timer statusUpdateTimer;

        public Frm_Main()
        {
            InitializeComponent();
        }

        #region 窗体模块
        private void Frm_Main_Load(object sender, EventArgs e)
        {
            Tssl_UserInfo.Text = $"用户名：{PublicVariable.CurrentUser.UserName}";
            Tssl_UserRole.Text = $"用户权限：{PublicVariable.CurrentUser.Role}";
            Tssl_LoginTime.Text = $"登录时间：{DateTime.Now}";

            statusUpdateTimer = new Timer();
            statusUpdateTimer.Interval = 1000; // 1000毫秒更新一次
            statusUpdateTimer.Tick += (s, e) => UpdateDataGridViewStatus();
            statusUpdateTimer.Start();
        }

        private void Frm_Main_Click(object sender, EventArgs e)
        {
            var dgv = DgvOperate.GetFocusedDataGridView(this.ActiveMdiChild);
            if (dgv == null) return;
            Tssl_RowCount.Text = $"行数：{dgv.Rows.Count}";
            Tssl_ColCount.Text = $"列数：{dgv.Columns.Count}";
        }

        private void Frm_Main_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                FormOperate.CloseProgram(e);
            }
        }
        #endregion

        #region 菜单栏：文件管理
        private void Tsml_FileNew_Click(object sender, EventArgs e)
        {
            Tsb_New_Click(sender, e);
        }

        private void Tsml_FileOpen_Click(object sender, EventArgs e)
        {

        }

        private void Tsml_Exit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定要退出吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                PublicVariable.CurrentUser = new PublicVariable.User();
                FormOperate.OpenOrActivateForm(ref PublicVariable.Frm_Login, () => new Frm_Login());
                this.Hide();
            }
        }
        #endregion

        #region 菜单栏：参数管理
        private void Tsml_EmissionCoefficient_Click(object sender, EventArgs e)
        {
            FormOperate.OpenOrActivateForm(ref PublicVariable.Frm_EmissionFactor, () => new Frm_EmissionFactor(), this);
        }

        private void Tsml_FuelConsumptionRate_Click(object sender, EventArgs e)
        {
            FormOperate.OpenOrActivateForm(ref PublicVariable.Frm_FuelConsumptionRate, () => new Frm_FuelConsumptionRate(), this);
        }

        private void Tsml_UnitConversion_Click(object sender, EventArgs e)
        {
            FormOperate.OpenOrActivateForm(ref PublicVariable.Frm_UnitConversion, () => new Frm_UnitConversion(), this);
        }
        #endregion

        #region 菜单栏：碳排放测算
        private void Tsml_CalServiceAreaCarbonEmission_Click(object sender, EventArgs e)
        {
            FormOperate.OpenOrActivateForm(ref PublicVariable.Frm_CalServiceAreaCarbonEmission, () => new Frm_CalServiceAreaCarbonEmission(), this);
        }

        private void Tsml_TollStationCarbonCalculation_Click_1(object sender, EventArgs e)
        {
            FormOperate.OpenOrActivateForm(ref PublicVariable.Frm_CalTollStationCarbonEmission, () => new Frm_CalTollStationCarbonEmission(), this);
        }

        private void Tsml_ManagementCenterCarbonCalculation_Click(object sender, EventArgs e)
        {
            FormOperate.OpenOrActivateForm(ref PublicVariable.Frm_CalManagementCenterCarbonEmission, () => new Frm_CalManagementCenterCarbonEmission(), this);
        }
        #endregion

        #region 菜单栏：碳排放预测
        //private void Tsml_ModelSetting_Click(object sender, EventArgs e)
        //{
        //    FormOperate.OpenOrActivateForm(ref PublicVariable.Frm_ModelDesc, () => new Frm_ModelDesc(), this);
        //}

        //private void Tsml_PlanningYearParameters_Click(object sender, EventArgs e)
        //{
        //    FormOperate.OpenOrActivateForm(ref PublicVariable.Frm_PlanningYearParameters, () => new Frm_PlanningYearParameters(), this);
        //}

        //private void Tsml_SceneSetting_Click(object sender, EventArgs e)
        //{
        //    FormOperate.OpenOrActivateForm(ref PublicVariable.Frm_SceneSettings, () => new Frm_SceneSettings(), this);
        //}

        //private void Tsml_PotentialEstimation_Click(object sender, EventArgs e)
        //{
        //    FormOperate.OpenOrActivateForm(ref PublicVariable.Frm_PotentialEstimation, () => new Frm_PotentialEstimation(), this);
        //}

        //private void Tsml_Optimization_Click(object sender, EventArgs e)
        //{
        //    FormOperate.OpenOrActivateForm(ref PublicVariable.Frm_OptimizationAlgorithm, () => new Frm_OptimizationAlgorithm(), this);
        //}
        #endregion

        #region 菜单栏：用户管理
        /// <summary>
        /// 用户管理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Tsml_UserManage_Click(object sender, EventArgs e)
        {
            FormOperate.OpenOrActivateForm(ref PublicVariable.Frm_UserPrivilegeManagement, () => new Frm_UserPrivilegeManagement(), this);
        }

        /// <summary>
        /// 退出登录
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Tsb_Logout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定要退出登录吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                FormOperate.OpenOrActivateForm(ref PublicVariable.Frm_Login, () => new Frm_Login());
                this.Dispose();
                PublicVariable.CurrentUser = new PublicVariable.User();
            }
        }
        #endregion

        #region 菜单栏：帮助模块
        private void Tsml_About_Click(object sender, EventArgs e)
        {
            FormOperate.OpenOrActivateForm(ref PublicVariable.Frm_About, () => new Frm_About(), this);
        }

        private void Tsml_SpecificationModel_Click(object sender, EventArgs e)
        {
            FormOperate.OpenOrActivateForm(ref PublicVariable.Frm_ModelDescription, () => new Frm_ModelDescription(), this);
        }
        #endregion

        #region 工具栏：文件操作
        private void Tsb_New_Click(object sender, EventArgs e)
        {
            var dgv = DgvOperate.GetFocusedDataGridView(this.ActiveMdiChild);
            if (dgv != null && this.ActiveMdiChild != null)
            {
                // 确认是否清空数据
                DialogResult result = MessageBox.Show($"确定要在 [{this.ActiveMdiChild.Text}] 窗体中新建空白数据表吗？", "确认新建", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    dgv.Rows.Clear();
                }
            }
        }

        private void Tsb_Copy_Click(object sender, EventArgs e)
        {
            var dgv = DgvOperate.GetFocusedDataGridView(this.ActiveMdiChild);
            if (dgv == null) return;
            DgvOperate.CopyToClipboard(dgv);
        }

        private void Tsb_Paste_Click(object sender, EventArgs e)
        {
            var dgv = DgvOperate.GetFocusedDataGridView(this.ActiveMdiChild);
            if (dgv == null) return;
            DgvOperate.PasteFromClipboard(dgv);
        }

        private void Tsb_Cut_Click(object sender, EventArgs e)
        {
            var dgv = DgvOperate.GetFocusedDataGridView(this.ActiveMdiChild);
            if (dgv == null) return;
            DgvOperate.CutToClipboard(dgv);
        }

        private void Tsb_Delete_Click(object sender, EventArgs e)
        {
            var dgv = DgvOperate.GetFocusedDataGridView(this.ActiveMdiChild);
            if (dgv == null) return;
            DgvOperate.DeleteSelectedCells(dgv);
        }
        #endregion

        #region 工具栏：文件保存、上传功能
        private void Tsb_UpLoad_Click(object sender, EventArgs e)
        {
            var dgv = DgvOperate.GetFocusedDataGridView(this.ActiveMdiChild);
            if (dgv == null) return;

            FormOperate.OpenOrActivateForm(ref PublicVariable.Frm_ReadFile, (DataGridView) => new Frm_ReadFile(DataGridView), this, dgv,
                (form) =>
                {
                    // 窗体关闭后的回调
                    if (form.DialogResult == DialogResult.OK && form.targetDgv != null)
                    {
                        DgvOperate.LoadDgvDataFromDgv(form.targetDgv, dgv);
                    }
                }
            );
        }

        private void Tsb_Save_Click(object sender, EventArgs e)
        {
            var dgv = DgvOperate.GetFocusedDataGridView(this.ActiveMdiChild);
            if (dgv != null)
            {
                OuterReadOrSaveDataOperate.SaveDataGridViewToFile(dgv);
            }
        }

        private void Tsb_SaveAll_Click(object sender, EventArgs e)
        {
            List<DataGridView> dgvList = (from dgv in DgvOperate.FindAllDataGridViews(this.ActiveMdiChild) select dgv).ToList();
            foreach (DataGridView dgv in dgvList)
            {
                OuterReadOrSaveDataOperate.SaveDataGridViewToFile(dgv);
            }
        }
        #endregion

        #region 工具栏：DataGridview操作
        private void Tsb_AddRow_Click(object sender, EventArgs e)
        {
            var dgv = DgvOperate.GetFocusedDataGridView(this.ActiveMdiChild);
            DgvOperate.AddRow(dgv, null);
        }

        private void Tsb_DeleteRow_Click(object sender, EventArgs e)
        {
            var dgv = DgvOperate.GetFocusedDataGridView(this.ActiveMdiChild);
            DgvOperate.DeleteSelectedRows(dgv);
        }

        private void Tsb_Ascending_Click(object sender, EventArgs e)
        {
            var dgv = DgvOperate.GetFocusedDataGridView(this.ActiveMdiChild);
            DgvOperate.SortSelectedColumn(dgv, System.Windows.Forms.SortOrder.Ascending);
        }

        private void Tsb_Descending_Click(object sender, EventArgs e)
        {
            var dgv = DgvOperate.GetFocusedDataGridView(this.ActiveMdiChild);
            DgvOperate.SortSelectedColumn(dgv, System.Windows.Forms.SortOrder.Descending);
        }
        #endregion

        #region 工具栏：碳排放测算及可视化
        private void Tsb_Cal_Click(object sender, EventArgs e)
        {
            if (this.ActiveMdiChild == null)
            {
                MessageBox.Show("未找到碳排放计算窗体，无法进行计算。", "系统提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var dgv = DgvOperate.GetFocusedDataGridView(this.ActiveMdiChild);
            switch (this.ActiveMdiChild)
            {
                case Frm_CalManagementCenterCarbonEmission:
                    CalCarbonEmission.CalManagementCenterCarbonEmission(ref dgv);
                    break;
                case Frm_CalServiceAreaCarbonEmission:
                    CalCarbonEmission.CalServiceAreaCarbonEmission(ref dgv);
                    break;
                case Frm_CalTollStationCarbonEmission:
                    CalCarbonEmission.CalTollStationCarbonEmission(ref dgv);
                    break;
                default:
                    MessageBox.Show("未找到碳排放计算窗体，无法进行计算。", "系统提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;
            }
        }

        private void Tsb_Visualize_Click(object sender, EventArgs e)
        {
            var dgv = DgvOperate.GetFocusedDataGridView(this.ActiveMdiChild);
            if (dgv == null) return;
            FormOperate.OpenOrActivateForm(ref PublicVariable.Frm_Plot, (DataGridView) => new Frm_Plot(DataGridView), this, dgv);
        }

        private void Tsb_Forecast_Click(object sender, EventArgs e)
        {

        }
        #endregion

        #region 工具栏：数据统计
        private void Tsb_Statistic_Click(object sender, EventArgs e)
        {
            var dgv = DgvOperate.GetFocusedDataGridView(this.ActiveMdiChild);
            if (dgv == null) return;
            FormOperate.OpenOrActivateForm(ref PublicVariable.Frm_StatisticResult, (DataGridView) => new Frm_StatisticResult(DataGridView), this, dgv);
        }

        private void Tsb_GroupData_Click(object sender, EventArgs e)
        {
            var dgv = DgvOperate.GetFocusedDataGridView(this.ActiveMdiChild);
            if (dgv == null) return;
            FormOperate.OpenOrActivateForm(ref PublicVariable.Frm_PivotTable, (DataGridView) => new Frm_PivotTable(DataGridView), this, dgv);
        }
        #endregion

        #region 状态栏功能
        // 更新状态栏显示
        private void UpdateDataGridViewStatus()
        {
            if (this.ActiveMdiChild == null)
            {
                Tssl_RowCount.Text = $"行数：0";
                Tssl_ColCount.Text = $"列数：0";
            }
            var dgv = DgvOperate.GetFocusedDataGridView(this.ActiveMdiChild, false);
            if (dgv == null) return;
            Tssl_RowCount.Text = $"行数：{dgv.Rows.Count}";
            Tssl_ColCount.Text = $"列数：{dgv.Columns.Count}";
        }
        #endregion
    }
}
