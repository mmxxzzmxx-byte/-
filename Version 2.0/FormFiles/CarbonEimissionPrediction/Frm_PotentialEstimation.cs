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
    public partial class Frm_PotentialEstimation : Form
    {
        public Frm_PotentialEstimation()
        {
            InitializeComponent();
            DgvOperate.ConfigDgv(dataGridView1);
            DgvOperate.ConfigDgv(dataGridView2);

            // 设置 dataGridView1 的列
            dataGridView1.Columns.Add("具体场景", "具体场景");
            dataGridView1.Columns.Add("私家车", "私家车(kg/人·km)");
            dataGridView1.Columns.Add("公交车", "公交车(kg/人·km)");
            dataGridView1.Columns.Add("出租车", "出租车(kg/人·km)");
            dataGridView1.Columns.Add("地铁", "地铁(kg/人·km)");
            // 添加示例数据
            dataGridView1.Rows.Add("场景一", "0.2139", "0.0333", "0.0349", "0.2334");
            dataGridView1.Rows.Add("场景二", "0.2103", "0.0299", "0.0349", "0.2315");
            dataGridView1.Rows.Add("场景三", "0.2079", "0.0297", "0.0349", "0.2239");
            dataGridView1.Rows.Add("场景四", "0.2139", "0.0333", "0.0349", "0.2334");

            // 点击按钮后的操作
            // 设置 dataGridView2 的列
            dataGridView2.Columns.Clear();
            dataGridView2.Columns.Add("场景", "场景");
            dataGridView2.Columns.Add("交通效能", "交通效能(亿人次·公里/年)");
            dataGridView2.Columns.Add("碳排放量", "碳排放量(万吨/年)");
            dataGridView2.Columns.Add("个人效用", "个人效用(亿元/年)");
            // 添加示例数据
            dataGridView2.Rows.Add("规划年", "65.05", "1086.96", "1569.08");
            dataGridView2.Rows.Add("场景一", "66.98", "963.31", "1177.37");
            dataGridView2.Rows.Add("场景二", "69.05", "822.41", "1122.67");
            dataGridView2.Rows.Add("场景三", "73.90", "663.52", "1077.78");
            dataGridView2.Rows.Add("场景四", "62.24", "1887.74", "1569.08");
            // 生成直方图
            GenerateCharts();
        }

        private void btncalculate_Click(object sender, EventArgs e)
        {

        }
        private void GenerateCharts()
        {
            //// 交通效能直方图
            //SetupChart(chartTrafficEfficiency, "交通效能", "交通效能(亿人次·公里/年)", System.Drawing.Color.Blue,
            //    new[] {("规划年", 65.05),("场景一", 66.98), ("场景二", 69.05) , ("场景三", 73.90), ("场景四", 62.24) }
            //);

            //// 碳排放量直方图
            //SetupChart(chartCarbonEmission, "碳排放量", "碳排放量(万吨/年)", System.Drawing.Color.Red,
            //    new[] { ("规划年", 1086.96) , ("场景一", 963.3) , ("场景二", 822.41) , ("场景三", 663.52) , ("场景四", 1887.74) }
            //);

            //// 个人效用直方图
            //SetupChart(chartPersonalUtility, "个人效用", "个人效用(亿元/年)", System.Drawing.Color.Green,
            //     new[] { ("规划年", 1569.08) , ("场景一", 1177.37) , ("场景二", 1122.67) , ("场景三", 1077.78) , ("场景四", 1569.08) }
            //);

        }

        private void Frm_PotentialEstimation_Load(object sender, EventArgs e)
        {

        }
        //    private void SetupChart(Chart chart, string chartTitle, string yAxisTitle, System.Drawing.Color seriesColor, (string x, double y)[] dataPoints)
        //    {
        //        chart.Series.Clear();
        //        chart.Titles.Clear();
        //        chart.Legends.Clear();

        //        // 设置图表标题
        //        chart.Titles.Add(chartTitle);

        //        // 设置纵坐标标题
        //        chart.ChartAreas[0].AxisY.Title = yAxisTitle;

        //        // 设置图例位置
        //        Legend legend = new Legend
        //        {
        //            Docking = Docking.Top,
        //            Alignment = StringAlignment.Near,
        //            IsDockedInsideChartArea = false
        //        };
        //        chart.Legends.Add(legend);

        //        // 设置图表区域大小（放大图表）
        //        chart.ChartAreas[0].Position = new ElementPosition(10, 30, 80, 60);

        //        // 添加数据系列并设置颜色
        //        Series series = chart.Series.Add(chartTitle);
        //        series.ChartType = SeriesChartType.Column;
        //        series.Color = seriesColor;

        //        // 添加数据点
        //        foreach (var point in dataPoints)
        //        {
        //            series.Points.AddXY(point.x, point.y);
        //        }
        //    }
    }
}
