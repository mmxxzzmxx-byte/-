using CarbonEmissionOptimizationSystem.Methods;
using NPOI.Util.Collections;
using System.Data;

namespace CarbonEmissionOptimizationSystem
{
    public partial class Frm_EmissionFactor : Form
    {
        public Frm_EmissionFactor()
        {
            InitializeComponent();
            Dgv_ElectricityEmissionFactors.KeyDown += Dgv_ElectricityEmissionFactors_KeyDown;
            Dgv_FuelEmissionFactors.KeyDown += Dgv_FuelEmissionFactors_KeyDown;
            DgvOperate.ConfigDgv(Dgv_ElectricityEmissionFactors);
            DgvOperate.ConfigDgv(Dgv_FuelEmissionFactors);
        }

        private void Frm_EmissionFactor_Load(object sender, EventArgs e)
        {
            InnerReadOrSaveDataOperate.LoadEmissionFactors(Dgv_ElectricityEmissionFactors, "ElectricityEmissionFactors");
            InnerReadOrSaveDataOperate.LoadEmissionFactors(Dgv_FuelEmissionFactors, "FuelEmissionFactors");
        }

        #region 更新因子数量
        private void Dgv_ElectricityEmissionFactors_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            tabPage1.Text = $"电力排放因子({Dgv_ElectricityEmissionFactors.Rows.Count})";
        }

        private void Dgv_ElectricityEmissionFactors_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            tabPage1.Text = $"电力排放因子({Dgv_ElectricityEmissionFactors.Rows.Count})";
        }

        private void Dgv_FuelEmissionFactors_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            tabPage2.Text = $"燃料排放因子({Dgv_FuelEmissionFactors.Rows.Count})";
        }

        private void Dgv_FuelEmissionFactors_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            tabPage2.Text = $"燃料排放因子({Dgv_FuelEmissionFactors.Rows.Count})";
        }
        #endregion

        #region 菜单栏选项
        private void Tsm_Reset_Click(object sender, EventArgs e)
        {
            // 弹出对话框，让用户选择是否重置
            if (MessageBox.Show("是否重置？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var sourceCtrl = Cms_DgvElectricityEmissionFactors.SourceControl;
                // 判断sender是否为Dgv_ElectricityEmissionFactors
                if (sourceCtrl.Name == Dgv_ElectricityEmissionFactors.Name)
                {
                    // 清空Dgv_ElectricityEmissionFactors
                    Dgv_ElectricityEmissionFactors.Rows.Clear();
                    // https://www.mee.gov.cn/xxgk2018/xxgk/xxgk01/202412/t20241226_1099413.html
                    Dgv_ElectricityEmissionFactors.Rows.Add("北京", "0.5580", "tCO2/MWh");
                    Dgv_ElectricityEmissionFactors.Rows.Add("天津", "0.7041", "tCO2/MWh");
                    Dgv_ElectricityEmissionFactors.Rows.Add("河北", "0.7252", "tCO2/MWh");
                    Dgv_ElectricityEmissionFactors.Rows.Add("山西", "0.7096", "tCO2/MWh");
                    Dgv_ElectricityEmissionFactors.Rows.Add("内蒙古", "0.6849", "tCO2/MWh");
                    Dgv_ElectricityEmissionFactors.Rows.Add("辽宁", "0.5626", "tCO2/MWh");
                    Dgv_ElectricityEmissionFactors.Rows.Add("吉林", "0.4932", "tCO2/MWh");
                    Dgv_ElectricityEmissionFactors.Rows.Add("黑龙江", "0.5368", "tCO2/MWh");
                    Dgv_ElectricityEmissionFactors.Rows.Add("上海", "0.5849", "tCO2/MWh");
                    Dgv_ElectricityEmissionFactors.Rows.Add("江苏", "0.5978", "tCO2/MWh");
                    Dgv_ElectricityEmissionFactors.Rows.Add("浙江", "0.5153", "tCO2/MWh");
                    Dgv_ElectricityEmissionFactors.Rows.Add("安徽", "0.6782", "tCO2/MWh");
                    Dgv_ElectricityEmissionFactors.Rows.Add("福建", "0.4092", "tCO2/MWh");
                    Dgv_ElectricityEmissionFactors.Rows.Add("江西", "0.5752", "tCO2/MWh");
                    Dgv_ElectricityEmissionFactors.Rows.Add("山东", "0.6410", "tCO2/MWh");
                    Dgv_ElectricityEmissionFactors.Rows.Add("河南", "0.6058", "tCO2/MWh");
                    Dgv_ElectricityEmissionFactors.Rows.Add("湖北", "0.4364", "tCO2/MWh");
                    Dgv_ElectricityEmissionFactors.Rows.Add("湖南", "0.4900", "tCO2/MWh");
                    Dgv_ElectricityEmissionFactors.Rows.Add("广东", "0.4403", "tCO2/MWh");
                    Dgv_ElectricityEmissionFactors.Rows.Add("广西", "0.4044", "tCO2/MWh");
                    Dgv_ElectricityEmissionFactors.Rows.Add("海南", "0.4184", "tCO2/MWh");
                    Dgv_ElectricityEmissionFactors.Rows.Add("重庆", "0.5227", "tCO2/MWh");
                    Dgv_ElectricityEmissionFactors.Rows.Add("四川", "0.1404", "tCO2/MWh");
                    Dgv_ElectricityEmissionFactors.Rows.Add("贵州", "0.4989", "tCO2/MWh");
                    Dgv_ElectricityEmissionFactors.Rows.Add("云南", "0.1073", "tCO2/MWh");
                    Dgv_ElectricityEmissionFactors.Rows.Add("陕西", "0.6558", "tCO2/MWh");
                    Dgv_ElectricityEmissionFactors.Rows.Add("甘肃", "0.4772", "tCO2/MWh");
                    Dgv_ElectricityEmissionFactors.Rows.Add("青海", "0.1567", "tCO2/MWh");
                    Dgv_ElectricityEmissionFactors.Rows.Add("宁夏", "0.6423", "tCO2/MWh");
                    Dgv_ElectricityEmissionFactors.Rows.Add("新疆", "0.6231", "tCO2/MWh");
                }
                else if (sourceCtrl.Name == Dgv_FuelEmissionFactors.Name)
                {
                    // 清空Dgv_FuelEmissionFactors
                    Dgv_FuelEmissionFactors.Rows.Clear();
                    // http://www.tanpaifang.com/tanjiliang/2014/0914/38053.html
                    Dgv_FuelEmissionFactors.Rows.Add("固体燃料", "无烟煤", "24.515", "GJ/t", "0.02749", "94", "0.09475");
                    Dgv_FuelEmissionFactors.Rows.Add("固体燃料", "烟煤", "23.204", "GJ/t", "0.02618", "93", "0.08927");
                    Dgv_FuelEmissionFactors.Rows.Add("固体燃料", "褐煤", "14.449 ", "GJ/t", "0.02800", "96", "0.09856");
                    Dgv_FuelEmissionFactors.Rows.Add("固体燃料", "洗精煤", "26.344", "GJ/t", "0.02540", "93", "0.08661");
                    Dgv_FuelEmissionFactors.Rows.Add("固体燃料", "其它洗煤", "15.373", "GJ/t", "0.0540", "90", "0.08382");
                    Dgv_FuelEmissionFactors.Rows.Add("固体燃料", "型煤", "17.460", "GJ/t", "0.03360", "90", "0.11088");
                    Dgv_FuelEmissionFactors.Rows.Add("固体燃料", "焦炭", "28.446", "GJ/t", "0.02940", "93", "0.09702");
                    Dgv_FuelEmissionFactors.Rows.Add("液体燃料", "原油", "42.620", "GJ/t", "0.02010", "98", "0.07223");
                    Dgv_FuelEmissionFactors.Rows.Add("液体燃料", "燃料油", "40.190", "GJ/t", "0.02110", "98", "0,07582");
                    Dgv_FuelEmissionFactors.Rows.Add("液体燃料", "汽油", "44.800", "GJ/t", "0.01890", "98", "0.06791");
                    Dgv_FuelEmissionFactors.Rows.Add("液体燃料", "柴油", "43.330", "GJ/t", "0.02020", "98", "0.07259");
                    Dgv_FuelEmissionFactors.Rows.Add("液体燃料", "一般煤油", "44.750", "GJ/t", "0.01960", "98", "0.07043");
                    Dgv_FuelEmissionFactors.Rows.Add("液体燃料", "石油焦", "31.000", "GJ/t", "0.02750", "98", "0.09882");
                    Dgv_FuelEmissionFactors.Rows.Add("液体燃料", "其它石油制品", "40.190", "GJ/t", "0.02000", "98", "0.07178");
                    Dgv_FuelEmissionFactors.Rows.Add("液体燃料", "焦油", "33.453", "GJ/t", "0.02200", "98", "0.07905");
                    Dgv_FuelEmissionFactors.Rows.Add("液体燃料", "粗苯", "41.816", "GJ/t", "0.02270", "98", "0.08157");
                    Dgv_FuelEmissionFactors.Rows.Add("气体燃料", "热力", "4.1868", "GJ/m3", "0.01220", "100", "0.08");
                    Dgv_FuelEmissionFactors.Rows.Add("气体燃料", "炼厂干气", "46.050", "GJ/m3", "0.01820", "99", "0.02977");
                    Dgv_FuelEmissionFactors.Rows.Add("气体燃料", "液化石油气", "47.310", "GJ/m3", "0.01720", "99", "0.06244");
                    Dgv_FuelEmissionFactors.Rows.Add("气体燃料", "液化天然气", "41.868", "GJ/m3", "0.01530", "99", "0.05554");
                    Dgv_FuelEmissionFactors.Rows.Add("气体燃料", "天然气", "389.310", "GJ/m3", "0.01530", "99", "0.05554");
                    Dgv_FuelEmissionFactors.Rows.Add("气体燃料", "焦炉煤气", "173.854", "GJ/m3", "0.01360", "99", "0.04937");
                    Dgv_FuelEmissionFactors.Rows.Add("气体燃料", "高炉煤气", "37.690", "GJ/m3", "0.07080", "99", "0.25700");
                    Dgv_FuelEmissionFactors.Rows.Add("气体燃料", "转炉煤气", "79.540", "GJ/m3", "0.04960", "99", "0.18005");
                    Dgv_FuelEmissionFactors.Rows.Add("气体燃料", "密闭电石炉炉气", "111.190", "GJ/m3", "0.03951", "99", "0.14342");
                    Dgv_FuelEmissionFactors.Rows.Add("气体燃料", "其它煤气", "52.340", "GJ/m3", "0.01220", "99", "0.04429");
                }
            }
        }

        private void Tsm_Save_Click(object sender, EventArgs e)
        {
            var sourceCtrl = Cms_DgvElectricityEmissionFactors.SourceControl;
            if (sourceCtrl.Name == Dgv_ElectricityEmissionFactors.Name)
            {
                InnerReadOrSaveDataOperate.SaveEmissionFactors(Dgv_ElectricityEmissionFactors, "ElectricityEmissionFactors");
            }
            else if (sourceCtrl.Name == Dgv_FuelEmissionFactors.Name)
            {
                InnerReadOrSaveDataOperate.SaveEmissionFactors(Dgv_FuelEmissionFactors, "FuelEmissionFactors");
            }
        }

        private void Tsm_SaveAll_Click(object sender, EventArgs e)
        {
            InnerReadOrSaveDataOperate.SaveEmissionFactors(Dgv_ElectricityEmissionFactors, "ElectricityEmissionFactors");
            InnerReadOrSaveDataOperate.SaveEmissionFactors(Dgv_FuelEmissionFactors, "FuelEmissionFactors");
        }

        private void Tsm_Reload_Click(object sender, EventArgs e)
        {
            var sourceCtrl = Cms_DgvElectricityEmissionFactors.SourceControl;
            if (sourceCtrl.Name == Dgv_ElectricityEmissionFactors.Name)
            {
                InnerReadOrSaveDataOperate.LoadEmissionFactors(Dgv_ElectricityEmissionFactors, "ElectricityEmissionFactors");
            }
            else if (sourceCtrl.Name == Dgv_FuelEmissionFactors.Name)
            {
                InnerReadOrSaveDataOperate.LoadEmissionFactors(Dgv_FuelEmissionFactors, "FuelEmissionFactors");
            }
        }
        #endregion

        private void Frm_EmissionFactor_FormClosing(object sender, FormClosingEventArgs e)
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

        private void Dgv_ElectricityEmissionFactors_KeyDown(object sender, KeyEventArgs e)
        {
            DgvOperate.HandleDataGridViewKeyDown(Dgv_ElectricityEmissionFactors, e);
        }

        private void Dgv_FuelEmissionFactors_KeyDown(object sender, KeyEventArgs e)
        {
            DgvOperate.HandleDataGridViewKeyDown(Dgv_FuelEmissionFactors, e);
        }
    }
}
