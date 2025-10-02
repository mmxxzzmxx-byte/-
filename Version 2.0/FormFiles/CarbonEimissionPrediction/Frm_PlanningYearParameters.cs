using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.OleDb;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;
using CarbonEmissionOptimizationSystem.Methods;

namespace CarbonEmissionOptimizationSystem
{
    public partial class Frm_PlanningYearParameters : Form
    {
        private string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\Users\sf.Han\source\repos\交通多目标碳排放优化分析系统.accdb";
        public Frm_PlanningYearParameters()
        {
            InitializeComponent();
            DgvOperate.ConfigDgv(dataGridView1);
        }

        private void Frm_PlanningYearParameters_Load(object sender, EventArgs e)
        {
            RefreshDataGridViewFromDB();
        }

        private void RefreshDataGridViewFromDB()
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // 验证并获取文本框值
            if (!double.TryParse(textBox出行总量.Text, out double travelTotal))
            {
                MessageBox.Show("出行总量必须为数字");
                return;
            }
            if (!double.TryParse(textBox客运周转需求量预测值.Text, out double passengerTurnover))
            {
                MessageBox.Show("客运周转需求量预测值必须为数字");
                return;
            }
            if (!double.TryParse(textBox碳排放量上限.Text, out double carbonUpper))
            {
                MessageBox.Show("碳排放量上限必须为数字");
                return;
            }
            if (!double.TryParse(textBox碳排放量下限.Text, out double carbonLower))
            {
                MessageBox.Show("碳排放量下限必须为数字");
                return;
            }
            if (!double.TryParse(textBox能源消耗限制.Text, out double energy))
            {
                MessageBox.Show("能源消耗限制必须为数字");
                return;
            }
            if (!double.TryParse(textBox人均占用道路面积.Text, out double roadArea))
            {
                MessageBox.Show("人均占用道路面积必须为数字");
                return;
            }
            if (!double.TryParse(textBox私家车客运周转量下限.Text, out double privateCarLower))
            {
                MessageBox.Show("私家车客运周转量下限必须为数字");
                return;
            }
            if (!double.TryParse(textBox私家车客运周转量上限.Text, out double privateCarUpper))
            {
                MessageBox.Show("私家车客运周转量上限必须为数字");
                return;
            }
            if (!double.TryParse(textBox公交车客运周转量下限.Text, out double busLower))
            {
                MessageBox.Show("公交车客运周转量下限必须为数字");
                return;
            }
            if (!double.TryParse(textBox公交车客运周转量上限.Text, out double busUpper))
            {
                MessageBox.Show("公交车客运周转量上限必须为数字");
                return;
            }
            if (!double.TryParse(textBox出租车客运周转量下限.Text, out double taxiLower))
            {
                MessageBox.Show("出租车客运周转量下限必须为数字");
                return;
            }
            if (!double.TryParse(textBox出租车客运周转量上限.Text, out double taxiUpper))
            {
                MessageBox.Show("出租车客运周转量上限必须为数字");
                return;
            }
            if (!double.TryParse(textBox地铁客运周转量下限.Text, out double metroLower))
            {
                MessageBox.Show("地铁客运周转量下限必须为数字");
                return;
            }
            if (!double.TryParse(textBox地铁客运周转量上限.Text, out double metroUpper))
            {
                MessageBox.Show("地铁客运周转量上限必须为数字");
                return;
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ClearControls(this.Controls);
        }
        private void ClearControls(Control.ControlCollection controls)
        {
            foreach (Control ctrl in controls)
            {
                if (ctrl is TextBox tb) tb.Text = "";
                else if (ctrl.HasChildren) ClearControls(ctrl.Controls);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("请选择要删除的记录");
                return;
            }
            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ID"].Value);
        }
    }
}
