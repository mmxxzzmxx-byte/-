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
    public partial class Frm_FuelConsumptionRate : Form
    {
        public Frm_FuelConsumptionRate()
        {
            InitializeComponent();
            Dgv_CarFuelConsumptionRate.KeyDown += Dgv_CarFuelConsumptionRate_KeyDown;
            Dgv_TruckFuelConsumptionRate.KeyDown += Dgv_TruckFuelConsumptionRate_KeyDown;
            DgvOperate.ConfigDgv(Dgv_CarFuelConsumptionRate);
            DgvOperate.ConfigDgv(Dgv_TruckFuelConsumptionRate);
        }

        private void Frm_FuelConsumptionRate_Load(object sender, EventArgs e)
        {
            InnerReadOrSaveDataOperate.LoadEmissionFactors(Dgv_CarFuelConsumptionRate, "CarFuelConsumptionRate");
            InnerReadOrSaveDataOperate.LoadEmissionFactors(Dgv_TruckFuelConsumptionRate, "TruckFuelConsumptionRate");
        }

        #region 统计因子数量
        private void Dgv_CarFuelConsumptionRate_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            tabPage1.Text = $"客车({Dgv_CarFuelConsumptionRate.Rows.Count})";
        }

        private void Dgv_CarFuelConsumptionRate_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            tabPage1.Text = $"客车({Dgv_CarFuelConsumptionRate.Rows.Count})";
        }

        private void Dgv_TruckFuelConsumptionRate_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            tabPage2.Text = $"货车({Dgv_TruckFuelConsumptionRate.Rows.Count})";
        }

        private void Dgv_TruckFuelConsumptionRate_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            tabPage2.Text = $"货车({Dgv_TruckFuelConsumptionRate.Rows.Count})";
        }
        #endregion

        #region 菜单项
        private void Tsm_Reset_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("是否重置？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var sourceCtrl = Cms_DgvCarFuelConsumptionRate.SourceControl;
                if (sourceCtrl.Name == Dgv_CarFuelConsumptionRate.Name)
                {
                    List<string[]> data = new List<string[]>
                    {
                        new string[] { "7座及以下", "汽油", "7.1", ""},
                        new string[] { "7座及以下", "柴油", "8.5", ""},
                        new string[] { "7座及以下", "电力", "13.5", ""},
                        new string[] { "7座及以下", "天然气", "6.9" , "" },

                        new string[] { "大于7座小于15座", "汽油", "11.9", ""},
                        new string[] { "大于7座小于15座", "柴油", "12.1", ""},
                        new string[] { "大于7座小于15座", "电力", "33.1", ""},
                        new string[] { "大于7座小于15座", "天然气", "17.9", ""},

                        new string[] { "大于15座小于30座", "汽油", "16.2", ""},
                        new string[] { "大于15座小于30座", "柴油", "21.9", ""},
                        new string[] { "大于15座小于30座", "电力", "53.9", ""},
                        new string[] { "大于15座小于30座", "天然气", "48.7", ""},

                        new string[] { "30 座以上", "汽油", "20.1", ""},
                        new string[] { "30 座以上", "柴油", "27.2", ""},
                        new string[] { "30 座以上", "电力", "66.9", ""},
                        new string[] { "30 座以上", "天然气", "60.3", "" }
                    };
                    Dgv_CarFuelConsumptionRate.Rows.Clear();
                    foreach (string[] item in data) 
                    {
                        switch (item[1])
                        {
                            case "汽油":
                                item[2] = Math.Round(double.TryParse(item[2], out double value1) ? value1 * 0.00075 : 0, 6).ToString();
                                item[3] = "t/100km";
                                break;
                            case "柴油":
                                item[2] = Math.Round(double.TryParse(item[2], out double value2) ? value2 * 0.00085 : 0, 6).ToString();
                                item[3] = "t/100km";
                                break;
                            case "电力":
                                item[3] = "kwh/100km";
                                break;
                            case "天然气":
                                item[3] = "m3/100km";
                                break;
                            default:
                                break;
                        }
                        Dgv_CarFuelConsumptionRate.Rows.Add(item);
                    }
                }
                else if (sourceCtrl.Name == Dgv_TruckFuelConsumptionRate.Name)
                {
                    
                    List<string[]> data = new List<string[]>
                    {
                        new string[] { "2吨及以下", "汽油", "7.7" , ""},
                        new string[] { "2吨及以下", "柴油", "10.8", ""},
                        new string[] { "2吨及以下", "电力", "22.1", ""},
                        new string[] { "2吨及以下", "天然气", "30.1", ""},

                        new string[] { "大于2吨，小于或等于4吨", "汽油", "14.1", ""},
                        new string[] { "大于2吨，小于或等于4吨", "柴油", "17.9", ""},
                        new string[] { "大于2吨，小于或等于4吨", "电力", "28.5", ""},
                        new string[] { "大于2吨，小于或等于4吨", "天然气", "35.4", ""},

                        new string[] { "大于4吨，小于8吨", "汽油", "21.2", ""},
                        new string[] { "大于4吨，小于8吨", "柴油", "22.9", ""},
                        new string[] { "大于4吨，小于8吨", "电力", "38.5", ""},
                        new string[] { "大于4吨，小于8吨", "天然气", "46.3", ""},

                        new string[] { "大于或等于8吨，小于20吨", "汽油", "25.3", ""},
                        new string[] { "大于或等于8吨，小于20吨", "柴油", "27.6", ""},
                        new string[] { "大于或等于8吨，小于20吨", "电力", "45.8", ""},
                        new string[] { "大于或等于8吨，小于20吨", "天然气", "54.3", ""},

                        new string[] { "20吨以上", "汽油", "30.3", ""},
                        new string[] { "20吨以上", "柴油", "36.1", ""},
                    };

                    Dgv_TruckFuelConsumptionRate.Rows.Clear();
                    foreach (string[] item in data)
                    {
                        switch (item[1])
                        {
                            case "汽油":
                                item[2] = Math.Round(double.TryParse(item[2], out double value1) ? value1 * 0.00075 : 0, 6).ToString();
                                item[3] = "t/100km";
                                break;
                            case "柴油":
                                item[2] = Math.Round(double.TryParse(item[2], out double value2) ? value2 * 0.00085 : 0, 6).ToString();
                                item[3] = "t/100km";
                                break;
                            case "电力":
                                item[3] = "kwh/100km";
                                break;
                            case "天然气":
                                item[3] = "m3/100km";
                                break;
                            default:
                                break;
                        }
                        Dgv_TruckFuelConsumptionRate.Rows.Add(item);
                    }
                }
            }
        }

        private void Tsm_Save_Click(object sender, EventArgs e)
        {
            var sourceCtrl = Cms_DgvCarFuelConsumptionRate.SourceControl;
            if (sourceCtrl.Name == Dgv_CarFuelConsumptionRate.Name)
            {
                InnerReadOrSaveDataOperate.SaveEmissionFactors(Dgv_CarFuelConsumptionRate, "CarFuelConsumptionRate");
            }
            else if (sourceCtrl.Name == Dgv_TruckFuelConsumptionRate.Name)
            {
                InnerReadOrSaveDataOperate.SaveEmissionFactors(Dgv_TruckFuelConsumptionRate, "TruckFuelConsumptionRate");
            }
        }

        private void Tsm_SaveAll_Click(object sender, EventArgs e)
        {
            InnerReadOrSaveDataOperate.SaveEmissionFactors(Dgv_CarFuelConsumptionRate, "CarFuelConsumptionRate");
            InnerReadOrSaveDataOperate.SaveEmissionFactors(Dgv_TruckFuelConsumptionRate, "TruckFuelConsumptionRate");
        }

        private void Tsm_Reload_Click(object sender, EventArgs e)
        {
            var sourceCtrl = Cms_DgvCarFuelConsumptionRate.SourceControl;
            if (sourceCtrl.Name == Dgv_CarFuelConsumptionRate.Name)
            {
                InnerReadOrSaveDataOperate.LoadEmissionFactors(Dgv_CarFuelConsumptionRate, "CarFuelConsumptionRate");
            }
            else if (sourceCtrl.Name == Dgv_TruckFuelConsumptionRate.Name)
            {
                InnerReadOrSaveDataOperate.LoadEmissionFactors(Dgv_TruckFuelConsumptionRate, "TruckFuelConsumptionRate");
            }
        }
        #endregion

        private void Frm_FuelConsumptionRate_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 提示用户是否保存数据
            DialogResult result = MessageBox.Show("是否保存数据？", "提示", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Tsm_SaveAll_Click(sender, e);
            }
            else if (result == DialogResult.No)
            {
                
            }
            else if (result == DialogResult.Cancel)
            {
                e.Cancel = true;
            }
        }

        private void Dgv_CarFuelConsumptionRate_KeyDown(object sender, KeyEventArgs e)
        {
            DgvOperate.HandleDataGridViewKeyDown(Dgv_CarFuelConsumptionRate, e);
        }

        private void Dgv_TruckFuelConsumptionRate_KeyDown(object sender, KeyEventArgs e)
        {
            DgvOperate.HandleDataGridViewKeyDown(Dgv_TruckFuelConsumptionRate, e);
        }
    }
}