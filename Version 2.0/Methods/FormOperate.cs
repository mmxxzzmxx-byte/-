using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace CarbonEmissionOptimizationSystem.Methods
{
    internal class FormOperate
    {
        #region  窗体操作
        /// <summary>
        /// 打开或激活窗体的通用方法（带实例创建委托）
        /// </summary>
        /// <typeparam name="T">要打开的窗体类型</typeparam>
        /// <param name="formInstance">窗体实例的引用</param>
        /// <param name="createInstance">创建窗体的委托</param>
        /// <param name="owner">父窗体，可选</param>
        /// <returns>是否成功打开或激活窗体</returns>
        /// <remarks>
        /// 如果窗体已打开，则激活该窗体；否则，创建并打开窗体。
        /// </remarks>
        public static void OpenOrActivateForm<T>(ref T? formInstance, Func<T> createInstance, Form? owner = null) where T : Form
        {
            // 定义需要管理员权限的窗体类型集合
            var adminOnlyForms = new HashSet<Type>
            {
                typeof(Frm_EmissionFactor),
                typeof(Frm_FuelConsumptionRate),
                typeof(Frm_UserPrivilegeManagement)
            };
            // 添加权限检查
            if (PublicVariable.CurrentUser.Role.Equals(PublicVariable.UserRole.NormalUser.ToString()) & adminOnlyForms.Contains(typeof(T)))
            {
                MessageBox.Show("您不是管理员，没有权限打开此窗体。", "权限不足", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (formInstance == null || formInstance.IsDisposed)
            {
                // 如果窗体未创建或已释放，则通过委托创建实例
                formInstance = createInstance();
                if (owner != null)
                {
                    //formInstance.Owner = owner;
                    formInstance.MdiParent = owner;
                    formInstance.StartPosition = FormStartPosition.CenterParent; // 确保窗体相对于父窗体居中显示
                    formInstance.ShowInTaskbar = false; // 确保窗体不在任务栏中显示为独立窗口
                    formInstance.TopMost = false; // 确保窗体不会始终显示在最前面
                }
                formInstance.Show();
            }
            else
            {
                // 如果窗体已存在，则激活并置于前台
                if (formInstance.WindowState == FormWindowState.Minimized)
                {
                    formInstance.WindowState = FormWindowState.Normal; // 恢复窗体
                }
                formInstance.Activate();
            }
        }

        /// <summary>
        /// 打开或激活窗体的通用方法（带实例创建委托）
        /// </summary>
        /// <typeparam name="T">要打开的窗体类型</typeparam>
        /// <param name="formInstance">窗体实例的引用</param>
        /// <param name="createInstance">创建窗体的委托</param>
        /// <param name="owner">父窗体，可选</param>
        /// <param name="dgv">传到新窗体的数据，可选</param>
        /// <param name="onClosed">窗体关闭时的回调函数</param>
        /// <returns>是否成功打开或激活窗体</returns>
        /// <remarks>
        /// 如果窗体已打开，则激活该窗体；否则，创建并打开窗体。
        /// </remarks>
        public static void OpenOrActivateForm<T>(ref T? formInstance, Func<DataGridView, T> createInstance, Form? owner = null, DataGridView dgv = null, Action<T> onClosed = null) where T : Form
        {
            // 定义需要管理员权限的窗体类型集合
            var adminOnlyForms = new HashSet<Type>
            {
                typeof(Frm_EmissionFactor),
                typeof(Frm_FuelConsumptionRate),
                typeof(Frm_UserPrivilegeManagement)
            };

            // 添加权限检查
            if (PublicVariable.CurrentUser.Role.Equals(PublicVariable.UserRole.NormalUser.ToString()) & adminOnlyForms.Contains(typeof(T)))
            {
                MessageBox.Show("您不是管理员，没有权限打开此窗体。", "权限不足", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (formInstance == null || formInstance.IsDisposed)
            {
                // 如果窗体未创建或已释放，则通过委托创建实例
                formInstance = createInstance(dgv);
                // 创建局部变量以避免在lambda中使用ref参数
                T localFormInstance = formInstance;

                if (owner != null)
                {
                    localFormInstance.MdiParent = owner;
                    localFormInstance.StartPosition = FormStartPosition.CenterParent;
                    localFormInstance.ShowInTaskbar = false;
                    localFormInstance.TopMost = false;
                }

                // 如果有回调函数，注册窗体关闭事件
                if (onClosed != null)
                {
                    localFormInstance.FormClosed += (sender, e) => onClosed(localFormInstance);
                }

                localFormInstance.Show();
            }
            else
            {
                // 如果窗体已存在，则激活并置于前台
                if (formInstance.WindowState == FormWindowState.Minimized)
                {
                    formInstance.WindowState = FormWindowState.Normal;
                }
                formInstance.Activate();
            }
        }
        #endregion

        #region 关闭程序事件
        public static void CloseProgram(FormClosingEventArgs e)
        {
            // 创建一个消息框，提示用户是否关闭程序
            DialogResult result = MessageBox.Show("是否关闭程序？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // 如果用户点击了"是"，则关闭程序
                Application.Exit();
            }
            else
            {
                // 如果用户点击了"否"，则还显示当前界面，避免程序被隐藏
                e.Cancel = true;
            }
        }
        #endregion
    }
}
