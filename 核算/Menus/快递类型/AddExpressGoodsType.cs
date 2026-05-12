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
    public partial class AddExpressGoodsType: Form
    {
        public int TypeId { get; set; }
        public AddExpressGoodsType(int typeId, string title)
        {
            InitializeComponent();
            TypeId = typeId;
            this.Text = title;
        }

        private void 保存ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (cbb_express.SelectedIndex < 0)
            {
                MessageBox.Show("快递不能为空！");
                return;
            }
            var name = this.tb_Name.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("快递产品类型不能为空！");
                return;
            }   
            ExpressGoodsTypeService.Add(new T_ExpressGoodsType 
            {
                ExpressId =  ((T_ExpressCompany)cbb_express.SelectedItem ).Id,
                ExpressName = ((T_ExpressCompany)cbb_express.SelectedItem).ExpressName,
                GoodsTypeName = name,
                IsDelete  = false
            });
            MessageBox.Show("保存成功！");
            this.DialogResult = DialogResult.OK;
        }

        private void 关闭ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AddExpressGoodsType_Load(object sender, EventArgs e)
        {
            var expressList = ExpressCompanyService.GetAll();
            cbb_express.DataSource = expressList;
        }
    }
}
