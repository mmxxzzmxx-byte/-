using ScottPlot;
using ScottPlot.WinForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarbonEmissionOptimizationSystem.Methods
{
    internal class MyPlot
    {
        // 添加一个新的接口用于图表绘制
        public interface IChartDrawer
        {
            void DrawChart(FormsPlot plot, Dictionary<string, double> data, Dictionary<string, string> labels, IPalette palette);
            string ChartTypeName { get; }
            bool SupportsLabels { get; }
        }

        // 饼图绘制类
        public class PieChartDrawer : IChartDrawer
        {
            public string ChartTypeName => "饼状图";
            public bool SupportsLabels => true;

            public void DrawChart(FormsPlot plot, Dictionary<string, double> data, Dictionary<string, string> labels, IPalette palette)
            {
                plot.Plot.Clear();

                List<PieSlice> slices = new List<PieSlice>();
                int count = 0;
                foreach (string key in data.Keys)
                {
                    slices.Add(new PieSlice()
                    {
                        Value = data[key],
                        Label = labels[key],
                        LegendText = key,
                        FillColor = palette.GetColor(count++)
                    });
                }

                var pie = plot.Plot.Add.Pie(slices);

                // 设置字体大小
                foreach (var item in slices)
                {
                    item.LabelStyle.FontSize = 20;
                }

                plot.Plot.Axes.Frameless();
                plot.Plot.HideGrid();
                plot.Plot.ShowLegend();
                plot.Plot.Legend.FontSize = 18;
                plot.Plot.Axes.AutoScale();
                plot.Refresh();
            }
        }

        // 环状图绘制类
        public class DonutChartDrawer : IChartDrawer
        {
            public string ChartTypeName => "环状图";
            public bool SupportsLabels => true;

            public void DrawChart(FormsPlot plot, Dictionary<string, double> data, Dictionary<string, string> labels, IPalette palette)
            {
                plot.Plot.Clear();

                List<PieSlice> slices = new List<PieSlice>();
                int count = 0;
                foreach (string key in data.Keys)
                {
                    slices.Add(new PieSlice()
                    {
                        Value = data[key],
                        Label = labels[key],
                        LegendText = key,
                        FillColor = palette.GetColor(count++)
                    });
                }

                var pie = plot.Plot.Add.Pie(slices);

                // 设置字体大小
                foreach (var item in slices)
                {
                    item.LabelStyle.FontSize = 20;
                }

                pie.DonutFraction = 0.5;
                plot.Plot.Axes.Frameless();
                plot.Plot.HideGrid();
                plot.Plot.ShowLegend();
                plot.Plot.Legend.FontSize = 18;
                plot.Plot.Axes.AutoScale();
                plot.Refresh();
            }
        }

        // 柱状图绘制类
        public class BarChartDrawer : IChartDrawer
        {
            public string ChartTypeName => "柱状图";
            public bool SupportsLabels => false;

            public void DrawChart(FormsPlot plot, Dictionary<string, double> data, Dictionary<string, string> labels, IPalette palette)
            {
                plot.Plot.Clear();

                int count = 1;
                Bar[] bars = new Bar[data.Count];
                Tick[] ticks = new Tick[data.Count];

                string[] keys = data.Keys.ToArray();
                for (int i = 0; i < keys.Length; i++)
                {
                    string key = keys[i];
                    count++;
                    ticks[i] = new Tick(count, key);
                    bars[i] = new Bar() { Position = count, Value = data[key] };
                }

                var barPlot = plot.Plot.Add.Bars(bars);
                count = 0;
                foreach (var item in barPlot.Bars)
                {
                    item.Label = item.Value.ToString();
                    item.FillColor = palette.GetColor(count++);
                }

                barPlot.ValueLabelStyle.FontSize = 20;
                plot.Plot.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks);
                plot.Plot.Axes.Bottom.MajorTickStyle.Length = 0;
                plot.Plot.Axes.SetLimitsX(-0.5, ticks.Length + 0.5);
                plot.Plot.Axes.SetLimitsY(0, data.Values.Max() * 1.05);
                plot.Plot.Axes.Margins(bottom: 0);
                plot.Refresh();
            }
        }

        // 高级曲线图绘制类（支持多系列数据）
        public class LineChartDrawer : IChartDrawer
        {
            public string ChartTypeName => "曲线图";
            public bool SupportsLabels => false;

            public void DrawChart(FormsPlot plot, Dictionary<string, double> data, Dictionary<string, string> labels, IPalette palette)
            {
                plot.Plot.Clear();

                // 将字典数据转换为点坐标
                string[] keys = data.Keys.ToArray();
                double[] xs = new double[keys.Length];
                double[] ys = new double[keys.Length];

                // 如果键是数字，直接使用键作为x值；否则使用索引
                for (int i = 0; i < keys.Length; i++)
                {
                    if (double.TryParse(keys[i], out double xValue))
                    {
                        xs[i] = xValue;
                    }
                    else
                    {
                        xs[i] = i;
                    }
                    ys[i] = data[keys[i]];
                }

                // 按x值排序以确保曲线正确显示
                var sortedPoints = xs.Zip(ys, (x, y) => new { X = x, Y = y }).OrderBy(p => p.X).ToArray();
                double[] sortedXs = sortedPoints.Select(p => p.X).ToArray();
                double[] sortedYs = sortedPoints.Select(p => p.Y).ToArray();

                // 添加曲线
                var linePlot = plot.Plot.Add.ScatterLine(sortedXs, sortedYs);
                linePlot.LineWidth = 3;
                linePlot.Color = palette.GetColor(0);
                linePlot.MarkerSize = 5;
                linePlot.MarkerShape = MarkerShape.FilledCircle;

                // 如果键不是数字，设置X轴标签
                bool areKeysNumeric = keys.All(k => double.TryParse(k, out _));
                if (!areKeysNumeric)
                {
                    Tick[] ticks = new Tick[keys.Length];
                    for (int i = 0; i < keys.Length; i++)
                    {
                        ticks[i] = new Tick(sortedXs[i], keys[i]);
                    }
                    plot.Plot.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks);
                    plot.Plot.Axes.Bottom.TickLabelStyle.Rotation = 45;
                }

                // 设置图表样式
                plot.Plot.ShowGrid();
                plot.Plot.Axes.AutoScale();

                plot.Refresh();
            }
        }

        // 散点图绘制类
        public class ScatterPlotDrawer : IChartDrawer
        {
            public string ChartTypeName => "散点图";
            public bool SupportsLabels => false;

            public void DrawChart(FormsPlot plot, Dictionary<string, double> data, Dictionary<string, string> labels, IPalette palette)
            {
                plot.Plot.Clear();

                // 将字典数据转换为点坐标
                string[] keys = data.Keys.ToArray();
                double[] xs = new double[keys.Length];
                double[] ys = new double[keys.Length];

                // 如果键是数字，直接使用键作为x值；否则使用索引
                for (int i = 0; i < keys.Length; i++)
                {
                    if (double.TryParse(keys[i], out double xValue))
                    {
                        xs[i] = xValue;
                    }
                    else
                    {
                        xs[i] = i;
                    }
                    ys[i] = data[keys[i]];
                }

                // 添加散点图
                var scatterPlot = plot.Plot.Add.ScatterPoints(xs, ys);
                scatterPlot.Color = palette.GetColor(0);
                scatterPlot.MarkerSize = 8;
                scatterPlot.MarkerShape = MarkerShape.FilledCircle;

                // 如果键不是数字，设置X轴标签
                bool areKeysNumeric = keys.All(k => double.TryParse(k, out _));
                if (!areKeysNumeric)
                {
                    Tick[] ticks = new Tick[keys.Length];
                    for (int i = 0; i < keys.Length; i++)
                    {
                        ticks[i] = new Tick(xs[i], keys[i]);
                    }
                    plot.Plot.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks);
                    plot.Plot.Axes.Bottom.TickLabelStyle.Rotation = 45;
                }

                // 设置图表样式
                plot.Plot.ShowGrid();
                plot.Plot.Axes.AutoScale();

                plot.Refresh();
            }
        }

        // 高级散点图绘制类（支持根据值大小调整点的大小）
        public class AdvancedScatterPlotDrawer : IChartDrawer
        {
            public string ChartTypeName => "高级散点图";
            public bool SupportsLabels => false;

            public void DrawChart(FormsPlot plot, Dictionary<string, double> data, Dictionary<string, string> labels, IPalette palette)
            {
                plot.Plot.Clear();

                // 将字典数据转换为点坐标
                string[] keys = data.Keys.ToArray();
                double[] xs = new double[keys.Length];
                double[] ys = new double[keys.Length];

                // 如果键是数字，直接使用键作为x值；否则使用索引
                for (int i = 0; i < keys.Length; i++)
                {
                    if (double.TryParse(keys[i], out double xValue))
                    {
                        xs[i] = xValue;
                    }
                    else
                    {
                        xs[i] = i;
                    }
                    ys[i] = data[keys[i]];
                }

                // 计算点大小，基于y值的相对大小
                double minSize = 5;
                double maxSize = 20;
                double minY = ys.Min();
                double maxY = ys.Max();
                double range = maxY - minY;

                double[] pointSizes = new double[ys.Length];
                for (int i = 0; i < ys.Length; i++)
                {
                    if (range == 0)
                        pointSizes[i] = (minSize + maxSize) / 2;
                    else
                        pointSizes[i] = minSize + (ys[i] - minY) / range * (maxSize - minSize);
                }

                // 添加散点图（气泡图效果）
                for (int i = 0; i < xs.Length; i++)
                {
                    var point = plot.Plot.Add.Scatter(xs[i], ys[i]);
                    //point.Color = palette.GetColor(i % palette.Count());  // 循环使用调色板颜色
                    point.MarkerSize = (float)pointSizes[i];
                    point.MarkerShape = MarkerShape.FilledCircle;
                }

                // 如果键不是数字，设置X轴标签
                bool areKeysNumeric = keys.All(k => double.TryParse(k, out _));
                if (!areKeysNumeric)
                {
                    Tick[] ticks = new Tick[keys.Length];
                    for (int i = 0; i < keys.Length; i++)
                    {
                        ticks[i] = new Tick(xs[i], keys[i]);
                    }
                    plot.Plot.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks);
                    plot.Plot.Axes.Bottom.TickLabelStyle.Rotation = 45;
                }

                // 设置图表样式
                plot.Plot.ShowGrid();
                plot.Plot.Axes.AutoScale();

                plot.Refresh();
            }
        }
    }
}
