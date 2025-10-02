using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace CarbonEmissionOptimizationSystem.Methods
{
    internal class InnerReadOrSaveDataOperate
    {
        // 还要判断某些字段是否具有唯一值

        #region 读取各种排放因子数据
        /// <summary>
        /// 读取电能排放因子: key=RegionName, value=ElectricityEmissionFactors (tCO2/MWh)
        /// </summary>
        public static void ReadElectricityEmissionFactors()
        {
            var tempData = LoadDataFromXml<PublicVariable.ElectricityEmissionFactors>(PublicVariable.ElectricityEmissionFactorsPath);
            if (PublicVariable.ElectricityEmissionFactorsData != null)
            {
                PublicVariable.ElectricityEmissionFactorsData.Clear();
            }
            else
            {
                PublicVariable.ElectricityEmissionFactorsData = new Dictionary<string, PublicVariable.ElectricityEmissionFactors>();
            }
            // 读取数据
            foreach (var item in tempData)
            {
                PublicVariable.ElectricityEmissionFactorsData.Add(item.RegionName, item);
            }
        }

        /// <summary>
        /// 读取燃料排放因子: key=FuelName, value=FuelEmissionFactors
        /// </summary>
        public static void ReadFuelEmissionFactors()
        {
            var tempData = LoadDataFromXml<PublicVariable.FuelEmissionFactors>(PublicVariable.FuelEmissionFactorsPath);
            if (PublicVariable.FuelEmissionFactorsData != null)
            {
                PublicVariable.FuelEmissionFactorsData.Clear();
            }
            else
            {
                PublicVariable.FuelEmissionFactorsData = new Dictionary<string, PublicVariable.FuelEmissionFactors>();
            }
            // 读取数据
            foreach (var item in tempData)
            {
                PublicVariable.FuelEmissionFactorsData.Add(item.FuelName, item);
            }
        }

        /// <summary>
        /// 读取汽车燃料消耗率: key=VehicleType;EnergyType, value=CarFuelConsumptionRate (百公里能耗(L/100km,m3/100km))
        /// </summary>
        public static void ReadCarFuelConsumptionRate()
        {
            var tempData = LoadDataFromXml<PublicVariable.CarFuelConsumptionRate>(PublicVariable.CarFuelConsumptionRatePath);
            if (PublicVariable.CarFuelConsumptionRateData != null)
            {
                PublicVariable.CarFuelConsumptionRateData.Clear();
            }
            else
            {
                PublicVariable.CarFuelConsumptionRateData = new Dictionary<string, PublicVariable.CarFuelConsumptionRate>();
            }
            // 读取数据
            foreach (var item in tempData)
            {
                PublicVariable.CarFuelConsumptionRateData.Add($"{item.VehicleType};{item.EnergyType}", item);
            }
        }

        /// <summary>
        /// 读取货车燃料消耗率: key=VehicleType;EnergyType, value=TruckFuelConsumptionRate  (百公里能耗(L/100km,m3/100km))
        /// </summary>
        public static void ReadTruckFuelConsumptionRate()
        {
            var tempData = LoadDataFromXml<PublicVariable.TruckFuelConsumptionRate>(PublicVariable.TruckFuelConsumptionRatePath);
            if (PublicVariable.TruckFuelConsumptionRateData != null)
            {
                PublicVariable.TruckFuelConsumptionRateData.Clear();
            }
            else
            {
                PublicVariable.TruckFuelConsumptionRateData = new Dictionary<string, PublicVariable.TruckFuelConsumptionRate>();
            }
            // 读取数据
            foreach (var item in tempData)
            {
                PublicVariable.TruckFuelConsumptionRateData.Add($"{item.VehicleType};{item.EnergyType}", item);
            }
        }

        /// <summary>
        /// 读取单位换算系数: key=输入单位;输出单位, value=换算系数
        /// </summary>
        public static void ReadUnitConversion(bool keyToLowerCase = true)
        {
            var tempData = LoadDataFromXml<PublicVariable.UnitConversion>(PublicVariable.UnitConversionPath);
            if (PublicVariable.UnitConversionData != null)
            {
                PublicVariable.UnitConversionData.Clear();
            }
            else
            {
                PublicVariable.UnitConversionData = new Dictionary<string, PublicVariable.UnitConversion>();
            }
            // 读取数据
            foreach (var item in tempData)
            {
                if (keyToLowerCase)
                {
                    PublicVariable.UnitConversionData.Add($"{item.InputUnit.ToLower()};{item.OutputUnit.ToLower()}", item);
                }
                else
                {
                    PublicVariable.UnitConversionData.Add($"{item.InputUnit};{item.OutputUnit}", item);
                }
            }
        }
        #endregion

        #region 加载因子
        /// <summary>
        /// 加载 emission factors
        /// </summary>
        /// <param name="dgv">Datagridview</param>
        /// <param name="type">类型</param>
        /// <remarks>
        /// 类型可为：FuelEmissionFactors、ElectricityEmissionFactors、CarFuelConsumptionRate、TruckFuelConsumptionRate、UnitConversion
        /// </remarks>
        /// <returns>bool</returns>
        public static bool LoadEmissionFactors(DataGridView dgv, string type)
        {
            if (dgv == null || string.IsNullOrEmpty(type))
            {
                return false;
            }

            try
            {
                string emissionFactorsPath = GetEmissionFactorsPath(type);
                if (string.IsNullOrEmpty(emissionFactorsPath) || !File.Exists(emissionFactorsPath))
                {
                    return false;
                }

                // 清空DataGridView
                dgv.Rows.Clear();
                bool isLoaded = false;
                isLoaded = type switch
                {
                    "FuelEmissionFactors" => LoadFuelEmissionFactors(dgv, emissionFactorsPath),
                    "ElectricityEmissionFactors" => LoadElectricityEmissionFactors(dgv, emissionFactorsPath),
                    "CarFuelConsumptionRate" => LoadCarFuelConsumptionRate(dgv, emissionFactorsPath),
                    "TruckFuelConsumptionRate" => LoadTruckFuelConsumptionRate(dgv, emissionFactorsPath),
                    "UnitConversion" => LoadUnitConversion(dgv, emissionFactorsPath),
                    _ => false,
                };
                return isLoaded;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载【{dgv.Parent?.Text ?? "表格"}】的数据时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// 加载燃料排放因子数据
        /// </summary>
        /// <param name="dgv">DataGridView控件</param>
        /// <param name="path">文件路径</param>
        /// <returns>是否成功</returns>
        private static bool LoadFuelEmissionFactors(DataGridView dgv, string path)
        {
            try
            {
                var colIndex = PublicVariable.FuelEmissionFactors.GetColIndex();
                var properties = typeof(PublicVariable.FuelEmissionFactors).GetProperties();
                var fuelEmissionFactors = LoadDataFromXml<PublicVariable.FuelEmissionFactors>(path);

                LoadDataToDataGridView(dgv, fuelEmissionFactors, properties, colIndex);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载燃料排放因子数据时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// 加载电力排放因子数据
        /// </summary>
        /// <param name="dgv">DataGridView控件</param>
        /// <param name="path">文件路径</param>
        /// <returns>是否成功</returns>
        private static bool LoadElectricityEmissionFactors(DataGridView dgv, string path)
        {
            try
            {
                var colIndex = PublicVariable.ElectricityEmissionFactors.GetColIndex();
                var properties = typeof(PublicVariable.ElectricityEmissionFactors).GetProperties();
                var electricityEmissionFactors = LoadDataFromXml<PublicVariable.ElectricityEmissionFactors>(path);

                LoadDataToDataGridView(dgv, electricityEmissionFactors, properties, colIndex);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载电力排放因子数据时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// 加载客车燃料消耗率数据
        /// </summary>
        /// <param name="dgv">DataGridView控件</param>
        /// <param name="path">文件路径</param>
        /// <returns>是否成功</returns>
        private static bool LoadCarFuelConsumptionRate(DataGridView dgv, string path)
        {
            try
            {
                var colIndex = PublicVariable.CarFuelConsumptionRate.GetColIndex();
                var properties = typeof(PublicVariable.CarFuelConsumptionRate).GetProperties();
                var carFuelConsumptionRates = LoadDataFromXml<PublicVariable.CarFuelConsumptionRate>(path);

                LoadDataToDataGridView(dgv, carFuelConsumptionRates, properties, colIndex);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载客车燃料消耗率数据时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// 加载货车燃料消耗率数据
        /// </summary>
        /// <param name="dgv">DataGridView控件</param>
        /// <param name="path">文件路径</param>
        /// <returns>是否成功</returns>
        private static bool LoadTruckFuelConsumptionRate(DataGridView dgv, string path)
        {
            try
            {
                var colIndex = PublicVariable.TruckFuelConsumptionRate.GetColIndex();
                var properties = typeof(PublicVariable.TruckFuelConsumptionRate).GetProperties();
                var truckFuelConsumptionRates = LoadDataFromXml<PublicVariable.TruckFuelConsumptionRate>(path);

                LoadDataToDataGridView(dgv, truckFuelConsumptionRates, properties, colIndex);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载货车燃料消耗率数据时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// 加载单位换算系数数据
        /// </summary>
        /// <param name="dgv">DataGridView控件</param>
        /// <param name="path">文件路径</param>
        /// <returns>是否成功</returns>
        private static bool LoadUnitConversion(DataGridView dgv, string path)
        {
            try
            {
                var colIndex = PublicVariable.UnitConversion.GetColIndex();
                var properties = typeof(PublicVariable.UnitConversion).GetProperties();
                var unitConversion = LoadDataFromXml<PublicVariable.UnitConversion>(path);

                LoadDataToDataGridView(dgv, unitConversion, properties, colIndex);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载单位换算系数数据时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// 将数据加载到DataGridView中
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="dgv">DataGridView控件</param>
        /// <param name="dataList">数据列表</param>
        /// <param name="properties">属性信息</param>
        /// <param name="colIndex">列索引映射</param>
        private static void LoadDataToDataGridView<T>(DataGridView dgv, IEnumerable<T> dataList, PropertyInfo[] properties, Dictionary<string, int> colIndex)
        {
            foreach (var item in dataList)
            {
                int index = dgv.Rows.Add();
                foreach (var prop in properties)
                {
                    if (colIndex.ContainsKey(prop.Name) && colIndex[prop.Name] < dgv.Columns.Count)
                    {
                        try
                        {
                            var value = prop.GetValue(item);
                            // 判断列是否为comboxcolumn
                            if (dgv.Columns[colIndex[prop.Name]] is DataGridViewComboBoxColumn column)
                            {
                                if (column.Items.Contains(value))
                                {
                                    dgv.Rows[index].Cells[colIndex[prop.Name]].Value = value;
                                }
                                else
                                {
                                    dgv.Rows[index].Cells[colIndex[prop.Name]].Value = null;
                                }
                            }
                            else
                            {
                                dgv.Rows[index].Cells[colIndex[prop.Name]].Value = value ?? DBNull.Value;
                            }
                        }
                        catch (Exception ex)
                        {
                            dgv.Rows[index].Cells[colIndex[prop.Name]].Value = DBNull.Value;
                        }
                    }
                }
            }
        }
        #endregion

        #region 保存因子
        /// <summary>
        /// 保存 emission factors
        /// </summary>
        /// <param name="dgv">Datagridview</param>
        /// <param name="type">类型</param>
        /// <remarks>
        /// 类型可为：FuelEmissionFactors、ElectricityEmissionFactors、CarFuelConsumptionRate、TruckFuelConsumptionRate、UnitConversion
        /// </remarks>
        /// <returns>bool</returns>
        public static bool SaveEmissionFactors(DataGridView dgv, string type)
        {
            if (dgv == null || string.IsNullOrEmpty(type))
            {
                return false;
            }
            if (DgvHasNullOrEmptyCell(dgv))
            {
                MessageBox.Show($"{dgv.Parent?.Text ?? "表格"} 有空值,保存失败!\n请补充完整表格。", "错误提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                return false;
            }

            try
            {
                // 检查数据是否为空
                if (DgvOperate.IsDgvEmpty(dgv))
                {
                    MessageBox.Show($"{dgv.Parent?.Text ?? "表格"} 为空,保存失败!", "错误提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                string emissionFactorsPath = GetEmissionFactorsPath(type);
                if (string.IsNullOrEmpty(emissionFactorsPath))
                {
                    MessageBox.Show($"未找到 {type} 的保存路径", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                bool isSaved = type switch
                {
                    "FuelEmissionFactors" => SaveFuelEmissionFactors(dgv, emissionFactorsPath),
                    "ElectricityEmissionFactors" => SaveElectricityEmissionFactors(dgv, emissionFactorsPath),
                    "CarFuelConsumptionRate" => SaveCarFuelConsumptionRate(dgv, emissionFactorsPath),
                    "TruckFuelConsumptionRate" => SaveTruckFuelConsumptionRate(dgv, emissionFactorsPath),
                    "UnitConversion" => SaveUnitConversion(dgv, emissionFactorsPath),
                    _ => false,
                };

                MessageBox.Show($"{dgv.Parent?.Text ?? "表格"} 保存{(isSaved == true ? "成功":"失败")}!", "系统提示", MessageBoxButtons.OK);
                return isSaved;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存【{dgv.Parent?.Text ?? "表格"}】的数据出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// 保存燃料排放因子数据
        /// </summary>
        /// <param name="dgv">DataGridView控件</param>
        /// <param name="path">文件路径</param>
        /// <returns>是否成功</returns>
        private static bool SaveFuelEmissionFactors(DataGridView dgv, string path)
        {
            try
            {
                var colIndex = PublicVariable.FuelEmissionFactors.GetColIndex();
                var properties = typeof(PublicVariable.FuelEmissionFactors).GetProperties();
                var factors = GetDataFromDataGridView<PublicVariable.FuelEmissionFactors>(dgv, properties, colIndex);

                SaveDataToXml<PublicVariable.FuelEmissionFactors>(factors, path);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存燃料排放因子数据时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// 保存电力排放因子数据
        /// </summary>
        /// <param name="dgv">DataGridView控件</param>
        /// <param name="path">文件路径</param>
        /// <returns>是否成功</returns>
        private static bool SaveElectricityEmissionFactors(DataGridView dgv, string path)
        {
            try
            {
                var colIndex = PublicVariable.ElectricityEmissionFactors.GetColIndex();
                var properties = typeof(PublicVariable.ElectricityEmissionFactors).GetProperties();
                var factors = GetDataFromDataGridView<PublicVariable.ElectricityEmissionFactors>(dgv, properties, colIndex);

                SaveDataToXml(factors, path);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存电力排放因子数据时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// 保存客车燃料消耗率数据
        /// </summary>
        /// <param name="dgv">DataGridView控件</param>
        /// <param name="path">文件路径</param>
        /// <returns>是否成功</returns>
        private static bool SaveCarFuelConsumptionRate(DataGridView dgv, string path)
        {
            try
            {
                var colIndex = PublicVariable.CarFuelConsumptionRate.GetColIndex();
                var properties = typeof(PublicVariable.CarFuelConsumptionRate).GetProperties();
                var factors = GetDataFromDataGridView<PublicVariable.CarFuelConsumptionRate>(dgv, properties, colIndex);

                SaveDataToXml(factors, path);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存客车燃料消耗率数据时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// 保存货车燃料消耗率数据
        /// </summary>
        /// <param name="dgv">DataGridView控件</param>
        /// <param name="path">文件路径</param>
        /// <returns>是否成功</returns>
        private static bool SaveTruckFuelConsumptionRate(DataGridView dgv, string path)
        {
            try
            {
                var colIndex = PublicVariable.TruckFuelConsumptionRate.GetColIndex();
                var properties = typeof(PublicVariable.TruckFuelConsumptionRate).GetProperties();
                var factors = GetDataFromDataGridView<PublicVariable.TruckFuelConsumptionRate>(dgv, properties, colIndex);

                SaveDataToXml(factors, path);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存货车燃料消耗率数据时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// 保存单位换算系数数据
        /// </summary>
        /// <param name="dgv">DataGridView控件</param>
        /// <param name="path">文件路径</param>
        /// <returns>是否成功</returns>
        private static bool SaveUnitConversion(DataGridView dgv, string path)
        {
            try
            {
                var colIndex = PublicVariable.UnitConversion.GetColIndex();
                var properties = typeof(PublicVariable.UnitConversion).GetProperties();
                var factors = GetDataFromDataGridView<PublicVariable.UnitConversion>(dgv, properties, colIndex);

                SaveDataToXml(factors, path);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存单位换算系数数据时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// 从DataGridView中获取数据
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="dgv">DataGridView控件</param>
        /// <param name="properties">属性信息</param>
        /// <param name="colIndex">列索引映射</param>
        /// <returns>数据列表</returns>
        private static List<T> GetDataFromDataGridView<T>(DataGridView dgv, PropertyInfo[] properties, Dictionary<string, int> colIndex) where T : new()
        {
            List<T> dataList = new List<T>();

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;

                // 使用 object 类型来处理结构体
                object itemObj = new T();
                foreach (var prop in properties)
                {
                    if (colIndex.ContainsKey(prop.Name) && colIndex[prop.Name] < dgv.Columns.Count)
                    {
                        try
                        {
                            var cellValue = row.Cells[colIndex[prop.Name]].Value;
                            if (cellValue != null && !string.IsNullOrEmpty(cellValue.ToString()))
                            {
                                SetValueToProperty(prop, itemObj, cellValue.ToString());
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"设置属性 {prop.Name} 时出错: {ex.Message}", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }

                // 将 object 转换回 T 类型
                dataList.Add((T)itemObj);
            }
            return dataList;
        }
        #endregion

        #region 私有方法
        /// <summary>
        /// 获取排放因子文件路径
        /// </summary>
        /// <param name="type">因子类型</param>
        /// <returns>文件路径</returns>
        private static string GetEmissionFactorsPath(string type)
        {
            string path;
            path = type switch
            {
                "FuelEmissionFactors" => PublicVariable.FuelEmissionFactorsPath,
                "ElectricityEmissionFactors" => PublicVariable.ElectricityEmissionFactorsPath,
                "CarFuelConsumptionRate" => PublicVariable.CarFuelConsumptionRatePath,
                "TruckFuelConsumptionRate" => PublicVariable.TruckFuelConsumptionRatePath,
                "UnitConversion" => PublicVariable.UnitConversionPath,
                _ => string.Empty
            };
            // 如果路径为空，则给予提示
            if (string.IsNullOrEmpty(path))
            {
                MessageBox.Show("无法获取" + type + "的路径！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return string.Empty;
            }
            return path;
        }

        private static bool DgvHasNullOrEmptyCell(DataGridView dgv)
        {
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value == null || string.IsNullOrEmpty(cell.Value.ToString()))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// 通用方法：将数据列表保存到XML文件
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="dataList">数据列表</param>
        /// <param name="filePath">文件路径</param>
        /// <param name="rootElementName">根元素名称</param>
        /// <param name="itemElementName">项目元素名称</param>
        /// <returns>是否保存成功</returns>
        public static bool SaveDataToXml<T>(List<T> dataList, string filePath, string rootElementName="datalist", string itemElementName="data")
        {
            try
            {
                if (dataList == null || string.IsNullOrEmpty(filePath))
                    return false;

                // 确保目录存在
                string directory = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                XmlDocument doc = new XmlDocument();
                XmlDeclaration xmlDeclaration = doc.CreateXmlDeclaration("1.0", "UTF-8", null);
                doc.AppendChild(xmlDeclaration);

                XmlElement root = doc.CreateElement(rootElementName);
                doc.AppendChild(root);
                var properties = typeof(T).GetProperties();
                foreach (var item in dataList)
                {
                    XmlElement itemElement = doc.CreateElement(itemElementName);
                    foreach (var prop in properties)
                    {
                        XmlElement propertyElement = doc.CreateElement(prop.Name);
                        var value = prop.GetValue(item);
                        propertyElement.InnerText = value?.ToString() ?? "";
                        itemElement.AppendChild(propertyElement);
                    }

                    root.AppendChild(itemElement);
                }
                doc.Save(filePath);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存数据到XML时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// 通用方法：从XML文件加载数据列表
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="filePath">文件路径</param>
        /// <param name="rootElementName">根元素名称</param>
        /// <param name="itemElementName">项目元素名称</param>
        /// <returns>数据列表</returns>
        public static List<T> LoadDataFromXml<T>(string filePath, string rootElementName = "datalist", string itemElementName = "data") where T : new()
        {
            List<T> dataList = new List<T>();

            try
            {
                if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
                    return dataList;

                XmlDocument doc = new XmlDocument();
                doc.Load(filePath);

                XmlNode root = doc.SelectSingleNode(rootElementName);
                if (root == null)
                    return dataList;

                var properties = typeof(T).GetProperties();
                foreach (XmlNode itemNode in root.SelectNodes(itemElementName))
                {
                    object itemObj = new T();
                    foreach (var prop in properties)
                    {
                        XmlNode propertyNode = itemNode.SelectSingleNode(prop.Name);
                        if (propertyNode != null)
                        {
                            try
                            {
                                SetValueToProperty(prop, itemObj, propertyNode.InnerText);
                            }
                            catch (Exception ex)
                            {
                                System.Diagnostics.Debug.WriteLine($"设置属性 {prop.Name} 时出错: {ex.Message}");
                            }
                        }
                    }

                    dataList.Add((T)itemObj);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"从XML加载数据时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dataList;
        }

        /// <summary>
        /// 通用方法：为属性设置值
        /// </summary>
        /// <param name="property">属性信息</param>
        /// <param name="obj">对象实例</param>
        /// <param name="value">值字符串</param>
        private static void SetValueToProperty(PropertyInfo property, object obj, string value)
        {
            if (string.IsNullOrEmpty(value))
                return;

            if (property.PropertyType == typeof(string))
            {
                property.SetValue(obj, value);
            }
            else if (property.PropertyType == typeof(double))
            {
                if (double.TryParse(value, out double doubleValue))
                {
                    property.SetValue(obj, doubleValue);
                }
            }
            else if (property.PropertyType == typeof(int))
            {
                if (int.TryParse(value, out int intValue))
                {
                    property.SetValue(obj, intValue);
                }
            }
            else if (property.PropertyType == typeof(double?))
            {
                if (double.TryParse(value, out double doubleValue))
                {
                    property.SetValue(obj, doubleValue);
                }
                else
                {
                    property.SetValue(obj, null);
                }
            }
            else if (property.PropertyType == typeof(int?))
            {
                if (int.TryParse(value, out int intValue))
                {
                    property.SetValue(obj, intValue);
                }
                else
                {
                    property.SetValue(obj, null);
                }
            }
        }
        #endregion
    }
}
