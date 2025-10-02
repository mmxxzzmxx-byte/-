using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace CarbonEmissionOptimizationSystem.Methods
{
    public class PublicVariable
    {
        #region 各种排放因子的保存路径，及加载到的变量
        public static string ElectricityEmissionFactorsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ElectricityEmissionFactors.xml");
        public static Dictionary<string, ElectricityEmissionFactors> ElectricityEmissionFactorsData = new Dictionary<string, ElectricityEmissionFactors>();

        public static string FuelEmissionFactorsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "FuelEmissionFactors.xml");
        public static Dictionary<string, FuelEmissionFactors> FuelEmissionFactorsData = new Dictionary<string, FuelEmissionFactors>();

        public static string CarFuelConsumptionRatePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "CarFuelConsumptionRate.xml");
        public static Dictionary<string, CarFuelConsumptionRate> CarFuelConsumptionRateData = new Dictionary<string, CarFuelConsumptionRate>();

        public static string TruckFuelConsumptionRatePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TruckFuelConsumptionRate.xml");
        public static Dictionary<string, TruckFuelConsumptionRate> TruckFuelConsumptionRateData = new Dictionary<string, TruckFuelConsumptionRate>();

        public static string UnitConversionPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "UnitConversion.xml");
        public static Dictionary<string, UnitConversion> UnitConversionData = new Dictionary<string, UnitConversion>();
        #endregion

        #region 各种界面的实例
        public static Frm_CalManagementCenterCarbonEmission Frm_CalManagementCenterCarbonEmission;
        public static Frm_CalServiceAreaCarbonEmission Frm_CalServiceAreaCarbonEmission;
        public static Frm_CalTollStationCarbonEmission Frm_CalTollStationCarbonEmission;

        public static Frm_ModelDesc Frm_ModelDesc;
        public static Frm_OptimizationAlgorithm Frm_OptimizationAlgorithm;
        public static Frm_PlanningYearParameters Frm_PlanningYearParameters;
        public static Frm_PotentialEstimation Frm_PotentialEstimation;
        public static Frm_SceneSettings Frm_SceneSettings;

        public static Frm_EmissionFactor Frm_EmissionFactor;
        public static Frm_FuelConsumptionRate Frm_FuelConsumptionRate;
        public static Frm_UnitConversion Frm_UnitConversion;

        //public static Frm_AboutBox Frm_AboutBox;
        public static Frm_ModelDescription Frm_ModelDescription;
        public static Frm_About Frm_About;

        public static Frm_CarbonEmissionVisualization Frm_CarbonEmissionVisualization;
        public static Frm_ModifyTable Frm_ModifyTable;
        public static Frm_PivotTable Frm_PivotTable;
        public static Frm_Plot Frm_Plot;
        public static Frm_ReadFile Frm_ReadFile;
        public static Frm_StatisticResult Frm_StatisticResult;
        public static Frm_UserPrivilegeManagement Frm_UserPrivilegeManagement;

        public static Frm_Login Frm_Login;
        #endregion

        // 将用户信息文件保存在软件路径
        public static string UserFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "users.xml");
        public static User CurrentUser = new User();

        public struct ElectricityEmissionFactors
        {
            public string RegionName { get; set; }  // 地区名称
            public double EmissionFactor { get; set; }  //  排放因子
            public string EmissionFactorUnit { get; set; }  // 排放因子单位(tCO2/MWh)

            // 获取列索引
            public static Dictionary<string, int> GetColIndex()
            {
                return new Dictionary<string, int>()
                {
                    {"RegionName", 0},
                    {"EmissionFactor", 1},
                    {"EmissionFactorUnit", 2}
                };
            }
        }
        
        public struct FuelEmissionFactors
        {
            public string FuelType { get; set; }    // 燃料类型
            public string FuelName { get; set; }   // 燃料品种
            public double LowCalorificValue { get; set; } //  低位发热量(GJ/t、GJ/m3)
            public string LowCalorificValueUnit { get; set; }   //  低位发热量单位
            public double CarbonContentPerCalorificValue { get; set; }  //  单位热值含碳量(tC/GJ)
            public double FuelCarbonOxidationRate { get; set; }     //  燃料碳氧化率(%)
            public double EmissionFactor { get; set; }  //  排放因子(tCO2/GJ)

            // 获取列索引
            public static Dictionary<string, int> GetColIndex()
            {
                return new Dictionary<string, int>()
                {
                    {"FuelType", 0},
                    {"FuelName", 1},
                    {"LowCalorificValue", 2},
                    {"LowCalorificValueUnit", 3},
                    {"CarbonContentPerCalorificValue", 4},
                    {"FuelCarbonOxidationRate", 5},
                    {"EmissionFactor", 6}
                };
            }
        }
        public struct CarFuelConsumptionRate
        {
            public string VehicleType { get; set; }    // 车辆类型
            public string EnergyType { get; set; }   // 能源类型
            public double FuelConsumptionPer100km { get; set; } //  百公里能耗(t/100km, m3/100km, kwh/100km)
            public string FuelConsumptionPer100kmUnit { get; set; } //  百公里能耗单位

            // 获取列索引
            public static Dictionary<string, int> GetColIndex()
            {
                return new Dictionary<string, int>()
                {
                    {"VehicleType", 0},
                    {"EnergyType", 1},
                    {"FuelConsumptionPer100km", 2},
                    {"FuelConsumptionPer100kmUnit", 3}
                };
            }
        }

        public struct TruckFuelConsumptionRate
        {
            public string VehicleType { get; set; }    // 车辆类型
            public string EnergyType { get; set; }   // 能源类型
            public double FuelConsumptionPer100km { get; set; } //  百公里能耗(t/100km, m3/100km, kwh/100km)
            public string FuelConsumptionPer100kmUnit { get; set; } //  百公里能耗单位

            // 获取列索引
            public static Dictionary<string, int> GetColIndex()
            {
                return new Dictionary<string, int>()
                {
                    {"VehicleType", 0},
                    {"EnergyType", 1},
                    {"FuelConsumptionPer100km", 2},
                    {"FuelConsumptionPer100kmUnit", 3}
                };
            }
        }

        public struct UnitConversion
        {
            public string InputUnit { get; set; }   // 输入单位
            public string OutputUnit { get; set; }  // 输出单位
            public double Coefficient { get; set; } // 转换系数

            // 获取列索引
            public static Dictionary<string, int> GetColIndex()
            {
                return new Dictionary<string, int>()
                {
                    {"InputUnit", 0},
                    {"OutputUnit", 1},
                    {"Coefficient", 2}
                };
            }
        }

        public struct User
        {
            public string Role { get; set; }    // 角色
            public string UserName { get; set; }    //  用户名
            public string UserPassword { get; set; }    //  密码

            // 获取列索引
            public static Dictionary<string, int> GetColIndex()
            {
                return new Dictionary<string, int>()
                {
                    {"Role", 0},
                    {"UserName", 1},
                    {"UserPassword", 2}
                };
            }
        }

        public struct CategoryItem
        {
            public string Name { get; set; }
            public List<string> SubItems { get; set; }
        }

        public struct ColumnStatistics
        {
            public string ColumnName { get; set; }
            public int RowCount { get; set; }
            public double? Sum { get; set; }
            public double? Max { get; set; }
            public double? Min { get; set; }
            public double? Average { get; set; }
            public double? StandardDeviation { get; set; }
        }

        public enum UserRole
        {
            Administrator,
            NormalUser
        }

        public enum ManagementCenterFacilityType
        {
            管理用房,
            热水供应,
            其他
        }

        public enum ServiceAreaFacilityType
        {
            超市区,
            汽修,
            加油站,
            绿化,
            太阳能光伏板,
            管理用房,
            热水供应,
            其他
        }

        public enum VehicleClass
        {
            客车,
            货车,
            专项作业车,
            其他
        }
    }
}
