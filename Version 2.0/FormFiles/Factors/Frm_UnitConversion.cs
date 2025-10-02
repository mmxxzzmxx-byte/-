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

namespace CarbonEmissionOptimizationSystem
{
    public partial class Frm_UnitConversion : Form
    {
        public Frm_UnitConversion()
        {
            InitializeComponent();
            Dgv_Main.KeyDown += Dgv_Main_KeyDown;
            DgvOperate.ConfigDgv(Dgv_Main);
        }

        private void Frm_UnitConversion_Load(object sender, EventArgs e)
        {
            Dgv_Main.Columns.Add("Column1", "输入单位");
            Dgv_Main.Columns.Add("Column2", "输出单位");
            Dgv_Main.Columns.Add("Column3", "转换系数");
            InnerReadOrSaveDataOperate.LoadEmissionFactors(Dgv_Main, "UnitConversion");
        }

        #region 菜单栏
        private void Tsm_Reload_Click(object sender, EventArgs e)
        {
            InnerReadOrSaveDataOperate.LoadEmissionFactors(Dgv_Main, "UnitConversion");
        }

        private void Tsm_Save_Click(object sender, EventArgs e)
        {
            InnerReadOrSaveDataOperate.SaveEmissionFactors(Dgv_Main, "UnitConversion");
        }

        private void Tsm_SaveAll_Click(object sender, EventArgs e)
        {
            InnerReadOrSaveDataOperate.SaveEmissionFactors(Dgv_Main, "UnitConversion");
        }

        private void Tsm_Reset_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("是否重置？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Dgv_Main.Rows.Clear();
                // 输入单位、输出单位、转换系数
                Dgv_Main.Rows.Add("km", "m", "1000");
                Dgv_Main.Rows.Add("m", "km", "0.001");
                Dgv_Main.Rows.Add("万辆", "辆", "10000");
                Dgv_Main.Rows.Add("辆", "万辆", "0.0001");
                Dgv_Main.Rows.Add("百公里", "公里", "100");
                Dgv_Main.Rows.Add("公里", "百公里", "0.01");
                Dgv_Main.Rows.Add("t", "kg", "1000");
                Dgv_Main.Rows.Add("kg", "t", "0.001");
                Dgv_Main.Rows.Add("kwh", "mwh", "0.001");
                Dgv_Main.Rows.Add("mwh", "kwh", "1000");
                Dgv_Main.Rows.Add("m3", "dm3", "1000");
            }

        }
        #endregion

        #region 私有方法
        private void Dgv_Main_KeyDown(object sender, KeyEventArgs e)
        {
            DgvOperate.HandleDataGridViewKeyDown(Dgv_Main, e);
        }
        #endregion

        private void Frm_UnitConversion_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 提示用户是否保存数据
            DialogResult result = MessageBox.Show("是否保存数据？", "提示", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Tsm_SaveAll_Click(sender, e);
            }
            else if (result == DialogResult.No)
            {

            }
            else if (result == DialogResult.Cancel)
            {
                e.Cancel = true;
            }
        }
    }
}
