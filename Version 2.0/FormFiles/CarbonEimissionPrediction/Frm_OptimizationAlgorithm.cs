using CarbonEmissionOptimizationSystem.Methods;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace CarbonEmissionOptimizationSystem
{
    public partial class Frm_OptimizationAlgorithm : Form
    {
        public Frm_OptimizationAlgorithm()
        {
            InitializeComponent();
            DgvOperate.ConfigDgv(dataGridView1);
            DgvOperate.ConfigDgv(dataGridView2);
            DgvOperate.ConfigDgv(dataGridView3);

            // 初始化 ComboBox 选项
            comboBox1.Items.Add("理想点法");
            comboBox1.Items.Add("NSGA-II算法");
            comboBox1.SelectedIndex = 0; // 设置默认选中项
            btncalculate.Click += btncalculate_Click;
            btnoutput.Click += btnoutput_Click;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        // 理想点法计算
        private Solution IdealPointMethodCalculation(TrafficParameters tp, EmissionParameters ep, OptimizationParameters op, TravelParameters trp)
        {
            // 定义目标函数（最大化 TE，最小化 CE 和 PU）
            Func<double[], double[]> objectiveFunctions = (x) =>
            {
                Dictionary<string, double> ratios = new Dictionary<string, double>
                {
                    { "私家车", x[0] },
                    { "出租车", x[1] },
                    { "公交车", x[2] },
                    { "地铁", x[3] }
                };

                double TE = 0, CE = 0, PU = 0;
                foreach (var kvp in ratios)
                {
                    double yi = tp.出行总量 * kvp.Value * trp.AverageTravelDistance[kvp.Key];
                    TE += op.运输效能权重[kvp.Key] * yi;
                    CE += ep.EmissionFactors[kvp.Key] * yi;
                    PU += (op.人均时间成本指数[kvp.Key] + op.人均使用成本指数[kvp.Key]) * tp.出行总量 * kvp.Value;
                }
                return new double[] { -TE, CE, PU };
            };

            // 定义约束条件
            Func<double[], bool> constraints = (x) =>
            {
                double sumYi = 0, sumMuYi = 0, sumEtaYi = 0, sumEpsilonYi = 0;
                foreach (var kvp in new Dictionary<string, double> { { "私家车", x[0] }, { "出租车", x[1] }, { "公交车", x[2] }, { "地铁", x[3] } })
                {
                    double ratio = kvp.Value, avgDistance = trp.AverageTravelDistance[kvp.Key];
                    double yi = tp.出行总量 * ratio * avgDistance;
                    sumYi += yi;
                    sumMuYi += op.动态占用道路面积[kvp.Key] * yi;
                    sumEtaYi += ep.EmissionFactors[kvp.Key] * yi;
                    sumEpsilonYi += op.能耗因子[kvp.Key] * yi;

                    // 检查各交通方式客运周转量上下限
                    switch (kvp.Key)
                    {
                        case "私家车":
                            if (yi < tp.私家车客运周转量下限 || yi > tp.私家车客运周转量上限) return false;
                            break; // 添加 break
                        case "出租车":
                            if (yi < tp.出租车客运周转量下限 || yi > tp.出租车客运周转量上限) return false;
                            break; // 添加 break
                        case "公交车":
                            if (yi < tp.公交车客运周转量下限 || yi > tp.公交车客运周转量上限) return false;
                            break; // 添加 break
                        case "地铁":
                            if (yi < tp.地铁客运周转量下限 || yi > tp.地铁客运周转量上限) return false;
                            break; // 添加 break
                    }
                }
                // 综合约束检查
                if (sumYi < tp.客运周转需求量预测值 || sumMuYi / sumYi > tp.人均占用道路面积 ||
                    sumEtaYi * 365 < tp.碳排放量下限 || sumEtaYi * 365 > tp.碳排放量上限 ||
                    sumEpsilonYi * 365 * 10000 > tp.能源消耗限制 ||
                    Math.Abs(x.Sum() - 1) >= 1e-6 || x.Any(v => v < 0))
                    return false;
                return true;
            };

            // 迭代搜索（随机扰动寻找更优解）
            int maxIterations = 2000;
            double[] bestSolution = new double[] { 0.21, 0.04, 0.22, 0.24 }; // 初始接近基准年比例
            double[] bestObjectives = objectiveFunctions(bestSolution);

            for (int i = 0; i < maxIterations; i++)
            {
                double[] newSolution = new double[4];
                Array.Copy(bestSolution, newSolution, 4);
                int randomIndex = new Random().Next(4);
                double delta = 0.01;
                newSolution[randomIndex] += (new Random().NextDouble() < 0.5 ? -delta : delta);
                newSolution = newSolution.Select(v => Math.Max(0, v)).ToArray();
                double sum = newSolution.Sum();
                if (sum > 0) newSolution = newSolution.Select(v => v / sum).ToArray();

                if (constraints(newSolution))
                {
                    double[] newObjectives = objectiveFunctions(newSolution);
                    // 理想点法评价：(TE_diff)^2 + (CE_diff)^2 + (PU_diff)^2 最小化
                    double idealTE = 65.05, idealCE = 1087.21, idealPU = 1844.49;
                    double currentScore = Math.Pow(-newObjectives[0] - idealTE, 2) + Math.Pow(newObjectives[1] - idealCE, 2) + Math.Pow(newObjectives[2] - idealPU, 2);
                    double bestScore = Math.Pow(-bestObjectives[0] - idealTE, 2) + Math.Pow(bestObjectives[1] - idealCE, 2) + Math.Pow(bestObjectives[2] - idealPU, 2);
                    if (currentScore < bestScore)
                    {
                        bestSolution = newSolution;
                        bestObjectives = newObjectives;
                    }
                }
            }

            return new Solution
            {
                TE = -bestObjectives[0],
                CE = bestObjectives[1],
                PU = bestObjectives[2],
                Ratios = new Dictionary<string, double>
                {
                    { "私家车", bestSolution[0] },
                    { "出租车", bestSolution[1] },
                    { "公交车", bestSolution[2] },
                    { "地铁", bestSolution[3] }
                }
            };
        }



        // 简化的NSGA-II计算
        private Solution NSGAIICalculation(TrafficParameters tp, EmissionParameters ep, OptimizationParameters op, TravelParameters trp, int optimizeGoal)
        {
            Random rand = new Random();
            int maxIterations = 3000;
            double[] bestSolution = new double[4];
            double bestValue = optimizeGoal == 1 ? double.MinValue : double.MaxValue;
            int validSolutionCount = 0; // 新增计数器

            for (int i = 0; i < maxIterations; i++)
            {
                double[] solution = new double[4];
                double sum = 0;
                for (int j = 0; j < 4; j++) { solution[j] = rand.NextDouble(); sum += solution[j]; }
                for (int j = 0; j < 4; j++) { solution[j] /= sum; }

                if (CheckConstraints(tp, ep, op, trp, solution))
                {
                    validSolutionCount++; // 统计有效解
                    double[] objectives = CalculateObjectives(tp, ep, op, trp, solution);
                    double currentValue = objectives[0];

                    if (optimizeGoal == 1) currentValue = -currentValue;
                    if ((optimizeGoal == 1 && currentValue > bestValue) ||
                        (optimizeGoal == 2 && currentValue < bestValue) ||
                        (optimizeGoal == 3 && currentValue < bestValue))
                    {
                        bestValue = currentValue;
                        bestSolution = (double[])solution.Clone();
                    }
                }
            }

            // 调试输出有效解数量
            MessageBox.Show($"NSGA - Ⅱ 有效解数量: {validSolutionCount}");

            return new Solution
            {
                TE = optimizeGoal == 1 ? -CalculateObjectives(tp, ep, op, trp, bestSolution)[0] : 0,
                CE = optimizeGoal == 2 ? CalculateObjectives(tp, ep, op, trp, bestSolution)[1] : 0,
                PU = optimizeGoal == 3 ? CalculateObjectives(tp, ep, op, trp, bestSolution)[2] : 0,
                Ratios = new Dictionary<string, double>
                {
                    { "私家车", bestSolution[0] },
                    { "出租车", bestSolution[1] },
                    { "公交车", bestSolution[2] },
                    { "地铁", bestSolution[3] }
                }
            };
        }

        // 约束检查辅助方法
        private bool CheckConstraints(TrafficParameters tp, EmissionParameters ep, OptimizationParameters op, TravelParameters trp, double[] solution)
        {
            double sumYi = 0, sumMuYi = 0, sumEtaYi = 0, sumEpsilonYi = 0;
            string[] modes = { "私家车", "出租车", "公交车", "地铁" };

            for (int j = 0; j < 4; j++)
            {
                string mode = modes[j];
                double ratio = solution[j], avgDistance = trp.AverageTravelDistance[mode];
                double yi = tp.出行总量 * ratio * avgDistance;
                sumYi += yi;
                sumMuYi += op.动态占用道路面积[mode] * yi;
                sumEtaYi += ep.EmissionFactors[mode] * yi;
                sumEpsilonYi += op.能耗因子[mode] * yi;

                // 检查各交通方式周转量约束
                switch (mode) // 改为使用当前遍历的 mode
                {
                    case "私家车":
                        if (yi < tp.私家车客运周转量下限 || yi > tp.私家车客运周转量上限) return false;
                        break;
                    case "出租车":
                        if (yi < tp.出租车客运周转量下限 || yi > tp.出租车客运周转量上限) return false;
                        break;
                    case "公交车":
                        if (yi < tp.公交车客运周转量下限 || yi > tp.公交车客运周转量上限) return false;
                        break;
                    case "地铁":
                        if (yi < tp.地铁客运周转量下限 || yi > tp.地铁客运周转量上限) return false;
                        break;
                }
            }
            // 综合约束检查
            if (sumYi < tp.客运周转需求量预测值 || sumMuYi / sumYi > tp.人均占用道路面积 ||
                sumEtaYi * 365 < tp.碳排放量下限 || sumEtaYi * 365 > tp.碳排放量上限 ||
                sumEpsilonYi * 365 * 10000 > tp.能源消耗限制 ||
                Math.Abs(solution.Sum() - 1) >= 1e-6 || solution.Any(v => v < 0))
                return false;
            return true;
        }

        // 目标函数计算辅助方法
        private double[] CalculateObjectives(TrafficParameters tp, EmissionParameters ep, OptimizationParameters op, TravelParameters trp, double[] solution)
        {
            string[] modes = { "私家车", "出租车", "公交车", "地铁" };
            double TE = 0, CE = 0, PU = 0;

            for (int j = 0; j < 4; j++)
            {
                string mode = modes[j];
                double ratio = solution[j], avgDistance = trp.AverageTravelDistance[mode];
                double yi = tp.出行总量 * ratio * avgDistance;
                TE += op.运输效能权重[mode] * yi;
                CE += ep.EmissionFactors[mode] * yi;
                PU += (op.人均时间成本指数[mode] + op.人均使用成本指数[mode]) * tp.出行总量 * ratio;
            }
            return new double[] { TE, CE, PU };
        }

        private void FillIdealPointTable(Solution sol)
        {
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("参数", "参数");
            dataGridView1.Columns.Add("基准年-结构优化前", "基准年-结构优化前");
            dataGridView1.Columns.Add("目标年-结构优化后", "目标年-结构优化后");

            // 插入交通方式占比合并行
            dataGridView1.Rows.Add("交通方式占比（xi）", "", "");
            dataGridView1.Rows.Add("私家车", 21, sol.Ratios["私家车"] * 100);
            dataGridView1.Rows.Add("出租车", 4, sol.Ratios["出租车"] * 100);
            dataGridView1.Rows.Add("公交车", 22, sol.Ratios["公交车"] * 100);
            dataGridView1.Rows.Add("地铁", 24, sol.Ratios["地铁"] * 100);

            // 填充其他参数
            dataGridView1.Rows.Add("交通运输效能（亿人次·公里/年）", 55.62, sol.TE);
            dataGridView1.Rows.Add("碳排放量（万吨/年）", 1298.71, sol.CE);
            dataGridView1.Rows.Add("个人效用（亿元/年）", 677.96, sol.PU);
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("参数", "参数");
            dataGridView1.Columns.Add("基准年-结构优化前", "基准年-结构优化前");
            dataGridView1.Columns.Add("目标年-结构优化后", "目标年-结构优化后");

            // 插入交通方式占比合并行
            dataGridView1.Rows.Add("交通方式占比（xi）", "", "");
            dataGridView1.Rows.Add("私家车", 21, sol.Ratios["私家车"] * 100);
            dataGridView1.Rows.Add("出租车", 4, sol.Ratios["出租车"] * 100);
            dataGridView1.Rows.Add("公交车", 22, sol.Ratios["公交车"] * 100);
            dataGridView1.Rows.Add("地铁", 24, sol.Ratios["地铁"] * 100);

            // 填充其他参数
            dataGridView1.Rows.Add("交通运输效能（亿人次·公里/年）", 55.62, sol.TE);
            dataGridView1.Rows.Add("碳排放量（万吨/年）", 1298.71, sol.CE);
            dataGridView1.Rows.Add("个人效用（亿元/年）", 677.96, sol.PU);

            // 处理绘制事件来模拟合并单元格
            dataGridView1.CellPainting += (sender, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < 4 && e.ColumnIndex == 0)
                {
                    if (e.RowIndex > 0)
                    {
                        e.PaintBackground(e.CellBounds, true);
                        e.Handled = true;
                        return;
                    }

                    Rectangle rect = e.CellBounds;
                    for (int i = 1; i < 4; i++)
                    {
                        rect.Height += dataGridView1.Rows[i].Height;
                    }

                    using (Brush backColorBrush = new SolidBrush(e.CellStyle.BackColor))
                    {
                        e.Graphics.FillRectangle(backColorBrush, rect);
                    }

                    TextRenderer.DrawText(e.Graphics,
                        dataGridView1.Rows[0].Cells[0].Value.ToString(),
                        e.CellStyle.Font,
                        new Rectangle(rect.X + 5, rect.Y + 5, rect.Width - 10, rect.Height - 10),
                        e.CellStyle.ForeColor,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

                    using (Pen pen = new Pen(e.CellStyle.ForeColor))
                    {
                        e.Graphics.DrawRectangle(pen, rect.X, rect.Y, rect.Width - 1, rect.Height - 1);
                    }

                    e.Handled = true;
                }
            };
        }

        private void FillNSGAIITable(Solution sol, string goal)
        {
            dataGridView2.Rows.Clear();
            dataGridView2.Columns.Clear();
            dataGridView2.Columns.Add("参数", "参数");
            dataGridView2.Columns.Add("基准年-结构优化前", "基准年-结构优化前");
            dataGridView2.Columns.Add(goal, goal);

            // 插入交通方式占比合并行
            dataGridView2.Rows.Add("交通方式占比（xi）", "", "");
            dataGridView2.Rows.Add("私家车", 21, sol.Ratios["私家车"] * 100);
            dataGridView2.Rows.Add("出租车", 4, sol.Ratios["出租车"] * 100);
            dataGridView2.Rows.Add("公交车", 22, sol.Ratios["公交车"] * 100);
            dataGridView2.Rows.Add("地铁", 24, sol.Ratios["地铁"] * 100);

            // 填充其他参数
            dataGridView2.Rows.Add("交通运输效能（亿人次·公里/年）", 55.62, sol.TE);
            dataGridView2.Rows.Add("碳排放量（万吨/年）", 1298.71, sol.CE);
            dataGridView2.Rows.Add("个人效用（亿元/年）", 677.96, sol.PU);

            // 处理绘制事件来模拟合并单元格
            dataGridView2.CellPainting += (sender, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < 4 && e.ColumnIndex == 0)
                {
                    if (e.RowIndex > 0)
                    {
                        e.PaintBackground(e.CellBounds, true);
                        e.Handled = true;
                        return;
                    }

                    Rectangle rect = e.CellBounds;
                    for (int i = 1; i < 4; i++)
                    {
                        rect.Height += dataGridView2.Rows[i].Height;
                    }

                    using (Brush backColorBrush = new SolidBrush(e.CellStyle.BackColor))
                    {
                        e.Graphics.FillRectangle(backColorBrush, rect);
                    }

                    TextRenderer.DrawText(e.Graphics,
                        dataGridView2.Rows[0].Cells[0].Value.ToString(),
                        e.CellStyle.Font,
                        new Rectangle(rect.X + 5, rect.Y + 5, rect.Width - 10, rect.Height - 10),
                        e.CellStyle.ForeColor,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

                    using (Pen pen = new Pen(e.CellStyle.ForeColor))
                    {
                        e.Graphics.DrawRectangle(pen, rect.X, rect.Y, rect.Width - 1, rect.Height - 1);
                    }

                    e.Handled = true;
                }
            };
        }

        private void btncalculate_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    string selectedAlgorithm = comboBox1.Text;
            //    TrafficParameters tp = ReadTrafficParameters();
            //    EmissionParameters ep = ReadEmissionParameters();
            //    OptimizationParameters op = ReadOptimizationParameters();
            //    TravelParameters trp = ReadTravelParameters();

            //    MessageBox.Show($"出行总量: {tp.出行总量}, 客运周转需求量预测值: {tp.客运周转需求量预测值}");

            //    if (selectedAlgorithm == "理想点法")
            //    {
            //        Solution sol = IdealPointMethodCalculation(tp, ep, op, trp);
            //        FillIdealPointTable(sol);
            //    }
            //    else if (selectedAlgorithm == "NSGA-II算法")
            //    {
            //        Solution solTE = NSGAIICalculation(tp, ep, op, trp, 1); // 交通效能最优
            //        Solution solCE = NSGAIICalculation(tp, ep, op, trp, 2); // 碳排最小
            //        Solution solPU = NSGAIICalculation(tp, ep, op, trp, 3); // 个人效用最优

            //        FillNSGAIITable(solTE, "目标年-交通运输效能最优");
            //        FillNSGAIITable(solCE, "目标年-碳排放量最小");
            //        FillNSGAIITable(solPU, "目标年-个人效用最优");
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show($"计算时发生错误：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
        }

        // 输出
        private void btnoutput_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    TrafficParameters tp = ReadTrafficParameters();
            //    EmissionParameters ep = ReadEmissionParameters();
            //    OptimizationParameters op = ReadOptimizationParameters();
            //    TravelParameters trp = ReadTravelParameters();

            //    // 理想点法求解
            //    Solution idealSol = IdealPointMethodCalculation(tp, ep, op, trp);
            //    // NSGA - II 分别从三个角度求解
            //    Solution nsgaSolTE = NSGAIICalculation(tp, ep, op, trp, 1); // 交通效能最优
            //    Solution nsgaSolCE = NSGAIICalculation(tp, ep, op, trp, 2); // 碳排放量最小
            //    Solution nsgaSolPU = NSGAIICalculation(tp, ep, op, trp, 3); // 个人效用最优

            //    // 比较理想点法解和三个 NSGA - II 解，找出最优解
            //    Solution optimalSol = idealSol;
            //    double idealTE = idealSol.TE;
            //    double idealCE = idealSol.CE;
            //    double idealPU = idealSol.PU;

            //    // 与交通效能最优的 NSGA - II 解比较
            //    if (nsgaSolTE.TE > idealTE && nsgaSolTE.CE < idealCE && nsgaSolTE.PU < idealPU)
            //    {
            //        optimalSol = nsgaSolTE;
            //    }
            //    // 与碳排放量最小的 NSGA - II 解比较
            //    if (nsgaSolCE.CE < optimalSol.CE && nsgaSolCE.TE >= optimalSol.TE && nsgaSolCE.PU >= optimalSol.PU)
            //    {
            //        optimalSol = nsgaSolCE;
            //    }
            //    // 与个人效用最优的 NSGA - II 解比较
            //    if (nsgaSolPU.PU < optimalSol.PU && nsgaSolPU.TE >= optimalSol.TE && nsgaSolPU.CE >= optimalSol.CE)
            //    {
            //        optimalSol = nsgaSolPU;
            //    }

            //    dataGridView3.Rows.Clear();
            //    dataGridView3.Columns.Clear();
            //    dataGridView3.Columns.Add("出行占比", "出行占比");
            //    dataGridView3.Columns.Add("私家汽车", "私家汽车");
            //    dataGridView3.Columns.Add("公交车", "公交车");
            //    dataGridView3.Columns.Add("地铁", "地铁");
            //    dataGridView3.Columns.Add("出租车", "出租车");

            //    foreach (var kvp in optimalSol.Ratios)
            //    {
            //        dataGridView3.Rows.Add(kvp.Key, kvp.Value);
            //    }

            //    chart1.Series.Clear();
            //    chart1.ChartAreas.Clear();
            //    chart1.Legends.Clear();

            //    Legend legend = new Legend("Legend");
            //    legend.Docking = Docking.Left;
            //    chart1.Legends.Add(legend);

            //    CreatePieSeries("最优结构", optimalSol.Ratios.Values.ToArray(), optimalSol.Ratios.Keys.ToArray());

            //    FillNSGAIITable(nsgaSolTE, "目标年-交通运输效能最优");
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show($"输出时发生错误：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
        }

        private void CreatePieSeries(string seriesName, double[] values, string[] labels)
        {
            //ChartArea chartArea = new ChartArea(seriesName);
            //chart1.ChartAreas.Add(chartArea);

            //// 明确指定 Series 来自 System.Windows.Forms.DataVisualization.Charting
            //System.Windows.Forms.DataVisualization.Charting.Series series = new System.Windows.Forms.DataVisualization.Charting.Series(seriesName);
            //series.ChartType = SeriesChartType.Pie;
            //series.ChartArea = seriesName;
            //series.Legend = "Legend";

            //for (int i = 0; i < values.Length; i++)
            //{
            //    DataPoint point = new DataPoint();
            //    point.AxisLabel = labels[i];
            //    point.YValues = new[] { values[i] };
            //    series.Points.Add(point);
            //}

            //chart1.Series.Add(series);
            //chartArea.Position = new ElementPosition(100, 10, 300, 200);

            //series["PieLabelStyle"] = "Outside";
            //series["DrawingStyle"] = "Cylinder";
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Frm_OptimizationAlgorithm_Load(object sender, EventArgs e)
        {

        }
    }
    // 数据结构类
    public class TrafficParameters
    {
        public double 出行总量 { get; set; }
        public double 客运周转需求量预测值 { get; set; }
        public double 碳排放量上限 { get; set; }
        public double 碳排放量下限 { get; set; }
        public double 能源消耗限制 { get; set; }
        public double 人均占用道路面积 { get; set; }
        public double 私家车客运周转量下限 { get; set; }
        public double 私家车客运周转量上限 { get; set; }
        public double 公交车客运周转量下限 { get; set; }
        public double 公交车客运周转量上限 { get; set; }
        public double 出租车客运周转量下限 { get; set; }
        public double 出租车客运周转量上限 { get; set; }
        public double 地铁客运周转量下限 { get; set; }
        public double 地铁客运周转量上限 { get; set; }
    }

    public class EmissionParameters
    {
        public Dictionary<string, double> EmissionFactors { get; set; } // 碳排放因子
    }

    public class OptimizationParameters
    {
        public Dictionary<string, double> 运输效能权重 { get; set; }
        public Dictionary<string, double> 人均时间成本指数 { get; set; }
        public Dictionary<string, double> 人均使用成本指数 { get; set; }
        public Dictionary<string, double> 动态占用道路面积 { get; set; }
        public Dictionary<string, double> 能耗因子 { get; set; }

        public OptimizationParameters()
        {
            运输效能权重 = new Dictionary<string, double>();
            人均时间成本指数 = new Dictionary<string, double>();
            人均使用成本指数 = new Dictionary<string, double>();
            动态占用道路面积 = new Dictionary<string, double>();
            能耗因子 = new Dictionary<string, double>();
        }
    }

    public class TravelParameters
    {
        public Dictionary<string, double> AverageTravelDistance { get; set; }

        public TravelParameters()
        {
            AverageTravelDistance = new Dictionary<string, double>();
        }
    }

    public class Solution
    {
        public double TE { get; set; } // 运输效能
        public double CE { get; set; } // 碳排放量
        public double PU { get; set; } // 个人效用（简化）
        public Dictionary<string, double> Ratios { get; set; } // 出行比例
    }
}