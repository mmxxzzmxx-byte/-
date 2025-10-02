using CarbonEmissionOptimizationSystem.Methods;
using System.Windows.Forms;

namespace CarbonEmissionOptimizationSystem
{
    public partial class Frm_Login : Form
    {
        public Frm_Login()
        {
            InitializeComponent();
        }

        private void Frm_Login_Load(object sender, EventArgs e)
        {
            // 通过usertype 添加到combobox中
            PublicVariable.UserRole[] userRoles = (PublicVariable.UserRole[])Enum.GetValues(typeof(PublicVariable.UserRole));
            Cmb_Role.Items.Clear();
            foreach (PublicVariable.UserRole userRole in userRoles)
            {
                Cmb_Role.Items.Add(userRole.ToString());
            }
            Cmb_Role.SelectedIndex = 0;
        }

        private Frm_Main frm_Main;
        private void Btn_Login_Click(object sender, EventArgs e)
        {
            string role = Cmb_Role.Text;
            string username = Txt_UserName.Text.Trim();
            string password = Txt_Password.Text.Trim();

            List<PublicVariable.User> loadedUsers = InnerReadOrSaveDataOperate.LoadDataFromXml<PublicVariable.User>(PublicVariable.UserFilePath);
            var loginUser = loadedUsers.Find(u => u.Role == role && u.UserName == username && u.UserPassword == password);
            if (loginUser.Role != null)
            {
                PublicVariable.CurrentUser = loginUser;
                FormOperate.OpenOrActivateForm(ref frm_Main, () => new Frm_Main());
                this.Hide();
            }
            else
            {
                MessageBox.Show("用户角色、用户名或密码错误，请重新输入！");
            }
        }

        private void Btn_Register_Click(object sender, EventArgs e)
        {
            string role = Cmb_Role.Text;
            string username = Txt_UserName.Text.Trim();
            string password = Txt_Password.Text.Trim();
            List<PublicVariable.User> loadedUsers = InnerReadOrSaveDataOperate.LoadDataFromXml<PublicVariable.User>(PublicVariable.UserFilePath);

            // 判断role是否已经选择
            if (Cmb_Role.SelectedIndex == -1)
            {
                MessageBox.Show("请选择用户角色！");
                return;
            }
            // 判断用户名是否为空，如果不为空则判断用户名是否已经存在
            if (username == "")
            {
                MessageBox.Show("用户名不能为空！");
                return;
            }
            else
            {
                var user = loadedUsers.Find(u => u.UserName == username && u.Role == role);
                if (user.UserName != null)
                {
                    MessageBox.Show("用户名已存在！");
                    return;
                }
            }
            // 验证密码是否为空
            if (Txt_Password.Text.Trim() == "")
            {
                MessageBox.Show("密码不能为空！");
                return;
            }
            PublicVariable.User newUser = new PublicVariable.User()
            {
                Role = Cmb_Role.Text,
                UserName = Txt_UserName.Text.Trim(),
                UserPassword = Txt_Password.Text.Trim()
            };
            loadedUsers.Add(newUser);
            MessageBox.Show("注册成功！");
            // 将用户信息保存到XML文件
            InnerReadOrSaveDataOperate.SaveDataToXml(loadedUsers, PublicVariable.UserFilePath);
        }

        private void Frm_Login_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
