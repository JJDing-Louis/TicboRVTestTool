namespace TicboRVTestTool
{
    partial class Main
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            btnSend = new Button();
            btnClear = new Button();
            rTxtResponse = new RichTextBox();
            rTxtRequest = new RichTextBox();
            rTxtLog = new RichTextBox();
            lbl_Request = new Label();
            lbl_Response = new Label();
            lbl_Log = new Label();
            lbl_StrTxCode = new Label();
            txt_StrTxCode = new TextBox();
            txt_StrFunCode = new TextBox();
            lbl_StrFunCode = new Label();
            SuspendLayout();
            // 
            // btnSend
            // 
            btnSend.Location = new Point(12, 12);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(94, 29);
            btnSend.TabIndex = 0;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(112, 12);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 1;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnListen_Click;
            // 
            // rTxtResponse
            // 
            rTxtResponse.Font = new Font("新細明體", 9F);
            rTxtResponse.Location = new Point(12, 427);
            rTxtResponse.Name = "rTxtResponse";
            rTxtResponse.Size = new Size(576, 440);
            rTxtResponse.TabIndex = 2;
            rTxtResponse.Text = "";
            // 
            // rTxtRequest
            // 
            rTxtRequest.Font = new Font("新細明體", 9F, FontStyle.Regular, GraphicsUnit.Point, 136);
            rTxtRequest.Location = new Point(12, 151);
            rTxtRequest.Name = "rTxtRequest";
            rTxtRequest.Size = new Size(576, 251);
            rTxtRequest.TabIndex = 3;
            rTxtRequest.Text = resources.GetString("rTxtRequest.Text");
            // 
            // rTxtLog
            // 
            rTxtLog.Font = new Font("新細明體", 9F, FontStyle.Regular, GraphicsUnit.Point, 136);
            rTxtLog.Location = new Point(594, 151);
            rTxtLog.Name = "rTxtLog";
            rTxtLog.Size = new Size(609, 716);
            rTxtLog.TabIndex = 4;
            rTxtLog.Text = "";
            // 
            // lbl_Request
            // 
            lbl_Request.AutoSize = true;
            lbl_Request.Location = new Point(13, 124);
            lbl_Request.Name = "lbl_Request";
            lbl_Request.Size = new Size(73, 19);
            lbl_Request.TabIndex = 5;
            lbl_Request.Text = "Request :";
            // 
            // lbl_Response
            // 
            lbl_Response.AutoSize = true;
            lbl_Response.Location = new Point(13, 405);
            lbl_Response.Name = "lbl_Response";
            lbl_Response.Size = new Size(83, 19);
            lbl_Response.TabIndex = 6;
            lbl_Response.Text = "Response :";
            // 
            // lbl_Log
            // 
            lbl_Log.AutoSize = true;
            lbl_Log.Location = new Point(594, 124);
            lbl_Log.Name = "lbl_Log";
            lbl_Log.Size = new Size(43, 19);
            lbl_Log.TabIndex = 7;
            lbl_Log.Text = "Log :";
            // 
            // lbl_StrTxCode
            // 
            lbl_StrTxCode.AutoSize = true;
            lbl_StrTxCode.Location = new Point(13, 56);
            lbl_StrTxCode.Name = "lbl_StrTxCode";
            lbl_StrTxCode.Size = new Size(86, 19);
            lbl_StrTxCode.TabIndex = 8;
            lbl_StrTxCode.Text = "strTxCode :";
            // 
            // txt_StrTxCode
            // 
            txt_StrTxCode.Location = new Point(112, 56);
            txt_StrTxCode.Name = "txt_StrTxCode";
            txt_StrTxCode.Size = new Size(125, 27);
            txt_StrTxCode.TabIndex = 9;
            txt_StrTxCode.Text = "SSNB91_test";
            // 
            // txt_StrFunCode
            // 
            txt_StrFunCode.Location = new Point(112, 95);
            txt_StrFunCode.Name = "txt_StrFunCode";
            txt_StrFunCode.Size = new Size(125, 27);
            txt_StrFunCode.TabIndex = 11;
            txt_StrFunCode.Text = "tdone";
            // 
            // lbl_StrFunCode
            // 
            lbl_StrFunCode.AutoSize = true;
            lbl_StrFunCode.Location = new Point(13, 95);
            lbl_StrFunCode.Name = "lbl_StrFunCode";
            lbl_StrFunCode.Size = new Size(99, 19);
            lbl_StrFunCode.TabIndex = 10;
            lbl_StrFunCode.Text = "StrFunCode :";
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1206, 867);
            Controls.Add(txt_StrFunCode);
            Controls.Add(lbl_StrFunCode);
            Controls.Add(txt_StrTxCode);
            Controls.Add(lbl_StrTxCode);
            Controls.Add(lbl_Log);
            Controls.Add(lbl_Response);
            Controls.Add(lbl_Request);
            Controls.Add(rTxtLog);
            Controls.Add(rTxtRequest);
            Controls.Add(rTxtResponse);
            Controls.Add(btnClear);
            Controls.Add(btnSend);
            Name = "Main";
            Text = "TibcoRV TestTool";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSend;
        private Button btnClear;
        private RichTextBox rTxtResponse;
        private RichTextBox rTxtRequest;
        private RichTextBox rTxtLog;
        private Label lbl_Request;
        private Label lbl_Response;
        private Label lbl_Log;
        private Label lbl_StrTxCode;
        private TextBox txt_StrTxCode;
        private TextBox txt_StrFunCode;
        private Label lbl_StrFunCode;
    }
}
