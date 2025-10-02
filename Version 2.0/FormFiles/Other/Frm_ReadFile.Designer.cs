namespace CarbonEmissionOptimizationSystem
{
    partial class Frm_ReadFile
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
            groupBox4 = new GroupBox();
            Dgv_FieldMatch = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewComboBoxColumn();
            groupBox3 = new GroupBox();
            Dgv_Preview = new DataGridView();
            groupBox2 = new GroupBox();
            Btn_Open = new Button();
            label2 = new Label();
            Txt_FilePath = new TextBox();
            label1 = new Label();
            Cmb_Sheets = new ComboBox();
            groupBox1 = new GroupBox();
            Chk_PreviewLinesCount = new CheckBox();
            Txt_Separator = new TextBox();
            Chk_Separator = new CheckBox();
            Chk_FileEncode = new CheckBox();
            Cmb_FileEncode = new ComboBox();
            Chk_RemoveTrailingSpace = new CheckBox();
            Chk_RemoveLeadingSpace = new CheckBox();
            Chk_HeaderRow = new CheckBox();
            Btn_OK = new Button();
            Btn_Cancel = new Button();
            Btn_Preview = new Button();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Dgv_FieldMatch).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Dgv_Preview).BeginInit();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(Dgv_FieldMatch);
            groupBox4.Location = new Point(806, 12);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(492, 385);
            groupBox4.TabIndex = 15;
            groupBox4.TabStop = false;
            groupBox4.Text = "Step4：匹配";
            // 
            // Dgv_FieldMatch
            // 
            Dgv_FieldMatch.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Dgv_FieldMatch.BackgroundColor = Color.White;
            Dgv_FieldMatch.BorderStyle = BorderStyle.None;
            Dgv_FieldMatch.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Dgv_FieldMatch.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2 });
            Dgv_FieldMatch.Dock = DockStyle.Fill;
            Dgv_FieldMatch.EditMode = DataGridViewEditMode.EditOnEnter;
            Dgv_FieldMatch.Location = new Point(3, 34);
            Dgv_FieldMatch.Name = "Dgv_FieldMatch";
            Dgv_FieldMatch.RowHeadersVisible = false;
            Dgv_FieldMatch.RowHeadersWidth = 82;
            Dgv_FieldMatch.Size = new Size(486, 348);
            Dgv_FieldMatch.TabIndex = 1;
            // 
            // Column1
            // 
            Column1.HeaderText = "目标字段";
            Column1.MinimumWidth = 10;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            Column1.Resizable = DataGridViewTriState.True;
            // 
            // Column2
            // 
            Column2.HeaderText = "导入字段";
            Column2.MinimumWidth = 10;
            Column2.Name = "Column2";
            Column2.Resizable = DataGridViewTriState.True;
            Column2.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(Dgv_Preview);
            groupBox3.Location = new Point(12, 403);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(1286, 347);
            groupBox3.TabIndex = 14;
            groupBox3.TabStop = false;
            groupBox3.Text = "Step3：预览";
            // 
            // Dgv_Preview
            // 
            Dgv_Preview.BackgroundColor = Color.White;
            Dgv_Preview.BorderStyle = BorderStyle.None;
            Dgv_Preview.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Dgv_Preview.Dock = DockStyle.Fill;
            Dgv_Preview.Location = new Point(3, 34);
            Dgv_Preview.Name = "Dgv_Preview";
            Dgv_Preview.RowHeadersWidth = 82;
            Dgv_Preview.Size = new Size(1280, 310);
            Dgv_Preview.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(Btn_Open);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(Txt_FilePath);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(Cmb_Sheets);
            groupBox2.Location = new Point(12, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(778, 148);
            groupBox2.TabIndex = 13;
            groupBox2.TabStop = false;
            groupBox2.Text = "Step1：属性项";
            // 
            // Btn_Open
            // 
            Btn_Open.Location = new Point(712, 44);
            Btn_Open.Name = "Btn_Open";
            Btn_Open.Size = new Size(53, 38);
            Btn_Open.TabIndex = 18;
            Btn_Open.Text = "...";
            Btn_Open.UseVisualStyleBackColor = true;
            Btn_Open.Click += Btn_Open_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 47);
            label2.Name = "label2";
            label2.Size = new Size(86, 31);
            label2.TabIndex = 6;
            label2.Text = "路径：";
            // 
            // Txt_FilePath
            // 
            Txt_FilePath.Location = new Point(138, 44);
            Txt_FilePath.Name = "Txt_FilePath";
            Txt_FilePath.Size = new Size(568, 38);
            Txt_FilePath.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 99);
            label1.Name = "label1";
            label1.Size = new Size(110, 31);
            label1.TabIndex = 1;
            label1.Text = "工作表：";
            // 
            // Cmb_Sheets
            // 
            Cmb_Sheets.DropDownStyle = ComboBoxStyle.DropDownList;
            Cmb_Sheets.FormattingEnabled = true;
            Cmb_Sheets.Location = new Point(138, 96);
            Cmb_Sheets.Name = "Cmb_Sheets";
            Cmb_Sheets.Size = new Size(627, 39);
            Cmb_Sheets.TabIndex = 2;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(Chk_PreviewLinesCount);
            groupBox1.Controls.Add(Txt_Separator);
            groupBox1.Controls.Add(Chk_Separator);
            groupBox1.Controls.Add(Chk_FileEncode);
            groupBox1.Controls.Add(Cmb_FileEncode);
            groupBox1.Controls.Add(Chk_RemoveTrailingSpace);
            groupBox1.Controls.Add(Chk_RemoveLeadingSpace);
            groupBox1.Controls.Add(Chk_HeaderRow);
            groupBox1.Location = new Point(12, 166);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(778, 231);
            groupBox1.TabIndex = 12;
            groupBox1.TabStop = false;
            groupBox1.Text = "Step2：设置项";
            // 
            // Chk_PreviewLinesCount
            // 
            Chk_PreviewLinesCount.AutoSize = true;
            Chk_PreviewLinesCount.Checked = true;
            Chk_PreviewLinesCount.CheckState = CheckState.Checked;
            Chk_PreviewLinesCount.Location = new Point(28, 88);
            Chk_PreviewLinesCount.Name = "Chk_PreviewLinesCount";
            Chk_PreviewLinesCount.Size = new Size(242, 35);
            Chk_PreviewLinesCount.TabIndex = 22;
            Chk_PreviewLinesCount.Text = "仅预览前20条数据";
            Chk_PreviewLinesCount.UseVisualStyleBackColor = true;
            // 
            // Txt_Separator
            // 
            Txt_Separator.Location = new Point(595, 35);
            Txt_Separator.Name = "Txt_Separator";
            Txt_Separator.Size = new Size(170, 38);
            Txt_Separator.TabIndex = 21;
            // 
            // Chk_Separator
            // 
            Chk_Separator.AutoSize = true;
            Chk_Separator.Location = new Point(447, 37);
            Chk_Separator.Name = "Chk_Separator";
            Chk_Separator.Size = new Size(118, 35);
            Chk_Separator.TabIndex = 20;
            Chk_Separator.Text = "分隔符";
            Chk_Separator.UseVisualStyleBackColor = true;
            Chk_Separator.CheckedChanged += Chk_Separator_CheckedChanged;
            // 
            // Chk_FileEncode
            // 
            Chk_FileEncode.AutoSize = true;
            Chk_FileEncode.Location = new Point(447, 88);
            Chk_FileEncode.Name = "Chk_FileEncode";
            Chk_FileEncode.Size = new Size(142, 35);
            Chk_FileEncode.TabIndex = 8;
            Chk_FileEncode.Text = "文件编码";
            Chk_FileEncode.UseVisualStyleBackColor = true;
            Chk_FileEncode.CheckedChanged += Chk_FileEncode_CheckedChanged;
            // 
            // Cmb_FileEncode
            // 
            Cmb_FileEncode.DropDownStyle = ComboBoxStyle.DropDownList;
            Cmb_FileEncode.FormattingEnabled = true;
            Cmb_FileEncode.Location = new Point(595, 86);
            Cmb_FileEncode.Name = "Cmb_FileEncode";
            Cmb_FileEncode.Size = new Size(170, 39);
            Cmb_FileEncode.TabIndex = 7;
            // 
            // Chk_RemoveTrailingSpace
            // 
            Chk_RemoveTrailingSpace.AutoSize = true;
            Chk_RemoveTrailingSpace.Location = new Point(28, 139);
            Chk_RemoveTrailingSpace.Name = "Chk_RemoveTrailingSpace";
            Chk_RemoveTrailingSpace.Size = new Size(334, 35);
            Chk_RemoveTrailingSpace.TabIndex = 6;
            Chk_RemoveTrailingSpace.Text = "从字符串值中除去尾部空格";
            Chk_RemoveTrailingSpace.UseVisualStyleBackColor = true;
            // 
            // Chk_RemoveLeadingSpace
            // 
            Chk_RemoveLeadingSpace.AutoSize = true;
            Chk_RemoveLeadingSpace.Location = new Point(28, 190);
            Chk_RemoveLeadingSpace.Name = "Chk_RemoveLeadingSpace";
            Chk_RemoveLeadingSpace.Size = new Size(334, 35);
            Chk_RemoveLeadingSpace.TabIndex = 6;
            Chk_RemoveLeadingSpace.Text = "从字符串值中除去前导空格";
            Chk_RemoveLeadingSpace.UseVisualStyleBackColor = true;
            // 
            // Chk_HeaderRow
            // 
            Chk_HeaderRow.AutoSize = true;
            Chk_HeaderRow.Checked = true;
            Chk_HeaderRow.CheckState = CheckState.Checked;
            Chk_HeaderRow.Location = new Point(28, 37);
            Chk_HeaderRow.Name = "Chk_HeaderRow";
            Chk_HeaderRow.Size = new Size(390, 35);
            Chk_HeaderRow.TabIndex = 3;
            Chk_HeaderRow.Text = "从第一行数据中读取变量名称(V)";
            Chk_HeaderRow.UseVisualStyleBackColor = true;
            // 
            // Btn_OK
            // 
            Btn_OK.Location = new Point(1130, 756);
            Btn_OK.Name = "Btn_OK";
            Btn_OK.Size = new Size(165, 63);
            Btn_OK.TabIndex = 16;
            Btn_OK.Text = "导入";
            Btn_OK.UseVisualStyleBackColor = true;
            Btn_OK.Click += Btn_OK_Click;
            // 
            // Btn_Cancel
            // 
            Btn_Cancel.Location = new Point(788, 756);
            Btn_Cancel.Name = "Btn_Cancel";
            Btn_Cancel.Size = new Size(165, 63);
            Btn_Cancel.TabIndex = 17;
            Btn_Cancel.Text = "取消";
            Btn_Cancel.UseVisualStyleBackColor = true;
            Btn_Cancel.Click += Btn_Cancel_Click;
            // 
            // Btn_Preview
            // 
            Btn_Preview.Location = new Point(959, 756);
            Btn_Preview.Name = "Btn_Preview";
            Btn_Preview.Size = new Size(165, 63);
            Btn_Preview.TabIndex = 19;
            Btn_Preview.Text = "预览";
            Btn_Preview.UseVisualStyleBackColor = true;
            Btn_Preview.Click += Btn_Preview_Click;
            // 
            // Frm_ReadFile
            // 
            AutoScaleDimensions = new SizeF(14F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1310, 831);
            Controls.Add(Btn_Preview);
            Controls.Add(Btn_Cancel);
            Controls.Add(Btn_OK);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Frm_ReadFile";
            Text = "文件读取窗口";
            Load += Frm_ReadFile_Load;
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)Dgv_FieldMatch).EndInit();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)Dgv_Preview).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox4;
        private GroupBox groupBox3;
        private DataGridView Dgv_Preview;
        private GroupBox groupBox2;
        private Label label2;
        private TextBox Txt_FilePath;
        private Label label1;
        private ComboBox Cmb_Sheets;
        private GroupBox groupBox1;
        private CheckBox Chk_FileEncode;
        private ComboBox Cmb_FileEncode;
        private CheckBox Chk_RemoveTrailingSpace;
        private CheckBox Chk_RemoveLeadingSpace;
        private CheckBox Chk_HeaderRow;
        private DataGridView Dgv_FieldMatch;
        private Button Btn_OK;
        private Button Btn_Cancel;
        private Button Btn_Open;
        private Button Btn_Preview;
        private CheckBox Chk_Separator;
        private TextBox Txt_Separator;
        private CheckBox Chk_PreviewLinesCount;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewComboBoxColumn Column2;
    }
}