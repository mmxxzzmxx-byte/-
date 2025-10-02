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
    public partial class Frm_ModifyTable : Form
    {
        public Frm_ModifyTable()
        {
            InitializeComponent();
            DgvOperate.ConfigDgv(Dgv_Main);
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void Frm_ModifyTable_Load(object sender, EventArgs e)
        {

        }
    }
}
