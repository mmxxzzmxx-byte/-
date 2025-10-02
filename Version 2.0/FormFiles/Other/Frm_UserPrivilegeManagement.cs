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
    public partial class Frm_UserPrivilegeManagement : Form
    {
        private DataTable table;

        public Frm_UserPrivilegeManagement()
        {
            InitializeComponent();
            DgvOperate.ConfigDgv(Dgv_UsersInfo);
        }

        private void Frm_UserPrivilegeManagement_Load(object sender, EventArgs e)
        {
            // 从xml文件中加载用户列表，并添加到table中
            List<PublicVariable.User> loadedUsers = InnerReadOrSaveDataOperate.LoadDataFromXml<PublicVariable.User>(PublicVariable.UserFilePath);
            table = new DataTable();
            table.Columns.Add("Role", typeof(string));
            table.Columns.Add("UserName", typeof(string));
            table.Columns.Add("UserPassword", typeof(string));
            foreach (var user in loadedUsers)
            {
                table.Rows.Add(user.Role, user.UserName, user.UserPassword);
            }

            // 从xml文件中加载用户列表，并更新DataGridView
            PublicVariable.UserRole[] userRoles = (PublicVariable.UserRole[])Enum.GetValues(typeof(PublicVariable.UserRole));
            Dgv_UsersInfo.AutoGenerateColumns = false;
            var comboBoxColumn = new DataGridViewComboBoxColumn
            {
                DataPropertyName = "Role",
                HeaderText = "角色",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            };
            comboBoxColumn.Items.AddRange([.. userRoles.Select(r => r.ToString())]);
            Dgv_UsersInfo.Columns.Add(comboBoxColumn);
            Dgv_UsersInfo.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "UserName",
                HeaderText = "用户名"
            });
            Dgv_UsersInfo.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "UserPassword",
                HeaderText = "密码"
            });
            // 为role列添加指定选项
            Dgv_UsersInfo.DataSource = table;
            // 设置第一列的格式为下拉框
            Dgv_UsersInfo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Dgv_UsersInfo.AllowUserToAddRows = false;

        }

        private void Btn_AddUser_Click(object sender, EventArgs e)
        {
            table.Rows.Add(PublicVariable.UserRole.Administrator, "", "");
        }

        private void Btn_DeleteUser_Click(object sender, EventArgs e)
        {
            // 判断是否选中行，如果没有选中行则不允许删除
            if (Dgv_UsersInfo.SelectedRows.Count == 0)
            {
                MessageBox.Show("请选择要删除的行！");
                return;
            }
            else
            {
                // 提示用户会删除哪些用户，并确认是否删除
                if (MessageBox.Show($"确定要删除所选用户吗？\n待删除的用户数量:{Dgv_UsersInfo.SelectedRows.Count}", "提示", MessageBoxButtons.YesNo) == DialogResult.No)
                {
                    return;
                }
                else
                {
                    // 遍历选中的行，删除行
                    foreach (DataGridViewRow row in Dgv_UsersInfo.SelectedRows)
                    {
                        Dgv_UsersInfo.Rows.Remove(row);
                    }
                }
            }
        }

        private void Btn_Save_Click(object sender, EventArgs e)
        {
            SaveUser();
        }

        private void Frm_UserPrivilegeManagement_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 提示用户是否保存数据
            DialogResult result = MessageBox.Show("是否保存？", "提示", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                SaveUser();
            }
            else if (result == DialogResult.No)
            {

            }
            else if (result == DialogResult.Cancel)
            {
                e.Cancel = true;
            }
        }

        private bool SaveUser()
        {
            List<PublicVariable.User> loadedUsers = new List<PublicVariable.User>();
            // 遍历datagridview的行，将数据保存到xml文件中
            foreach (DataGridViewRow row in Dgv_UsersInfo.Rows)
            {
                string role = row.Cells[0].Value.ToString().Trim();
                string userName = row.Cells[1].Value.ToString().Trim();
                string userPassword = row.Cells[2].Value.ToString().Trim();

                // 首先检查用户名是否为空，或者重复，如果为空则提示用户输入用户名，或者重复则提示用户修改用户名
                if (userName == "")
                {
                    MessageBox.Show("用户名不能为空，请修改后保存！");
                    row.Selected = true;
                    return false;
                }
                else if (userPassword == "")
                {
                    MessageBox.Show("密码不能为空，请修改后保存！");
                    row.Selected = true;
                    return false;
                }
                else
                {
                    PublicVariable.User temp = loadedUsers.Find(u => u.UserName == userName && u.Role == role);
                    if (temp.UserName != null)
                    {
                        MessageBox.Show("用户名已存在，请修改后保存！");
                        row.Selected = true;
                        return false;
                    }
                }

                PublicVariable.User user = new PublicVariable.User()
                {
                    Role = role,
                    UserName = userName,
                    UserPassword = userPassword
                };
                loadedUsers.Add(user);
            }
            InnerReadOrSaveDataOperate.SaveDataToXml(loadedUsers, PublicVariable.UserFilePath);
            MessageBox.Show("保存成功！");
            return true;
        }
    }
}
