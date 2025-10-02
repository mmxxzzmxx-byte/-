using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarbonEmissionOptimizationSystem.Methods
{
    internal class OuterReadOrSaveDataOperate
    {
        #region 保存DataGridView数据
        /// <summary>
        /// 保存DataGridView数据
        /// </summary>
        /// <param name="dgv">DataGridView</param>
        public static void SaveDataGridViewToFile(DataGridView dgv)
        {
            if (dgv == null || dgv.Rows.Count == 0)
            {
                MessageBox.Show("没有数据可以保存。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            string filePath = GetSaveFilePath(DgvOperate.GetDataGridViewFileName(dgv));
            if (filePath != string.Empty)
            {
                string fileExtension = Path.GetExtension(filePath).ToLower();

                switch (fileExtension)
                {
                    case ".csv":
                        SaveToCsv(dgv, filePath);
                        break;
                    case ".xls":
                    case ".xlsx":
                        SaveToExcel(dgv, filePath);
                        break;
                    case ".xml":
                        SaveToXml(dgv, filePath);
                        break;
                    default:
                        MessageBox.Show("不支持的文件格式。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                }
            }
        }

        private static void SaveToCsv(DataGridView dataGridView, string filePath)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(filePath))
                {
                    // 写入列头
                    for (int i = 0; i < dataGridView.Columns.Count; i++)
                    {
                        sw.Write(dataGridView.Columns[i].HeaderText);
                        if (i < dataGridView.Columns.Count - 1)
                        {
                            sw.Write(",");
                        }
                    }
                    sw.WriteLine();

                    // 写入数据行
                    foreach (DataGridViewRow row in dataGridView.Rows)
                    {
                        for (int i = 0; i < dataGridView.Columns.Count; i++)
                        {
                            if (!string.IsNullOrEmpty(row.Cells[i].Value?.ToString()))
                            {
                                sw.Write(row.Cells[i].Value.ToString());
                            }

                            if (i < dataGridView.Columns.Count - 1)
                            {
                                sw.Write(",");
                            }
                        }
                        sw.WriteLine();
                    }
                }

                MessageBox.Show("CSV文件保存成功。", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存CSV文件时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void SaveToExcel(DataGridView dataGridView, string filePath)
        {
            try
            {
                string fileExtension = Path.GetExtension(filePath).ToLower();
                // 根据文件扩展名确定Excel格式
                IWorkbook workbook = fileExtension switch
                {
                    ".xlsx" => new XSSFWorkbook(),
                    ".xls" => new HSSFWorkbook(),
                    _ => new XSSFWorkbook()
                };

                // 创建工作表
                ISheet sheet = workbook.CreateSheet("Sheet1");
                // 创建标题行
                IRow headerRow = sheet.CreateRow(0);

                // 写入列头
                for (int i = 0; i < dataGridView.Columns.Count; i++)
                {
                    ICell cell = headerRow.CreateCell(i);
                    cell.SetCellValue(dataGridView.Columns[i].HeaderText);
                }

                // 写入数据行
                for (int i = 0; i < dataGridView.Rows.Count; i++)
                {
                    IRow row = sheet.CreateRow(i + 1);
                    for (int j = 0; j < dataGridView.Columns.Count; j++)
                    {
                        ICell cell = row.CreateCell(j);
                        var cellValue = dataGridView.Rows[i].Cells[j].Value?.ToString();
                        if (!string.IsNullOrEmpty(cellValue))
                        {
                            // 尝试将字符串转换为数字，如果成功则设置为数字类型
                            if (double.TryParse(cellValue, out double numericValue))
                            {
                                cell.SetCellValue(numericValue);
                            }
                            else
                            {
                                cell.SetCellValue(cellValue);
                            }
                        }
                    }
                }

                // 保存文件
                using (var fileData = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                {
                    workbook.Write(fileData);
                }
                MessageBox.Show("Excel文件保存成功。", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存Excel文件时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void SaveToXml(DataGridView dataGridView, string filePath)
        {
            try
            {
                var table = new DataTable("Data");

                // 创建列
                foreach (DataGridViewColumn column in dataGridView.Columns)
                {
                    table.Columns.Add(column.HeaderText, typeof(string));
                }

                // 添加行数据
                foreach (DataGridViewRow row in dataGridView.Rows)
                {
                    var dataRow = table.NewRow();
                    for (int i = 0; i < dataGridView.Columns.Count; i++)
                    {
                        dataRow[i] = row.Cells[i].Value?.ToString();
                    }
                    table.Rows.Add(dataRow);
                }

                table.WriteXml(filePath);
                MessageBox.Show("XML文件保存成功。", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存XML文件时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region 读取数据到datagridview
        /// <summary>
        /// 读取csv文件到datagridview
        /// </summary>
        /// <param name="filePath">待读取的文件路径</param>
        /// <param name="fistRowAsColumns">是否将第一行作为列名</param>
        /// <param name="previewLinesCount">读取前多少行数据</param>
        /// <param name="removeLeadingSpace">是否移除前导空格</param>
        /// <param name="removeTrailingSpace">是否移除尾部空格</param>
        /// <param name="encode">文件编码</param>
        /// <param name="seperator">分隔符</param>
        /// <param name="dgv">datagridview</param>
        public static void ReadCsvFileToDgv(string filePath, bool fistRowAsColumns, int previewLinesCount, bool removeLeadingSpace, bool removeTrailingSpace, string encode, string seperator, DataGridView dgv)
        {
            try
            {
                // 清空 DataGridView
                dgv.Rows.Clear();
                dgv.Columns.Clear();

                // 读取指定行数的数据
                var lines = File.ReadLines(filePath, Encoding.GetEncoding(encode))
                               .Take(previewLinesCount > 0 ? previewLinesCount : int.MaxValue)
                               .Where(line => !string.IsNullOrEmpty(line))
                               .ToList();

                if (lines.Count == 0)
                {
                    MessageBox.Show("没有可读取的数据。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                List<string[]> allRows = new List<string[]>();
                // 解析所有行
                foreach (string line in lines)
                {
                    // 按分隔符分割行数据
                    string[] values = line.Split(new string[] { seperator }, StringSplitOptions.None);
                    // 处理空格
                    if (removeLeadingSpace || removeTrailingSpace)
                    {
                        for (int i = 0; i < values.Length; i++)
                        {
                            if (removeLeadingSpace)
                            {
                                values[i] = values[i].TrimStart();
                            }
                            if (removeTrailingSpace)
                            {
                                values[i] = values[i].TrimEnd();
                            }
                        }
                    }
                    allRows.Add(values);
                }

                if (allRows.Count == 0)
                {
                    MessageBox.Show("CSV文件无法解析或为空。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // 处理列标题和数据
                if (fistRowAsColumns && allRows.Count > 0)
                {
                    // 使用第一行作为列名
                    List<string> columnsNamesList = new List<string>();
                    foreach (string columnName in allRows[0])
                    {
                        if (string.IsNullOrEmpty(columnName))
                        {
                            columnsNamesList.Add($"列{columnsNamesList.Count}");
                        }
                        columnsNamesList.Add(columnName);
                    }
                    // 处理重复列名
                    List<string> uniqueColumnNames = MakeUniqueColumnNames(columnsNamesList);
                    for (int i = 0; i < uniqueColumnNames.Count; i++)
                    {
                        dgv.Columns.Add(uniqueColumnNames[i], uniqueColumnNames[i]);
                    }
                    // 添加剩余行作为数据（如果还有数据的话）
                    for (int i = 1; i < allRows.Count; i++)
                    {
                        dgv.Rows.Add(allRows[i]);
                    }
                }
                else if (!fistRowAsColumns && allRows.Count > 0)
                {
                    // 自动生成列名
                    int maxColumnCount = allRows.Max(row => row.Length); // 获取最大列数
                    for (int i = 0; i < maxColumnCount; i++)
                    {
                        dgv.Columns.Add($"Column{i}", $"Column{i}");
                    }
                    // 添加所有行作为数据
                    foreach (string[] row in allRows)
                    {
                        dgv.Rows.Add(row);
                    }
                }
                //MessageBox.Show($"CSV文件读取成功，共读取 {allRows.Count} 行数据。", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"读取CSV文件时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 读取XLS文件到datagridview
        /// </summary>
        /// <param name="filePath">待读取的文件路径</param>
        /// <param name="sheetName">读取哪个sheet</param>
        /// <param name="fistRowAsColumns">是否将第一行作为列名</param>
        /// <param name="previewLinesCount">读取前多少行数据</param>
        /// <param name="removeLeadingSpace">是否移除前导空格</param>
        /// <param name="removeTrailingSpace">是否移除尾部空格</param>
        /// <param name="dgv">datagridview</param>
        public static void ReadExcelFileToDgv(string filePath, string sheetName, bool fistRowAsColumns, int previewLinesCount, bool removeLeadingSpace, bool removeTrailingSpace, DataGridView dgv)
        {
            try
            {
                // 清空 DataGridView
                dgv.Rows.Clear();
                dgv.Columns.Clear();

                // 检查文件是否存在
                if (!File.Exists(filePath))
                {
                    MessageBox.Show("XLS文件不存在。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (var file = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    string fileExtension = Path.GetExtension(filePath).ToLower();
                    // 根据文件扩展名确定Excel格式
                    IWorkbook workbook = fileExtension switch
                    {
                        ".xlsx" => new XSSFWorkbook(file),
                        ".xls" => new HSSFWorkbook(file),
                        _ => new XSSFWorkbook(file)
                    };

                    // 获取工作表
                    ISheet worksheet = !string.IsNullOrEmpty(sheetName) ? workbook.GetSheet(sheetName) : workbook.GetSheetAt(0);
                    if (worksheet == null)
                    {
                        MessageBox.Show("无法找到指定的工作表。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    // 获取行数
                    int rowCount = worksheet.PhysicalNumberOfRows;
                    if (rowCount == 0)
                    {
                        MessageBox.Show("Excel工作表中没有数据。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    // 限制读取行数
                    int maxRows = previewLinesCount > 0 ? Math.Min(previewLinesCount, rowCount) : rowCount;
                    List<List<string>> allRows = new List<List<string>>();

                    // 读取数据
                    for (int i = 0; i < maxRows; i++)
                    {
                        IRow row = worksheet.GetRow(i);
                        if (row == null) continue;

                        List<string> rowData = new List<string>();
                        int cellCount = row.LastCellNum;

                        for (int j = 0; j < cellCount; j++)
                        {
                            ICell cell = row.GetCell(j);
                            string cellValue = string.Empty;

                            if (cell != null)
                            {
                                switch (cell.CellType)
                                {
                                    case CellType.String:
                                        cellValue = cell.StringCellValue;
                                        break;
                                    case CellType.Numeric:
                                        if (DateUtil.IsCellDateFormatted(cell))
                                        {
                                            cellValue = cell.DateCellValue.ToString();
                                        }
                                        else
                                        {
                                            cellValue = cell.NumericCellValue.ToString();
                                        }
                                        break;
                                    case CellType.Boolean:
                                        cellValue = cell.BooleanCellValue.ToString();
                                        break;
                                    case CellType.Formula:
                                        try
                                        {
                                            cellValue = cell.NumericCellValue.ToString();
                                        }
                                        catch
                                        {
                                            cellValue = cell.StringCellValue;
                                        }
                                        break;
                                    default:
                                        cellValue = string.Empty;
                                        break;
                                }
                            }

                            // 处理空格
                            if (removeLeadingSpace)
                            {
                                cellValue = cellValue.TrimStart();
                            }
                            if (removeTrailingSpace)
                            {
                                cellValue = cellValue.TrimEnd();
                            }
                            rowData.Add(cellValue);
                        }
                        allRows.Add(rowData);
                    }

                    if (allRows.Count == 0)
                    {
                        MessageBox.Show("没有可读取的数据。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    // 确定最大列数
                    int maxColumnCount = allRows.Max(r => r.Count);
                    // 处理列标题和数据
                    if (fistRowAsColumns && allRows.Count > 0)
                    {
                        // 使用第一行作为列名并处理重复列名
                        List<string> columnNames = new List<string>();
                        for (int i = 0; i < Math.Min(allRows[0].Count, maxColumnCount); i++)
                        {
                            string columnName = allRows[0][i];
                            // 确保列名不为空
                            if (string.IsNullOrEmpty(columnName))
                            {
                                columnName = $"列{i + 1}";
                            }
                            columnNames.Add(columnName);
                        }

                        // 处理重复列名
                        List<string> uniqueColumnNames = MakeUniqueColumnNames(columnNames);
                        // 添加去重后的列名
                        for (int i = 0; i < uniqueColumnNames.Count; i++)
                        {
                            dgv.Columns.Add(uniqueColumnNames[i], uniqueColumnNames[i]);
                        }

                        // 添加剩余行作为数据
                        for (int i = 1; i < allRows.Count; i++)
                        {
                            // 确保数组长度一致
                            var rowData = allRows[i];
                            if (rowData.Count < maxColumnCount)
                            {
                                rowData.AddRange(Enumerable.Repeat(string.Empty, maxColumnCount - rowData.Count));
                            }
                            dgv.Rows.Add(rowData.ToArray());
                        }
                    }
                    else if (!fistRowAsColumns && allRows.Count > 0)
                    {
                        // 自动生成列名
                        for (int i = 0; i < maxColumnCount; i++)
                        {
                            dgv.Columns.Add($"Column{i}", $"Column{i}");
                        }

                        // 添加所有行作为数据
                        foreach (var row in allRows)
                        {
                            // 确保数组长度一致
                            var rowData = row.ToList();
                            if (rowData.Count < maxColumnCount)
                            {
                                rowData.AddRange(Enumerable.Repeat(string.Empty, maxColumnCount - rowData.Count));
                            }
                            dgv.Rows.Add(rowData.ToArray());
                        }
                    }
                    //MessageBox.Show($"Excel文件读取成功，共读取 {allRows.Count} 行数据。", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"读取Excel文件时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 读取XML文件到datagridview
        /// </summary>
        /// <param name="filePath">待读取的文件路径</param>
        /// <param name="removeLeadingSpace">是否移除前导空格</param>
        /// <param name="removeTrailingSpace">是否移除尾部空格</param>
        /// <param name="dgv">datagridview</param>
        public static void ReadXMLFileToDgv(string filePath, bool removeLeadingSpace, bool removeTrailingSpace, DataGridView dgv)
        {
            try
            {
                // 清空 DataGridView
                dgv.Rows.Clear();
                dgv.Columns.Clear();

                // 检查文件是否存在
                if (!File.Exists(filePath))
                {
                    MessageBox.Show("XML文件不存在。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // 读取XML文件到DataSet
                DataSet dataSet = new DataSet();
                dataSet.ReadXml(filePath);
                if (dataSet.Tables.Count == 0)
                {
                    MessageBox.Show("XML文件中没有数据表。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // 使用第一个表的数据
                DataTable dataTable = dataSet.Tables[0];
                if (dataTable.Rows.Count == 0)
                {
                    MessageBox.Show("XML文件中没有数据。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // 创建列
                foreach (DataColumn column in dataTable.Columns)
                {
                    dgv.Columns.Add(column.ColumnName, column.Caption ?? column.ColumnName);
                }

                // 添加数据行
                foreach (DataRow row in dataTable.Rows)
                {
                    object[] cellValues = new object[dataTable.Columns.Count];

                    for (int i = 0; i < dataTable.Columns.Count; i++)
                    {
                        string cellValue = row[i]?.ToString() ?? string.Empty;

                        // 处理空格
                        if (removeLeadingSpace)
                        {
                            cellValue = cellValue.TrimStart();
                        }
                        if (removeTrailingSpace)
                        {
                            cellValue = cellValue.TrimEnd();
                        }

                        cellValues[i] = cellValue;
                    }

                    dgv.Rows.Add(cellValues);
                }

                //MessageBox.Show($"XML文件读取成功，共读取 {dataTable.Rows.Count} 行数据。", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"读取XML文件时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 处理重复列名，通过添加后缀确保列名唯一
        /// </summary>
        /// <param name="columnNames">原始列名列表</param>
        /// <returns>去重后的列名列表</returns>
        private static List<string> MakeUniqueColumnNames(List<string> columnNames)
        {
            List<string> uniqueNames = new List<string>();
            Dictionary<string, int> nameCount = new Dictionary<string, int>();

            foreach (string name in columnNames)
            {
                string uniqueName = name;
                if (nameCount.TryGetValue(name, out int value))
                {
                    // 如果列名已存在，添加序号后缀
                    nameCount[name] = ++value;
                    uniqueName = $"{name}_{value}";
                }
                else
                {
                    // 第一次出现的列名
                    nameCount[name] = 0;
                }
                uniqueNames.Add(uniqueName);
            }
            return uniqueNames;
        }
        #endregion

        #region 其他
        /// <summary>
        /// 获取读取文件的路径信息
        /// </summary>
        /// <returns>若点确定，则返回选择的文件路径；否则返回string.Empty</returns>
        public static string GetReadFilePath()
        {
            string filePath = string.Empty;
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "CSV 文件|*.csv|Excel 文件|*.xlsx|Excel 文件|*.xls|XML 文件|*.xml",
                Title = "选择要读取的文件",
                Multiselect = false,
                FilterIndex = 1
            };
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                filePath = openFileDialog.FileName;
            }
            return filePath;
        }

        /// <summary>
        /// 获取文件保存路径信息
        /// </summary>
        /// <returns>若点确定，则返回选择的保存路径；否则返回string.Empty</returns>
        public static string GetSaveFilePath(string fileName="保存数据")
        {
            string filePath = string.Empty;
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "CSV 文件|*.csv|Excel 文件|*.xlsx|Excel 文件|*.xls|XML 文件|*.xml",
                Title = "选择保存路径和格式",
                FileName = fileName
            };
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                filePath = saveFileDialog.FileName;
            }
            return filePath;
        }

        // 获取Excel文件的sheets - 支持xlsx和xls格式
        public static List<string> GetExcelSheets(string filePath)
        {
            List<string> sheets = new List<string>();
            try
            {
                // 检查文件是否存在
                if (!File.Exists(filePath))
                {
                    MessageBox.Show("Excel文件不存在。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return sheets;
                }

                // 根据文件扩展名确定Excel格式
                string fileExtension = Path.GetExtension(filePath).ToLower();
                using (var file = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    IWorkbook workbook;
                    if (fileExtension == ".xlsx")
                    {
                        workbook = new XSSFWorkbook(file); // Excel 2007+格式
                    }
                    else if (fileExtension == ".xls")
                    {
                        workbook = new HSSFWorkbook(file); // Excel 97-2003格式
                    }
                    else
                    {
                        MessageBox.Show("不支持的Excel文件格式。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return sheets;
                    }

                    // 获取所有工作表名称
                    for (int i = 0; i < workbook.NumberOfSheets; i++)
                    {
                        sheets.Add(workbook.GetSheetName(i));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"读取Excel工作表名称时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return sheets;
        }
        #endregion
    }
}