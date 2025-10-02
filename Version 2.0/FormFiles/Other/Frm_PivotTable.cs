using CarbonEmissionOptimizationSystem.Methods;
using MathNet.Numerics.Statistics;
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
    public partial class Frm_PivotTable : Form
    {
        public DataGridView sourceDataGridView;
        public char separator = ';';
        public List<string> statisticInfo;

        public int usedColumnIndex = 0;
        public int groupColumnIndex = 1;
        public int fieldNameColumnIndex = 2;
        public int infoColumnIndex = 3;

        public Frm_PivotTable(DataGridView sourceDgv)
        {
            InitializeComponent();
            DgvOperate.ConfigDgv(Dgv_Main);
            DgvOperate.ConfigDgv(Dgv_Fields);
            Dgv_Main.AllowUserToAddRows = false;
            Dgv_Fields.AllowUserToAddRows = false;
            Dgv_Main.KeyDown += Dgv_Main_KeyDown;
            Dgv_Fields.KeyDown += Dgv_Fields_KeyDown;

            sourceDataGridView = DgvOperate.DetectColumnType(sourceDgv);
        }

        private void Dgv_Main_KeyDown(object sender, KeyEventArgs e)
        {
            DgvOperate.HandleDataGridViewKeyDown(Dgv_Main, e);
        }

        private void Dgv_Fields_KeyDown(object sender, KeyEventArgs e)
        {
            DgvOperate.HandleDataGridViewKeyDown(Dgv_Fields, e);
        }

        private void Frm_PivotTable_Load(object sender, EventArgs e)
        {
            AddFileToDgv(sourceDataGridView, Dgv_Fields);
        }

        #region 控件事件
        private void Btn_Reset_Click(object sender, EventArgs e)
        {
            AddFileToDgv(sourceDataGridView, Dgv_Fields);
        }

        private void Btn_Apply_Click(object sender, EventArgs e)
        {
            try
            {
                var fieldStatsConfig = new Dictionary<string, List<string>>(); // 字段名 -> 统计类型列表
                var groupFields = new List<string>(); // 分组字段列表
                var usedFields = new List<string>(); // 使用字段列表
                foreach (DataGridViewRow row in Dgv_Fields.Rows)
                {
                    if (row.IsNewRow) continue;
                    string fieldName = row.Cells[fieldNameColumnIndex].Value?.ToString();
                    if (string.IsNullOrEmpty(fieldName)) continue;

                    // 1.检查是否为使用字段
                    bool isUsedField = false;
                    var usedCellValue = row.Cells[usedColumnIndex].Value;
                    if (usedCellValue is bool usedBoolValue)
                    {
                        isUsedField = usedBoolValue;
                    }
                    else if (usedCellValue != null && bool.TryParse(usedCellValue.ToString(), out bool parsedUsedValue))
                    {
                        isUsedField = parsedUsedValue;
                    }

                    // 2.获取统计信息配置
                    if (isUsedField)
                    {
                        usedFields.Add(fieldName);
                        var infoValue = row.Cells[infoColumnIndex].Value?.ToString();
                        var statTypes = new List<string>();

                        if (!string.IsNullOrEmpty(infoValue))
                        {
                            // 根据info列的值确定统计类型
                            if (infoValue.Contains("平均值") || infoValue.Contains("avg") || infoValue.Contains("average"))
                                statTypes.Add("平均值");
                            if (infoValue.Contains("计数") || infoValue.Contains("count"))
                                statTypes.Add("计数");
                            if (infoValue.Contains("求和") || infoValue.Contains("sum"))
                                statTypes.Add("求和");
                            if (infoValue.Contains("最大值") || infoValue.Contains("max"))
                                statTypes.Add("最大值");
                            if (infoValue.Contains("最小值") || infoValue.Contains("min"))
                                statTypes.Add("最小值");
                            if (infoValue.Contains("标准差") || infoValue.Contains("std"))
                                statTypes.Add("标准差");
                        }

                        // 如果没有指定统计类型，默认添加基本统计
                        if (statTypes.Count == 0)
                        {
                            statTypes.AddRange(new[] { "计数" }); // 默认至少统计计数
                        }
                        fieldStatsConfig[fieldName] = statTypes;
                    }

                    // 3.检查是否为分组字段
                    bool isGroupField = false;
                    var groupCellValue = row.Cells[groupColumnIndex].Value;
                    if (groupCellValue is bool groupBoolValue)
                    {
                        isGroupField = groupBoolValue;
                    }
                    else if (groupCellValue != null && bool.TryParse(groupCellValue.ToString(), out bool parsedGroupValue))
                    {
                        isGroupField = parsedGroupValue;
                    }

                    if (isGroupField)
                    {
                        groupFields.Add(fieldName);
                    }
                }

                if (usedFields.Count == 0)
                {
                    MessageBox.Show("请在第一列中选择至少一个字段进行统计！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (groupFields.Count == 0)
                {
                    MessageBox.Show("请在第二列中选择至少一个字段作为分组字段！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // 4. 根据分组字段对sourceDataGridView进行分组统计
                var groupedData = GroupAndStatisticalData(sourceDataGridView, groupFields, usedFields, fieldStatsConfig);
                // 5. 将统计好的数据加载到Dgv_Main中
                LoadStatisticalDataToDgv(groupedData, Dgv_Main);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"统计过程中发生错误：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Dgv_Fields_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // 判断选中单元格的第一行的索引
            if (Dgv_Fields.SelectedCells.Count > 0)
            {
                int rowIndex = Dgv_Fields.SelectedCells[0].RowIndex;
                var value = Dgv_Fields.Rows[rowIndex].Cells[infoColumnIndex].Value;
                string? newvalue = value == null ? "" : value.ToString();
                ParseStatisticalinformation(newvalue);
            }
        }

        private void Chk_Mean_CheckedChanged(object sender, EventArgs e)
        {
            // 判断选中单元格的第一行的索引
            if (Dgv_Fields.SelectedCells.Count > 0)
            {
                int rowIndex = Dgv_Fields.SelectedCells[0].RowIndex;
                Dgv_Fields.Rows[rowIndex].Cells[infoColumnIndex].Value = string.Join(separator, GetStatisticalinformation());
            }
        }

        private void Chk_Count_CheckedChanged(object sender, EventArgs e)
        {
            // 判断选中单元格的第一行的索引
            if (Dgv_Fields.SelectedCells.Count > 0)
            {
                int rowIndex = Dgv_Fields.SelectedCells[0].RowIndex;
                Dgv_Fields.Rows[rowIndex].Cells[infoColumnIndex].Value = string.Join(separator, GetStatisticalinformation());
            }
        }

        private void Chk_Sum_CheckedChanged(object sender, EventArgs e)
        {
            // 判断选中单元格的第一行的索引
            if (Dgv_Fields.SelectedCells.Count > 0)
            {
                int rowIndex = Dgv_Fields.SelectedCells[0].RowIndex;
                Dgv_Fields.Rows[rowIndex].Cells[infoColumnIndex].Value = string.Join(separator, GetStatisticalinformation());
            }
        }
        #endregion

        #region 私有方法
        private void AddFileToDgv(DataGridView sourceDgv, DataGridView targetDgv)
        {
            // 将sourceDgv中的列名添加到targetDgv的行中
            targetDgv.Rows.Clear();
            statisticInfo = new List<string>() { "平均值", "计数", "求和" };
            foreach (DataGridViewColumn column in sourceDgv.Columns)
            {
                int rowIndex = targetDgv.Rows.Add(true, false, column.HeaderText, string.Join(separator, statisticInfo));
                // 确保复选框列正确设置值
                targetDgv.Rows[rowIndex].Cells[usedColumnIndex].Value = true;
                targetDgv.Rows[rowIndex].Cells[groupColumnIndex].Value = false;
            }
        }

        /// <summary>
        /// 解析统计信息
        /// </summary>
        /// <param name="info">信息字段 string</param>
        private void ParseStatisticalinformation(string info)
        {
            if (info == null)
            {
                Chk_Mean.Checked = false;
                Chk_Count.Checked = false;
                Chk_Sum.Checked = false;
                return;
            }

            info = info.Trim();
            if (string.IsNullOrEmpty(info))
            {
                Chk_Mean.Checked = false;
                Chk_Count.Checked = false;
                Chk_Sum.Checked = false;
            }
            else
            {
                statisticInfo = info.Split(separator).ToList();
                Chk_Mean.Checked = statisticInfo.Contains("平均值");
                Chk_Count.Checked = statisticInfo.Contains("计数");
                Chk_Sum.Checked = statisticInfo.Contains("求和");
            }
        }

        private List<string> GetStatisticalinformation()
        {
            List<string> statisticInfo = new List<string>();
            if (Chk_Mean.Checked)
            {
                statisticInfo.Add("平均值");
            }
            if (Chk_Count.Checked)
            {
                statisticInfo.Add("计数");
            }
            if (Chk_Sum.Checked)
            {
                statisticInfo.Add("求和");
            }
            return statisticInfo;
        }

        /// <summary>
        /// 根据分组字段对数据进行分组统计
        /// </summary>
        /// <param name="sourceDgv">源数据DataGridView</param>
        /// <param name="groupFields">分组字段列表</param>
        /// <param name="usedFields">使用字段列表</param>
        /// <param name="fieldStatsConfig">字段统计配置</param>
        /// <returns>分组统计结果</returns>
        private static List<Dictionary<string, object>> GroupAndStatisticalData(DataGridView sourceDgv, List<string> groupFields, List<string> usedFields, Dictionary<string, List<string>> fieldStatsConfig)
        {
            var result = new List<Dictionary<string, object>>();

            // 获取列索引映射
            var columnIndices = new Dictionary<string, int>();
            foreach (DataGridViewColumn column in sourceDgv.Columns)
            {
                columnIndices[column.HeaderText] = column.Index;
            }

            // 检查所有需要的列是否存在
            foreach (var field in groupFields.Concat(usedFields))
            {
                if (!columnIndices.ContainsKey(field))
                {
                    throw new Exception($"列 '{field}' 在源数据中不存在");
                }
            }

            // 分组数据
            var groups = new Dictionary<string, List<Dictionary<string, object>>>();
            foreach (DataGridViewRow row in sourceDgv.Rows)
            {
                if (row.IsNewRow) continue;

                // 构建分组键
                var groupKeyValues = new List<string>();
                foreach (var groupField in groupFields)
                {
                    var cellValue = row.Cells[columnIndices[groupField]].Value?.ToString() ?? "";
                    groupKeyValues.Add(cellValue);
                }
                string groupKey = string.Join("|", groupKeyValues);

                // 创建行数据字典
                var rowData = new Dictionary<string, object>();
                foreach (var field in groupFields.Concat(usedFields))
                {
                    rowData[field] = row.Cells[columnIndices[field]].Value;
                }

                // 添加到对应分组
                if (!groups.TryGetValue(groupKey, out List<Dictionary<string, object>>? value))
                {
                    value = new List<Dictionary<string, object>>();
                    groups[groupKey] = value;
                }
                value.Add(rowData);
            }

            // 对每个分组进行统计
            foreach (var group in groups)
            {
                var groupResult = new Dictionary<string, object>();

                // 添加分组字段值
                var groupKeyValues = group.Key.Split('|');
                for (int i = 0; i < groupFields.Count; i++)
                {
                    groupResult[groupFields[i]] = groupKeyValues[i];
                }

                // 对每个使用字段进行统计
                foreach (var field in usedFields)
                {
                    var values = new List<double>();
                    var stringValues = new List<string>();
                    bool isNumeric = true;

                    // 收集数据
                    foreach (var rowData in group.Value)
                    {
                        if (rowData[field] != null)
                        {
                            string stringValue = rowData[field].ToString();
                            if (double.TryParse(stringValue, out double numericValue))
                            {
                                values.Add(numericValue);
                                stringValues.Add(stringValue);
                            }
                            else
                            {
                                isNumeric = false;
                                stringValues.Add(stringValue);
                            }
                        }
                    }

                    // 根据数据类型进行统计
                    var statTypes = fieldStatsConfig.TryGetValue(field, out List<string>? value) ? value : new List<string> { "计数" };

                    foreach (var statType in statTypes)
                    {
                        string resultKey = $"{field}_{statType}";

                        if (isNumeric)
                        {
                            switch (statType)
                            {
                                case "计数":
                                    groupResult[resultKey] = values.Count;
                                    break;
                                case "求和":
                                    groupResult[resultKey] = values.Sum();
                                    break;
                                case "平均值":
                                    groupResult[resultKey] = values.Count > 0 ? values.Average() : 0;
                                    break;
                                case "最大值":
                                    groupResult[resultKey] = values.Count > 0 ? values.Max() : 0;
                                    break;
                                case "最小值":
                                    groupResult[resultKey] = values.Count > 0 ? values.Min() : 0;
                                    break;
                                case "标准差":
                                    if (values.Count > 1)
                                    {
                                        double average = values.Average();
                                        double variance = values.Select(x => Math.Pow(x - average, 2)).Average();
                                        groupResult[resultKey] = Math.Sqrt(variance);
                                    }
                                    else
                                    {
                                        groupResult[resultKey] = 0;
                                    }
                                    break;
                            }
                        }
                        else
                        {
                            // 字符串类型仅统计计数
                            if (statType == "计数")
                            {
                                groupResult[resultKey] = stringValues.Count;
                            }
                        }
                    }
                }
                result.Add(groupResult);
            }
            return result;
        }

        /// <summary>
        /// 将统计结果加载到目标DataGridView中
        /// </summary>
        /// <param name="statisticalData">统计结果数据</param>
        /// <param name="targetDgv">目标DataGridView</param>
        private static void LoadStatisticalDataToDgv(List<Dictionary<string, object>> statisticalData, DataGridView targetDgv)
        {
            // 清空目标DataGridView
            targetDgv.Rows.Clear();
            targetDgv.Columns.Clear();

            if (statisticalData == null || statisticalData.Count == 0)
            {
                return;
            }

            // 获取所有可能的列名
            var allColumnNames = new HashSet<string>();
            foreach (var row in statisticalData)
            {
                foreach (var key in row.Keys)
                {
                    allColumnNames.Add(key);
                }
            }
            // 确保列存在
            foreach (var columnName in allColumnNames)
            {
                if (!targetDgv.Columns.Cast<DataGridViewColumn>().Any(c => c.Name == columnName))
                {
                    targetDgv.Columns.Add(columnName, columnName);
                }
            }

            // 添加数据行
            foreach (var rowData in statisticalData)
            {
                var rowIndex = targetDgv.Rows.Add();
                var dgvRow = targetDgv.Rows[rowIndex];

                foreach (var kvp in rowData)
                {
                    if (targetDgv.Columns.Contains(kvp.Key))
                    {
                        dgvRow.Cells[kvp.Key].Value = kvp.Value;
                    }
                }
            }

            // 自动调整列宽
            targetDgv.AutoResizeColumns();
        }
        #endregion
    }
}
