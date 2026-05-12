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
using 核算.Menus.价格;
using 核算.Menus.重量等级;
using 核算.Models.Entity;
using 核算.Service;

namespace 核算.Menus
{
    public partial class PriceManagement: Form
    {
        public PriceManagement()
        {
            InitializeComponent();
        }

        private void PriceManagement_Load(object sender, EventArgs e)
        {
            var customerList = CustomerService.GetAll();
            customerList.Insert(0, new T_Customer { Id = 0, CustomerName = "全部客户" });
            cbb_customer.DataSource = customerList;

            LoadData();
        }

        private void LoadData()
        {
            var customer = cbb_customer.SelectedItem as T_Customer;
            var list = PriceService.GetAll(customer.Id);
            dataGridView1.DataSource = list.ToDataTable();
        }

        private void 查询ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void 添加ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var editForm = new EditCustomerPrice("添加价格", 0);
            editForm.ShowDialog();
            if (editForm.DialogResult == DialogResult.Cancel)
            {
                LoadData();
            }
        }

        private void 修改ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("请先选择一行数据");
                return;
            }
            if (dataGridView1.SelectedRows.Count > 1)
            {
                MessageBox.Show("只能选择一行数据进行修改");
                return;
            }
            var selectedRow = dataGridView1.SelectedRows[0];
            var id = Convert.ToInt32(selectedRow.Cells["Id"].Value);
            var editForm = new EditCustomerPrice("修改价格", id);
            editForm.ShowDialog();
            if (editForm.DialogResult == DialogResult.Cancel)
            {
                LoadData();
            }
        }

        private void 删除ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("请先选择一行数据");
                return;
            }
            var selectedRows = dataGridView1.SelectedRows;
            var confirmResult = MessageBox.Show($"确定要删除{selectedRows.Count}行大区吗？", "确认删除", MessageBoxButtons.YesNo);
            if (confirmResult == DialogResult.Yes)
            {
                foreach (DataGridViewRow selectedRow in selectedRows)
                {
                    var customerId = Convert.ToInt32(selectedRow.Cells["Id"].Value);
                    var customer = PriceService.GetById(customerId);
                    if (customer?.IsDelete ?? true)
                    {
                        continue;
                    }
                    customer.IsDelete = true;
                    customer.UpdateTime = DateTime.Now;
                    PriceService.Update(customer);
                }
            }
            MessageBox.Show("删除成功！");
            LoadData();
        }

        private void 关闭ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbb_customer_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
