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

namespace 核算.Menus.字段
{
    public partial class FieldConfig: Form
    {
        public FieldConfig()
        {
            InitializeComponent();
        }

        private void 保存ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FieldConfigService.Delete();
            FieldConfigService.AddRange(new List<T_FieldConfig>()
            {
                new T_FieldConfig
                {
                    FieldCode = "SF_Address",
                    FieldName = "顺丰地址",
                    FieldValue = tb_sf_address.Text,
                    CreateTime = DateTime.Now,
                    IsDelete = false,
                    Remarks = ""
                },
                new T_FieldConfig
                {
                    FieldCode = "SF_Weight",
                    FieldName = "顺丰重量",
                    FieldValue = tb_sf_weight.Text,
                    CreateTime = DateTime.Now,
                    IsDelete = false,
                    Remarks = ""
                },
                new T_FieldConfig
                {
                    FieldCode = "EMS_Address",
                    FieldName = "邮政地址",
                    FieldValue = tb_ems_address.Text,
                    CreateTime = DateTime.Now,
                    IsDelete = false,
                    Remarks = ""
                },
                new T_FieldConfig
                {
                    FieldCode = "EMS_Weight",
                    FieldName = "邮政重量",
                    FieldValue = tb_ems_weight.Text,
                    CreateTime = DateTime.Now,
                    IsDelete = false,
                    Remarks = ""
                },
                new T_FieldConfig
                {
                    FieldCode = "ValusAddService",
                    FieldName = "增值服务",
                    FieldValue = tb_valueAddService.Text,
                    CreateTime = DateTime.Now,
                    IsDelete = false,
                    Remarks = ""
                },
                new T_FieldConfig
                {
                    FieldCode = "GoodsType",
                    FieldName = "产品类型",
                    FieldValue = tb_goodsType.Text,
                    CreateTime = DateTime.Now,
                    IsDelete = false,
                    Remarks = ""
                },
                new T_FieldConfig
                {
                    FieldCode = "SF_TH_Address",
                    FieldName = "顺丰三方地址",
                    FieldValue = tb_sf_th_address.Text,
                    CreateTime = DateTime.Now,
                    IsDelete = false,
                    Remarks = ""
                },
                new T_FieldConfig
                {
                    FieldCode = "SF_TH_Weight",
                    FieldName = "顺丰三方重量",
                    FieldValue = tb_sf_th_weight.Text,
                    CreateTime = DateTime.Now,
                    IsDelete = false,
                    Remarks = ""
                }
            });
            MessageBox.Show("保存成功！");
        }

        public void LoadData()
        {
            var configs = 核算.Service.FieldConfigService.GetAll();
            foreach (var config in configs)
            {
                if (config.FieldCode == "SF_Address")
                {
                    tb_sf_address.Text = config.FieldValue;
                }
                if (config.FieldCode == "SF_Weight")
                {
                    tb_sf_weight.Text = config.FieldValue;
                }
                if (config.FieldCode == "EMS_Address")
                {
                    tb_ems_address.Text = config.FieldValue;
                }
                if (config.FieldCode == "EMS_Weight")
                {
                    tb_ems_weight.Text = config.FieldValue;
                }
                if (config.FieldCode == "ValusAddService")
                {
                    tb_valueAddService.Text = config.FieldValue;
                }
                if (config.FieldCode == "GoodsType")
                {
                    tb_goodsType.Text = config.FieldValue;
                }
                if (config.FieldCode == "SF_TH_Address")
                {
                    tb_sf_th_address.Text = config.FieldValue;
                }
                if (config.FieldCode == "SF_TH_Weight")
                {
                    tb_sf_th_weight.Text = config.FieldValue;
                }
            }
        }
        private void FieldConfig_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void 关闭ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
