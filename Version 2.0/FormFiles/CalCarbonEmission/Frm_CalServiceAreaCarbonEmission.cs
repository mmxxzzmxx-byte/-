using CarbonEmissionOptimizationSystem.Methods;
using Microsoft.VisualBasic.FileIO;
using NPOI.Util;
using System.Text;
using static CarbonEmissionOptimizationSystem.Methods.PublicVariable;

namespace CarbonEmissionOptimizationSystem
{
    public partial class Frm_CalServiceAreaCarbonEmission : Form
    {
        // 缓存列索引，避免每次查找
        private int energyTypeColumnIndex = -1;
        private int cityColumnIndex = -1;
        private int emissionFactorColumnIndex = -1; //碳排放系数索引
        private int facilityTypeIndex = -1; //设施类型索引
        private int flowIndex = -1; //用电量，用水量，车流量索引
        private int avgMileIndex = -1; //年均里程索引
        private int kwhIndex = -1; //百公里能耗索引
        private int emissionValueIndex = -1; //排放量索引

        public Frm_CalServiceAreaCarbonEmission()
        {
            InitializeComponent();
            Dgv_Main.KeyDown += Dgv_Main_KeyDown;
            DgvOperate.ConfigDgv(Dgv_Main);
        }

        private void Frm_CalCarbonEmission_Load(object sender, EventArgs e)
        {
            InnerReadOrSaveDataOperate.ReadElectricityEmissionFactors();
            InnerReadOrSaveDataOperate.ReadFuelEmissionFactors();
            InnerReadOrSaveDataOperate.ReadUnitConversion();
            List<string> units = new List<string>();
            foreach (var key in PublicVariable.UnitConversionData.Keys)
            {
                units.Add(key.Split(";")[0]);
                units.Add(key.Split(";")[1]);
            }
            // 从因子表中获取变量
            Dictionary<int, List<string>> keyValuePairs = new Dictionary<int, List<string>>
            {
                { 1, Enum.GetNames(typeof(PublicVariable.ServiceAreaFacilityType)).ToList()},
                { 2, PublicVariable.FuelEmissionFactorsData.Keys.ToList() },            // energyType
                { 3, PublicVariable.ElectricityEmissionFactorsData.Keys.ToList() },     // region
                { 5, units }
            };
            keyValuePairs[2].Insert(0, "电力");   // 添加电力
            // 对regions、vehicleType、energyType中的元素去重
            foreach (int key in keyValuePairs.Keys)
            {
                keyValuePairs[key] = new HashSet<string>(keyValuePairs[key]).ToList();
                if (Dgv_Main.Columns[key] is DataGridViewComboBoxColumn column)
                {
                    column.Items.Clear();
                    foreach (string item in keyValuePairs[key])
                    {
                        column.Items.Add(item);
                    }
                }
            }
        }

        #region 文件操作按钮
        private void Btn_Save_Click(object sender, EventArgs e)
        {
            OuterReadOrSaveDataOperate.SaveDataGridViewToFile(Dgv_Main);
        }

        private void Tsb_Load_Click(object sender, EventArgs e)
        {
            FormOperate.OpenOrActivateForm(
                ref PublicVariable.Frm_ReadFile,
                (DataGridView) => new Frm_ReadFile(DataGridView),
                this.MdiParent,
                Dgv_Main,
                (form) =>
                {
                    // 窗体关闭后的回调
                    if (form.DialogResult == DialogResult.OK && form.targetDgv != null)
                    {
                        DgvOperate.LoadDgvDataFromDgv(form.targetDgv, Dgv_Main);
                    }
                }
            );
        }
        #endregion

        #region 操作按钮
        private void Tscb_EditMode_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Tsb_Sum_Click(object sender, EventArgs e)
        {

        }

        private void Tsb_Calculate_Click(object sender, EventArgs e)
        {
            if (Dgv_Main.Rows.Count == 0)
            {
                MessageBox.Show("没有数据可计算！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // 初始化因子库
                InnerReadOrSaveDataOperate.ReadElectricityEmissionFactors();
                InnerReadOrSaveDataOperate.ReadFuelEmissionFactors();
                InnerReadOrSaveDataOperate.ReadCarFuelConsumptionRate();

                // 获取Dgv_csv中各列的索引（根据列名匹配）
                int facilityTypeIndex = 0;
                int energyTypeColumnIndex = 1;
                int cityColumnIndex = 2;
                int emissionFactorColumnIndex = 3;
                int flowIndex = 4;
                int avgMileIndex = 5;
                int kwhIndex = 6;
                int emissionValueIndex = 7;

                // 遍历所有行进行计算
                for (int i = 0; i < Dgv_Main.Rows.Count; i++)
                {
                    DataGridViewRow row = Dgv_Main.Rows[i];
                    if (row.IsNewRow) continue; // 跳过新行

                    // 计算排放因子
                    string energyType = row.Cells[energyTypeColumnIndex].Value?.ToString();
                    string city = row.Cells[cityColumnIndex].Value?.ToString()?.Replace(" ", "");

                    if (!string.IsNullOrEmpty(energyType) && !string.IsNullOrEmpty(city))
                    {
                        double factorValue = 0;
                        if (energyType == "电力")
                        {
                            PublicVariable.ElectricityEmissionFactorsData.TryGetValue(city, out ElectricityEmissionFactors factors);
                            factorValue = factors.EmissionFactor;
                        }
                        else
                        {
                            PublicVariable.FuelEmissionFactorsData.TryGetValue(energyType, out FuelEmissionFactors factors);
                            factorValue = factors.EmissionFactor;
                        }
                        row.Cells[emissionFactorColumnIndex].Value = factorValue;
                    }

                    // 计算年均里程
                    string facilityType = row.Cells[facilityTypeIndex].Value?.ToString();
                    if (!string.IsNullOrEmpty(facilityType))
                    {
                        double trafficFlow = 0;
                        if (IsVehicleFacilityType(facilityType)) // 新增辅助方法判断是否为车辆类型
                        {
                            trafficFlow = GetAnnualAvgMile(i, flowIndex, Dgv_Main); // 修改后的方法，指定表格
                        }
                        row.Cells[avgMileIndex].Value = trafficFlow;
                    }

                    // 计算百公里能耗
                    if (!string.IsNullOrEmpty(facilityType) && !string.IsNullOrEmpty(energyType))
                    {
                        PublicVariable.CarFuelConsumptionRateData.TryGetValue($"{facilityType};{energyType}", out CarFuelConsumptionRate factors);
                        row.Cells[kwhIndex].Value = factors.FuelConsumptionPer100km;
                    }

                    // 计算最终碳排放量
                    if (!string.IsNullOrEmpty(facilityType) && !string.IsNullOrEmpty(energyType) &&
                        row.Cells[flowIndex].Value != null && row.Cells[emissionFactorColumnIndex].Value != null)
                    {
                        double elecValue = Convert.ToDouble(row.Cells[flowIndex].Value);
                        double CO2Factor = Convert.ToDouble(row.Cells[emissionFactorColumnIndex].Value);
                        double avgMile = Convert.ToDouble(row.Cells[avgMileIndex].Value ?? 0);
                        double kwh = Convert.ToDouble(row.Cells[kwhIndex].Value ?? 0);
                        double avgEmitHeat = 0;

                        if (facilityType == "超市区" || facilityType == "汽修" || facilityType == "加油站" || facilityType == "绿化" ||
                            facilityType == "太阳能光伏板" || facilityType == "收费站" || facilityType == "管理用房")
                        {
                            if (energyType == "电力")
                            {
                                row.Cells[emissionValueIndex].Value = elecValue * CO2Factor;
                            }
                            else
                            {
                                PublicVariable.FuelEmissionFactorsData.TryGetValue(energyType, out FuelEmissionFactors factors);
                                row.Cells[emissionValueIndex].Value = elecValue * CO2Factor * factors.LowCalorificValue;
                            }
                        }
                        else if (facilityType == "热水供应")
                        {
                            if (energyType == "热力")
                            {
                                row.Cells[emissionValueIndex].Value = elecValue * 80 * 4.1868 * 0.11 * 0.001;
                            }
                            else
                            {
                                PublicVariable.FuelEmissionFactorsData.TryGetValue(energyType, out FuelEmissionFactors factors);
                                row.Cells[emissionValueIndex].Value = elecValue * CO2Factor * factors.LowCalorificValue;
                            }
                        }
                        else if (IsVehicleFacilityType(facilityType))
                        {
                            if (energyType == "电力")
                            {
                                row.Cells[emissionValueIndex].Value = avgMile * kwh / 100 * CO2Factor;
                            }
                            else if (energyType == "液化石油气" || energyType == "液化天然气")
                            {
                                PublicVariable.FuelEmissionFactorsData.TryGetValue(energyType, out FuelEmissionFactors factors);
                                row.Cells[emissionValueIndex].Value = avgMile * kwh * (1e-2) * factors.LowCalorificValue * CO2Factor;
                            }
                            else if (energyType == "柴油")
                            {
                                PublicVariable.FuelEmissionFactorsData.TryGetValue(energyType, out FuelEmissionFactors factors);
                                row.Cells[emissionValueIndex].Value = avgMile * 0.84 * kwh * (1e-1) * factors.LowCalorificValue * CO2Factor;
                            }
                            else if (energyType == "汽油")
                            {
                                PublicVariable.FuelEmissionFactorsData.TryGetValue(energyType, out FuelEmissionFactors factors);
                                row.Cells[emissionValueIndex].Value = avgMile * 0.73 * kwh * (1e-1) * factors.LowCalorificValue * CO2Factor;
                            }
                        }
                    }
                }

                MessageBox.Show("排放量计算完成！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"计算过程中发生错误：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Tsb_BarGraph_Click(object sender, EventArgs e)
        {
            // 生成新的窗体
            //FormOperate.OpenOrActivateForm(ref PublicVariable.Frm_Plot, () => new Frm_Plot(), this.MdiParent);
            //// 创建一个列表来存储所有设施类型
            //List<string> allValues = new List<string>();
            //// 遍历所有行获取值
            //foreach (DataGridViewRow row in Dgv_Main.Rows)
            //{
            //    // 检查行是否是新行或空行
            //    if (!row.IsNewRow && row.Cells["FacilityType"].Value != null)
            //    {
            //        string value = row.Cells["FacilityType"].Value.ToString();
            //        if (!string.IsNullOrWhiteSpace(value))
            //        {
            //            allValues.Add(value);
            //        }
            //    }
            //}
            //allValues = allValues.Distinct().ToList();

            //// 创建一个新字典，键为设施类型，值为排放量
            //Dictionary<string, double> facilityDict = new Dictionary<string, double>();
            //foreach (string facilityType in allValues)
            //{
            //    facilityDict.Add(facilityType, 0);
            //}
            //foreach (string facilityType in allValues)
            //{
            //    foreach (DataGridViewRow row in Dgv_Main.Rows)
            //    {
            //        if (row.Cells["FacilityType"].Value == facilityType)
            //        {
            //            facilityDict[facilityType] += Convert.ToDouble(row.Cells["CarbonEmission"].Value);
            //        }
            //    }
            //}

            //// 准备数据
            //string[] xLabels = facilityDict.Keys.ToArray();
            //double[] yValues = facilityDict.Values.ToArray();
            //double[] positions = Enumerable.Range(0, xLabels.Length).Select(x => (double)x).ToArray();

            //// 检查是否有数据
            //if (xLabels.Length == 0 || yValues.Length == 0)
            //{
            //    MessageBox.Show("没有可用的数据来绘制图表", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    return;
            //}

            //// 绘制柱状图
            //var barPlot = barGraphForm.formsPlot1.Plot.Add.Bars(yValues);
            //barPlot.Color = Colors.Silver;

            //// 设置横轴刻度标签（均匀分布）
            //var ticks = positions.Zip(xLabels, (pos, label) => new Tick(pos, label)).ToArray();
            //barGraphForm.formsPlot1.Plot.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks);

            //// 自动设置中文字体
            //barGraphForm.formsPlot1.Plot.Font.Automatic();

            //// 设置图表标题和坐标轴标签
            //barGraphForm.formsPlot1.Plot.Title("设施类型 vs 碳排放量", size: 16);
            //barGraphForm.formsPlot1.Plot.Axes.Bottom.Label.Text = "设施类型";
            //barGraphForm.formsPlot1.Plot.Axes.Left.Label.Text = "碳排放量";

            //// 设置坐标轴范围
            //double yMax = yValues.Length > 0 ? yValues.Max() * 1.1 : 10; // 处理空数据情况，默认设为10
            //barGraphForm.formsPlot1.Plot.Axes.SetLimits(
            //    bottom: 0,                        // 纵轴从0开始
            //    top: yMax                         // 自动计算的最大值或有默认值
            //);

            //// 刷新图表
            //barGraphForm.formsPlot1.Refresh();
            //barGraphForm.ShowDialog();
        }

        private void Tsb_PivotTable_Click(object sender, EventArgs e)
        {

        }
        #endregion

        #region 工具栏修改属性表
        private void Tsb_ModifyTable_Click(object sender, EventArgs e)
        {
            FormOperate.OpenOrActivateForm(ref PublicVariable.Frm_ModifyTable, () => new Frm_ModifyTable(), this.MdiParent);
        }

        private void Tsb_EmissionFactor_Click(object sender, EventArgs e)
        {
            FormOperate.OpenOrActivateForm(ref PublicVariable.Frm_EmissionFactor, () => new Frm_EmissionFactor(), this.MdiParent);
        }

        private void Tsb_FuelConsumptionRate_Click(object sender, EventArgs e)
        {
            FormOperate.OpenOrActivateForm(ref PublicVariable.Frm_FuelConsumptionRate, () => new Frm_FuelConsumptionRate(), this.MdiParent);
        }
        #endregion

        #region 私有方法
        private void Dgv_Main_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (Dgv_Main.IsCurrentCellDirty && (Dgv_Main.CurrentCell.ColumnIndex == energyTypeColumnIndex || Dgv_Main.CurrentCell.ColumnIndex == cityColumnIndex || Dgv_Main.CurrentCell.ColumnIndex == facilityTypeIndex || Dgv_Main.CurrentCell.ColumnIndex == flowIndex || Dgv_Main.CurrentCell.ColumnIndex == kwhIndex || Dgv_Main.CurrentCell.ColumnIndex == emissionFactorColumnIndex || Dgv_Main.CurrentCell.ColumnIndex == emissionValueIndex))
            {
                Dgv_Main.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        // 判断是否为车辆类型设施
        private static bool IsVehicleFacilityType(string facilityType)
        {
            string[] cars = new string[]
            {
                "7座及以下", "大于7座小于15座", "大于15座小于30座", "30座以上", "2吨及以下", "大于2吨，小于或等于4吨", "大于4吨，小于8吨", "大于或等于8吨，小于20吨", "20吨及以上"
            };
            return cars.Contains(facilityType);
        }

        private double GetAnnualAvgMile(int i)
        {
            return Convert.ToDouble(Dgv_Main.Rows[i].Cells[flowIndex].Value) * 3.5;
        }

        private static double GetAnnualAvgMile(int rowIndex, int flowColumnIndex, DataGridView dgv)
        {
            var value = dgv.Rows[rowIndex].Cells[flowColumnIndex].Value;
            if (value == null) return 0;

            return Convert.ToDouble(value) * 3.5;
        }

        private void Dgv_Main_KeyDown(object sender, KeyEventArgs e)
        {
            DgvOperate.HandleDataGridViewKeyDown(Dgv_Main, e);
        }
        #endregion

        private void Frm_CalServiceAreaCarbonEmission_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("是否关闭窗体？", "提示", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                
            }
            else if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
            else if (result == DialogResult.Cancel)
            {
                e.Cancel = true;
            }
        }
    }
}