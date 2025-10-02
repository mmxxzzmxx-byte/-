using CarbonEmissionOptimizationSystem.Methods;
using ScottPlot;
using System.Data;
using static CarbonEmissionOptimizationSystem.Methods.MyPlot;

namespace CarbonEmissionOptimizationSystem
{
    public partial class Frm_Plot : Form
    {
        private DataGridView sourceDataGridView;
        private List<MyPlot.IChartDrawer> chartDrawers;

        public Frm_Plot(DataGridView sourceDgv)
        {
            InitializeComponent();
            sourceDataGridView = DgvOperate.DetectColumnType(sourceDgv);
            this.Text = $"{DgvOperate.GetDataGridViewFileName(sourceDgv)} 可视化";
        }

        private void Frm_Plot_Load(object sender, EventArgs e)
        {
            InitializeChartDrawers();   // 初始化图表绘制器
            InitializeFplot();          // 初始化FPlot，设置字体大小等
            LoadChartTypes();           // 加载图表类型
            LoadData();

            // 初始化标签类型
            Cmb_LabelType.Items.Clear();
            Cmb_LabelType.Items.AddRange(new string[] { "不显示", "值", "百分比", "名称", "名称(值)", "名称(百分比)" });

            // 初始化旋转角度
            double start = 0;
            double stop = 360;
            double step = 60;
            Cmb_RotateXaxisLabel.Items.Clear();
            Cmb_RotateXaxisLabel.Items.AddRange(Enumerable.Range(0, (int)((stop - start) / step) + 1).Select(i => $"{start + (i * step)}").ToArray());
            Cmb_RotateXaxisLabel.SelectedIndex = 0;
            Cmb_RotateYaxisLabel.Items.Clear();
            Cmb_RotateYaxisLabel.Items.AddRange(Enumerable.Range(0, (int)((stop - start) / step) + 1).Select(i => $"{start + (i * step)}").ToArray());
            Cmb_RotateYaxisLabel.SelectedIndex = 0;

            // 加载下拉框选项
            Cmb_PlotType.SelectedIndex = 0;
            Cmb_LabelType.SelectedIndex = 1;
            Cmb_Class.SelectedIndex = Cmb_Class.Items.Count - 1;
        }

        private void Cmb_RotateXaxisLabel_Leave(object sender, EventArgs e)
        {
            string text = Cmb_RotateXaxisLabel.Text;
            if (int.TryParse(Cmb_RotateXaxisLabel.Text, out int value))
            {
                if (value > 360)
                {
                    MessageBox.Show("数值不能超过360！", "系统提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Cmb_RotateXaxisLabel.SelectedIndex = -1;
                }
                else if (value < 0)
                {
                    MessageBox.Show("数值不能小于0！", "系统提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Cmb_RotateXaxisLabel.SelectedIndex = 0;
                }
            }
            else
            {
                MessageBox.Show("请输入整数！", "系统提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Cmb_RotateXaxisLabel.Text = text;
            }
        }

        private void Cmb_RotateYaxisLabel_DragLeave(object sender, EventArgs e)
        {
            string text = Cmb_RotateYaxisLabel.Text;
            if (int.TryParse(Cmb_RotateYaxisLabel.Text, out int value))
            {
                if (value > 360)
                {
                    MessageBox.Show("数值不能超过360！", "系统提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Cmb_RotateYaxisLabel.SelectedIndex = -1;
                }
                else if (value < 0)
                {
                    MessageBox.Show("数值不能小于0！", "系统提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Cmb_RotateYaxisLabel.SelectedIndex = 0;
                }
            }
            else
            {
                MessageBox.Show("请输入整数！", "系统提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Cmb_RotateYaxisLabel.Text = text;
            }
        }

        private void Cmb_PlotType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (chartDrawers != null && (Cmb_PlotType.Text == "环状图" || Cmb_PlotType.Text == "柱状图"))
            {
                Cmb_LabelType.Enabled = false;
            }
            else
            {
                Cmb_LabelType.Enabled = true;
            }
        }

        private void Btn_CreatFig_Click(object sender, EventArgs e)
        {
            if (!ValidateComboBoxSelection(Cmb_PlotType, "绘图类型") || !ValidateComboBoxSelection(Cmb_XAxes, "X轴字段") || !ValidateComboBoxSelection(Cmb_YAxes, "Y轴字段"))
            {
                return;
            }

            InitializeFplot();          // 初始化FPlot，设置字体大小等

            // 获取数据
            DataTable dt = DgvOperate.ConvertDataGridViewToDataTable(sourceDataGridView);
            string xAxes = Cmb_XAxes.Text;
            string yAxes = Cmb_YAxes.Text;
            var xData = dt.AsEnumerable().Select(r => r[xAxes]);
            var yData = Cmb_YAxes.Text == "计数" ? dt.AsEnumerable().Select(r => 1.0) : dt.AsEnumerable().Select(r => Convert.ToDouble(r[yAxes]));
            var cData = string.IsNullOrEmpty(Cmb_Class.Text) ? null : dt.AsEnumerable().Select(r => r[Cmb_Class.Text]);

            // 获取数据字典，key为标签，value为统计结果{sum:0, count:0}
            Dictionary<string, double> mergedData = new Dictionary<string, double>();
            // 合并数据的通用方法
            for (int i = 0; i < xData.Count(); i++)
            {
                // 根据是否有分类数据确定key
                string key = cData != null ? $"{cData.ElementAt(i)}-{xData.ElementAt(i)}" : xData.ElementAt(i).ToString();
                double yValue = yData.ElementAt(i);

                // 更新或添加数据
                if (mergedData.ContainsKey(key))
                {
                    mergedData[key] += yValue;
                }
                else
                {
                    mergedData.Add(key, yValue);
                }
            }

            // 设置标签
            Dictionary<string, string> mergedDataLabel = new Dictionary<string, string>();
            foreach (string key in mergedData.Keys)
            {
                switch (Cmb_LabelType.Text)
                {
                    case "不显示":
                        mergedDataLabel.Add(key, "");
                        break;
                    case "值":
                        mergedDataLabel.Add(key, mergedData[key].ToString());
                        break;
                    case "百分比":
                        mergedDataLabel.Add(key, $"{Math.Round(mergedData[key] / mergedData.Values.Sum() * 100, 2)}%");
                        break;
                    case "名称":
                        mergedDataLabel.Add(key, key);
                        break;
                    case "名称(值)":
                        mergedDataLabel.Add(key, $"{key}({mergedData[key]})");
                        break;
                    case "名称(百分比)":
                        mergedDataLabel.Add(key, $"{key}({Math.Round(mergedData[key] / mergedData.Values.Sum() * 100, 2)}%)");
                        break;
                    default:
                        mergedDataLabel.Add(key, "");
                        break;
                }
            }

            // 获取选中的图表绘制器并绘制图表
            IChartDrawer selectedDrawer = chartDrawers[Cmb_PlotType.SelectedIndex];
            DrawChart(selectedDrawer, mergedData, mergedDataLabel);
        }

        private static bool ValidateComboBoxSelection(ComboBox comboBox, string itemName)
        {
            if (comboBox.SelectedIndex == -1)
            {
                MessageBox.Show($"请选择{itemName}！");
                return false;
            }
            return true;
        }

        #region 绘图模块
        private void LoadChartTypes()
        {
            Cmb_PlotType.Items.Clear();
            foreach (var drawer in chartDrawers)
            {
                Cmb_PlotType.Items.Add(drawer.ChartTypeName);
            }
            if (Cmb_PlotType.Items.Count > 0)
            {
                Cmb_PlotType.SelectedIndex = 0;
            }
        }

        private void LoadData()
        {
            // 加载数据
            if (sourceDataGridView.Rows.Count == 0)
            {
                MessageBox.Show("无数据，无法生成图表！");
                return;
            }

            // 判断dt中每列的数据类型，如果可以转换为double，则将其转为double，并将列名添加到Y轴中
            foreach (DataGridViewColumn column in sourceDataGridView.Columns)
            {
                if (DgvOperate.IsNumericType(column.ValueType))
                {
                    Cmb_YAxes.Items.Add(column.HeaderText);
                }
                Cmb_XAxes.Items.Add(column.HeaderText);
                Cmb_Class.Items.Add(column.HeaderText);
            }
            Cmb_YAxes.Items.Add("计数");
            Cmb_Class.Items.Add(string.Empty);
        }

        private void InitializeFplot()
        {
            Fplot_Main.Reset();
            // 设置绘图区域的属性
            Fplot_Main.Plot.XLabel("X轴", 16);
            Fplot_Main.Plot.YLabel("Y轴", 16);
            Fplot_Main.Plot.Axes.Bottom.TickLabelStyle.FontSize = 16;
            Fplot_Main.Plot.Axes.Left.TickLabelStyle.FontSize = 16;
            Fplot_Main.Plot.Font.Automatic();
            Fplot_Main.Refresh();
        }

        private void InitializeChartDrawers()
        {
            chartDrawers = new List<IChartDrawer>
            {
                // 添加新图表类型时，只需在这里添加新的绘制器实例
                new PieChartDrawer(),
                new DonutChartDrawer(),
                new BarChartDrawer(),
                new LineChartDrawer(),
                new ScatterPlotDrawer(),           // 添加基本散点图
                new AdvancedScatterPlotDrawer()    // 添加高级散点图
            };
        }

        // 创建一个通用的图表绘制方法
        private void DrawChart(IChartDrawer chartDrawer, Dictionary<string, double> data, Dictionary<string, string> labels)
        {
            IPalette palette = new ScottPlot.Palettes.Category20();
            chartDrawer.DrawChart(Fplot_Main, data, labels, palette);

            // 确保坐标轴可见（除非是饼图等特殊图表）
            if (!(chartDrawer is PieChartDrawer || chartDrawer is DonutChartDrawer))
            {
                Fplot_Main.Plot.Axes.Frame(true);  // 确保坐标轴框架可见
                Fplot_Main.Plot.ShowGrid();        // 显示网格线
            }

            Fplot_Main.Plot.Font.Set("微软雅黑");
            Fplot_Main.Plot.Title(chartDrawer.ChartTypeName);
            Fplot_Main.Plot.Axes.Bottom.TickLabelStyle.FontSize = 22;
            Fplot_Main.Plot.Axes.Left.TickLabelStyle.FontSize = 22;

            // 应用旋转角度设置
            if (int.TryParse(Cmb_RotateXaxisLabel.Text, out int xRotation))
            {
                Fplot_Main.Plot.Axes.Bottom.TickLabelStyle.Rotation = xRotation;
                AdjustXAxisLabelAlignment(xRotation);
            }
            if (int.TryParse(Cmb_RotateYaxisLabel.Text, out int yRotation))
            {
                Fplot_Main.Plot.Axes.Left.TickLabelStyle.Rotation = yRotation;
                AdjustYAxisLabelAlignment(yRotation);
            }

            Fplot_Main.Plot.Font.Automatic();
            Fplot_Main.Refresh();
        }

        // 调整X轴标签对齐方式
        private void AdjustXAxisLabelAlignment(int rotation)
        {
            var labelStyle = Fplot_Main.Plot.Axes.Bottom.TickLabelStyle;

            // 根据旋转角度设置合适的对齐方式
            if (rotation == 0 || rotation == 360)
            {
                labelStyle.Alignment = Alignment.UpperCenter;
            }
            else if (rotation > 0 && rotation < 180)
            {
                labelStyle.Alignment = Alignment.MiddleLeft;
            }
            else if (rotation == 180)
            {
                labelStyle.Alignment = Alignment.LowerCenter;
            }
            else if (rotation > 180 && rotation <= 360)
            {
                labelStyle.Alignment = Alignment.MiddleRight;
            }
            else
            {
                labelStyle.Alignment = Alignment.MiddleLeft;
            }
        }

        // 调整Y轴标签对齐方式
        private void AdjustYAxisLabelAlignment(int rotation)
        {
            var labelStyle = Fplot_Main.Plot.Axes.Left.TickLabelStyle;

            // 根据旋转角度设置合适的对齐方式
            if (rotation == 0 || rotation == 360)
            {
                labelStyle.Alignment = Alignment.MiddleRight;
            }
            else if (rotation > 0 && rotation <= 90)
            {
                labelStyle.Alignment = Alignment.MiddleRight;
            }
            else if (rotation > 90 && rotation <= 180)
            {
                labelStyle.Alignment = Alignment.MiddleLeft;
            }
            else if (rotation > 180 && rotation <= 270)
            {
                labelStyle.Alignment = Alignment.MiddleLeft;
            }
            else if (rotation > 270 && rotation < 360)
            {
                labelStyle.Alignment = Alignment.MiddleRight;
            }
            else
            {
                labelStyle.Alignment = Alignment.MiddleRight;
            }
        }
        #endregion
    }
}