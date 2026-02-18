using System;
using System.Windows.Forms;
using TIBCO.Rendezvous;

namespace TicboRVTestTool
{
    public partial class Main : Form
    {
        // Tibco RV 配置
        private readonly string daemon = "tcp:10.10.2.222:7500";
        private readonly string requestSubject = "scsb.eai.request";
        private readonly string responseSubject = "scsb.eai.response";
        private readonly string funCode = "tdone";
        double timeout = 75;
        /// <summary>
        /// 傳輸物件
        /// </summary>
        private Transport transport;
        /// <summary>
        /// 響應事件監聽器
        /// </summary>
        private Listener listener;  

        public Main()
        {
            InitializeComponent();

        }

        // 初始化 TIBCO Rendezvous 环境
        private void InitializeTibcoRV()
        {
            try
            {
                TIBCO.Rendezvous.Environment.Open();
                transport = new NetTransport(null, null, daemon);
                AppendLog("TIBCO Rendezvous 初始化成功。");
            }
            catch (Exception ex)
            {
                AppendLog($"TIBCO 初始化失败: {ex.Message}");
            }
        }

        // 发送消息
        private void btnSend_Click(object sender, EventArgs e)
        {
            if (transport is null)
            { 
                InitializeTibcoRV();
                if (transport is null)
                    return;
            }
            // 取的要輸入的 XML
            string xmlMessage = rTxtRequest.Text;
            string StrTxCode =txt_StrTxCode.Text;
            string StrFunCode = txt_StrFunCode.Text;
            if (string.IsNullOrEmpty(xmlMessage))
            {
                MessageBox.Show("请输入要發送的 XML 消息！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(StrTxCode))
            {
                MessageBox.Show("请输入要發送的 StrTxCode！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(StrFunCode))
            {
                MessageBox.Show("请输入要發送的 StrFunCode！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 建立要發送的訊息
                var message = new TIBCO.Rendezvous.Message();
                message.SendSubject = requestSubject;
                message.AddField($"StrTxCode", ConvertToUTF8( StrTxCode));
                message.AddField($"StrFunCode", ConvertToUTF8(StrFunCode));
                message.AddField($"StrInputXML", ConvertToUTF8(xmlMessage));
                AppendLog($"Message : {ConvertToUTF8( message.ToString())}");
                AppendLog($"SendMessageContent : {ConvertToUTF8(message.GetField("StrInputXML"))}");
                TIBCO.Rendezvous.Message replyMsg = null;
                replyMsg = transport.SendRequest(message, timeout);
                if (replyMsg != null)
                {
                    string receivedXml = string.Empty;
                    //receivedXml += replyMsg.ToString();
                    receivedXml += ConvertToUTF8($" {replyMsg.GetField("StrOutputXML").Value}\n");
                    rTxtResponse.Text = receivedXml;    
                }
                else
                {
                    AppendLog($"資料無收到回傳!");
                    return;
                }
                //AppendLog($"消息已發送到主题 [{requestSubject}]：{xmlMessage}");
                AppendLog($"消息已發送到主题!");
            }
            catch (Exception ex)
            {
                AppendLog($"發送消息失败: {ex.Message}\nTrace : {ex.StackTrace}");
            }
        }

        // 開啟監聽
        private void btnListen_Click(object sender, EventArgs e)
        {
            rTxtLog.Clear();
            rTxtRequest.Clear();
            rTxtResponse.Clear();
        }

        // 处理接收到的消息
        private void Listener_MessageReceived(object sender, MessageReceivedEventArgs e)
        {
            try
            {
                string receivedXml =string.Empty;
                receivedXml += e.Message.ToString();
                receivedXml += e.Message.GetField("xml").Value.ToString();
                AppendLog($"收到消息：{receivedXml}");
                Invoke(new Action(() =>
                {
                    // 更新接收到的內容
                    rTxtResponse.Text = receivedXml;
                }));
            }
            catch (Exception ex)
            {
                AppendLog($"處理接收到的消息時發生錯誤: {ex.Message}");
            }
        }

        // 窗体关闭时释放资源
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            if (listener != null)
            {
                listener.Destroy();
                listener = null;
                AppendLog("監聽器已關閉。");
            }

            if (transport != null)
            {
                transport.Destroy();
                transport = null;
                AppendLog("TIBCO 傳輸已關閉。");
            }

            TIBCO.Rendezvous.Environment.Close();
            AppendLog("TIBCO 環境已關閉。");
        }

        // 日志输出到文本框
        private void AppendLog(string message)
        {
            rTxtLog.Invoke(new Action(() =>
            {
                rTxtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {ConvertToUTF8( message)}\r\n");
            }));
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InitializeTibcoRV();
        }

        private string ConvertToUTF8(string input)
        {
            var utf8Bytes = System.Text.Encoding.UTF8.GetBytes(input);
            return System.Text.Encoding.UTF8.GetString(utf8Bytes);
        }

    }
}
