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
using 核算.Models.Entity;
using 核算.Service;
using static System.Windows.Forms.CheckedListBox;

namespace 核算.Menus.快递大区
{
    public partial class EditExpressArea: Form
    {
        public int ExpressAreaId { get; set; }

        public EditExpressArea(string title, int id)
        {
            InitializeComponent();
            ExpressAreaId = id;
            this.Text = title;
        }

        private void EditExpressArea_Load(object sender, EventArgs e)
        {
            clb_province.Items.Clear();
            var provinces = ProvinceService.GetAll();
            foreach (var item in provinces)
            {
                clb_province.Items.Add(item.Name);
            }

            var customerList = CustomerService.GetAll();
            cbb_customer.DataSource = customerList;
            if (ExpressAreaId > 0)
            {
                var entity = ExpressAreaService.GetById(ExpressAreaId);
                if (entity == null)
                {
                    MessageBox.Show("大区信息不存在或已被删除。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                var customer = customerList.FirstOrDefault(c => c.Id == entity.CustomerId);
                cbb_customer.SelectedItem = customer;
                tb_express.Text = customer.ExpressName;
                tb_isDifferentiateType.Text = customer.IsDifferentiateType ? "是" : "否";

                cbb_expressGoodsType.DataSource = ExpressGoodsTypeService.GetByExpressId(customer.ExpressId);
                cbb_areaName.Text = entity.AreaName; 
                foreach (var province in entity.ProvinceName.Split('、'))
                {
                    var index = clb_province.GetIndex(province);
                    if(index >= 0) clb_province.SetItemChecked(index, true);
                }              
            
                tb_remarks.Text = entity.Remarks;
            }
        }

        private void 保存ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var provinceStr = string.Empty;
            foreach (var item in clb_province.CheckedItems)
            {
                provinceStr += $"{item.ToString()}、";
            }
            provinceStr = provinceStr.TrimEnd('、');
            var entity = new T_ExpressArea
            {
                Id = ExpressAreaId,
                ExpressId = ((T_Customer)cbb_customer.SelectedItem).ExpressId,
                ExpressName = ((T_Customer)cbb_customer.SelectedItem).ExpressName,
                ExpressGoodsTypeId = cbb_expressGoodsType.Enabled ? ((T_ExpressGoodsType)cbb_expressGoodsType.SelectedItem).Id : (int?)null,
                ExpressGoodsTypeName = cbb_expressGoodsType.Enabled ? ((T_ExpressGoodsType)cbb_expressGoodsType.SelectedItem).GoodsTypeName : string.Empty,
                AreaName = (cbb_expressGoodsType.Enabled ? ((T_ExpressGoodsType)cbb_expressGoodsType.SelectedItem).GoodsTypeName.Substring(0,2) : string.Empty) + cbb_areaName.Text.Trim(),
                CustomerId = ((T_Customer)cbb_customer.SelectedItem).Id,
                CustomerName = ((T_Customer)cbb_customer.SelectedItem).CustomerName,
                ProvinceName = provinceStr,
                Remarks = tb_remarks.Text.Trim(),
                IsDelete = false
            };
            var result = false;
            var existingArea = ExpressAreaService.GetByName(entity.AreaName);
            if (ExpressAreaId > 0)
            {
                if (existingArea != null && existingArea.Id != ExpressAreaId && existingArea.ExpressId == entity.ExpressId && entity.CustomerId == existingArea.CustomerId)
                {
                    MessageBox.Show("保存失败，快递大区名称已存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                result = ExpressAreaService.Update(entity) > 0;
            }
            else
            {
                if (existingArea != null && existingArea.ExpressId == entity.ExpressId && existingArea.CustomerId == entity.CustomerId)
                {
                    MessageBox.Show("保存失败，快递大区名称已存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                result = ExpressAreaService.Add(entity) > 0;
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

        private void cbb_customer_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbb_expressGoodsType.Enabled = true;

            var expressName = ((T_Customer)cbb_customer.SelectedItem).ExpressName;
            tb_express.Text = expressName;

            var isDifferentiateType = ((T_Customer)cbb_customer.SelectedItem).IsDifferentiateType;
            tb_isDifferentiateType.Text = isDifferentiateType ? "是" : "否";

            if (isDifferentiateType)
            {
                var expressTypes = ExpressGoodsTypeService.GetByExpressId(((T_Customer)cbb_customer.SelectedItem).ExpressId);
                cbb_expressGoodsType.DataSource = expressTypes;
            }
            else
            {
                cbb_expressGoodsType.Enabled = false;
            }
        }
    }
}
