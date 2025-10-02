using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarbonEmissionOptimizationSystem.Methods
{
    internal class DgvOperate
    {
        public static void ConfigDgv(DataGridView dgv)
        {
            if (dgv == null) return;

            EnableDoubleBuffering(dgv); // 设置双缓冲区
            SetRowColor(dgv, "style1"); // 设置行颜色
            NotSortableColumn(dgv);     // 禁止用户调整列宽
            dgv.AllowUserToResizeRows= false;   // 禁止用户调整行高
            dgv.BackgroundColor = Color.White;  // 设置背景颜色为白色

            // 设置下拉表列类型
            foreach (DataGridViewColumn column in dgv.Columns)
            {
                if (column is DataGridViewComboBoxColumn c)
                {
                    c.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                }
            }

            // 启用剪贴板复制
            dgv.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
            // 允许用户添加行
            dgv.AllowUserToAddRows = true;
            // 允许用户删除行
            dgv.AllowUserToDeleteRows = true;
            // 设置选择模式
            dgv.SelectionMode = DataGridViewSelectionMode.CellSelect;
            // 启用多选
            dgv.MultiSelect = true;
        }

        #region DataGridView基础属性设置
        /// <summary>
        /// 设置DataGridView行颜色
        /// </summary>
        /// <param name="dgv">DataGridView</param>
        /// <param name="colorStyle">颜色风格
        /// style1: 奇数行为white，偶数行为(230, 230, 230)
        /// default: style1
        /// </param>
        public static void SetRowColor(DataGridView dgv, string colorStyle)
        {
            // 设置DatagridView交替颜色
            switch (colorStyle)
            {
                case "style1":
                    dgv.RowsDefaultCellStyle.BackColor = Color.White;
                    dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 247, 250);
                    break;
                default:
                    dgv.RowsDefaultCellStyle.BackColor = Color.White;
                    dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(230, 230, 230);
                    break;
            }

        }

        public static void NotSortableColumn(DataGridView dgv)
        {
            // 禁止每列可以排序
            foreach (DataGridViewColumn column in dgv.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.Programmatic;
            }
        }

        public static void EnableDoubleBuffering(Control control)
        {
            typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(control, true, null);
        }
        #endregion

        #region 推断Datagridview的列数据类型
        /// <summary>
        /// 根据前N行数据，获取每一列的数据类型：分为两类：double、string
        /// </summary>
        /// <param name="dgv">待推断的DataGridView</param>
        /// <param name="checkCount">检查前多少行判断列的数据类型</param>
        /// <param name="checkAllCol">是否检查所有列; true:检查，fals:仅检查数据类型为空的列</param>
        /// <returns>添加字段类型后的DataGridView</returns>
        public static DataGridView DetectColumnType(DataGridView dgv, int checkCount = int.MaxValue, bool checkAllCol = true)
        {
            if (dgv == null || dgv.Columns.Count == 0)
            {
                return dgv;
            }

            // 限制检查的行数不超过DataGridView中的实际行数
            int rowsToCheck = Math.Min(checkCount, dgv.Rows.Count);

            // 遍历每一列
            for (int colIndex = 0; colIndex < dgv.Columns.Count; colIndex++)
            {
                DataGridViewColumn column = dgv.Columns[colIndex];

                // 如果ignore为false，且列已经有ValueType，则跳过
                if (!checkAllCol && column.ValueType != null)
                {
                    continue;
                }

                // 默认数据类型为string
                Type inferredType = typeof(string);

                // 检查前N行数据来推断类型
                bool isDoubleType = true;
                int checkedRowCount = 0;

                for (int rowIndex = 0; rowIndex < rowsToCheck && isDoubleType; rowIndex++)
                {
                    // 跳过新行
                    if (dgv.Rows[rowIndex].IsNewRow)
                    {
                        continue;
                    }

                    var cellValue = dgv.Rows[rowIndex].Cells[colIndex].Value?.ToString();
                    checkedRowCount++;

                    // 如果值为空或空白，跳过这一行
                    if (string.IsNullOrWhiteSpace(cellValue))
                    {
                        continue;
                    }

                    // 尝试解析为double
                    if (!double.TryParse(cellValue, out _))
                    {
                        isDoubleType = false;
                    }
                }

                // 如果所有检查的行都能解析为double，则设置为double类型
                if (isDoubleType && checkedRowCount > 0)
                {
                    inferredType = typeof(double);
                }

                // 设置列的数据类型
                column.ValueType = inferredType;
            }
            return dgv;
        }

        /// <summary>
        /// 智能判断列的数据类型
        /// </summary>
        /// <param name="dataGridView">DataGridView控件</param>
        /// <param name="columnIndex">列索引</param>
        /// <returns>判断出的数据类型</returns>
        public static Type DetectSingleColumnType(DataGridView dataGridView, int columnIndex)
        {
            // 如果ValueType为空，则通过数据内容判断
            var rows = dataGridView.Rows.Cast<DataGridViewRow>().Where(r => !r.IsNewRow).ToList();

            // 统计各种数据类型的匹配数量
            int numericCount = 0;
            int dateTimeCount = 0;
            int booleanCount = 0;
            int totalCount = 0;

            foreach (var row in rows)
            {
                var cellValue = row.Cells[columnIndex].Value?.ToString();
                if (string.IsNullOrEmpty(cellValue)) continue;

                totalCount++;

                // 尝试解析为数值类型
                if (double.TryParse(cellValue, out _))
                {
                    numericCount++;
                }
                // 尝试解析为日期时间类型
                else if (DateTime.TryParse(cellValue, out _))
                {
                    dateTimeCount++;
                }
                // 尝试解析为布尔类型
                else if (bool.TryParse(cellValue, out _) ||
                        cellValue.Equals("是", StringComparison.OrdinalIgnoreCase) ||
                        cellValue.Equals("否", StringComparison.OrdinalIgnoreCase) ||
                        cellValue.Equals("yes", StringComparison.OrdinalIgnoreCase) ||
                        cellValue.Equals("no", StringComparison.OrdinalIgnoreCase))
                {
                    booleanCount++;
                }
            }

            // 根据匹配比例判断类型（如果某种类型匹配超过80%的数据）
            if (totalCount > 0)
            {
                double numericRatio = (double)numericCount / totalCount;
                double dateTimeRatio = (double)dateTimeCount / totalCount;
                double booleanRatio = (double)booleanCount / totalCount;

                if (numericRatio >= 0.8)
                {
                    return typeof(double);
                }
                else if (dateTimeRatio >= 0.8)
                {
                    return typeof(DateTime);
                }
                else if (booleanRatio >= 0.8)
                {
                    return typeof(bool);
                }
            }
            // 默认返回字符串类型
            return typeof(string);
        }

        /// <summary>
        /// 判断类型是否为数值类型
        /// </summary>
        /// <param name="type">要判断的类型</param>
        /// <returns>是否为数值类型</returns>
        public static bool IsNumericType(Type type)
        {
            switch (Type.GetTypeCode(type))
            {
                case TypeCode.Byte:
                case TypeCode.SByte:
                case TypeCode.UInt16:
                case TypeCode.UInt32:
                case TypeCode.UInt64:
                case TypeCode.Int16:
                case TypeCode.Int32:
                case TypeCode.Int64:
                case TypeCode.Decimal:
                case TypeCode.Double:
                case TypeCode.Single:
                    return true;
                default:
                    return false;
            }
        }
        #endregion

        #region 添加\删除行
        /// <summary>
        /// 添加一行数据；判断是否有活动单元格，如果有则在活动单元格下面添加一行，否则在最后一行添加
        /// </summary>
        /// <param name="dgv">Datagridview</param>
        /// <param name="rowData">新建行中要填加的数据，如果为null，则表示不添加数据</param>
        public static void AddRow(DataGridView dgv, List<string> rowData)
        {
            if (dgv == null)
            {
                MessageBox.Show("您未选中数据表，无法添加行！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                int insertIndex = -1;
                // 判断是否有活动单元格
                if (dgv.CurrentCell != null && dgv.CurrentCell.RowIndex >= 0)
                {
                    insertIndex = dgv.CurrentCell.RowIndex + 1;
                }
                else
                {
                    // 如果没有活动单元格，则在最后一行添加
                    // 注意：Rows.Count - 1 是因为最后一行可能是新行（AllowUserToAddRows=true时）
                    insertIndex = dgv.Rows.Count > 0 ? dgv.Rows.Count - 1 : 0;
                    // 如果是空的DataGridView，确保索引为0
                    if (dgv.Rows.Count == 0)
                    {
                        insertIndex = 0;
                    }
                }

                // 确保插入索引有效
                insertIndex = Math.Max(0, Math.Min(insertIndex, dgv.Rows.Count));

                // 添加新行并获取新行的索引
                dgv.Rows.Insert(insertIndex);
                int rowIndex = insertIndex;

                // 如果提供了行数据，则填充数据
                if (rowData != null && rowData.Count > 0)
                {
                    DataGridViewRow newRow = dgv.Rows[rowIndex];
                    // 填充数据，确保不超出列数
                    for (int i = 0; i < Math.Min(rowData.Count, dgv.Columns.Count); i++)
                    {
                        // 检查是否为ComboBox列并验证值的有效性
                        if (dgv.Columns[i] is DataGridViewComboBoxColumn comboBoxColumn)
                        {
                            if (comboBoxColumn.Items.Contains(rowData[i]))
                            {
                                newRow.Cells[i].Value = rowData[i];
                            }
                        }
                        else
                        {
                            newRow.Cells[i].Value = rowData[i];
                        }
                    }
                }
                // 设置新行获得焦点
                dgv.CurrentCell = dgv.Rows[rowIndex].Cells[0];
            }
            catch (Exception ex)
            {
                MessageBox.Show($"添加行时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 删除DataGridView中选中的行
        /// </summary>
        /// <param name="dgv">DataGridView控件</param>
        /// <param name="showConfirmation">是否显示确认对话框</param>
        public static void DeleteSelectedRows(DataGridView dgv, bool showConfirmation = true)
        {
            if (dgv == null)
            {
                MessageBox.Show("您未选中数据表，无法删除行！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (dgv.SelectedRows.Count == 0)
            {
                // 如果没有选中整行，检查是否选中了单元格
                if (dgv.SelectedCells.Count == 0)
                {
                    MessageBox.Show("请先选择要删除的行。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }

            try
            {
                List<DataGridViewRow> rowsToDelete = new List<DataGridViewRow>();

                // 如果选中了整行
                if (dgv.SelectedRows.Count > 0)
                {
                    foreach (DataGridViewRow row in dgv.SelectedRows)
                    {
                        // 跳过新行和只读行
                        if (!row.IsNewRow && !row.ReadOnly)
                        {
                            rowsToDelete.Add(row);
                        }
                    }
                }
                // 如果只选中了单元格
                else if (dgv.SelectedCells.Count > 0)
                {
                    // 获取选中单元格所在的行（去重）
                    HashSet<int> rowIndices = new HashSet<int>();
                    foreach (DataGridViewCell cell in dgv.SelectedCells)
                    {
                        if (!dgv.Rows[cell.RowIndex].IsNewRow && !dgv.Rows[cell.RowIndex].ReadOnly)
                        {
                            rowIndices.Add(cell.RowIndex);
                        }
                    }

                    // 添加到待删除列表
                    foreach (int rowIndex in rowIndices)
                    {
                        rowsToDelete.Add(dgv.Rows[rowIndex]);
                    }
                }

                if (rowsToDelete.Count == 0)
                {
                    MessageBox.Show("没有可删除的行。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // 显示确认对话框
                if (showConfirmation)
                {
                    string message = rowsToDelete.Count == 1 ? "确定要删除选中的行吗？" : $"确定要删除选中的 {rowsToDelete.Count} 行吗？";
                    DialogResult result = MessageBox.Show(message, "确认删除", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.No)
                    {
                        return;
                    }
                }

                // 按行索引降序排列，避免删除过程中索引变化的问题
                var sortedRows = rowsToDelete.OrderByDescending(row => row.Index).ToList();
                // 删除行
                dgv.SuspendLayout();
                try
                {
                    foreach (DataGridViewRow row in sortedRows)
                    {
                        dgv.Rows.RemoveAt(row.Index);
                    }

                    MessageBox.Show($"成功删除 {rowsToDelete.Count} 行。", "删除成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                finally
                {
                    dgv.ResumeLayout();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"删除行时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 删除DataGridView中指定索引的行
        /// </summary>
        /// <param name="dgv">DataGridView控件</param>
        /// <param name="rowIndex">要删除的行索引</param>
        /// <param name="showConfirmation">是否显示确认对话框</param>
        public static void DeleteRow(DataGridView dgv, int rowIndex, bool showConfirmation = true)
        {
            if (dgv == null)
            {
                MessageBox.Show("您未选中数据表，无法删除行！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // 验证行索引
                if (rowIndex < 0 || rowIndex >= dgv.Rows.Count)
                {
                    MessageBox.Show("行索引超出范围。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 检查是否为新行或只读行
                DataGridViewRow row = dgv.Rows[rowIndex];
                if (row.IsNewRow)
                {
                    MessageBox.Show("不能删除新行。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (row.ReadOnly)
                {
                    MessageBox.Show("不能删除只读行。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // 显示确认对话框
                if (showConfirmation)
                {
                    DialogResult result = MessageBox.Show("确定要删除该行吗？", "确认删除", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.No)
                    {
                        return;
                    }
                }

                // 删除行
                dgv.SuspendLayout();
                try
                {
                    dgv.Rows.RemoveAt(rowIndex);
                    MessageBox.Show("行删除成功。", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                finally
                {
                    dgv.ResumeLayout();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"删除行时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 删除DataGridView中所有数据行（保留新行）
        /// </summary>
        /// <param name="dgv">DataGridView控件</param>
        /// <param name="showConfirmation">是否显示确认对话框</param>
        public static void DeleteAllRows(DataGridView dgv, bool showConfirmation = true)
        {
            if (dgv == null)
            {
                MessageBox.Show("您未选中数据表，无法删除行！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show("没有数据可删除。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // 计算可删除的行数（排除新行）
                int deletableRows = dgv.Rows.Cast<DataGridViewRow>().Count(row => !row.IsNewRow && !row.ReadOnly);

                if (deletableRows == 0)
                {
                    MessageBox.Show("没有可删除的行。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // 显示确认对话框
                if (showConfirmation)
                {
                    string message = $"确定要删除所有 {deletableRows} 行数据吗？";
                    DialogResult result = MessageBox.Show(message, "确认删除", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.No)
                    {
                        return;
                    }
                }

                // 删除所有行（除了新行）
                dgv.SuspendLayout();
                try
                {
                    // 从后往前删除，避免索引变化问题
                    for (int i = dgv.Rows.Count - 1; i >= 0; i--)
                    {
                        if (!dgv.Rows[i].IsNewRow && !dgv.Rows[i].ReadOnly)
                        {
                            dgv.Rows.RemoveAt(i);
                        }
                    }
                    MessageBox.Show($"成功删除 {deletableRows} 行数据。", "删除成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                finally
                {
                    dgv.ResumeLayout();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"删除所有行时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region 排序
        /// <summary>
        /// 对未绑定的DataGridView中选中的列进行排序（仅适用于未绑定的DataGridView）
        /// </summary>
        /// <param name="dgv">DataGridView控件</param>
        /// <param name="sortOrder">排序顺序（默认为升序）</param>
        public static void SortSelectedColumn(DataGridView dgv, SortOrder sortOrder = SortOrder.Ascending)
        {
            if (dgv == null)
            {
                MessageBox.Show("您未选中数据表，无法执行排序功能！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (dgv.SelectedCells.Count == 0)
            {
                MessageBox.Show("请先选择要排序的列。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (dgv.DataSource != null)
            {
                MessageBox.Show("此功能仅适用于未绑定的DataGridView。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // 保存当前的选择状态
                var selectedCells = new List<Point>();
                foreach (DataGridViewCell cell in dgv.SelectedCells)
                {
                    selectedCells.Add(new Point(cell.ColumnIndex, cell.RowIndex));
                }

                // 获取选中的列索引
                int columnIndex = GetSelectedColumnIndex(dgv);
                DataGridViewColumn column = dgv.Columns[columnIndex];
                // 检查列是否允许排序
                if (column.SortMode == DataGridViewColumnSortMode.NotSortable)
                {
                    MessageBox.Show($"列 '{column.HeaderText}' 不支持排序。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                // 执行排序
                SortColumn(dgv, columnIndex, sortOrder);
                // 更新排序图标
                UpdateSortGlyph(dgv, column, sortOrder);

                // 清除选中状态
                dgv.ClearSelection();
                // 恢复选择状态
                foreach (var point in selectedCells)
                {
                    dgv.Rows[point.Y].Cells[point.X].Selected = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"排序时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 获取选中单元格所在的列索引
        /// </summary>
        /// <param name="dgv">DataGridView控件</param>
        /// <returns>列索引，如果没有选中则返回-1</returns>
        private static int GetSelectedColumnIndex(DataGridView dgv)
        {
            if (dgv.SelectedCells.Count > 0)
            {
                // 返回第一个选中单元格的列索引
                return dgv.SelectedCells[0].ColumnIndex;
            }
            // 检查是否选中了整列
            if (dgv.SelectedColumns.Count > 0)
            {
                return dgv.SelectedColumns[0].Index;
            }
            return -1;
        }

        /// <summary>
        /// 对 DataGridView 的指定列进行升/降序排序，支持数字、日期和字符串（不依赖数据绑定）
        /// </summary>
        public static void SortColumn(DataGridView dgv, int columnIndex, SortOrder sortOrder)
        {
            var rows = dgv.Rows.Cast<DataGridViewRow>().Where(r => !r.IsNewRow).ToList();

            Type columnType = dgv.Columns[columnIndex].ValueType;
            // 排序逻辑
            rows.Sort((r1, r2) =>
            {
                var val1 = r1.Cells[columnIndex].Value?.ToString();
                var val2 = r2.Cells[columnIndex].Value?.ToString();

                int result;
                if (columnType == typeof(double) && double.TryParse(val1, out double d1) && double.TryParse(val2, out double d2))
                {
                    result = d1.CompareTo(d2);
                }
                else if (columnType == typeof(DateTime) && DateTime.TryParse(val1, out DateTime t1) && DateTime.TryParse(val2, out DateTime t2))
                {
                    result = t1.CompareTo(t2);
                }
                else
                {
                    result = String.Compare(val1, val2);
                }

                return sortOrder == System.Windows.Forms.SortOrder.Ascending ? result : -result;
            });

            dgv.Rows.Clear();
            foreach (var row in rows)
            {
                dgv.Rows.Add(row.Cells.Cast<DataGridViewCell>().Select(c => c.Value).ToArray());
            }
        }

        /// <summary>
        /// 切换选中列的排序顺序
        /// </summary>
        /// <param name="dgv">DataGridView控件</param>
        public static void ToggleSortSelectedColumn(DataGridView dgv)
        {
            if (dgv == null)
            {
                MessageBox.Show("您未选中数据表，无法执行排序功能！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (dgv.SelectedCells.Count == 0)
            {
                MessageBox.Show("请先选择要排序的列。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (dgv.DataSource != null)
            {
                MessageBox.Show("此功能仅适用于未绑定的DataGridView。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int columnIndex = dgv.SelectedCells[0].ColumnIndex;
                DataGridViewColumn column = dgv.Columns[columnIndex];

                if (column.SortMode == DataGridViewColumnSortMode.NotSortable)
                {
                    MessageBox.Show($"列 '{column.HeaderText}' 不支持排序。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // 确定下一个排序顺序
                SortOrder nextSortOrder = SortOrder.Ascending;
                if (column.HeaderCell.SortGlyphDirection == SortOrder.Ascending)
                {
                    nextSortOrder = SortOrder.Descending;
                }
                else
                {
                    nextSortOrder = SortOrder.Ascending;
                }

                // 执行排序
                SortColumn(dgv, columnIndex, nextSortOrder);
                UpdateSortGlyph(dgv, column, nextSortOrder);

                string orderText = nextSortOrder == SortOrder.Ascending ? "升序" : "降序";
                MessageBox.Show($"列 '{column.HeaderText}' 已按{orderText}排序。", "排序完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"排序时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 更新列的排序图标
        /// </summary>
        /// <param name="dgv">DataGridView控件</param>
        /// <param name="column">排序的列</param>
        /// <param name="sortOrder">排序顺序</param>
        private static void UpdateSortGlyph(DataGridView dgv, DataGridViewColumn column, SortOrder sortOrder)
        {
            // 清除其他列的排序图标
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.HeaderCell.SortGlyphDirection = col == column ? sortOrder : SortOrder.None;
            }
        }
        #endregion

        #region 读取DGV数据
        // 判断Datagridview是否为空
        public static bool IsDgvEmpty(DataGridView dgv)
        {
            if (dgv == null)
                return true;

            // 检查除新行外是否有数据行
            return dgv.Rows.Cast<DataGridViewRow>().Count(row => !row.IsNewRow) == 0;
        }

        /// <summary>
        /// 将sourceDgv的数据复制到targetDgv
        /// </summary>
        /// <param name="sourceDgv">源数据</param>
        /// <param name="targetDgv">目标数据</param>
        /// <remarks>
        /// 如果源数据中的列名在目标数据中存在，则将数据拷贝到目标数据中；如果源数据中的列名在目标数据中不存在，则忽略该列
        /// </remarks>
        /// <return>targetDgv</return>
        public static void LoadDgvDataFromDgv(DataGridView sourceDgv, DataGridView targetDgv)
        {
            if (sourceDgv == null || targetDgv == null) { return; }
            targetDgv.Rows.Clear();
            Dictionary<int, List<string>> colItems = new Dictionary<int, List<string>>();

            // 遍历targetDgv的列，如果这个列属于combox类型，则提取combox的选项
            foreach (DataGridViewColumn column in targetDgv.Columns)
            {
                if (column is DataGridViewComboBoxColumn comboBoxColumn)
                {
                    colItems.Add(column.Index, comboBoxColumn.Items.Cast<string>().ToList());
                }
            }
            // 遍历每一行，将sourceDgv添加到targetDgv中
            foreach (DataGridViewRow sourceRow in sourceDgv.Rows)
            {
                int rowIndex = targetDgv.Rows.Add();
                DataGridViewRow targetRow = targetDgv.Rows[rowIndex];

                for (int j = 0; j < sourceDgv.Columns.Count; j++)
                {
                    var cellValue = sourceRow.Cells[j].Value;
                    targetRow.Cells[j].Value = colItems.TryGetValue(j, out List<string>? value)
                        ? (cellValue != null && value.Contains(cellValue) ? cellValue : "")
                        : cellValue;
                }
            }
        }

        /// <summary>
        /// 将Datagridview转为DataTable
        /// </summary>
        /// <param name="dgv">DataGridView</param>
        /// <returns>DataTable</returns>
        public static DataTable ConvertDataGridViewToDataTable(DataGridView dgv)
        {
            DataTable dt = new DataTable();

            // 添加列
            foreach (DataGridViewColumn column in dgv.Columns)
            {
                dt.Columns.Add(column.HeaderText, column.ValueType ?? typeof(string));
            }

            // 添加行
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (!row.IsNewRow) // 跳过新行
                {
                    DataRow dataRow = dt.NewRow();
                    for (int i = 0; i < dgv.Columns.Count; i++)
                    {
                        dataRow[i] = row.Cells[i].Value ?? DBNull.Value;
                    }
                    dt.Rows.Add(dataRow);
                }
            }

            return dt;
        }
        #endregion

        #region 获取活动窗体及相关信息
        public static DataGridView GetFocusedDataGridView(Form activeChildForm, bool showMessage = true)
        {
            if (activeChildForm == null) return null;

            DataGridView focusedDgv = null;
            int focusedCount = 0;

            foreach (var dgv in FindAllDataGridViews(activeChildForm))
            {
                if (dgv.Focused)
                {
                    focusedDgv = dgv;
                    focusedCount++;
                }
            }

            if (focusedCount == 1)
            {
                return focusedDgv;
            }
            else if (focusedCount > 1 && showMessage)
            {
                MessageBox.Show("选择的表单超过1个！");
            }
            else if (focusedCount == 0 && showMessage)
            {
                MessageBox.Show("请选择一个表单！");
            }
            return null;
        }

        public static IEnumerable<DataGridView> FindAllDataGridViews(Control parent)
        {
            if (parent == null) { yield break; }
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is DataGridView dgv)
                    yield return dgv;

                // 递归搜索子容器
                foreach (var child in FindAllDataGridViews(ctrl))
                    yield return child;
            }
        }

        /// <summary>
        /// 获取DataGridView的文件名（基于父控件和窗体名称）
        /// </summary>
        /// <param name="dataGridView">DataGridView控件</param>
        /// <returns>符合Windows命名规则的文件名</returns>
        public static string GetDataGridViewFileName(DataGridView dataGridView)
        {
            if (dataGridView == null)
                return string.Empty;

            try
            {
                string fileName = string.Empty;
                // 获取DataGridView所在窗体的名称
                string formName = GetFormName(dataGridView);
                // 获取父控件名称
                string parentControlName = GetParentControlName(dataGridView);
                // 组合名称
                fileName = !string.IsNullOrEmpty(parentControlName) ? $"{formName}_{parentControlName}" : $"{formName}";
                // 清理文件名，确保符合Windows命名规则
                fileName = SanitizeFileName(fileName);
                return fileName;
            }
            catch (Exception)
            {
                // 如果出现异常，返回默认名称
                return SanitizeFileName("DataGridView_Unknown");
            }
        }

        /// <summary>
        /// 获取DataGridView所在窗体的名称
        /// </summary>
        /// <param name="dataGridView">DataGridView控件</param>
        /// <returns>窗体名称</returns>
        private static string GetFormName(DataGridView dataGridView)
        {
            try
            {
                // 通过FindForm方法获取窗体
                Form form = dataGridView.FindForm();
                if (form != null)
                {
                    return string.IsNullOrEmpty(form.Text) ? form.Name : form.Text;
                }

                // 如果FindForm失败，尝试通过Parent属性向上查找
                Control parent = dataGridView.Parent;
                while (parent != null)
                {
                    if (parent is Form parentForm)
                    {
                        return string.IsNullOrEmpty(parentForm.Text) ? parentForm.Name : parentForm.Text;
                    }
                    parent = parent.Parent;
                }
            }
            catch
            {
                // 忽略异常
            }
            return "UnknownForm";
        }

        /// <summary>
        /// 获取DataGridView的父控件名称
        /// </summary>
        /// <param name="dataGridView">DataGridView控件</param>
        /// <returns>父控件名称，如果没有父控件则返回空字符串</returns>
        private static string GetParentControlName(DataGridView dataGridView)
        {
            try
            {
                // 检查是否有父控件且不是窗体
                if (dataGridView.Parent != null && dataGridView.Parent is not Form)
                {
                    return string.IsNullOrEmpty(dataGridView.Parent.Text) ? dataGridView.Parent.Name : dataGridView.Parent.Text;
                }
            }
            catch
            {
                // 忽略异常
            }
            return string.Empty;
        }

        /// <summary>
        /// 清理文件名，确保符合Windows命名规则
        /// </summary>
        /// <param name="fileName">原始文件名</param>
        /// <returns>清理后的文件名</returns>
        private static string SanitizeFileName(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return "Untitled";

            // Windows不允许的字符
            string invalidChars = new string(Path.GetInvalidFileNameChars());
            string escapedInvalidChars = Regex.Escape(invalidChars);
            string pattern = $"[{escapedInvalidChars}]+";
            // 替换非法字符为下划线
            string sanitized = Regex.Replace(fileName, pattern, "_");
            // 确保文件名不为空
            if (string.IsNullOrEmpty(sanitized))
                sanitized = "Untitled";
            // 限制文件名长度（Windows最大255字符）
            if (sanitized.Length > 200) // 留一些空间给文件扩展名
                sanitized = sanitized.Substring(0, 200);

            // 检查是否是Windows保留名称
            string[] reservedNames = {"CON", "PRN", "AUX", "NUL", "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
                "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9"};
            string upperName = sanitized.ToUpper();
            foreach (string reserved in reservedNames)
            {
                if (upperName == reserved || upperName.StartsWith(reserved + "."))
                {
                    sanitized = "_" + sanitized;
                    break;
                }
            }
            return sanitized;
        }
        #endregion

        #region 复制粘贴功能
        /// <summary>
        /// 复制选中的单元格数据到剪贴板（可选择是否包含列标题）
        /// </summary>
        /// <param name="dataGridView">DataGridView控件</param>
        /// <param name="includeHeaders">是否包含列标题</param>
        public static void CopyToClipboard(DataGridView dataGridView, bool includeHeaders = false)
        {
            if (dataGridView == null || dataGridView.SelectedCells.Count == 0)
            {
                return;
            }

            try
            {
                StringBuilder sb = new StringBuilder();

                // 获取选中的行和列的索引，以便按顺序排列
                var selectedRows = new System.Collections.Generic.SortedSet<int>();
                var selectedCols = new System.Collections.Generic.SortedSet<int>();

                foreach (DataGridViewCell cell in dataGridView.SelectedCells)
                {
                    selectedRows.Add(cell.RowIndex);
                    selectedCols.Add(cell.ColumnIndex);
                }

                bool firstCol = true;
                if (includeHeaders)
                {
                    // 添加列名（仅包含选中的列）
                    foreach (int colIndex in selectedCols)
                    {
                        if (!firstCol)
                        {
                            sb.Append("\t"); // 使用制表符分隔列
                        }
                        sb.Append(dataGridView.Columns[colIndex].HeaderText);
                        firstCol = false;
                    }
                    sb.AppendLine(); // 列名结束后换行
                }

                // 添加选中单元格的数据
                foreach (int rowIndex in selectedRows)
                {
                    firstCol = true;
                    foreach (int colIndex in selectedCols)
                    {
                        DataGridViewCell cell = dataGridView.Rows[rowIndex].Cells[colIndex];
                        if (!firstCol)
                        {
                            sb.Append("\t");
                        }
                        // 处理单元格值为 null 的情况
                        sb.Append(cell.Value?.ToString() ?? "");
                        firstCol = false;
                    }
                    sb.AppendLine();
                }

                // 将构建的字符串复制到剪贴板
                Clipboard.SetText(sb.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"复制数据时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 从剪贴板粘贴数据到DataGridView
        /// </summary>
        /// <param name="dataGridView">DataGridView控件</param>
        /// <param name="startRow">开始行索引</param>
        /// <param name="startCol">开始列索引</param>
        public static void PasteFromClipboard(DataGridView dataGridView, int startRow = -1, int startCol = -1)
        {
            if (dataGridView == null)
            {
                return;
            }

            try
            {
                // 检查剪贴板是否有数据
                if (!Clipboard.ContainsText())
                {
                    return;
                }

                // 获取剪贴板中的文本数据
                string clipboardText = Clipboard.GetText();
                if (string.IsNullOrEmpty(clipboardText))
                {
                    return;
                }

                // 解析剪贴板数据
                string[][] clipboardData = ParseClipboardData(clipboardText);
                // 获取选中区域的信息
                List<int> rowIndexList = new List<int>();
                List<int> colIndexList = new List<int>();
                foreach (DataGridViewCell cell in dataGridView.SelectedCells)
                {
                    rowIndexList.Add(cell.RowIndex);
                    colIndexList.Add(cell.ColumnIndex);
                }
                // 如果用户只复制了一条数据，但是选中了多个区域，则将数据填充到所有选中的区域中
                if (clipboardData != null && clipboardData.Sum(row => row.Length) == 1)
                {
                    string[][] tempClipboardData = new string[rowIndexList.Max() - rowIndexList.Min() + 1][];
                    string value = clipboardData[0][0];
                    // 判断用户选中了多少行、多少列
                    for(int i = 0; i < (rowIndexList.Max() - rowIndexList.Min() + 1); i++)
                    {
                        tempClipboardData[i] = new string[colIndexList.Max() - colIndexList.Min() + 1];
                        for(int j = 0; j< (colIndexList.Max() - colIndexList.Min() + 1); j++)
                        {
                            tempClipboardData[i][j] = value;
                        }
                    }
                    clipboardData = tempClipboardData;
                }

                // 确定起始位置
                int targetRow = startRow >= 0 ? startRow : rowIndexList.Min();
                int targetCol = startCol >= 0 ? startCol : colIndexList.Min();

                // 确保起始位置有效
                targetRow = Math.Max(0, Math.Min(targetRow, dataGridView.Rows.Count - 1));
                targetCol = Math.Max(0, Math.Min(targetCol, dataGridView.Columns.Count - 1));

                // 粘贴数据
                PasteDataToGrid(dataGridView, clipboardData, targetRow, targetCol);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"粘贴数据时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 解析剪贴板中的数据
        /// </summary>
        /// <param name="clipboardText">剪贴板文本</param>
        /// <returns>二维字符串数组</returns>
        private static string[][] ParseClipboardData(string clipboardText)
        {
            // 按行分割
            string[] lines = clipboardText.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            List<string[]> result = new List<string[]>();
            foreach (string line in lines)
            {
                // 按制表符分割（Excel等程序通常使用制表符分隔列）
                string[] cells = line.Split('\t');
                result.Add(cells);
            }

            return result.ToArray();
        }

        /// <summary>
        /// 将数据粘贴到DataGridView
        /// </summary>
        /// <param name="dataGridView">DataGridView控件</param>
        /// <param name="data">要粘贴的数据</param>
        /// <param name="startRow">起始行</param>
        /// <param name="startCol">起始列</param>
        private static void PasteDataToGrid(DataGridView dataGridView, string[][] data, int startRow, int startCol)
        {
            if (data == null || data.Length == 0) { return; }
            dataGridView.SuspendLayout();

            try
            {
                for (int i = 0; i < data.Length; i++)
                {
                    int rowIndex = startRow + i;

                    // 如果行不存在，添加新行
                    while (rowIndex >= dataGridView.Rows.Count - 1) // -1 是因为最后一行可能是新行
                    {
                        if (dataGridView.AllowUserToAddRows)
                        {
                            dataGridView.Rows.Add();
                        }
                        else
                        {
                            break;
                        }
                    }

                    // 确保行索引有效
                    if (rowIndex >= dataGridView.Rows.Count || dataGridView.Rows[rowIndex].IsNewRow)
                    {
                        continue;
                    }

                    for (int j = 0; j < data[i].Length; j++)
                    {
                        int colIndex = startCol + j;
                        // 确保列索引有效
                        if (colIndex >= dataGridView.Columns.Count)
                            continue;
                        // 检查列是否可编辑
                        if (dataGridView.Columns[colIndex].ReadOnly)
                            continue;
                        // 判断单元格是否为comboBox
                        if (dataGridView.Rows[rowIndex].Cells[colIndex] is DataGridViewComboBoxCell cell)
                        {
                            if (cell.Items.Contains(data[i][j]))
                            {
                                dataGridView.Rows[rowIndex].Cells[colIndex].Value = data[i][j];
                            }
                        }
                        else if (dataGridView.Rows[rowIndex].Cells[colIndex] is DataGridViewTextBoxCell textBoxCell)
                        {
                            textBoxCell.Value = data[i][j];
                        }
                    }
                }

                // 选中粘贴的区域
                SelectPastedArea(dataGridView, startRow, startCol, data.Length, data.Max(row => row.Length));
            }
            finally
            {
                dataGridView.ResumeLayout();
            }
        }

        /// <summary>
        /// 选中粘贴的区域
        /// </summary>
        /// <param name="dataGridView">DataGridView控件</param>
        /// <param name="startRow">起始行</param>
        /// <param name="startCol">起始列</param>
        /// <param name="rowCount">行数</param>
        /// <param name="colCount">列数</param>
        private static void SelectPastedArea(DataGridView dataGridView, int startRow, int startCol, int rowCount, int colCount)
        {
            try
            {
                int endRow = Math.Min(startRow + rowCount - 1, dataGridView.Rows.Count - 1);
                int endCol = Math.Min(startCol + colCount - 1, dataGridView.Columns.Count - 1);

                if (endRow >= startRow && endCol >= startCol)
                {
                    dataGridView.ClearSelection();
                    for (int i = startRow; i <= endRow; i++)
                    {
                        for (int j = startCol; j <= endCol; j++)
                        {
                            if (i < dataGridView.Rows.Count && j < dataGridView.Columns.Count)
                            {
                                dataGridView[j, i].Selected = true;
                            }
                        }
                    }
                }
            }
            catch
            {
                // 忽略选择错误
            }
        }

        /// <summary>
        /// 剪切选中的单元格数据到剪贴板
        /// </summary>
        /// <param name="dataGridView">DataGridView控件</param>
        public static void CutToClipboard(DataGridView dataGridView)
        {
            if (dataGridView == null || dataGridView.SelectedCells.Count == 0)
            {
                return;
            }

            try
            {
                // 先复制数据
                CopyToClipboard(dataGridView);
                // 然后清空选中的单元格
                foreach (DataGridViewCell cell in dataGridView.SelectedCells)
                {
                    if (!cell.ReadOnly && !dataGridView.Rows[cell.RowIndex].IsNewRow)
                    {
                        cell.Value = null;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"剪切数据时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 删除选中的单元格数据
        /// </summary>
        /// <param name="dataGridView">DataGridView控件</param>
        public static void DeleteSelectedCells(DataGridView dataGridView)
        {
            if (dataGridView == null || dataGridView.SelectedCells.Count == 0)
            {
                return;
            }

            try
            {
                foreach (DataGridViewCell cell in dataGridView.SelectedCells)
                {
                    if (!cell.ReadOnly && !dataGridView.Rows[cell.RowIndex].IsNewRow)
                    {
                        cell.Value = null;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"删除数据时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region 快捷键处理
        /// <summary>
        /// 处理DataGridView的键盘快捷键
        /// </summary>
        /// <param name="dataGridView">DataGridView控件</param>
        /// <param name="e">键盘事件参数</param>
        public static void HandleDataGridViewKeyDown(DataGridView dataGridView, KeyEventArgs e)
        {
            if (dataGridView == null)
                return;
            // Ctrl+C 复制
            if (e.Control && e.KeyCode == Keys.C)
            {
                CopyToClipboard(dataGridView);
                e.Handled = true;
            }
            // Ctrl+V 粘贴
            else if (e.Control && e.KeyCode == Keys.V)
            {
                PasteFromClipboard(dataGridView);
                e.Handled = true;
            }
            // Ctrl+X 剪切
            else if (e.Control && e.KeyCode == Keys.X)
            {
                CutToClipboard(dataGridView);
                e.Handled = true;
            }
            // Delete 删除
            else if (e.KeyCode == Keys.Delete)
            {
                DeleteSelectedCells(dataGridView);
                e.Handled = true;
            }
        }
        #endregion
    }
}