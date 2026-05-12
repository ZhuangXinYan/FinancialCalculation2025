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

namespace 核算.Menus.客户
{
    public partial class EditCustomer: Form
    {
        private int CustomerId { get; set; }

        public EditCustomer(string title, int id)
        {
            InitializeComponent();
            this.Text = title;
            CustomerId = id;
        }

        private void EditCustomer_Load(object sender, EventArgs e)
        {
            var expressList = ExpressCompanyService.GetAll();
            cbb_Express.DataSource = expressList;

            if (CustomerId > 0)
            {
                var entity = CustomerService.GetById(CustomerId);
                if (entity == null)
                {
                    MessageBox.Show("客户信息不存在或已被删除。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                
                var express = expressList.FirstOrDefault(p=> p.Id == entity.ExpressId);
                if (express != null)
                {
                    cbb_Express.SelectedItem = express;
                }
                tb_code.Text = entity.CustomerCode;
                tb_name.Text = entity.CustomerName;
                tb_floatingWeight.Text = entity.FloatingWeight.ToString();
                cb_isReturnCost.Checked = entity.IsReturnCosts;
                cb_isDifferentiateType.Checked = entity.IsDifferentiateType;
                tb_remarks.Text = entity.Remarks;
            }
        }

        private void 保存ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var entity = new T_Customer
            {
                Id = CustomerId,
                CustomerCode = tb_code.Text.Trim(),
                CustomerName = tb_name.Text.Trim(),
                FloatingWeight = decimal.Parse(tb_floatingWeight.Text.Trim()),
                ExpressId = ((T_ExpressCompany)cbb_Express.SelectedItem).Id,
                ExpressName = ((T_ExpressCompany)cbb_Express.SelectedItem).ExpressName,
                IsReturnCosts = cb_isReturnCost.Checked,
                IsDifferentiateType = cb_isDifferentiateType.Checked,
                Remarks = tb_remarks.Text.Trim(),
                IsDelete = false
            };
            var result = false;
            var existingCustomer = CustomerService.GetByName(entity.CustomerName);
            if (CustomerId > 0)
            {
                if (existingCustomer != null && existingCustomer.Id != CustomerId)
                {
                    MessageBox.Show("客户名称已存在，请修改后重新保存。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                entity.UpdateTime = DateTime.Now;
                result = CustomerService.Update(entity) > 0;
            }
            else
            {
                if (existingCustomer != null)
                {
                    MessageBox.Show("客户名称已存在，请修改后重新保存。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                entity.CreateTime = DateTime.Now;
                result = CustomerService.Add(entity) > 0;
            }
            if (result)
            {
                var dialog = MessageBox.Show("保存成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (dialog == DialogResult.OK)
                {
                    this.Close();
                }
            }
            else
            {
                MessageBox.Show("保存失败！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void 关闭ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
