using Microsoft.VisualBasic;
using NPOI.SS.Formula.Eval;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarbonEmissionOptimizationSystem.Methods
{
    internal class CalCarbonEmission
    {
        #region 主函数
        public static void CalManagementCenterCarbonEmission(ref DataGridView dgv)
        {
            if (!IsValidDataGridView(dgv)) return;
            // 初始化因子库
            InnerReadOrSaveDataOperate.ReadElectricityEmissionFactors();
            InnerReadOrSaveDataOperate.ReadFuelEmissionFactors();
            InnerReadOrSaveDataOperate.ReadUnitConversion();
            // 获取Dgv_csv中各列的索引（根据列名匹配）
            int dateColIndex = 0;           // 日期列索引
            int facilityTypeColIndex = 1;   // 设施类型列索引
            int energyTypeColIndex = 2;     // 能源类型列索引
            int regionColIndex = 3;         // 地区列索引
            int usageAmountColIndex = 4;    // 用量列索引
            int unitColIndex = 5;           // 用量单位索引
            int emissionColIndex = 6;       // 排放量列索引

            // 遍历dgv中的每一行，计算碳排放量
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) { continue; }
                // 判断能源类型列的值是否为空
                if (row.Cells[energyTypeColIndex].Value == null) { continue; }
                string? energyType = row.Cells[energyTypeColIndex].Value.ToString();
                // 获取使用量
                if (row.Cells[usageAmountColIndex].Value == null) { continue; }
                if (!double.TryParse(row.Cells[usageAmountColIndex].Value.ToString(), out double usage)) { continue; }
                // 获取单位
                if (row.Cells[unitColIndex].Value == null) { continue; }
                string? unit = row.Cells[unitColIndex].Value.ToString();
                
                // 获取碳排放量
                double emissionFactor;
                string unitConversionDataKey;
                switch (energyType)
                {
                    case "电力":
                        {
                            if (row.Cells[regionColIndex].Value == null) { continue; }
                            string? region = row.Cells[regionColIndex].Value.ToString();
                            if (!PublicVariable.ElectricityEmissionFactorsData.ContainsKey(region))
                            {
                                SendMessage($"未识别的地区【{region}】,请检查数据或在因子库中添加。\n有效的地区：{string.Join(";", PublicVariable.ElectricityEmissionFactorsData.Keys)}");
                                row.Cells[emissionColIndex].Value = null;
                                continue;
                            }
                            unitConversionDataKey = $"{unit};{PublicVariable.ElectricityEmissionFactorsData[region].EmissionFactorUnit.Split("/")[1]}";
                            emissionFactor = PublicVariable.ElectricityEmissionFactorsData[region].EmissionFactor;
                            break;
                        }
                    default:
                        {
                            if (!PublicVariable.FuelEmissionFactorsData.ContainsKey(energyType))
                            {
                                SendMessage($"未识别的能源类型【{energyType}】,请检查数据或在因子库中添加。\n有效的能源类型：{string.Join(";", PublicVariable.FuelEmissionFactorsData.Keys)}");
                                row.Cells[emissionColIndex].Value = null;
                                continue;
                            }
                            unitConversionDataKey = $"{unit};{PublicVariable.FuelEmissionFactorsData[energyType].LowCalorificValueUnit.Split("/")[1]}";
                            emissionFactor = PublicVariable.FuelEmissionFactorsData[energyType].LowCalorificValue
                                * PublicVariable.FuelEmissionFactorsData[energyType].EmissionFactor;
                            break;
                        }
                }
                // 获取单位换算系数
                double unitCoefficient = 1;
                unitConversionDataKey = unitConversionDataKey.ToLower();
                if (unitConversionDataKey.Split(";")[0] != unitConversionDataKey.Split(";")[1])
                {
                    if (!PublicVariable.UnitConversionData.ContainsKey(unitConversionDataKey))
                    {
                        SendMessage($"不存在【{unitConversionDataKey.Split(";")[0]}】到【{unitConversionDataKey.Split(";")[1]}】的单位换算系数");
                        row.Cells[emissionColIndex].Value = null;
                        continue;
                    }
                    unitCoefficient = PublicVariable.UnitConversionData[unitConversionDataKey].Coefficient;
                }
                // 电力碳排放量 = 使用量 * 单位换算系数 * 地区电力排放因子(tCO2/MWh)
                // 燃料碳排放量 = 使用量 * 单位换算系数 * 低位发热量(GJ/t、GJ/m3) * 排放因子()
                double emission = usage * unitCoefficient * emissionFactor;
                row.Cells[emissionColIndex].Value = Round(emission);
            }
        }

        public static void CalServiceAreaCarbonEmission(ref DataGridView dgv)
        {
            if (!IsValidDataGridView(dgv)) return;
            // 初始化因子库
            InnerReadOrSaveDataOperate.ReadElectricityEmissionFactors();
            InnerReadOrSaveDataOperate.ReadFuelEmissionFactors();
            InnerReadOrSaveDataOperate.ReadUnitConversion();
            // 获取Dgv_csv中各列的索引（根据列名匹配）
            int dateColIndex = 0;           // 日期列索引
            int facilityTypeColIndex = 1;   // 设施类型列索引
            int energyTypeColIndex = 2;     // 能源类型列索引
            int regionColIndex = 3;         // 地区列索引
            int usageAmountColIndex = 4;    // 用量列索引
            int unitColIndex = 5;           // 用量单位索引
            int emissionColIndex = 6;       // 排放量列索引

            // 遍历dgv中的每一行，计算碳排放量
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) { continue; }
                // 判断能源类型列的值是否为空
                if (row.Cells[energyTypeColIndex].Value == null) { continue; }
                string? energyType = row.Cells[energyTypeColIndex].Value.ToString();
                // 获取使用量
                if (row.Cells[usageAmountColIndex].Value == null) { continue; }
                if (!double.TryParse(row.Cells[usageAmountColIndex].Value.ToString(), out double usage)) { continue; }
                // 获取单位
                if (row.Cells[unitColIndex].Value == null) { continue; }
                string? unit = row.Cells[unitColIndex].Value.ToString();

                // 获取碳排放量
                double emissionFactor;
                string unitConversionDataKey;
                switch (energyType)
                {
                    case "电力":
                        {
                            if (row.Cells[regionColIndex].Value == null) { continue; }
                            string? region = row.Cells[regionColIndex].Value.ToString();
                            if (!PublicVariable.ElectricityEmissionFactorsData.ContainsKey(region))
                            {
                                SendMessage($"未识别的地区【{region}】,请检查数据或在因子库中添加。\n有效的地区：{string.Join(";", PublicVariable.ElectricityEmissionFactorsData.Keys)}");
                                row.Cells[emissionColIndex].Value = null;
                                continue;
                            }
                            unitConversionDataKey = $"{unit};{PublicVariable.ElectricityEmissionFactorsData[region].EmissionFactorUnit.Split("/")[1]}";
                            emissionFactor = PublicVariable.ElectricityEmissionFactorsData[region].EmissionFactor;
                            break;
                        }
                    default:
                        {
                            if (!PublicVariable.FuelEmissionFactorsData.ContainsKey(energyType))
                            {
                                SendMessage($"未识别的能源类型【{energyType}】,请检查数据或在因子库中添加。\n有效的能源类型：{string.Join(";", PublicVariable.FuelEmissionFactorsData.Keys)}");
                                row.Cells[emissionColIndex].Value = null;
                                continue;
                            }
                            unitConversionDataKey = $"{unit};{PublicVariable.FuelEmissionFactorsData[energyType].LowCalorificValueUnit.Split("/")[1]}";
                            emissionFactor = PublicVariable.FuelEmissionFactorsData[energyType].LowCalorificValue
                                * PublicVariable.FuelEmissionFactorsData[energyType].EmissionFactor;
                            break;
                        }
                }
                // 获取单位换算系数
                double unitCoefficient = 1;
                unitConversionDataKey = unitConversionDataKey.ToLower();
                if (unitConversionDataKey.Split(";")[0] != unitConversionDataKey.Split(";")[1])
                {
                    if (!PublicVariable.UnitConversionData.ContainsKey(unitConversionDataKey))
                    {
                        SendMessage($"不存在【{unitConversionDataKey.Split(";")[0]}】到【{unitConversionDataKey.Split(";")[1]}】的单位换算系数");
                        row.Cells[emissionColIndex].Value = null;
                        continue;
                    }
                    unitCoefficient = PublicVariable.UnitConversionData[unitConversionDataKey].Coefficient;
                }
                // 电力碳排放量 = 使用量 * 单位换算系数 * 地区电力排放因子(tCO2/MWh)
                // 燃料碳排放量 = 使用量 * 单位换算系数 * 低位发热量(GJ/t、GJ/m3) * 排放因子(tCO2/GJ)
                double emission = usage * unitCoefficient * emissionFactor;
                row.Cells[emissionColIndex].Value = Round(emission);
            }
        }

        public static void CalTollStationCarbonEmission(ref DataGridView dgv)
        {
            if (!IsValidDataGridView(dgv)) return;
            // 初始化因子库
            InnerReadOrSaveDataOperate.ReadElectricityEmissionFactors();
            InnerReadOrSaveDataOperate.ReadFuelEmissionFactors();
            InnerReadOrSaveDataOperate.ReadCarFuelConsumptionRate();
            InnerReadOrSaveDataOperate.ReadTruckFuelConsumptionRate();
            InnerReadOrSaveDataOperate.ReadUnitConversion();
            // 获取Dgv_csv中各列的索引（根据列名匹配）
            int dateColIndex = 0;                   // 日期列索引
            int vehClassColIndex = 1;               // 设施类型列索引
            int vehTypeColIndex = 2;                // 能源类型列索引
            int energyTypeColIndex = 3;             // 能源类型列索引
            int regionColIndex = 4;                 // 地区列索引
            int vehCountColIndex = 5;               // 用量列索引
            int averageAnnualMileageColIndex = 6;   // 平均年里程列索引
            int emissionColIndex = 7;               // 排放量列索引

            // 遍历dgv中的每一行，计算碳排放量
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) { continue; }
                // 判断车辆类别列是否为空
                if (row.Cells[vehClassColIndex].Value == null) { continue; }
                string? vehClass = row.Cells[vehClassColIndex].Value.ToString();
                if (string.IsNullOrEmpty(vehClass)) { continue; }
                // 获取车辆类型列是否为空
                if (row.Cells[vehTypeColIndex].Value == null) { continue; }
                string? vehType = row.Cells[vehTypeColIndex].Value.ToString();
                if (string.IsNullOrEmpty(vehType)) { continue; }
                // 判断能源类型列的值是否为空
                if (row.Cells[energyTypeColIndex].Value == null) { continue; }
                string? energyType = row.Cells[energyTypeColIndex].Value.ToString();
                if (string.IsNullOrEmpty(energyType)) { continue; }
                // 获取车辆数
                if (row.Cells[vehCountColIndex].Value == null) { continue; }
                if (!double.TryParse(row.Cells[vehCountColIndex].Value.ToString(), out double vehCount)) { continue; }
                // 获取年均行驶里程
                if (row.Cells[averageAnnualMileageColIndex].Value == null) { continue; }
                if (!double.TryParse(row.Cells[averageAnnualMileageColIndex].Value.ToString(), out double averageAnnualMileage)) { continue; }

                // 获取百公里能耗
                string keyOfConsumptionRate = $"{vehType};{energyType}";
                double fuelConsumptionPer100km = 0;
                string inputUnit = "";
                if (Enum.TryParse<PublicVariable.VehicleClass>(vehClass, out PublicVariable.VehicleClass vehicleClass))
                {
                    switch (vehicleClass)
                    {
                        case PublicVariable.VehicleClass.客车:
                            if (!PublicVariable.CarFuelConsumptionRateData.ContainsKey(keyOfConsumptionRate))
                            {
                                SendMessage($"未找到对应的【{vehType}】的【{energyType}】的百公里能耗！");
                                row.Cells[emissionColIndex].Value = null;
                                continue;
                            }
                            fuelConsumptionPer100km = PublicVariable.CarFuelConsumptionRateData[keyOfConsumptionRate].FuelConsumptionPer100km;
                            inputUnit = PublicVariable.CarFuelConsumptionRateData[keyOfConsumptionRate].FuelConsumptionPer100kmUnit.Split("/")[0];
                            break;
                        case PublicVariable.VehicleClass.货车:
                            if (!PublicVariable.TruckFuelConsumptionRateData.ContainsKey(keyOfConsumptionRate))
                            {
                                SendMessage($"未找到对应的【{vehType}】的【{energyType}】的百公里能耗！");
                                row.Cells[emissionColIndex].Value = null;
                                continue;
                            }
                            fuelConsumptionPer100km = PublicVariable.TruckFuelConsumptionRateData[keyOfConsumptionRate].FuelConsumptionPer100km;
                            inputUnit = PublicVariable.TruckFuelConsumptionRateData[keyOfConsumptionRate].FuelConsumptionPer100kmUnit.Split("/")[0];
                            break;
                        default:
                            {
                                SendMessage($"未识别的车辆类别【{vehClass}】");
                                row.Cells[emissionColIndex].Value = null;
                                continue;
                            }
                    }
                }
                else
                {
                    SendMessage($"未识别的车辆类别【{vehClass}】");
                    row.Cells[emissionColIndex].Value = null;
                    continue;
                }

                // 获取燃料的排放因子
                double emissionFactors;
                string outputUnit;
                switch (energyType)
                {
                    case "电力":
                        {
                            if (row.Cells[regionColIndex].Value == null) { continue; }
                            string? region = row.Cells[regionColIndex].Value.ToString();
                            if (!PublicVariable.ElectricityEmissionFactorsData.ContainsKey(region))
                            {
                                SendMessage($"未识别的地区【{region}】,请检查数据或在因子库中添加。\n有效的地区：{string.Join(";", PublicVariable.ElectricityEmissionFactorsData.Keys)}");
                                row.Cells[emissionColIndex].Value = null;
                                continue;
                            }
                            emissionFactors = PublicVariable.ElectricityEmissionFactorsData[region].EmissionFactor;
                            outputUnit = PublicVariable.ElectricityEmissionFactorsData[region].EmissionFactorUnit.Split("/")[1];
                            break;
                        }
                    default:
                        {
                            if (!PublicVariable.FuelEmissionFactorsData.ContainsKey(energyType))
                            {
                                SendMessage($"未识别的能源类型【{energyType}】,请检查数据或在因子库中添加。\n有效的能源类型：{string.Join(";", PublicVariable.FuelEmissionFactorsData.Keys)}");
                                row.Cells[emissionColIndex].Value = null;
                                continue;
                            }
                            emissionFactors = PublicVariable.FuelEmissionFactorsData[energyType].LowCalorificValue
                                * PublicVariable.FuelEmissionFactorsData[energyType].EmissionFactor;
                            outputUnit = PublicVariable.FuelEmissionFactorsData[energyType].LowCalorificValueUnit.Split("/")[1];
                            break;
                        }
                }
                // 获取单位转换因子
                double unitCoefficient = 1;
                string unitConversionDataKey = $"{inputUnit};{outputUnit}".ToLower();
                if (unitConversionDataKey.Split(";")[0] != unitConversionDataKey.Split(";")[1])
                {
                    if (!PublicVariable.UnitConversionData.ContainsKey(unitConversionDataKey))
                    {
                        SendMessage($"不存在【{unitConversionDataKey.Split(";")[0]}】到【{unitConversionDataKey.Split(";")[1]}】的单位换算系数");
                        row.Cells[emissionColIndex].Value = null;
                        continue;
                    }
                    unitCoefficient = PublicVariable.UnitConversionData[unitConversionDataKey].Coefficient;
                }
                // 电力碳排放量 = 车辆数(辆) * 年均行驶里程(km) / 100 * 百公里能耗(L/100km) * 地区电力排放因子(tCO2/MWh)
                // 燃料碳排放量 = 车辆数(辆) * 年均行驶里程(km) / 100 * 百公里能耗(L/100km) * 低位发热量(GJ/t、GJ/m3) * 排放因子(tCO2/GJ)
                double emission = vehCount * averageAnnualMileage / 100 * fuelConsumptionPer100km * unitCoefficient * emissionFactors;
                row.Cells[emissionColIndex].Value = Round(emission);
            }
        }
        #endregion

        #region 辅助函数
        private static double Round(double value, int decimalPlaces = 6)
        {
            return Math.Round(value, decimalPlaces);
        }

        private static bool IsValidDataGridView(DataGridView dgv)
        {
            // 判断DataGridView是否为空
            if (dgv == null) return false;
            // 判断去掉新行后的行数是否为0
            if (!dgv.Rows.Cast<DataGridViewRow>().Any(row => !row.IsNewRow)) return false;
            return true;
        }

        private static void SendMessage(string message)
        {
            MessageBox.Show(message, "错误提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        #endregion
    }
}
