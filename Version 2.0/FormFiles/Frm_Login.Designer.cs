namespace CarbonEmissionOptimizationSystem
{
    partial class Frm_Login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Login));
            Cmb_Role = new ComboBox();
            Txt_UserName = new TextBox();
            Txt_Password = new TextBox();
            label1 = new Label();
            label2 = new Label();
            Btn_Login = new Button();
            Btn_Register = new Button();
            label3 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // Cmb_Role
            // 
            Cmb_Role.DropDownStyle = ComboBoxStyle.DropDownList;
            Cmb_Role.FormattingEnabled = true;
            Cmb_Role.Location = new Point(240, 115);
            Cmb_Role.Margin = new Padding(4);
            Cmb_Role.Name = "Cmb_Role";
            Cmb_Role.Size = new Size(379, 49);
            Cmb_Role.TabIndex = 0;
            // 
            // Txt_UserName
            // 
            Txt_UserName.Location = new Point(240, 193);
            Txt_UserName.Margin = new Padding(4);
            Txt_UserName.Name = "Txt_UserName";
            Txt_UserName.Size = new Size(379, 48);
            Txt_UserName.TabIndex = 1;
            // 
            // Txt_Password
            // 
            Txt_Password.Location = new Point(240, 270);
            Txt_Password.Margin = new Padding(4);
            Txt_Password.Name = "Txt_Password";
            Txt_Password.PasswordChar = '*';
            Txt_Password.Size = new Size(379, 48);
            Txt_Password.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 134);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(117, 196);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(123, 42);
            label1.TabIndex = 3;
            label1.Text = "用户名:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 134);
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(149, 273);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(91, 42);
            label2.TabIndex = 4;
            label2.Text = "密码:";
            // 
            // Btn_Login
            // 
            Btn_Login.BackColor = Color.LightGray;
            Btn_Login.Location = new Point(240, 350);
            Btn_Login.Margin = new Padding(4);
            Btn_Login.Name = "Btn_Login";
            Btn_Login.Size = new Size(174, 67);
            Btn_Login.TabIndex = 5;
            Btn_Login.Text = "登录";
            Btn_Login.UseVisualStyleBackColor = false;
            Btn_Login.Click += Btn_Login_Click;
            // 
            // Btn_Register
            // 
            Btn_Register.BackColor = Color.LightGray;
            Btn_Register.Location = new Point(445, 350);
            Btn_Register.Margin = new Padding(4);
            Btn_Register.Name = "Btn_Register";
            Btn_Register.Size = new Size(174, 67);
            Btn_Register.TabIndex = 6;
            Btn_Register.Text = "注册";
            Btn_Register.UseVisualStyleBackColor = false;
            Btn_Register.Click += Btn_Register_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 134);
            label3.ForeColor = SystemColors.ControlLightLight;
            label3.Location = new Point(85, 118);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(155, 42);
            label3.TabIndex = 7;
            label3.Text = "用户角色:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Microsoft YaHei UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 134);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(57, 32);
            label4.Name = "label4";
            label4.Size = new Size(688, 50);
            label4.TabIndex = 8;
            label4.Text = "高速公路运营期管理服务设施碳排放计算";
            // 
            // Frm_Login
            // 
            AutoScaleDimensions = new SizeF(19F, 41F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(810, 466);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(Btn_Register);
            Controls.Add(Btn_Login);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Txt_Password);
            Controls.Add(Txt_UserName);
            Controls.Add(Cmb_Role);
            Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "Frm_Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "高速公路运营期管理服务设施碳排放计算软件";
            FormClosing += Frm_Login_FormClosing;
            Load += Frm_Login_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox Cmb_Role;
        private TextBox Txt_UserName;
        private TextBox Txt_Password;
        private Label label1;
        private Label label2;
        private Button Btn_Login;
        private Button Btn_Register;
        private Label label3;
        private Label label4;
    }
}
