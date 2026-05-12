namespace 核算
{
    partial class MainForm
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.btn_import = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.tb_floatingWeight = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.button1 = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.btn_exportCategory = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cb_isDifferentiateType = new System.Windows.Forms.CheckBox();
            this.cb_charging = new System.Windows.Forms.CheckBox();
            this.cbb_customer = new System.Windows.Forms.ComboBox();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.btn_calculate = new System.Windows.Forms.Button();
            this.btn_export = new System.Windows.Forms.Button();
            this.btn_customerExport = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.tableLayoutPanel9 = new System.Windows.Forms.TableLayoutPanel();
            this.rb_kg = new System.Windows.Forms.RadioButton();
            this.rb_g = new System.Windows.Forms.RadioButton();
            this.tableLayoutPanel7 = new System.Windows.Forms.TableLayoutPanel();
            this.rb_3 = new System.Windows.Forms.RadioButton();
            this.rb_1 = new System.Windows.Forms.RadioButton();
            this.rb_2 = new System.Windows.Forms.RadioButton();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.rb_price_bk = new System.Windows.Forms.RadioButton();
            this.rb_price_kg = new System.Windows.Forms.RadioButton();
            this.label8 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lb_remarks = new System.Windows.Forms.Label();
            this.lb_express = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.客户管理ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.客户列表ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.客户发件人管理ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.参数配置ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.快递公司管理ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.快递产品类型配置ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.省市区配置ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.快递大区配置ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.重量等级配置ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.价格配置ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.系统参数配置ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.字段配置ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.固定价格配置ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.改址撤单ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.邮政速递ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.lb_total = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.tableLayoutPanel9.SuspendLayout();
            this.tableLayoutPanel7.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_import
            // 
            this.btn_import.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_import.Location = new System.Drawing.Point(4, 4);
            this.btn_import.Margin = new System.Windows.Forms.Padding(4);
            this.btn_import.Name = "btn_import";
            this.btn_import.Size = new System.Drawing.Size(60, 22);
            this.btn_import.TabIndex = 0;
            this.btn_import.Text = "导入";
            this.btn_import.UseVisualStyleBackColor = true;
            this.btn_import.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(4, 3);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(118, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "客户：";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tableLayoutPanel2.SetColumnSpan(this.dataGridView1, 2);
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(1, 186);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(1);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 30;
            this.dataGridView1.Size = new System.Drawing.Size(1382, 465);
            this.dataGridView1.TabIndex = 2;
            // 
            // listBox1
            // 
            this.tableLayoutPanel4.SetColumnSpan(this.listBox1, 2);
            this.listBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 23;
            this.listBox1.Location = new System.Drawing.Point(0, 0);
            this.listBox1.Margin = new System.Windows.Forms.Padding(0);
            this.listBox1.Name = "listBox1";
            this.tableLayoutPanel4.SetRowSpan(this.listBox1, 2);
            this.listBox1.ScrollAlwaysVisible = true;
            this.listBox1.Size = new System.Drawing.Size(688, 157);
            this.listBox1.TabIndex = 4;
            // 
            // tb_floatingWeight
            // 
            this.tb_floatingWeight.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tb_floatingWeight.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.tb_floatingWeight.Location = new System.Drawing.Point(130, 34);
            this.tb_floatingWeight.Margin = new System.Windows.Forms.Padding(4);
            this.tb_floatingWeight.Name = "tb_floatingWeight";
            this.tb_floatingWeight.Size = new System.Drawing.Size(363, 29);
            this.tb_floatingWeight.TabIndex = 6;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 6;
            this.tableLayoutPanel2.SetColumnSpan(this.tableLayoutPanel1, 2);
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 9.105083F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 26.82117F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.697866F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.93145F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 19.46858F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.97584F));
            this.tableLayoutPanel1.Controls.Add(this.button1, 5, 1);
            this.tableLayoutPanel1.Controls.Add(this.label10, 2, 4);
            this.tableLayoutPanel1.Controls.Add(this.btn_exportCategory, 4, 1);
            this.tableLayoutPanel1.Controls.Add(this.label5, 2, 2);
            this.tableLayoutPanel1.Controls.Add(this.label7, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.label9, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.label3, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.cb_isDifferentiateType, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.cb_charging, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.cbb_customer, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.tb_floatingWeight, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel3, 4, 0);
            this.tableLayoutPanel1.Controls.Add(this.label2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel9, 3, 2);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel7, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel5, 3, 4);
            this.tableLayoutPanel1.Controls.Add(this.label8, 4, 2);
            this.tableLayoutPanel1.Controls.Add(this.label6, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.lb_remarks, 5, 2);
            this.tableLayoutPanel1.Controls.Add(this.lb_express, 3, 1);
            this.tableLayoutPanel1.Controls.Add(this.textBox1, 2, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 35);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.MinimumSize = new System.Drawing.Size(0, 150);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 5;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1384, 150);
            this.tableLayoutPanel1.TabIndex = 7;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button1.Location = new System.Drawing.Point(1179, 34);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(88, 22);
            this.button1.TabIndex = 14;
            this.button1.Text = "Excel合并";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // label10
            // 
            this.label10.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.label10.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label10.Location = new System.Drawing.Point(501, 133);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(112, 20);
            this.label10.TabIndex = 1;
            this.label10.Text = "价格计算：";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btn_exportCategory
            // 
            this.btn_exportCategory.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_exportCategory.Location = new System.Drawing.Point(910, 34);
            this.btn_exportCategory.Margin = new System.Windows.Forms.Padding(4);
            this.btn_exportCategory.Name = "btn_exportCategory";
            this.btn_exportCategory.Size = new System.Drawing.Size(88, 22);
            this.btn_exportCategory.TabIndex = 0;
            this.btn_exportCategory.Text = "导出分类结果";
            this.btn_exportCategory.UseVisualStyleBackColor = true;
            this.btn_exportCategory.Click += new System.EventHandler(this.btn_exportCategory_Click);
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label5.Location = new System.Drawing.Point(501, 65);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(112, 20);
            this.label5.TabIndex = 1;
            this.label5.Text = "重量单位：";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label7.Location = new System.Drawing.Point(4, 90);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(118, 30);
            this.label7.TabIndex = 1;
            this.label7.Text = "重量计算方式：";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label9
            // 
            this.label9.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label9.Location = new System.Drawing.Point(4, 120);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(118, 46);
            this.label9.TabIndex = 1;
            this.label9.Text = "是否区分产品：";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label3.Location = new System.Drawing.Point(4, 60);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(118, 30);
            this.label3.TabIndex = 1;
            this.label3.Text = "是否退货计费：";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cb_isDifferentiateType
            // 
            this.cb_isDifferentiateType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cb_isDifferentiateType.AutoSize = true;
            this.cb_isDifferentiateType.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cb_isDifferentiateType.Location = new System.Drawing.Point(130, 129);
            this.cb_isDifferentiateType.Margin = new System.Windows.Forms.Padding(4);
            this.cb_isDifferentiateType.Name = "cb_isDifferentiateType";
            this.cb_isDifferentiateType.Size = new System.Drawing.Size(363, 27);
            this.cb_isDifferentiateType.TabIndex = 7;
            this.cb_isDifferentiateType.Text = "区分";
            this.cb_isDifferentiateType.UseVisualStyleBackColor = true;
            // 
            // cb_charging
            // 
            this.cb_charging.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cb_charging.AutoSize = true;
            this.cb_charging.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cb_charging.Location = new System.Drawing.Point(130, 64);
            this.cb_charging.Margin = new System.Windows.Forms.Padding(4);
            this.cb_charging.Name = "cb_charging";
            this.cb_charging.Size = new System.Drawing.Size(363, 22);
            this.cb_charging.TabIndex = 7;
            this.cb_charging.Text = "退货计费";
            this.cb_charging.UseVisualStyleBackColor = true;
            // 
            // cbb_customer
            // 
            this.cbb_customer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cbb_customer.DisplayMember = "CustomerName";
            this.cbb_customer.DropDownHeight = 100;
            this.cbb_customer.FormattingEnabled = true;
            this.cbb_customer.IntegralHeight = false;
            this.cbb_customer.ItemHeight = 23;
            this.cbb_customer.Location = new System.Drawing.Point(129, 2);
            this.cbb_customer.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.cbb_customer.Name = "cbb_customer";
            this.cbb_customer.Size = new System.Drawing.Size(365, 31);
            this.cbb_customer.TabIndex = 10;
            this.cbb_customer.ValueMember = "Id";
            this.cbb_customer.SelectedIndexChanged += new System.EventHandler(this.cbb_customer_SelectedIndexChanged);
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 4;
            this.tableLayoutPanel1.SetColumnSpan(this.tableLayoutPanel3, 2);
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel3.Controls.Add(this.btn_calculate, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.btn_export, 2, 0);
            this.tableLayoutPanel3.Controls.Add(this.btn_import, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.btn_customerExport, 3, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(906, 0);
            this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(478, 30);
            this.tableLayoutPanel3.TabIndex = 8;
            // 
            // btn_calculate
            // 
            this.btn_calculate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.btn_calculate.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_calculate.Location = new System.Drawing.Point(123, 4);
            this.btn_calculate.Margin = new System.Windows.Forms.Padding(4);
            this.btn_calculate.Name = "btn_calculate";
            this.btn_calculate.Size = new System.Drawing.Size(65, 22);
            this.btn_calculate.TabIndex = 0;
            this.btn_calculate.Text = "计算";
            this.btn_calculate.UseVisualStyleBackColor = true;
            this.btn_calculate.Click += new System.EventHandler(this.btn_calculate_Click);
            // 
            // btn_export
            // 
            this.btn_export.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_export.Location = new System.Drawing.Point(242, 4);
            this.btn_export.Margin = new System.Windows.Forms.Padding(4);
            this.btn_export.Name = "btn_export";
            this.btn_export.Size = new System.Drawing.Size(88, 22);
            this.btn_export.TabIndex = 0;
            this.btn_export.Text = "导出核算账单";
            this.btn_export.UseVisualStyleBackColor = true;
            this.btn_export.Click += new System.EventHandler(this.btn_export_Click);
            // 
            // btn_customerExport
            // 
            this.btn_customerExport.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_customerExport.Location = new System.Drawing.Point(361, 4);
            this.btn_customerExport.Margin = new System.Windows.Forms.Padding(4);
            this.btn_customerExport.Name = "btn_customerExport";
            this.btn_customerExport.Size = new System.Drawing.Size(89, 22);
            this.btn_customerExport.TabIndex = 0;
            this.btn_customerExport.Text = "导出客户账单";
            this.btn_customerExport.UseVisualStyleBackColor = true;
            this.btn_customerExport.Click += new System.EventHandler(this.btn_customerExport_Click);
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(4, 33);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(118, 23);
            this.label2.TabIndex = 1;
            this.label2.Text = "压秤：";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tableLayoutPanel9
            // 
            this.tableLayoutPanel9.ColumnCount = 2;
            this.tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel9.Controls.Add(this.rb_kg, 1, 0);
            this.tableLayoutPanel9.Controls.Add(this.rb_g, 0, 0);
            this.tableLayoutPanel9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel9.Location = new System.Drawing.Point(617, 60);
            this.tableLayoutPanel9.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel9.Name = "tableLayoutPanel9";
            this.tableLayoutPanel9.RowCount = 1;
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel9.Size = new System.Drawing.Size(289, 30);
            this.tableLayoutPanel9.TabIndex = 12;
            // 
            // rb_kg
            // 
            this.rb_kg.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.rb_kg.AutoSize = true;
            this.rb_kg.Location = new System.Drawing.Point(147, 3);
            this.rb_kg.Name = "rb_kg";
            this.rb_kg.Size = new System.Drawing.Size(139, 24);
            this.rb_kg.TabIndex = 0;
            this.rb_kg.Text = "千克";
            this.rb_kg.UseVisualStyleBackColor = true;
            this.rb_kg.CheckedChanged += new System.EventHandler(this.rb_g_CheckedChanged);
            // 
            // rb_g
            // 
            this.rb_g.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.rb_g.AutoSize = true;
            this.rb_g.Checked = true;
            this.rb_g.Location = new System.Drawing.Point(3, 3);
            this.rb_g.Name = "rb_g";
            this.rb_g.Size = new System.Drawing.Size(138, 24);
            this.rb_g.TabIndex = 0;
            this.rb_g.TabStop = true;
            this.rb_g.Text = "克";
            this.rb_g.UseVisualStyleBackColor = true;
            this.rb_g.CheckedChanged += new System.EventHandler(this.rb_g_CheckedChanged);
            // 
            // tableLayoutPanel7
            // 
            this.tableLayoutPanel7.ColumnCount = 3;
            this.tableLayoutPanel1.SetColumnSpan(this.tableLayoutPanel7, 3);
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34.06593F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65.93407F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 449F));
            this.tableLayoutPanel7.Controls.Add(this.rb_3, 2, 0);
            this.tableLayoutPanel7.Controls.Add(this.rb_1, 0, 0);
            this.tableLayoutPanel7.Controls.Add(this.rb_2, 1, 0);
            this.tableLayoutPanel7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel7.Location = new System.Drawing.Point(126, 90);
            this.tableLayoutPanel7.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel7.Name = "tableLayoutPanel7";
            this.tableLayoutPanel7.RowCount = 1;
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel7.Size = new System.Drawing.Size(780, 30);
            this.tableLayoutPanel7.TabIndex = 13;
            // 
            // rb_3
            // 
            this.rb_3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.rb_3.AutoSize = true;
            this.rb_3.Location = new System.Drawing.Point(333, 3);
            this.rb_3.Name = "rb_3";
            this.rb_3.Size = new System.Drawing.Size(444, 24);
            this.rb_3.TabIndex = 0;
            this.rb_3.TabStop = true;
            this.rb_3.Text = "百分位取整后保留十分位";
            this.rb_3.UseVisualStyleBackColor = true;
            this.rb_3.CheckedChanged += new System.EventHandler(this.rb_1_CheckedChanged);
            // 
            // rb_1
            // 
            this.rb_1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.rb_1.AutoSize = true;
            this.rb_1.Checked = true;
            this.rb_1.Location = new System.Drawing.Point(3, 3);
            this.rb_1.Name = "rb_1";
            this.rb_1.Size = new System.Drawing.Size(106, 24);
            this.rb_1.TabIndex = 0;
            this.rb_1.TabStop = true;
            this.rb_1.Text = "直接取整";
            this.rb_1.UseVisualStyleBackColor = true;
            this.rb_1.CheckedChanged += new System.EventHandler(this.rb_1_CheckedChanged);
            // 
            // rb_2
            // 
            this.rb_2.AutoSize = true;
            this.rb_2.Location = new System.Drawing.Point(115, 3);
            this.rb_2.Name = "rb_2";
            this.rb_2.Size = new System.Drawing.Size(212, 24);
            this.rb_2.TabIndex = 0;
            this.rb_2.TabStop = true;
            this.rb_2.Text = "百分位四舍五入后向上取整";
            this.rb_2.UseVisualStyleBackColor = true;
            this.rb_2.CheckedChanged += new System.EventHandler(this.rb_1_CheckedChanged);
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.ColumnCount = 2;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel5.Controls.Add(this.rb_price_bk, 1, 0);
            this.tableLayoutPanel5.Controls.Add(this.rb_price_kg, 0, 0);
            this.tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel5.Location = new System.Drawing.Point(617, 120);
            this.tableLayoutPanel5.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 1;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(289, 46);
            this.tableLayoutPanel5.TabIndex = 12;
            // 
            // rb_price_bk
            // 
            this.rb_price_bk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.rb_price_bk.AutoSize = true;
            this.rb_price_bk.Location = new System.Drawing.Point(147, 9);
            this.rb_price_bk.Name = "rb_price_bk";
            this.rb_price_bk.Size = new System.Drawing.Size(139, 27);
            this.rb_price_bk.TabIndex = 0;
            this.rb_price_bk.Text = "计算到十分位";
            this.rb_price_bk.UseVisualStyleBackColor = true;
            this.rb_price_bk.CheckedChanged += new System.EventHandler(this.rb_g_CheckedChanged);
            // 
            // rb_price_kg
            // 
            this.rb_price_kg.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.rb_price_kg.AutoSize = true;
            this.rb_price_kg.Checked = true;
            this.rb_price_kg.Location = new System.Drawing.Point(3, 9);
            this.rb_price_kg.Name = "rb_price_kg";
            this.rb_price_kg.Size = new System.Drawing.Size(138, 27);
            this.rb_price_kg.TabIndex = 0;
            this.rb_price_kg.TabStop = true;
            this.rb_price_kg.Text = "整公斤";
            this.rb_price_kg.UseVisualStyleBackColor = true;
            this.rb_price_kg.CheckedChanged += new System.EventHandler(this.rb_g_CheckedChanged);
            // 
            // label8
            // 
            this.label8.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(909, 63);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(263, 23);
            this.label8.TabIndex = 11;
            this.label8.Text = "备注：";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(500, 33);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(114, 23);
            this.label6.TabIndex = 11;
            this.label6.Text = "快递公司：";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lb_remarks
            // 
            this.lb_remarks.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lb_remarks.AutoSize = true;
            this.lb_remarks.Location = new System.Drawing.Point(1178, 63);
            this.lb_remarks.Name = "lb_remarks";
            this.lb_remarks.Size = new System.Drawing.Size(203, 23);
            this.lb_remarks.TabIndex = 11;
            // 
            // lb_express
            // 
            this.lb_express.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lb_express.AutoSize = true;
            this.lb_express.Location = new System.Drawing.Point(620, 33);
            this.lb_express.Name = "lb_express";
            this.lb_express.Size = new System.Drawing.Size(283, 23);
            this.lb_express.TabIndex = 11;
            // 
            // textBox1
            // 
            this.textBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.SetColumnSpan(this.textBox1, 2);
            this.textBox1.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.textBox1.Location = new System.Drawing.Point(507, 3);
            this.textBox1.Margin = new System.Windows.Forms.Padding(10, 3, 10, 3);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(389, 29);
            this.textBox1.TabIndex = 15;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.dataGridView1, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel1, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.menuStrip1, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel4, 0, 3);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 4;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 70.87379F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 29.12621F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1384, 845);
            this.tableLayoutPanel2.TabIndex = 8;
            // 
            // menuStrip1
            // 
            this.tableLayoutPanel2.SetColumnSpan(this.menuStrip1, 2);
            this.menuStrip1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.客户管理ToolStripMenuItem,
            this.参数配置ToolStripMenuItem,
            this.改址撤单ToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(12, 4, 0, 4);
            this.menuStrip1.Size = new System.Drawing.Size(1384, 35);
            this.menuStrip1.TabIndex = 8;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // 客户管理ToolStripMenuItem
            // 
            this.客户管理ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.客户列表ToolStripMenuItem,
            this.客户发件人管理ToolStripMenuItem});
            this.客户管理ToolStripMenuItem.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.客户管理ToolStripMenuItem.Name = "客户管理ToolStripMenuItem";
            this.客户管理ToolStripMenuItem.Size = new System.Drawing.Size(92, 27);
            this.客户管理ToolStripMenuItem.Text = "客户管理";
            // 
            // 客户列表ToolStripMenuItem
            // 
            this.客户列表ToolStripMenuItem.Name = "客户列表ToolStripMenuItem";
            this.客户列表ToolStripMenuItem.Size = new System.Drawing.Size(213, 28);
            this.客户列表ToolStripMenuItem.Text = "客户列表";
            this.客户列表ToolStripMenuItem.Click += new System.EventHandler(this.客户列表ToolStripMenuItem_Click);
            // 
            // 客户发件人管理ToolStripMenuItem
            // 
            this.客户发件人管理ToolStripMenuItem.Name = "客户发件人管理ToolStripMenuItem";
            this.客户发件人管理ToolStripMenuItem.Size = new System.Drawing.Size(213, 28);
            this.客户发件人管理ToolStripMenuItem.Text = "客户发件人管理";
            this.客户发件人管理ToolStripMenuItem.Click += new System.EventHandler(this.客户发件人管理ToolStripMenuItem_Click);
            // 
            // 参数配置ToolStripMenuItem
            // 
            this.参数配置ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.快递公司管理ToolStripMenuItem,
            this.快递产品类型配置ToolStripMenuItem,
            this.省市区配置ToolStripMenuItem,
            this.快递大区配置ToolStripMenuItem,
            this.重量等级配置ToolStripMenuItem,
            this.价格配置ToolStripMenuItem,
            this.系统参数配置ToolStripMenuItem,
            this.字段配置ToolStripMenuItem,
            this.固定价格配置ToolStripMenuItem});
            this.参数配置ToolStripMenuItem.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.参数配置ToolStripMenuItem.Name = "参数配置ToolStripMenuItem";
            this.参数配置ToolStripMenuItem.Size = new System.Drawing.Size(92, 27);
            this.参数配置ToolStripMenuItem.Text = "参数配置";
            // 
            // 快递公司管理ToolStripMenuItem
            // 
            this.快递公司管理ToolStripMenuItem.Name = "快递公司管理ToolStripMenuItem";
            this.快递公司管理ToolStripMenuItem.Size = new System.Drawing.Size(230, 28);
            this.快递公司管理ToolStripMenuItem.Text = "快递公司管理";
            this.快递公司管理ToolStripMenuItem.Click += new System.EventHandler(this.快递公司管理ToolStripMenuItem_Click);
            // 
            // 快递产品类型配置ToolStripMenuItem
            // 
            this.快递产品类型配置ToolStripMenuItem.Name = "快递产品类型配置ToolStripMenuItem";
            this.快递产品类型配置ToolStripMenuItem.Size = new System.Drawing.Size(230, 28);
            this.快递产品类型配置ToolStripMenuItem.Text = "快递产品类型配置";
            this.快递产品类型配置ToolStripMenuItem.Click += new System.EventHandler(this.快递产品类型配置ToolStripMenuItem_Click);
            // 
            // 省市区配置ToolStripMenuItem
            // 
            this.省市区配置ToolStripMenuItem.Name = "省市区配置ToolStripMenuItem";
            this.省市区配置ToolStripMenuItem.Size = new System.Drawing.Size(230, 28);
            this.省市区配置ToolStripMenuItem.Text = "省市区配置";
            this.省市区配置ToolStripMenuItem.Click += new System.EventHandler(this.省市区配置ToolStripMenuItem_Click);
            // 
            // 快递大区配置ToolStripMenuItem
            // 
            this.快递大区配置ToolStripMenuItem.Name = "快递大区配置ToolStripMenuItem";
            this.快递大区配置ToolStripMenuItem.Size = new System.Drawing.Size(230, 28);
            this.快递大区配置ToolStripMenuItem.Text = "快递大区配置";
            this.快递大区配置ToolStripMenuItem.Click += new System.EventHandler(this.快递大区配置ToolStripMenuItem_Click);
            // 
            // 重量等级配置ToolStripMenuItem
            // 
            this.重量等级配置ToolStripMenuItem.Name = "重量等级配置ToolStripMenuItem";
            this.重量等级配置ToolStripMenuItem.Size = new System.Drawing.Size(230, 28);
            this.重量等级配置ToolStripMenuItem.Text = "重量等级配置";
            this.重量等级配置ToolStripMenuItem.Click += new System.EventHandler(this.重量等级配置ToolStripMenuItem_Click);
            // 
            // 价格配置ToolStripMenuItem
            // 
            this.价格配置ToolStripMenuItem.Name = "价格配置ToolStripMenuItem";
            this.价格配置ToolStripMenuItem.Size = new System.Drawing.Size(230, 28);
            this.价格配置ToolStripMenuItem.Text = "价格配置";
            this.价格配置ToolStripMenuItem.Click += new System.EventHandler(this.价格配置ToolStripMenuItem_Click);
            // 
            // 系统参数配置ToolStripMenuItem
            // 
            this.系统参数配置ToolStripMenuItem.Name = "系统参数配置ToolStripMenuItem";
            this.系统参数配置ToolStripMenuItem.Size = new System.Drawing.Size(230, 28);
            this.系统参数配置ToolStripMenuItem.Text = "系统参数配置";
            this.系统参数配置ToolStripMenuItem.Click += new System.EventHandler(this.系统参数配置ToolStripMenuItem_Click);
            // 
            // 字段配置ToolStripMenuItem
            // 
            this.字段配置ToolStripMenuItem.Name = "字段配置ToolStripMenuItem";
            this.字段配置ToolStripMenuItem.Size = new System.Drawing.Size(230, 28);
            this.字段配置ToolStripMenuItem.Text = "字段配置";
            this.字段配置ToolStripMenuItem.Click += new System.EventHandler(this.字段配置ToolStripMenuItem_Click);
            // 
            // 固定价格配置ToolStripMenuItem
            // 
            this.固定价格配置ToolStripMenuItem.Name = "固定价格配置ToolStripMenuItem";
            this.固定价格配置ToolStripMenuItem.Size = new System.Drawing.Size(230, 28);
            this.固定价格配置ToolStripMenuItem.Text = "固定价格配置";
            this.固定价格配置ToolStripMenuItem.Click += new System.EventHandler(this.固定价格配置ToolStripMenuItem_Click);
            // 
            // 改址撤单ToolStripMenuItem
            // 
            this.改址撤单ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.邮政速递ToolStripMenuItem});
            this.改址撤单ToolStripMenuItem.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.改址撤单ToolStripMenuItem.Name = "改址撤单ToolStripMenuItem";
            this.改址撤单ToolStripMenuItem.Size = new System.Drawing.Size(92, 27);
            this.改址撤单ToolStripMenuItem.Text = "改址撤单";
            // 
            // 邮政速递ToolStripMenuItem
            // 
            this.邮政速递ToolStripMenuItem.Name = "邮政速递ToolStripMenuItem";
            this.邮政速递ToolStripMenuItem.Size = new System.Drawing.Size(179, 28);
            this.邮政速递ToolStripMenuItem.Text = "邮政速递-8";
            this.邮政速递ToolStripMenuItem.Click += new System.EventHandler(this.邮政速递ToolStripMenuItem_Click);
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 4;
            this.tableLayoutPanel2.SetColumnSpan(this.tableLayoutPanel4, 2);
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel4.Controls.Add(this.lb_total, 3, 0);
            this.tableLayoutPanel4.Controls.Add(this.listBox1, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.progressBar1, 0, 2);
            this.tableLayoutPanel4.Controls.Add(this.label4, 2, 1);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(3, 655);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 3;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 138F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(1378, 187);
            this.tableLayoutPanel4.TabIndex = 9;
            // 
            // lb_total
            // 
            this.lb_total.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lb_total.AutoSize = true;
            this.lb_total.Location = new System.Drawing.Point(1035, 0);
            this.lb_total.Name = "lb_total";
            this.lb_total.Size = new System.Drawing.Size(340, 19);
            this.lb_total.TabIndex = 0;
            this.lb_total.Text = "总计：";
            this.lb_total.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // progressBar1
            // 
            this.progressBar1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel4.SetColumnSpan(this.progressBar1, 4);
            this.progressBar1.Location = new System.Drawing.Point(0, 160);
            this.progressBar1.Margin = new System.Windows.Forms.Padding(0);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(1378, 23);
            this.progressBar1.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(691, 76);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(338, 23);
            this.label4.TabIndex = 11;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1384, 845);
            this.Controls.Add(this.tableLayoutPanel2);
            this.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(1400, 814);
            this.Name = "MainForm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "快递费用核算";
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel9.ResumeLayout(false);
            this.tableLayoutPanel9.PerformLayout();
            this.tableLayoutPanel7.ResumeLayout(false);
            this.tableLayoutPanel7.PerformLayout();
            this.tableLayoutPanel5.ResumeLayout(false);
            this.tableLayoutPanel5.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn_import;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TextBox tb_floatingWeight;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem 参数配置ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 快递公司管理ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 省市区配置ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 快递大区配置ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 价格配置ToolStripMenuItem;
        private System.Windows.Forms.CheckBox cb_charging;
        private System.Windows.Forms.ToolStripMenuItem 重量等级配置ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 系统参数配置ToolStripMenuItem;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Button btn_calculate;
        private System.Windows.Forms.Button btn_export;
        private System.Windows.Forms.ToolStripMenuItem 客户管理ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 客户列表ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 客户发件人管理ToolStripMenuItem;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.Label lb_total;
        private System.Windows.Forms.ToolStripMenuItem 改址撤单ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 邮政速递ToolStripMenuItem;
        private System.Windows.Forms.ComboBox cbb_customer;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RadioButton rb_1;
        private System.Windows.Forms.RadioButton rb_2;
        private System.Windows.Forms.RadioButton rb_3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.RadioButton rb_g;
        private System.Windows.Forms.RadioButton rb_kg;
        private System.Windows.Forms.Button btn_customerExport;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ToolStripMenuItem 字段配置ToolStripMenuItem;
        private System.Windows.Forms.Label lb_express;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.ToolStripMenuItem 固定价格配置ToolStripMenuItem;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel9;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel7;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lb_remarks;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.CheckBox cb_isDifferentiateType;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.RadioButton rb_price_bk;
        private System.Windows.Forms.RadioButton rb_price_kg;
        private System.Windows.Forms.ToolStripMenuItem 快递产品类型配置ToolStripMenuItem;
        private System.Windows.Forms.Button btn_exportCategory;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textBox1;
    }
}

