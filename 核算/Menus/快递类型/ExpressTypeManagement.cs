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

namespace 核算.Menus
{
    public partial class ExpressTypeManagement: Form
    {
        public ExpressTypeManagement()
        {
            InitializeComponent();
        }

        private void ExpressTypeManagement_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void 添加ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var addForm = new AddExpressGoodsType(0, "添加快递产品类型");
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
            var list = ExpressGoodsTypeService.GetAll();
            this.dataGridView1.DataSource = list.ToDataTable();
        }

        private void 关闭ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
