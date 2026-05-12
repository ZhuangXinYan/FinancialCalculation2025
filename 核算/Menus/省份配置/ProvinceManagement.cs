using NPOI.SS.Formula.Functions;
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
using 核算.Menus.省份配置;
using 核算.Service;

namespace 核算.Menus
{
    public partial class ProvinceManagement: Form
    {
        public ProvinceManagement()
        {
            InitializeComponent();
        }

        private void 查询ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void ProvinceManagement_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void 添加ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EditProvince editProvince = new EditProvince("添加省份", 0);
            editProvince.ShowDialog();
            if (editProvince.DialogResult == DialogResult.Cancel)
            {
                LoadData();
            }
        }

        private void 修改ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this.dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("请先选择要修改的省份。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (this.dataGridView1.SelectedRows.Count > 1)
            {
                MessageBox.Show("只能修改一条省份信息。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int selectedId = Convert.ToInt32(this.dataGridView1.SelectedRows[0].Cells["Id"].Value);
            EditProvince editProvince = new EditProvince("修改省份", selectedId);
            editProvince.ShowDialog();
            if (editProvince.DialogResult == DialogResult.Cancel)
            {
                LoadData();
            }
        }

        public void LoadData()
        {
            var list = ProvinceService.GetAll();
            this.dataGridView1.DataSource = list.ToDataTable(); ;
        }

        private void 关闭ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
