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

namespace 核算.Menus.省份配置
{
    public partial class EditProvince: Form
    {
        private int provinceId { get; set; }

        public EditProvince(string title,int id)
        {
            this.Text = title;
            provinceId =  id;
            InitializeComponent();
        }

        private void EditProvince_Load(object sender, EventArgs e)
        {
            if (provinceId > 0)
            {
                var entity = ProvinceService.GetById(provinceId);
                if (entity == null)
                {
                    MessageBox.Show("省份信息不存在或已被删除。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                tb_code.Text = entity.Code;
                tb_name.Text = entity.Name;
                tb_fullName.Text = entity.FullName;
            }
        }

        private void 保存ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var entity = new T_Province
            {
                Id = provinceId,
                Code = tb_code.Text.Trim(),
                Name = tb_name.Text.Trim(),
                FullName = tb_fullName.Text.Trim(),
                IsDelete = false
            };
            var result = false;
            if (provinceId > 0)
            {
                result = ProvinceService.Update(entity) > 0; 
            }
            else
            {
                result = ProvinceService.Add(entity) > 0;
            }
            if (result)
            {
                var dialog =  MessageBox.Show("保存成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
