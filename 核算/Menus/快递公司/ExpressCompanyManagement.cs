using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using 核算.Helper;
using 核算.Menus.快递公司;
using 核算.Service;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace 核算.Menus
{
    public partial class ExpressCompanyManagement: Form
    {
        public ExpressCompanyManagement()
        {
            InitializeComponent();
        }

        private void ExpressCompanyManagement_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void 添加ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var addForm = new AddExpressCompany();
            addForm.ShowDialog();
            if (addForm.DialogResult == DialogResult.Cancel)
            {
                LoadData();
            }
        }

        private void 查询ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            var list = ExpressCompanyService.GetAll();
            this.dataGridView1.DataSource = list.ToDataTable();
        }

        private void 关闭ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
