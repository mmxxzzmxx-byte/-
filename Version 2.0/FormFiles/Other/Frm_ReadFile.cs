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
    public partial class Frm_ReadFile : Form
    {
        public DataGridView? targetDgv;

        public Frm_ReadFile(DataGridView dgv)
        {
            // 注册编码提供程序,不然无法读取GB2312、GBK等编码的文件
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            InitializeComponent();
            DgvOperate.ConfigDgv(Dgv_FieldMatch);
            DgvOperate.ConfigDgv(Dgv_Preview);
            Dgv_Preview.AllowUserToAddRows = false;
            Dgv_Preview.AllowUserToDeleteRows = false;
            Dgv_FieldMatch.AllowUserToAddRows = false;
            Dgv_FieldMatch.AllowUserToDeleteRows = false;

            // 将dgv的列名添加到Dgv_FieldMatch中
            foreach (DataGridViewColumn column in dgv.Columns)
            {
                Dgv_FieldMatch.Rows.Add(column.HeaderText, "");
            }
        }

        private void Frm_ReadFile_Load(object sender, EventArgs e)
        {
            Cmb_FileEncode.Items.Clear();
            // 添加支持的编码格式
            Cmb_FileEncode.Items.Add("UTF-8");
            Cmb_FileEncode.Items.Add("GB2312");
            Cmb_FileEncode.Items.Add("GBK");
            Cmb_FileEncode.Items.Add("GB18030");
            Cmb_FileEncode.Items.Add("ASCII");
            Cmb_FileEncode.SelectedIndex = 0;
            Txt_Separator.Text = ",";
            Txt_Separator.Enabled = false;
            Cmb_FileEncode.Enabled = false;
        }

        #region 按钮事件
        // 获取文件路径，并对Step2的各个控件属性进行设置
        private void Btn_Open_Click(object sender, EventArgs e)
        {
            string filePath = OuterReadOrSaveDataOperate.GetReadFilePath();
            if (filePath != string.Empty)
            {
                Txt_FilePath.Text = filePath;
                string fileExtension = Path.GetExtension(filePath).ToLower();
                switch (fileExtension)
                {
                    case ".csv":
                        {
                            // 配置信息
                            Cmb_Sheets.Enabled = false;
                            Chk_HeaderRow.Enabled = true;
                            Chk_PreviewLinesCount.Enabled = true;
                            Chk_RemoveLeadingSpace.Enabled = true;
                            Chk_RemoveTrailingSpace.Enabled = true;
                            Chk_Separator.Enabled = true;
                            Chk_FileEncode.Enabled = true;
                            break;
                        }
                    case ".xls":
                    case ".xlsx":
                        {
                            // 配置信息
                            Cmb_Sheets.Enabled = true;
                            List<string> sheetNames = OuterReadOrSaveDataOperate.GetExcelSheets(filePath);
                            Cmb_Sheets.DataSource = sheetNames;
                            if (sheetNames != null && sheetNames.Count > 0)
                            {
                                Cmb_Sheets.SelectedIndex = 0;
                            }

                            Chk_HeaderRow.Enabled = true;
                            Chk_PreviewLinesCount.Enabled = true;
                            Chk_RemoveLeadingSpace.Enabled = true;
                            Chk_RemoveTrailingSpace.Enabled = true;
                            Chk_Separator.Enabled = false;
                            Chk_FileEncode.Enabled = false;
                            break;
                        }
                    case ".xml":
                        {
                            // 配置信息
                            Cmb_Sheets.Enabled = false;
                            Chk_HeaderRow.Enabled = false;
                            Chk_PreviewLinesCount.Enabled = false;
                            Chk_RemoveLeadingSpace.Enabled = true;
                            Chk_RemoveTrailingSpace.Enabled = true;
                            Chk_Separator.Enabled = false;
                            Chk_FileEncode.Enabled = false;
                            break;
                        }
                    default:
                        break;
                }
            }

            // 清除已有内容
            Dgv_Preview.Rows.Clear();
            Dgv_Preview.Columns.Clear();
            ClearDgv();
        }

        // 取消
        private void Btn_Cancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // 预览，点击预览后会根据Step1、Step2的设置读取文件，并将columns添加到Step4的第二列中
        private void Btn_Preview_Click(object sender, EventArgs e)
        {
            Dictionary<string, object> pairs = GetParameters();
            string filePath = (string)pairs["FilePath"];
            if (filePath != "")
            {
                // 读取配置参数
                string fileExtension = Path.GetExtension(filePath).ToLower();
                switch (fileExtension)
                {
                    case ".csv":
                        {
                            // 读取csv文件,并将数据导入到Dgv_Preview中
                            OuterReadOrSaveDataOperate.ReadCsvFileToDgv(filePath, (bool)pairs["FirstRowAsColumnNames"], (int)pairs["PreviewRowsCount"], (bool)pairs["RemoveLeadingSpace"], (bool)pairs["RemoveTrailingSpace"], (string)pairs["FileEncoding"], (string)pairs["Separator"], Dgv_Preview);
                            break;
                        }
                    case ".xls":
                    case ".xlsx":
                        {
                            OuterReadOrSaveDataOperate.ReadExcelFileToDgv(filePath, (string)pairs["SheetName"], (bool)pairs["FirstRowAsColumnNames"], (int)pairs["PreviewRowsCount"], (bool)pairs["RemoveLeadingSpace"], (bool)pairs["RemoveTrailingSpace"], Dgv_Preview);
                            break;
                        }
                    case ".xml":
                        {
                            OuterReadOrSaveDataOperate.ReadXMLFileToDgv(filePath, (bool)pairs["RemoveLeadingSpace"], (bool)pairs["RemoveTrailingSpace"], Dgv_Preview);
                            break;
                        }
                    default:
                        MessageBox.Show("不支持的文件格式。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                }
            }

            ClearDgv();
            // 获取Dgv_Preview的列名，然后将其添加到Dgv_FieldMatch的column2(columntype为DatagridviewComboxColumn)的items中
            if (Dgv_FieldMatch.Columns["Column2"] is DataGridViewComboBoxColumn comboBoxColumn)
            {
                comboBoxColumn.Items.Add("");   // 添加空选项
                foreach (DataGridViewColumn column in Dgv_Preview.Columns)
                {
                    comboBoxColumn.Items.Add(column.Name);
                }
            }
            AutomaticMatchField();
        }

        private void Btn_OK_Click(object sender, EventArgs e)
        {
            // 根据设置读取文件数据到dataGridView中
            DataGridView sourceDgv = new DataGridView();
            targetDgv = new DataGridView();

            Dictionary<string, object> pairs = GetParameters();
            pairs["PreviewRowsCount"] = int.MaxValue;
            string filePath = (string)pairs["FilePath"];
            if (filePath != "")
            {
                string fileExtension = Path.GetExtension(filePath).ToLower();
                switch (fileExtension)
                {
                    case ".csv":
                        {
                            // 读取csv文件,并将数据导入到Dgv_Preview中
                            OuterReadOrSaveDataOperate.ReadCsvFileToDgv(filePath, (bool)pairs["FirstRowAsColumnNames"], (int)pairs["PreviewRowsCount"], (bool)pairs["RemoveLeadingSpace"], (bool)pairs["RemoveTrailingSpace"], (string)pairs["FileEncoding"], (string)pairs["Separator"], sourceDgv);
                            break;
                        }
                    case ".xls":
                    case ".xlsx":
                        {
                            OuterReadOrSaveDataOperate.ReadExcelFileToDgv(filePath, (string)pairs["SheetName"], (bool)pairs["FirstRowAsColumnNames"], (int)pairs["PreviewRowsCount"], (bool)pairs["RemoveLeadingSpace"], (bool)pairs["RemoveTrailingSpace"], sourceDgv);
                            break;
                        }
                    case ".xml":
                        {
                            OuterReadOrSaveDataOperate.ReadXMLFileToDgv(filePath, (bool)pairs["RemoveLeadingSpace"], (bool)pairs["RemoveTrailingSpace"], sourceDgv);
                            break;
                        }
                    default:
                        MessageBox.Show("不支持的文件格式。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                }
            }

            // Step 1: 提取映射关系
            Dictionary<string, List<string>> fieldMapping = new Dictionary<string, List<string>>();
            foreach (DataGridViewRow row in Dgv_FieldMatch.Rows)
            {
                if (row.IsNewRow) { continue; }
                string? oldName = row.Cells[1].Value?.ToString();
                string? newName = row.Cells[0].Value?.ToString();
                if (string.IsNullOrEmpty(oldName) || string.IsNullOrEmpty(newName)) { continue;}
                if (!fieldMapping.TryGetValue(oldName, out List<string>? value))
                {
                    fieldMapping[oldName] = new List<string>();
                }
                fieldMapping[oldName].Add(newName);
            }

            // Step 2: 创建新 DataGridView 的列
            HashSet<string> addedColumns = new HashSet<string>();
            foreach (var entry in fieldMapping.Values.SelectMany(v => v))
            {
                if (!addedColumns.Contains(entry))
                {
                    targetDgv.Columns.Add(entry, entry);
                    addedColumns.Add(entry);
                }
            }

            // Step 3: 按行填充数据
            foreach (DataGridViewRow rowA in sourceDgv.Rows)
            {
                // 如果rowA中各个单元格的值都为空，则跳过
                if (rowA.Cells.Cast<DataGridViewCell>().All(cell => cell.Value is null or (object)""))
                {
                    continue;
                }
                if (rowA.IsNewRow) continue;
                int rowIndex = targetDgv.Rows.Add();
                DataGridViewRow rowC = targetDgv.Rows[rowIndex];
                foreach (var kvp in fieldMapping)
                {
                    string oldField = kvp.Key;
                    object value = rowA.Cells[oldField]?.Value;
                    foreach (string newField in kvp.Value)
                    {
                        rowC.Cells[newField].Value = value;
                    }
                }
            }
            targetDgv.AllowUserToAddRows = false;

            // 退出窗体；设置对话框结果为OK
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        #endregion

        private void Chk_Separator_CheckedChanged(object sender, EventArgs e)
        {
            Txt_Separator.Enabled = Chk_Separator.Checked;
        }

        private void Chk_FileEncode_CheckedChanged(object sender, EventArgs e)
        {
            Cmb_FileEncode.Enabled = Chk_FileEncode.Checked;
        }
        
        private void ClearDgv()
        {
            // 清除Dgv_FieldMatch的第二列数据，并将items清空
            foreach (DataGridViewRow row in Dgv_FieldMatch.Rows)
            {
                row.Cells[1].Value = null;
            }
            // 获取Dgv_Preview的列名，然后将其添加到Dgv_FieldMatch的column2(columntype为DatagridviewComboxColumn)的items中
            if (Dgv_FieldMatch.Columns[1] is DataGridViewComboBoxColumn comboBoxColumn)
            {
                comboBoxColumn.Items.Clear();
            }
        }

        private Dictionary<string, object> GetParameters()
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                // 读取配置参数
                { "FilePath", Txt_FilePath.Text.Trim()},
                { "SheetName", Cmb_Sheets.Text},
                { "FirstRowAsColumnNames", Chk_HeaderRow.Enabled && Chk_HeaderRow.Checked },
                { "PreviewRowsCount",  Chk_PreviewLinesCount.Enabled && Chk_PreviewLinesCount.Checked ? 20 : int.MaxValue},
                { "RemoveLeadingSpace", Chk_RemoveLeadingSpace.Enabled && Chk_RemoveLeadingSpace.Checked },
                { "RemoveTrailingSpace", Chk_RemoveTrailingSpace.Enabled && Chk_RemoveTrailingSpace.Checked },
                { "Separator", Chk_Separator.Enabled && Chk_Separator.Checked ? Txt_Separator.Text : "," },
                { "FileEncoding", Chk_FileEncode.Enabled && Chk_FileEncode.Checked ? Cmb_FileEncode.Text : "utf-8" },
            };
            return parameters;
        }
    
        private void AutomaticMatchField()
        {
            // 判断第二列单元格的下拉框元素是否存在与第一列单元格值相同的元素，如果一致则自动选择该元素
            if (Dgv_FieldMatch.Columns[1] is DataGridViewComboBoxColumn comboBoxColumn)
            {
                foreach (DataGridViewRow row in Dgv_FieldMatch.Rows)
                {
                    for (int i = 0; i < comboBoxColumn.Items.Count; i++)
                    {
                        if (row.Cells[0].Value.ToString() == comboBoxColumn.Items[i].ToString())
                        {
                            row.Cells[1].Value = comboBoxColumn.Items[i].ToString();
                            break;
                        }
                    }
                }
            }
        }
    }
}
