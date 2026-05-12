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

namespace 核算.Menus.重量等级
{
    public partial class EditWeightGrade: Form
    {
        public int WeightGradeId { get; set; }

        public EditWeightGrade(string title, int id)
        {
            InitializeComponent();
            WeightGradeId = id;
            this.Text = title;
        }

        private void EditWeightGrade_Load(object sender, EventArgs e)
        {
            var expressList = ExpressCompanyService.GetAll();
            cbb_Express.DataSource = expressList;

            if (WeightGradeId > 0)
            {
                var entity = WeightGradeService.GetById(WeightGradeId);
                if (entity == null)
                {
                    MessageBox.Show("等级不存在或已被删除。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                tb_weightGrade.Text = entity.Name;
                tb_startWeight.Text = entity.StartWeight.ToString();
                tb_endWeight.Text = entity.EndWeight.ToString();
                var express = expressList.FirstOrDefault(p => p.Id == entity.ExpressId);
                if (express != null)
                {
                    cbb_Express.SelectedItem = express;
                }
                tb_remarks.Text = entity.Remarks;


            }
        }

        private void 保存ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var entity = new T_WeightGrade
            {
                Id = WeightGradeId,
                ExpressId = ((T_ExpressCompany)cbb_Express.SelectedItem).Id,
                ExpressName = ((T_ExpressCompany)cbb_Express.SelectedItem).ExpressName,
                Name = tb_weightGrade.Text.Trim(),
                StartWeight = double.Parse(tb_startWeight.Text.Trim()),
                EndWeight = double.Parse(tb_endWeight.Text.Trim()),
                Remarks = tb_remarks.Text.Trim(),
                IsDelete = false
            };
            var result = false;
            var existingArea = WeightGradeService.GetByName(entity.Name);
            if (WeightGradeId > 0)
            {
                if (existingArea != null && existingArea.Id != WeightGradeId && existingArea.ExpressId == entity.ExpressId)
                {
                    MessageBox.Show("保存失败，等级名称已存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                result = WeightGradeService.Update(entity) > 0;
            }
            else
            {
                if (existingArea != null && existingArea.ExpressId == entity.ExpressId)
                {
                    MessageBox.Show("保存失败，等级名称已存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                result = WeightGradeService.Add(entity) > 0;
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
