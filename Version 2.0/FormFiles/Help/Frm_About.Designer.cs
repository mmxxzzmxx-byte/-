namespace CarbonEmissionOptimizationSystem
{
    partial class Frm_About
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Rtb_Main = new RichTextBox();
            SuspendLayout();
            // 
            // Rtb_Main
            // 
            Rtb_Main.BorderStyle = BorderStyle.None;
            Rtb_Main.BulletIndent = 5;
            Rtb_Main.Location = new Point(12, 12);
            Rtb_Main.Name = "Rtb_Main";
            Rtb_Main.Size = new Size(819, 446);
            Rtb_Main.TabIndex = 0;
            Rtb_Main.Text = "软件名称：高速公路管理服务设施碳排放计算\n版本：1.0\n版权所有：©️ 北京交通大学\n\n开发环境：Visual Studio 17.0\n编程语言：C#\n推荐CPU：Inter Core i3-4330 及以上\n推荐分辨率：1360 * 768 及以上\n推荐内存：1 GB 及以上\n推荐系统：Windows 7/8/10/11 （64位）";
            // 
            // Frm_About
            // 
            AutoScaleDimensions = new SizeF(14F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(616, 470);
            Controls.Add(Rtb_Main);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "Frm_About";
            Text = "关于软件";
            Load += Frm_About_Load;
            ResumeLayout(false);
        }

        #endregion

        private RichTextBox Rtb_Main;
    }
}