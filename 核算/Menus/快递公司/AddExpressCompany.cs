using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using 核算.Models.Entity;
using 核算.Service;

namespace 核算.Menus.快递公司
{
    public partial class AddExpressCompany: Form
    {
        public AddExpressCompany()
        {
            InitializeComponent();
        }
        private void AddExpressCompany_Load(object sender, EventArgs e)
        {
            this.tb_Name.Focus();
        }

        private void 保存ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var name = this.tb_Name.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("快递公司名称不能为空！");
                return;
            }   
            ExpressCompanyService.Add(new T_ExpressCompany { ExpressName = name });
            MessageBox.Show("保存成功！");
            this.DialogResult = DialogResult.OK;
        }

        private void 关闭ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AddExpressCompany_Load_1(object sender, EventArgs e)
        {

        }
    }
}
