using CarbonEmissionOptimizationSystem.Methods;
using Microsoft.VisualBasic.FileIO;
using ScottPlot;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarbonEmissionOptimizationSystem
{
    public partial class Frm_CarbonEmissionVisualization : Form
    {
        
        public Frm_CarbonEmissionVisualization()
        {
            InitializeComponent();
            DgvOperate.ConfigDgv(Dgv_fwq);
            DgvOperate.ConfigDgv(Dgv_sfz);
            DgvOperate.ConfigDgv(Dgv_glzx);
        }

        private void Frm_SceneSettings_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "CSV文件 (*.csv)|*.csv|所有文件 (*.*)|*.*";
                openFileDialog.Title = "选择CSV文件";
                openFileDialog.Multiselect = false; // 暂不支持多文件导入

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // 使用 TextFieldParser 解析CSV（支持带引号的字段）
                        using (TextFieldParser parser = new TextFieldParser(openFileDialog.FileName, Encoding.UTF8))
                        {
                            parser.TextFieldType = FieldType.Delimited;
                            parser.SetDelimiters(","); // 逗号分隔
                            parser.HasFieldsEnclosedInQuotes = true; // 处理带引号的字段（如 "a,b" 会被视为一个字段）

                            // 读取CSV表头
                            string[] headers = parser.ReadFields();
                            if (headers == null || headers.Length == 0)
                            {
                                MessageBox.Show("CSV文件格式错误，未找到表头！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            // 清空表格原有数据和列
                            Dgv_fwq.Rows.Clear();
                            Dgv_fwq.Columns.Clear();

                            // 为表格添加列（使用CSV表头作为列名）
                            foreach (string header in headers)
                            {
                                Dgv_fwq.Columns.Add(header, header);
                            }

                            // 逐行读取CSV数据并填充到表格
                            while (!parser.EndOfData)
                            {
                                string[] fields = parser.ReadFields();
                                if (fields != null && fields.Length > 0)
                                {
                                    DataGridViewRow row = new DataGridViewRow();
                                    row.CreateCells(Dgv_fwq); // 创建与列数匹配的空单元格

                                    // 填充单元格数据
                                    for (int i = 0; i < fields.Length; i++)
                                    {
                                        if (i < row.Cells.Count)
                                        {
                                            row.Cells[i].Value = fields[i];
                                        }
                                    }

                                    Dgv_fwq.Rows.Add(row);
                                }
                            }

                            MessageBox.Show("CSV文件导入成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"导入失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // 创建一个列表来存储所有设施类型
            List<string> allValues = new List<string>();
            // 遍历所有行获取值
            foreach (DataGridViewRow row in Dgv_glzx.Rows)
            {
                // 检查行是否是新行或空行
                if (!row.IsNewRow && row.Cells["设施类型"].Value != null)
                {
                    string value = row.Cells["设施类型"].Value.ToString();
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        allValues.Add(value);
                    }
                }
            }
            allValues = allValues.Distinct().ToList();

            // 创建一个新字典，键为设施类型，值为排放量
            Dictionary<string, double> facilityDict = new Dictionary<string, double>();
            foreach (string facilityType in allValues)
            {
                facilityDict.Add(facilityType, 0);
            }
            foreach (string facilityType in allValues)
            {
                foreach (DataGridViewRow row in Dgv_glzx.Rows)
                {
                    if (row.Cells["设施类型"].Value == facilityType)
                    {
                        facilityDict[facilityType] += Convert.ToDouble(row.Cells["排放量"].Value);
                    }
                }
            }

            // 准备数据
            string[] xLabels = facilityDict.Keys.ToArray();
            double[] yValues = facilityDict.Values.ToArray();
            double[] positions = Enumerable.Range(0, xLabels.Length).Select(x => (double)x).ToArray();

            // 检查是否有数据
            if (xLabels.Length == 0 || yValues.Length == 0)
            {
                MessageBox.Show("没有可用的数据来绘制图表", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 绘制柱状图
            var barPlot = this.formsPlotfwq.Plot.Add.Bars(yValues);
            barPlot.Color = Colors.Silver;

            // 设置横轴刻度标签（均匀分布）
            var ticks = positions.Zip(xLabels, (pos, label) => new Tick(pos, label)).ToArray();
            this.formsPlotfwq.Plot.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks);

            // 自动设置中文字体
            this.formsPlotfwq.Plot.Font.Automatic();

            // 设置图表标题和坐标轴标签
            this.formsPlotfwq.Plot.Title("设施类型 vs 碳排放量", size: 16);
            this.formsPlotfwq.Plot.Axes.Bottom.Label.Text = "设施类型";
            this.formsPlotfwq.Plot.Axes.Left.Label.Text = "碳排放量";

            // 设置坐标轴范围
            double yMax = yValues.Length > 0 ? yValues.Max() * 1.1 : 10; // 处理空数据情况，默认设为10
            this.formsPlotfwq.Plot.Axes.SetLimits(
                bottom: 0,                        // 纵轴从0开始
                top: yMax                         // 自动计算的最大值或有默认值
            );

            // 刷新图表
            this.formsPlotfwq.Refresh();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "CSV文件 (*.csv)|*.csv|所有文件 (*.*)|*.*";
                openFileDialog.Title = "选择CSV文件";
                openFileDialog.Multiselect = false; // 暂不支持多文件导入

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // 使用 TextFieldParser 解析CSV（支持带引号的字段）
                        using (TextFieldParser parser = new TextFieldParser(openFileDialog.FileName, Encoding.UTF8))
                        {
                            parser.TextFieldType = FieldType.Delimited;
                            parser.SetDelimiters(","); // 逗号分隔
                            parser.HasFieldsEnclosedInQuotes = true; // 处理带引号的字段（如 "a,b" 会被视为一个字段）

                            // 读取CSV表头
                            string[] headers = parser.ReadFields();
                            if (headers == null || headers.Length == 0)
                            {
                                MessageBox.Show("CSV文件格式错误，未找到表头！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            // 清空表格原有数据和列
                            Dgv_sfz.Rows.Clear();
                            Dgv_sfz.Columns.Clear();

                            // 为表格添加列（使用CSV表头作为列名）
                            foreach (string header in headers)
                            {
                                Dgv_sfz.Columns.Add(header, header);
                            }

                            // 逐行读取CSV数据并填充到表格
                            while (!parser.EndOfData)
                            {
                                string[] fields = parser.ReadFields();
                                if (fields != null && fields.Length > 0)
                                {
                                    DataGridViewRow row = new DataGridViewRow();
                                    row.CreateCells(Dgv_sfz); // 创建与列数匹配的空单元格

                                    // 填充单元格数据
                                    for (int i = 0; i < fields.Length; i++)
                                    {
                                        if (i < row.Cells.Count)
                                        {
                                            row.Cells[i].Value = fields[i];
                                        }
                                    }

                                    Dgv_sfz.Rows.Add(row);
                                }
                            }

                            MessageBox.Show("CSV文件导入成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"导入失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            // 创建一个列表来存储所有设施类型
            List<string> allValues = new List<string>();
            // 遍历所有行获取值
            foreach (DataGridViewRow row in Dgv_sfz.Rows)
            {
                // 检查行是否是新行或空行
                if (!row.IsNewRow && row.Cells["设施类型"].Value != null)
                {
                    string value = row.Cells["设施类型"].Value.ToString();
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        allValues.Add(value);
                    }
                }
            }
            allValues = allValues.Distinct().ToList();

            // 创建一个新字典，键为设施类型，值为排放量
            Dictionary<string, double> facilityDict = new Dictionary<string, double>();
            foreach (string facilityType in allValues)
            {
                facilityDict.Add(facilityType, 0);
            }
            foreach (string facilityType in allValues)
            {
                foreach (DataGridViewRow row in Dgv_sfz.Rows)
                {
                    if (row.Cells["设施类型"].Value == facilityType)
                    {
                        facilityDict[facilityType] += Convert.ToDouble(row.Cells["排放量"].Value);
                    }
                }
            }

            // 准备数据
            string[] xLabels = facilityDict.Keys.ToArray();
            double[] yValues = facilityDict.Values.ToArray();
            double[] positions = Enumerable.Range(0, xLabels.Length).Select(x => (double)x).ToArray();

            // 检查是否有数据
            if (xLabels.Length == 0 || yValues.Length == 0)
            {
                MessageBox.Show("没有可用的数据来绘制图表", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 绘制柱状图
            var barPlot = this.formsPlotsfz.Plot.Add.Bars(yValues);
            barPlot.Color = Colors.Silver;

            // 设置横轴刻度标签（均匀分布）
            var ticks = positions.Zip(xLabels, (pos, label) => new Tick(pos, label)).ToArray();
            this.formsPlotsfz.Plot.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks);

            // 自动设置中文字体
            this.formsPlotsfz.Plot.Font.Automatic();

            // 设置图表标题和坐标轴标签
            this.formsPlotsfz.Plot.Title("设施类型 vs 碳排放量", size: 16);
            this.formsPlotsfz.Plot.Axes.Bottom.Label.Text = "设施类型";
            this.formsPlotsfz.Plot.Axes.Left.Label.Text = "碳排放量";

            // 设置坐标轴范围
            double yMax = yValues.Length > 0 ? yValues.Max() * 1.1 : 10; // 处理空数据情况，默认设为10
            this.formsPlotsfz.Plot.Axes.SetLimits(
                bottom: 0,                        // 纵轴从0开始
                top: yMax                         // 自动计算的最大值或有默认值
            );

            // 刷新图表
            this.formsPlotsfz.Refresh();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "CSV文件 (*.csv)|*.csv|所有文件 (*.*)|*.*";
                openFileDialog.Title = "选择CSV文件";
                openFileDialog.Multiselect = false; // 暂不支持多文件导入

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // 使用 TextFieldParser 解析CSV（支持带引号的字段）
                        using (TextFieldParser parser = new TextFieldParser(openFileDialog.FileName, Encoding.UTF8))
                        {
                            parser.TextFieldType = FieldType.Delimited;
                            parser.SetDelimiters(","); // 逗号分隔
                            parser.HasFieldsEnclosedInQuotes = true; // 处理带引号的字段（如 "a,b" 会被视为一个字段）

                            // 读取CSV表头
                            string[] headers = parser.ReadFields();
                            if (headers == null || headers.Length == 0)
                            {
                                MessageBox.Show("CSV文件格式错误，未找到表头！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            // 清空表格原有数据和列
                            Dgv_glzx.Rows.Clear();
                            Dgv_glzx.Columns.Clear();

                            // 为表格添加列（使用CSV表头作为列名）
                            foreach (string header in headers)
                            {
                                Dgv_glzx.Columns.Add(header, header);
                            }

                            // 逐行读取CSV数据并填充到表格
                            while (!parser.EndOfData)
                            {
                                string[] fields = parser.ReadFields();
                                if (fields != null && fields.Length > 0)
                                {
                                    DataGridViewRow row = new DataGridViewRow();
                                    row.CreateCells(Dgv_glzx); // 创建与列数匹配的空单元格

                                    // 填充单元格数据
                                    for (int i = 0; i < fields.Length; i++)
                                    {
                                        if (i < row.Cells.Count)
                                        {
                                            row.Cells[i].Value = fields[i];
                                        }
                                    }

                                    Dgv_glzx.Rows.Add(row);
                                }
                            }

                            MessageBox.Show("CSV文件导入成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"导入失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            // 创建一个列表来存储所有设施类型
            List<string> allValues = new List<string>();
            // 遍历所有行获取值
            foreach (DataGridViewRow row in Dgv_glzx.Rows)
            {
                // 检查行是否是新行或空行
                if (!row.IsNewRow && row.Cells["设施类型"].Value != null)
                {
                    string value = row.Cells["设施类型"].Value.ToString();
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        allValues.Add(value);
                    }
                }
            }
            allValues = allValues.Distinct().ToList();

            // 创建一个新字典，键为设施类型，值为排放量
            Dictionary<string, double> facilityDict = new Dictionary<string, double>();
            foreach (string facilityType in allValues)
            {
                facilityDict.Add(facilityType, 0);
            }
            foreach (string facilityType in allValues)
            {
                foreach (DataGridViewRow row in Dgv_glzx.Rows)
                {
                    if (row.Cells["设施类型"].Value == facilityType)
                    {
                        facilityDict[facilityType] += Convert.ToDouble(row.Cells["排放量"].Value);
                    }
                }
            }

            // 准备数据
            string[] xLabels = facilityDict.Keys.ToArray();
            double[] yValues = facilityDict.Values.ToArray();
            double[] positions = Enumerable.Range(0, xLabels.Length).Select(x => (double)x).ToArray();

            // 检查是否有数据
            if (xLabels.Length == 0 || yValues.Length == 0)
            {
                MessageBox.Show("没有可用的数据来绘制图表", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 绘制柱状图
            var barPlot = this.formsPlotglzx.Plot.Add.Bars(yValues);
            barPlot.Color = Colors.Silver;

            // 设置横轴刻度标签（均匀分布）
            var ticks = positions.Zip(xLabels, (pos, label) => new Tick(pos, label)).ToArray();
            this.formsPlotglzx.Plot.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks);

            // 自动设置中文字体
            this.formsPlotglzx.Plot.Font.Automatic();

            // 设置图表标题和坐标轴标签
            this.formsPlotglzx.Plot.Title("设施类型 vs 碳排放量", size: 16);
            this.formsPlotglzx.Plot.Axes.Bottom.Label.Text = "设施类型";
            this.formsPlotglzx.Plot.Axes.Left.Label.Text = "碳排放量";

            // 设置坐标轴范围
            double yMax = yValues.Length > 0 ? yValues.Max() * 1.1 : 10; // 处理空数据情况，默认设为10
            this.formsPlotglzx.Plot.Axes.SetLimits(
                bottom: 0,                        // 纵轴从0开始
                top: yMax                         // 自动计算的最大值或有默认值
            );

            // 刷新图表
            this.formsPlotglzx.Refresh();
        }
    }
}
