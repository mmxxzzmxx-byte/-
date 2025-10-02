namespace CarbonEmissionOptimizationSystem
{
    partial class Frm_ModifyTable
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
            groupBox1 = new GroupBox();
            richTextBox1 = new RichTextBox();
            label1 = new Label();
            Dgv_Main = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            Btn_OK = new Button();
            Btn_Cancel = new Button();
            Btn_AddField = new Button();
            Btn_DropField = new Button();
            Btn_MoveUp = new Button();
            Btn_MoveDown = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Dgv_Main).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(richTextBox1);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(Dgv_Main);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1074, 670);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "表格属性";
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(6, 554);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(1062, 110);
            richTextBox1.TabIndex = 2;
            richTextBox1.Text = "";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 520);
            label1.Name = "label1";
            label1.Size = new Size(110, 31);
            label1.TabIndex = 1;
            label1.Text = "字段描述";
            // 
            // Dgv_Main
            // 
            Dgv_Main.AllowUserToAddRows = false;
            Dgv_Main.AllowUserToDeleteRows = false;
            Dgv_Main.AllowUserToResizeRows = false;
            Dgv_Main.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Dgv_Main.BackgroundColor = Color.White;
            Dgv_Main.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Dgv_Main.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6, Column7 });
            Dgv_Main.Location = new Point(6, 37);
            Dgv_Main.Name = "Dgv_Main";
            Dgv_Main.RowHeadersVisible = false;
            Dgv_Main.RowHeadersWidth = 82;
            Dgv_Main.Size = new Size(1062, 480);
            Dgv_Main.TabIndex = 0;
            // 
            // Column1
            // 
            Column1.HeaderText = "字段名";
            Column1.MinimumWidth = 10;
            Column1.Name = "Column1";
            // 
            // Column2
            // 
            Column2.HeaderText = "类型";
            Column2.MinimumWidth = 10;
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.HeaderText = "宽度";
            Column3.MinimumWidth = 10;
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.HeaderText = "精度";
            Column4.MinimumWidth = 10;
            Column4.Name = "Column4";
            // 
            // Column5
            // 
            Column5.HeaderText = "默认值";
            Column5.MinimumWidth = 10;
            Column5.Name = "Column5";
            // 
            // Column6
            // 
            Column6.HeaderText = "格式";
            Column6.MinimumWidth = 10;
            Column6.Name = "Column6";
            // 
            // Column7
            // 
            Column7.HeaderText = "展示名";
            Column7.MinimumWidth = 10;
            Column7.Name = "Column7";
            // 
            // Btn_OK
            // 
            Btn_OK.Location = new Point(1106, 54);
            Btn_OK.Name = "Btn_OK";
            Btn_OK.Size = new Size(166, 50);
            Btn_OK.TabIndex = 1;
            Btn_OK.Text = "确定";
            Btn_OK.UseVisualStyleBackColor = true;
            // 
            // Btn_Cancel
            // 
            Btn_Cancel.Location = new Point(1106, 110);
            Btn_Cancel.Name = "Btn_Cancel";
            Btn_Cancel.Size = new Size(166, 50);
            Btn_Cancel.TabIndex = 2;
            Btn_Cancel.Text = "取消";
            Btn_Cancel.UseVisualStyleBackColor = true;
            // 
            // Btn_AddField
            // 
            Btn_AddField.Location = new Point(1106, 222);
            Btn_AddField.Name = "Btn_AddField";
            Btn_AddField.Size = new Size(166, 50);
            Btn_AddField.TabIndex = 3;
            Btn_AddField.Text = "添加字段";
            Btn_AddField.UseVisualStyleBackColor = true;
            Btn_AddField.Click += button3_Click;
            // 
            // Btn_DropField
            // 
            Btn_DropField.Location = new Point(1106, 278);
            Btn_DropField.Name = "Btn_DropField";
            Btn_DropField.Size = new Size(166, 50);
            Btn_DropField.TabIndex = 4;
            Btn_DropField.Text = "删除字段";
            Btn_DropField.UseVisualStyleBackColor = true;
            // 
            // Btn_MoveUp
            // 
            Btn_MoveUp.Location = new Point(1106, 390);
            Btn_MoveUp.Name = "Btn_MoveUp";
            Btn_MoveUp.Size = new Size(166, 50);
            Btn_MoveUp.TabIndex = 5;
            Btn_MoveUp.Text = "上移";
            Btn_MoveUp.UseVisualStyleBackColor = true;
            // 
            // Btn_MoveDown
            // 
            Btn_MoveDown.Location = new Point(1106, 446);
            Btn_MoveDown.Name = "Btn_MoveDown";
            Btn_MoveDown.Size = new Size(166, 50);
            Btn_MoveDown.TabIndex = 6;
            Btn_MoveDown.Text = "下移";
            Btn_MoveDown.UseVisualStyleBackColor = true;
            // 
            // Frm_ModifyTable
            // 
            AutoScaleDimensions = new SizeF(14F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1290, 694);
            Controls.Add(Btn_MoveDown);
            Controls.Add(Btn_MoveUp);
            Controls.Add(Btn_DropField);
            Controls.Add(Btn_AddField);
            Controls.Add(Btn_Cancel);
            Controls.Add(Btn_OK);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Frm_ModifyTable";
            Text = "修改表格";
            Load += Frm_ModifyTable_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Dgv_Main).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private DataGridView Dgv_Main;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
        private Label label1;
        private RichTextBox richTextBox1;
        private Button Btn_OK;
        private Button Btn_Cancel;
        private Button Btn_AddField;
        private Button Btn_DropField;
        private Button Btn_MoveUp;
        private Button Btn_MoveDown;
    }
}