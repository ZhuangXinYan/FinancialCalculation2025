using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using NPOI.SS.Formula.PTG;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using 核算.Helper;
using 核算.Menus;
using 核算.Menus.价格;
using 核算.Menus.字段;
using 核算.Menus.邮政改址撤单;
using 核算.Models.Entity;
using 核算.Service;
using static Siia.Common.ExcelHelper;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using RadioButton = System.Windows.Forms.RadioButton;

namespace 核算
{
    public partial class MainForm: Form
    {
        #region 全局变量、构造函数
        public string fileName { get; set; }
        public int CustomerId { get; set; }
        public int ExpressId { get; set; }

        public MainForm()
        {
            Control.CheckForIllegalCrossThreadCalls = false; // 允许跨线程访问控件
            InitializeComponent();
        }
        #endregion

        #region FormLoad

        private void cbb_customer_SelectedIndexChanged(object sender, EventArgs e)
        {
            lb_remarks.Text = "";
            var customer = cbb_customer.SelectedItem as T_Customer;
            if (customer != null)
            {
                tb_floatingWeight.Text = customer.FloatingWeight.ToString();
                cb_charging.Checked = customer.IsReturnCosts;
                CustomerId = customer.Id;
                ExpressId = customer.ExpressId;
                lb_express.Text = $"{customer.ExpressName}";
                lb_remarks.Text = customer.Remarks;

                cb_charging.Checked = customer.IsReturnCosts;
                cb_isDifferentiateType.Checked = customer.IsDifferentiateType;
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadCustomer();
        }

        private void LoadCustomer()
        {
            var customers = CustomerService.GetAll();
            cbb_customer.DataSource = customers;
        } 
        #endregion

        #region 导入

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog dialog = new OpenFileDialog();
                dialog.Multiselect = false;
                dialog.Filter = "*.xls|*.xlsx";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    var fileName = dialog.FileName;               
                    var dt = GetDataTable(fileName);

                    dataGridView1.DataSource = dt;
                    SetText($"【系统消息】导入成功！总行数：{dt.Rows.Count}");
                }
            }
            catch (Exception ex)
            {
                SetText($"【系统消息】{ex.Message}");
                return;
            }
        }

        public DataTable GetDataTable(string filepath, bool isUnion = false)
        {
            var dt = new DataTable("xls");
            if (filepath.Last() == 's')
            {
                dt = x2003.ImportExcelFile(filepath);
            }
            else
            {
                dt = ImportExcelFile(filepath, isUnion);
            }
            return dt;
        }

        public DataTable ImportExcelFile(string filePath, bool isUnion = false)
        {
            try
            {
                using (FileStream file = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    XSSFWorkbook xssfworkbook = new XSSFWorkbook(file);
                    NPOI.SS.UserModel.ISheet sheet = xssfworkbook.GetSheetAt(0);
                    System.Collections.IEnumerator rows = sheet.GetRowEnumerator();
                    DataTable dt = new DataTable();
                    var titleRowIndex = 0;
                    var titleRow = sheet.GetRow(titleRowIndex);
                    foreach (var item in titleRow.Cells)
                    {
                        dt.Columns.Add(item.RichStringCellValue.ToString());
                    }
                    if (!isUnion)
                    {
                        dt.Columns.Add("省份", typeof(string));
                        dt.Columns.Add("快递大区", typeof(string));
                        dt.Columns.Add("上浮重量", typeof(string));
                        dt.Columns.Add("计费重量(千克)", typeof(string));
                        dt.Columns.Add("计价重量", typeof(string));
                        dt.Columns.Add("重量档位", typeof(string));
                        dt.Columns.Add("邮费", typeof(string));
                    }
                   
                    while (rows.MoveNext())
                    {
                        XSSFRow row = (XSSFRow)rows.Current;
                        if (row.RowNum < titleRowIndex + 1)
                        {
                            continue;
                        }
                        DataRow dr = dt.NewRow();
                        foreach (DataColumn item in dt.Columns)
                        {
                            var columnName = item.ColumnName;
                            var cell = row.Cells.FirstOrDefault(c => c.ColumnIndex == item.Ordinal);
                            if (cell == null)
                            {
                                dr[item.Ordinal] = "";
                            }
                            else
                            {
                                if (columnName.Contains("时间") || columnName.Contains("日期"))
                                {
                                    try
                                    {
                                        dr[item.Ordinal] = cell.DateCellValue;
                                    }
                                    catch (Exception)
                                    {
                                        dr[item.Ordinal] = cell.RichStringCellValue;
                                    }
                                    continue;
                                }
                                if (cell.CellType == CellType.Formula)
                                {
                                    dr[item.Ordinal] = cell.NumericCellValue;
                                    continue;
                                }
                                if (cell.CellType == CellType.Numeric)
                                {
                                    dr[item.Ordinal] = cell.NumericCellValue;
                                    continue;
                                }
                                dr[item.Ordinal] = cell.ToString();
                            }
                        }

                        dt.Rows.Add(dr);
                    }
                    return dt;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

#endregion

        #region 导出
        private void btn_export_Click(object sender, EventArgs e)
        {
            try
            {
                var dt = dataGridView1.DataSource as DataTable;
                var path = "C:\\Users\\Administrator\\Desktop\\导出数据";
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                var customer = cbb_customer.Text;
                if (!string.IsNullOrWhiteSpace(textBox1.Text)) customer = textBox1.Text;
                var filename =path + $"\\{customer}-核算-{DateTime.Now:yyyyMMddHHmmss}.xlsx";      
                TableToExcelForXLS(dt, filename);

                SetText("【系统消息】导出成功！");
            }
            catch (Exception ex)
            {

                throw;
            }
        }


        private void btn_customerExport_Click(object sender, EventArgs e)
        {
            try
            {
                var dt = dataGridView1.DataSource as DataTable;
                var path = "C:\\Users\\Administrator\\Desktop\\导出数据";
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                var filename = path + $"\\{textBox1.Text}-账单-{DateTime.Now:yyyyMMddHHmmss}.xlsx"; 
                dt.Columns.Remove("省份");
                dt.Columns.Remove("快递大区");
                dt.Columns.Remove("上浮重量");
                dt.Columns.Remove("计价重量");
                dt.Columns.Remove("重量档位");
                if (dataGridView1.Columns["重量(克)"] != null)
                {
                    dt.Columns.Remove("重量(克)");
                }
                if (dataGridView1.Columns["计费重量(克)"] != null)
                {
                    dt.Columns.Remove("计费重量(克)");
                }
                if (dataGridView1.Columns["总邮资"] != null)
                {
                    dt.Columns.Remove("总邮资");
                }                    

                TableToExcelForXLS(dt, filename);
                SetText("【系统消息】导出成功！");
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        private void btn_exportCategory_Click(object sender, EventArgs e)
        {
            try
            {
                var dt = dataGridView1.DataSource as DataTable;
                var path = "C:\\Users\\Administrator\\Desktop\\导出数据\\分类账单";
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                var customers =  dt.AsEnumerable().GroupBy(row => row.Field<string>("寄件人"));
                  
                foreach (var item in customers)
                {
                    var customerName = item.Key.Replace('*','1');
                    var customerDt = item.CopyToDataTable();
                    if (customerDt.Rows.Count == 0) continue; // 如果没有数据则跳过
                    var customerFileName = $"{path}\\{customerName}.xlsx";
                    TableToExcelForXLS(customerDt, customerFileName);
                }

                SetText("【系统消息】导出成功！");
            }
            catch (Exception ex)
            {
                SetText("【系统消息】导出失败！");
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog dialog = new OpenFileDialog();
                dialog.Multiselect = true;
                dialog.Filter = "*.xls|*.xlsx";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    var fileNames = dialog.FileNames;
                    var resultDt = new DataTable("xls");
                    foreach (var fileName in fileNames)
                    {
                        var dt = GetDataTable(fileName,true);
                        resultDt.Merge(dt);
                    }
                    var path = "C:\\Users\\Administrator\\Desktop\\导出合并数据";
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }
                    var customerFileName = $"{path}\\{DateTime.Now.ToString("yyyyMMdd")}.xlsx";
                    TableToExcelForXLS(resultDt, customerFileName);
                    SetText($"【系统消息】导出成功！总行数：{resultDt.Rows.Count}");
                }
            }
            catch (Exception ex)
            {
                SetText($"【系统消息】{ex.Message}");
                return;
            }
        }

        public static void TableToExcelForXLS(DataTable dt, string file)
        {
            XSSFWorkbook hssfworkbook = new XSSFWorkbook();
            ISheet sheet = hssfworkbook.CreateSheet("Test");

            //表头
            IRow row = sheet.CreateRow(0);
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                ICell cell = row.CreateCell(i);
                cell.SetCellValue(dt.Columns[i].ColumnName);
            }

            //数据
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                IRow row1 = sheet.CreateRow(i + 1);
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    ICell cell = row1.CreateCell(j);
                    if (dt.Columns[j].ColumnName == "邮费")
                    {
                        cell.SetCellType(CellType.Numeric);
                        var str = dt.Rows[i][j].ToString();
                        var p = double.TryParse(str, out var outp) ? outp : 0;
                        cell.SetCellValue(p);
                    }
                    else
                    {
                        cell.SetCellValue(dt.Rows[i][j].ToString());
                    }
                }
            }
            IRow newRow = sheet.CreateRow(dt.Rows.Count + 1);
            ICell newCell = newRow.CreateCell(0);
            var total = dt.AsEnumerable().Sum(p => {
                var str = p.Field<string>("邮费").ToString();
                return double.TryParse(str, out var outp) ? outp : 0;
            });
            newCell.SetCellValue("合计：" + total.ToString());

            //转为字节数组
            MemoryStream stream = new MemoryStream();
            hssfworkbook.Write(stream);
            var buf = stream.ToArray();

            //保存为Excel文件
            using (FileStream fs = new FileStream(file, FileMode.Create, FileAccess.Write))
            {
                fs.Write(buf, 0, buf.Length);
                fs.Flush();
            }
        }
        #endregion

        #region 省、区、重量、邮费
        /// <summary>
        /// 获取地址中的省份信息
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        public string GetProvince(string address)
        {     
            var provinces = ProvinceService.GetAll();
            if (string.IsNullOrEmpty(address)) return string.Empty;
            foreach (var province in provinces)
            {
                if (address.Contains(province.Name))
                {
                    return province.Name;
                }
            }
            return string.Empty;
        }

        public T_ExpressArea  GetArea(int customerId, string province, bool isSpecialArea = false)
        {
            var areas = ExpressAreaService.GetByCustomerId(customerId, isSpecialArea);
            if (areas == null || !areas.Any())
            {
                SetText("【系统消息】快递大区未配置！");
                return null;
            }
            if (string.IsNullOrEmpty(province))
            {
                SetText("【系统消息】省份不能为空！");
                return null;
            }
            foreach (var area in areas)
            {
                if (area.ProvinceName.Contains(province))
                {
                    return area;
                }
            }
            return null;
        }

        public int GetWeight(int weight)
        {          
            return weight;
        }

        public T_WeightGrade GetWeightGrade(double weight, bool isSpecial = false)
        {
            var weightGrades = WeightGradeService.GetByExpressId(ExpressId, isSpecial);           
            foreach (var grade in weightGrades)
            {
                if (weight > grade.StartWeight && weight <= grade.EndWeight)
                {
                    return grade;
                }
            }
            return null;
        }

        public T_WeightGrade GetSpecialWeightGrade(double weight)
        {
            return GetWeightGrade(weight, true);
        }

        public double GetPrice(int customerId, int expressId, int areaId, T_WeightGrade weightGrade, double weight, bool isSpecial = false)
        {
            var price = PriceService.GetCustomerPrice(customerId, expressId, areaId, weightGrade.Id);
            if (price == null)
            {
                SetText("【系统消息】价格未配置！");
                return 0;
            }
            if (weightGrade.Name.Contains("续重"))
            {
                var grades = WeightGradeService.GetByExpressId(expressId, isSpecial);
                var maxGrade = grades.FirstOrDefault(p=> p.StartWeight < weightGrade.StartWeight  && p.EndWeight >= weightGrade.StartWeight);
                if (maxGrade == null)
                {
                    SetText("【系统消息】重量等级未配置！");
                    return 0;
                }
               
                var continuedWeight = (int)weight - maxGrade.EndWeight;
                var continuedWeightPrice = price.Price * continuedWeight;
                price = PriceService.GetCustomerPrice(customerId, expressId, areaId, maxGrade.Id);
                return price.Price + continuedWeightPrice;
            }
            return price.Price;
        }

        #endregion

        #region 进度条
        private delegate void SetPos(int ipos, string vinfo);

        private void SetPosBar(int ipos, string vinfo)
        {
            if (progressBar1.InvokeRequired)
            {
                SetPos d = new SetPos(SetPosBar);
                Invoke(d, new object[] { ipos, vinfo });
            }
            else
            {
                this.progressBar1.Value = ipos;
                this.progressBar1.Refresh();
            }
        }
        #endregion

        #region 计算

        private Thread thread = null;

        private void btn_calculate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb_floatingWeight.Text.Trim()))
            {
                MessageBox.Show("【系统消息】请先输入上浮重量，不上浮输入0。");
                return;
            }
            var dt = dataGridView1.DataSource as DataTable;
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("【系统消息】请先导入数据");
                return;
            } 
            SetText($"【系统消息】当前客户：{cbb_customer.Text}，上浮重量：{tb_floatingWeight.Text.Trim()}KG，{(cb_charging.Checked ? "退货计费":"退货不计费")}。");
            SetText($"【系统消息】重量计算方式：{radioButtonText}，计量单位：{radioButtonWeightText}");

            var field_address = "";
            if (lb_express.Text.Contains("顺丰"))
                field_address = FieldConfigService.GetByCode("SF_Address")?.FieldValue;
            if (lb_express.Text.Contains("邮政"))
                field_address = FieldConfigService.GetByCode("EMS_Address")?.FieldValue;
            if (string.IsNullOrWhiteSpace(field_address))
            {
                MessageBox.Show("【系统消息】请先配置字段");
                return;
            }
            var field_weight = "";
            if (lb_express.Text.Contains("顺丰"))
                field_weight = FieldConfigService.GetByCode("SF_Weight")?.FieldValue;
            if (lb_express.Text.Contains("邮政"))
                field_weight = FieldConfigService.GetByCode("EMS_Weight")?.FieldValue;
            if (string.IsNullOrWhiteSpace(field_weight))
            {
                MessageBox.Show("【系统消息】请先配置字段");
                return;
            }
            thread = new Thread(new ThreadStart(() => Calculate(dt, field_address , field_weight)));
            thread.Start();
        }

        /// <summary>
        /// 计算
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="field_address"></param>
        /// <param name="field_weight"></param>
        private void Calculate(DataTable dt, string field_address, string field_weight)
        {
            var index = 0;
            var totalPrice = 0d;
            var count = dt.Rows.Count;
            var pageCount = 100;
            var pageSize = count / pageCount;
            var page = 0;
            try
            {
                foreach (DataRow row in dt.Rows)
                {
                    // 进度条
                    index++;
                    if (index >= page * pageSize) page++;                    
                    if (index == count) page = pageCount;
                    if (page > 100) page = 100;
                    SetPosBar(page, "");
                    // 跳过合计行和空行
                    if (row[0].ToString() == "合计" || row[0].ToString() == "") continue;
                    // 省份
                    var address = row[field_address].ToString().Trim();
                    var province = GetProvince(address);
                    row["省份"] = province;
                    // 大区
                    T_ExpressArea area = null;
                    if (lb_express.Text.Contains("顺丰") && cb_isDifferentiateType.Checked)
                    {
                        var goodsType = row["产品类型"].ToString().Trim();
                        if (goodsType == SFGoodsTypeEnum.电商标快.ToString())
                        {
                            area = GetArea(CustomerId, province, true);
                            row["快递大区"] = area.AreaName;
                        }
                    }
                    if (area == null)
                    {
                        area = GetArea(CustomerId, province);
                        row["快递大区"] = area.AreaName;
                    }    
                    // 重量 & 换算
                    var weightStr = row[field_weight].ToString().Trim();
                    var weight = 0d;
                    if (rb_g.Checked)
                    {
                        var weight_g = Convert.ToInt32(weightStr);
                        weight = weight_g / 1000d;
                    }
                    else if (rb_kg.Checked) weight = Convert.ToDouble(weightStr);
                    // 压称重量
                    var floatingWeight = Convert.ToDouble(tb_floatingWeight.Text.Trim());
                    if (floatingWeight > 0d) weight = weight + floatingWeight;
                    row["上浮重量"] = floatingWeight;
                    row["计费重量(千克)"] = weight;
                    // 计价重量
                    if (rb_1.Checked) weight = Math.Ceiling(weight);
                    else if (rb_2.Checked)
                    {
                        weight = Math.Round(weight, 1, MidpointRounding.AwayFromZero);
                        weight = Math.Ceiling(weight);
                    }
                    else if (rb_3.Checked) weight = Math.Round(weight, 1, MidpointRounding.AwayFromZero);
                    row["计价重量"] = weight;
                    // 计价方式
                    if (rb_price_kg.Checked)
                    {
                        // 重量档位
                        var weightGrade = GetWeightGrade(weight);
                        // 特殊计价：区分电商、填仓
                        var isspecial = false;
                        if (CustomerId == 15)
                        {
                            weightGrade = GetSpecialWeightGrade(weight);
                            isspecial = true;
                        }
                        if (lb_express.Text.Contains("顺丰") && cb_isDifferentiateType.Checked)
                        {
                            var goodsType = row["产品类型"].ToString().Trim();
                            if (goodsType == SFGoodsTypeEnum.电商标快.ToString())
                            {
                                weightGrade = GetSpecialWeightGrade(weight);
                                isspecial = true;
                            }
                        }
                        row["重量档位"] = weightGrade.Name;
                        // 邮费
                        var price = GetPrice(CustomerId, ExpressId, area.Id, weightGrade, weight, isspecial);
                        row["邮费"] = price;
                        totalPrice = totalPrice + price;
                    }
                }
                lb_total.Text = $"总邮费: {totalPrice}元";
                SetText($"【系统消息】总邮费为：{totalPrice}元");
            }
            catch (Exception ex)
            {
                SetText($"【系统错误】{ex.Message}");
                SetText($"【系统错误】错误行号：{index + 1}");
            }
        }
        #endregion

        #region ListBox消息
        /// <summary>
        /// 委托
        /// </summary>
        /// <param name="text"></param>
        private delegate void SetTextDelegate(string text);
        /// <summary>
        /// 提示框累加信息
        /// </summary>
        /// <param name="text">提示信息</param>
        private void SetText(string text)
        {
            if (listBox1.InvokeRequired)
            {
                SetTextDelegate d = new SetTextDelegate(SetText);
                Invoke(d, new object[] { text });
            }
            else
            {
                if (!this.listBox1.IsDisposed)
                {
                    this.listBox1.Items.Add(text + "\n");
                    liasbox();
                }
            }

        }

        /// <summary>
        /// listBox自动下拉
        /// </summary>
        public void liasbox()
        {
            this.listBox1.SelectedIndex = this.listBox1.Items.Count - 1;
            this.listBox1.SelectedIndex = -1;
        }
        #endregion

        #region 菜单

        private void 客户列表ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CustomerManagement form = new CustomerManagement();
            form.ShowDialog();
            if (form.DialogResult == DialogResult.Cancel)
            {
                LoadCustomer();
            }
        }

        private void 客户发件人管理ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SenderManagement form = new SenderManagement();
            form.ShowDialog();
        }

        private void 快递公司管理ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExpressCompanyManagement form = new ExpressCompanyManagement();
            form.ShowDialog();
        }

        private void 价格配置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PriceManagement form = new PriceManagement();
            form.ShowDialog();
        }

        private void 省市区配置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ProvinceManagement form = new ProvinceManagement();
            form.ShowDialog();
        }

        private void 快递大区配置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExpressAreaManagement form = new ExpressAreaManagement();
            form.ShowDialog();
        }

        private void 重量等级配置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WeightGradeManagement form = new WeightGradeManagement();
            form.ShowDialog();
        }

        private void 系统参数配置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SystemConfigManagement form = new SystemConfigManagement();
            form.ShowDialog();
        }
        private void 邮政速递ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            CancelOrder form = new CancelOrder();
            var dialog = form.ShowDialog();
            if (dialog == DialogResult.Cancel)
            {
                this.Show();
            }
        }

        private void 字段配置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FieldConfig config = new FieldConfig();
            config.ShowDialog();
        }

        private void 固定价格配置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FixedPriceConfig form = new FixedPriceConfig();
            form.ShowDialog();
        }

        private void 快递产品类型配置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExpressTypeManagement form = new ExpressTypeManagement();
            form.ShowDialog();
        }
        #endregion

        #region 计重方式
        private string radioButtonText = "直接取整";

        private void rb_1_CheckedChanged(object sender, EventArgs e)
        {
            var radioButton = (RadioButton)sender;
            radioButtonText = radioButton.Text;
        }

        private string radioButtonWeightText = "克";
        private void rb_g_CheckedChanged(object sender, EventArgs e)
        {
            var radioButton = (RadioButton)sender;
            radioButtonWeightText = radioButton.Text;
        } 
        #endregion
    }
}
