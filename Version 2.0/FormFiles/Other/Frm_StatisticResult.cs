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
    public partial class Frm_StatisticResult : Form
    {
        public DataGridView sourceDataGridView;

        public Frm_StatisticResult(DataGridView dgv)
        {
            InitializeComponent();
            Dgv_Main.KeyDown += Dgv_Main_KeyDown;
            DgvOperate.ConfigDgv(Dgv_Main);

            sourceDataGridView = DgvOperate.DetectColumnType(dgv);
            StatisticDgv(sourceDataGridView, Dgv_Main);
            Dgv_Main.AllowUserToAddRows = false;
            this.Text = $"{DgvOperate.GetDataGridViewFileName(dgv)} 统计结果";
        }

        private void Frm_StatisticResult_Load(object sender, EventArgs e)
        {

        }

        private void Dgv_Main_KeyDown(object sender, KeyEventArgs e)
        {
            DgvOperate.HandleDataGridViewKeyDown(Dgv_Main, e);
        }

        private static void StatisticDgv(DataGridView sourceDgv, DataGridView targetDgv)
        {
            var statisticsList = CalculateStatistics(sourceDgv);
            // 将统计结果添加到目标DataGridView
            targetDgv.Rows.Clear();
            foreach (var statistic in statisticsList)
            {
                targetDgv.Rows.Add(
                    statistic.ColumnName,
                    statistic.RowCount,
                    Math.Round((decimal)statistic.Sum, 4),
                    Math.Round((decimal)statistic.Average, 4),
                    statistic.Min,
                    statistic.Max,
                    Math.Round((decimal)statistic.StandardDeviation, 4));
            }
        }

        /// <summary>
        /// 计算DataGridView各数值列的统计数据
        /// </summary>
        /// <param name="dataGridView">要统计的DataGridView</param>
        /// <returns>各列统计数据列表</returns>
        private static List<PublicVariable.ColumnStatistics> CalculateStatistics(DataGridView dataGridView)
        {
            var statisticsList = new List<PublicVariable.ColumnStatistics>();
            var rows = dataGridView.Rows.Cast<DataGridViewRow>().Where(r => !r.IsNewRow).ToList();

            foreach (DataGridViewColumn column in dataGridView.Columns)
            {
                // 智能判断列的数据类型
                Type columnType = column.ValueType;

                // 检查列是否为数值类型
                if (DgvOperate.IsNumericType(columnType))
                {
                    var stats = CalculateNumericColumnStats(dataGridView, column.Index);
                    stats.ColumnName = column.HeaderText;
                    statisticsList.Add(stats);
                }
            }
            return statisticsList;
        }

        /// <summary>
        /// 计算数值列的统计数据
        /// </summary>
        /// <param name="dataGridView">DataGridView控件</param>
        /// <param name="columnIndex">列索引</param>
        /// <returns>列统计数据</returns>
        private static PublicVariable.ColumnStatistics CalculateNumericColumnStats(DataGridView dataGridView, int columnIndex)
        {
            var values = new List<double>();
            // 收集所有有效数值
            foreach (DataGridViewRow row in dataGridView.Rows)
            {
                if (row.IsNewRow) continue;
                var cellValue = row.Cells[columnIndex].Value;
                if (cellValue != null && double.TryParse(cellValue.ToString(), out double numericValue))
                {
                    values.Add(numericValue);
                }
            }
            var stats = new PublicVariable.ColumnStatistics { RowCount = values.Count };

            if (values.Count > 0)
            {
                stats.Sum = values.Sum();
                stats.Max = values.Max();
                stats.Min = values.Min();
                stats.Average = values.Average();

                // 计算标准差
                if (values.Count > 1)
                {
                    double variance = values.Select(val => Math.Pow(val - stats.Average.Value, 2)).Average();
                    stats.StandardDeviation = Math.Sqrt(variance);
                }
            }
            return stats;
        }
    }
}
