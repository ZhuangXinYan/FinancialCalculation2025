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

namespace 核算.Menus.价格
{
    public partial class EditCustomerPrice : Form
    {
        public int PriceId { get; set; }

        public EditCustomerPrice(string title, int id)
        {
            InitializeComponent();
            PriceId = id;
            this.Text = title;
        }

        private void EditCustomerPrice_Load(object sender, EventArgs e)
        {
            var customerList = CustomerService.GetAll();   
            cbb_customer.DataSource = customerList;

            var weights = WeightGradeService.GetAll();
            cbb_weightGrade.DataSource = weights;

            if (PriceId > 0)
            {
                var entity = PriceService.GetById(PriceId);
                if (entity == null)
                {
                    MessageBox.Show("价格信息不存在或已被删除。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                tb_price.Text = entity.Price.ToString();
                var customer = customerList.FirstOrDefault(p => p.Id == entity.CustomerId);
                if (customer != null)
                {
                    cbb_customer.SelectedItem = customer;
                }
                lb_ExpressName.Text = entity.ExpressName;
                var weight = weights.FirstOrDefault(p => p.Id == entity.WeightGradeId);
                if (weight != null)
                {
                    cbb_weightGrade.SelectedItem = weight;
                }

                var areas = ExpressAreaService.GetAll();
                cbb_area.DataSource = areas;

                var area = areas.FirstOrDefault(p=> p.Id == entity.ExpressAreaId);
                if (area != null)
                {
                    cbb_area.SelectedItem = area;
                }
                tb_remarks.Text = entity.Remarks;
            }
        }



        private void 保存ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var price = double.TryParse(tb_price.Text.Trim(), out var outprice) ? outprice : 0;
            if (price <= 0)
            {
                MessageBox.Show("请填写正确的价格。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var entity = new T_Price
            {
                Id = PriceId,
                CustomerId = ((T_Customer)cbb_customer.SelectedItem).Id,
                CustomerName = ((T_Customer)cbb_customer.SelectedItem).CustomerName,
                ExpressId = ((T_Customer)cbb_customer.SelectedItem).ExpressId,
                ExpressName = ((T_Customer)cbb_customer.SelectedItem).ExpressName,
                ExpressAreaId = ((T_ExpressArea)cbb_area.SelectedItem).Id,
                ExpressAreaName = ((T_ExpressArea)cbb_area.SelectedItem).AreaName,
                WeightGradeId = ((T_WeightGrade)cbb_weightGrade.SelectedItem).Id,
                WeightGradeName = ((T_WeightGrade)cbb_weightGrade.SelectedItem).Name,
                Price = price,
                Remarks = tb_remarks.Text.Trim(),
                IsDelete = false
            };
            var result = false;
            var existingPrice = PriceService.GetCustomerPrice(entity.CustomerId, entity.ExpressId, entity.ExpressAreaId, entity.WeightGradeId);
            if (PriceId > 0)
            {
                if (existingPrice != null && existingPrice.Id != PriceId)
                {
                    MessageBox.Show("保存失败，快递大区价格已存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                entity.UpdateTime= DateTime.Now;
                result = PriceService.Update(entity) > 0;              
            }
            else
            {
                if (existingPrice != null)
                {
                    MessageBox.Show("保存失败，快递大区价格已存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                entity.CreateTime   = DateTime.Now;
                result = PriceService.Add(entity) > 0;               
            }
            if (result)
            {              
                //this.Close();                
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

        private int expressId = 0;

        private void cbb_customer_SelectedIndexChanged(object sender, EventArgs e)
        {
            var customer = (T_Customer)cbb_customer.SelectedItem;
            expressId = customer.ExpressId;
            var areas = ExpressAreaService.GetByCustomerId(customer.Id);
            cbb_area.DataSource = areas;

            var weights = WeightGradeService.GetByExpressId(expressId);
            cbb_weightGrade.DataSource = weights;

            expressId = 0;
        }
    }
}
