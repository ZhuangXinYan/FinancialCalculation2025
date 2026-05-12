using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static 核算.MainForm;
using 核算.Helper;
using System.Threading;

namespace 核算.Menus.邮政改址撤单
{
    public partial class CancelOrder: Form
    {
        public CancelOrder()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var expressCodeStr = textBox1.Text;
            if (string.IsNullOrWhiteSpace(expressCodeStr))
            {
                SetText("【系统消息】请输入快递单号");
                return;
            }
            expressCodeStr = expressCodeStr.Replace("\r\n",",");
            var expressCodes = expressCodeStr.Split(',');
            foreach (var code in expressCodes)
            {
                Thread.Sleep(100);
                var codeTrim = code.Trim(); 
                if (!string.IsNullOrWhiteSpace(codeTrim))
                {
                    Cancel(new CancelOrderDto() { identification = "2", waybillNo = codeTrim });
                }
            }
        }

        public class CancelOrderDto
        {
            /// <summary>
            /// 撤单改址标识
            /// 改址标识（仅支持寄件人修改）1
            /// 撤单标识：2
            /// 作废标识：3
            /// 催投标识：4 
            /// 再派标识：5
            /// </summary>
            public string identification { get; set; }
            /// <summary>
            /// 邮件号
            /// </summary>
            public string waybillNo { get; set; }
            /// <summary>
            /// 修改后的收件人省份
            /// 撤单改址标识为1时必填
            /// </summary>
            public string receiverProv { get; set; }
            /// <summary>
            /// 修改后的收件人城市
            /// 撤单改址标识为1时必填
            /// </summary>
            public string receiverCity { get; set; }
            /// <summary>
            /// 修改后的收件人区县
            /// 撤单改址标识为1时必填
            /// </summary>
            public string receiverCounty { get; set; }
            /// <summary>
            /// 修改后的收件人地址
            /// 撤单改址标识为1时必填
            /// </summary>
            public string receiverAddress { get; set; }
        }

        public class EmsResponseDto
        {
            public string serialNo { get; set; }
            public string retCode { get; set; }
            public string retMsg { get; set; }
            public string retBody { get; set; }
            public object retDate { get; set; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dto"></param>
        public void Cancel(CancelOrderDto dto)
        {
            var apiCode = "020007";
            var senderNo = "1100219507231";
            //沙箱环境
            //var sbox_url = "https://api.ems.com.cn/amp-prod-api/f/amp/api/test";
            //var authorization_Test = "U7qEehjrBKULUDVF";
            //var secretKey_Test = "Mmd5bGsxaGY3WGtjRXlnSQ==";
            // 正式环境
            var pro_url = "https://api.ems.com.cn/amp-prod-api/f/amp/api/open"; 
            var authorization = "Sr7FcT63eXSeLG20";
            var secretKey_Product = "MWlnSlRqWTM1U2duUTBLZQ==";
            var timeStamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            //加密
            var logitcsInterface = JsonConvert.SerializeObject(dto);
            var signStr = logitcsInterface + secretKey_Product;
            var encrypted = SM4Helper.ECBEncrypt(Encoding.UTF8.GetBytes(signStr), secretKey_Product);
            var cipherText = Convert.ToBase64String(encrypted);
            var postCipherText = "|$4|" + cipherText;
            //请求
            var client = new HttpClient();
            var request = new HttpRequestMessage(HttpMethod.Post, pro_url);
            var collection = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("apiCode", apiCode),
                new KeyValuePair<string, string>("senderNo", senderNo),
                new KeyValuePair<string, string>("authorization", authorization),
                new KeyValuePair<string, string>("timeStamp", timeStamp),
                new KeyValuePair<string, string>("logitcsInterface",postCipherText)
            };
            var requestContent = new FormUrlEncodedContent(collection);
            request.Content = requestContent;
            var response = client.SendAsync(request).Result;
            var content = response.Content.ReadAsStringAsync().Result;
            var result = JsonConvert.DeserializeObject<EmsResponseDto>(content);
            if (result.retMsg.Contains("已经妥投"))
            {
                SetSenderNo($"单号：{dto.waybillNo}，已妥投");
            }
            SetText($"【接口消息】单号：{dto.waybillNo}，Message：{result.retMsg}");
        }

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

        /// <summary>
        /// 委托
        /// </summary>
        /// <param name="text"></param>
        private delegate void SetSenderNoDelegate(string text);
        /// <summary>
        /// 提示框累加信息
        /// </summary>
        /// <param name="text">提示信息</param>
        private void SetSenderNo(string text)
        {
            if (listBox1.InvokeRequired)
            {
                SetSenderNoDelegate d = new SetSenderNoDelegate(SetSenderNo);
                Invoke(d, new object[] { text });
            }
            else
            {
                if (!this.listBox2.IsDisposed)
                {
                    this.listBox2.Items.Add(text + "\n");
                    listbox2();
                }
            }

        }

        /// <summary>
        /// listBox自动下拉
        /// </summary>
        public void listbox2()
        {
            this.listBox2.SelectedIndex = this.listBox2.Items.Count - 1;
            this.listBox2.SelectedIndex = -1;
        }
        #endregion

        #region 键盘事件

        private void listBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.C)
            {
                if (listBox2.SelectedItems.Count > 0)
                {
                    StringBuilder sb = new StringBuilder();
                    foreach (var item in listBox2.SelectedItems)
                    {
                        sb.AppendLine(item.ToString());
                    }
                    Clipboard.SetText(sb.ToString());
                }
            }
        }

        private void listBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.C)
            {
                if (listBox1.SelectedItems.Count > 0)
                {
                    StringBuilder sb = new StringBuilder();
                    foreach (var item in listBox1.SelectedItems)
                    {
                        sb.AppendLine(item.ToString());
                    }
                    Clipboard.SetText(sb.ToString());
                }
            }
        }
        #endregion
    }
}
