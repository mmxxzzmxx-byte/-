namespace CarbonEmissionOptimizationSystem
{
    partial class Frm_UserPrivilegeManagement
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
            tableLayoutPanel1 = new TableLayoutPanel();
            Dgv_UsersInfo = new DataGridView();
            Btn_AddUser = new Button();
            Btn_DeleteUser = new Button();
            Btn_Save = new Button();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Dgv_UsersInfo).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(Dgv_UsersInfo, 0, 0);
            tableLayoutPanel1.Controls.Add(Btn_AddUser, 1, 1);
            tableLayoutPanel1.Controls.Add(Btn_DeleteUser, 2, 1);
            tableLayoutPanel1.Controls.Add(Btn_Save, 3, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 83.3333359F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel1.Size = new Size(848, 450);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // Dgv_UsersInfo
            // 
            Dgv_UsersInfo.BorderStyle = BorderStyle.Fixed3D;
            Dgv_UsersInfo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tableLayoutPanel1.SetColumnSpan(Dgv_UsersInfo, 4);
            Dgv_UsersInfo.Dock = DockStyle.Fill;
            Dgv_UsersInfo.Location = new Point(3, 3);
            Dgv_UsersInfo.Name = "Dgv_UsersInfo";
            Dgv_UsersInfo.RowHeadersWidth = 82;
            Dgv_UsersInfo.Size = new Size(842, 369);
            Dgv_UsersInfo.TabIndex = 0;
            // 
            // Btn_AddUser
            // 
            Btn_AddUser.Dock = DockStyle.Fill;
            Btn_AddUser.Location = new Point(215, 378);
            Btn_AddUser.Name = "Btn_AddUser";
            Btn_AddUser.Size = new Size(206, 69);
            Btn_AddUser.TabIndex = 1;
            Btn_AddUser.Text = "添加用户";
            Btn_AddUser.UseVisualStyleBackColor = true;
            Btn_AddUser.Click += Btn_AddUser_Click;
            // 
            // Btn_DeleteUser
            // 
            Btn_DeleteUser.Dock = DockStyle.Fill;
            Btn_DeleteUser.Location = new Point(427, 378);
            Btn_DeleteUser.Name = "Btn_DeleteUser";
            Btn_DeleteUser.Size = new Size(206, 69);
            Btn_DeleteUser.TabIndex = 2;
            Btn_DeleteUser.Text = "删除用户";
            Btn_DeleteUser.UseVisualStyleBackColor = true;
            Btn_DeleteUser.Click += Btn_DeleteUser_Click;
            // 
            // Btn_Save
            // 
            Btn_Save.Dock = DockStyle.Fill;
            Btn_Save.Location = new Point(639, 378);
            Btn_Save.Name = "Btn_Save";
            Btn_Save.Size = new Size(206, 69);
            Btn_Save.TabIndex = 3;
            Btn_Save.Text = "保存编辑";
            Btn_Save.UseVisualStyleBackColor = true;
            Btn_Save.Click += Btn_Save_Click;
            // 
            // Frm_UserPrivilegeManagement
            // 
            AutoScaleDimensions = new SizeF(14F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(848, 450);
            Controls.Add(tableLayoutPanel1);
            Name = "Frm_UserPrivilegeManagement";
            Text = "用户权限管理";
            FormClosing += Frm_UserPrivilegeManagement_FormClosing;
            Load += Frm_UserPrivilegeManagement_Load;
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)Dgv_UsersInfo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private DataGridView Dgv_UsersInfo;
        private Button Btn_AddUser;
        private Button Btn_DeleteUser;
        private Button Btn_Save;
    }
}