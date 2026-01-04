namespace LLMChatbot
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtConversation = new System.Windows.Forms.RichTextBox();
            this.txtUserInput = new System.Windows.Forms.TextBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbModel = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtApiKey = new System.Windows.Forms.TextBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnToggleKey = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // txtConversation
            this.txtConversation.Location = new System.Drawing.Point(12, 70);
            this.txtConversation.Name = "txtConversation";
            this.txtConversation.ReadOnly = true;
            this.txtConversation.Size = new System.Drawing.Size(600, 300);
            this.txtConversation.TabIndex = 0;

            // txtUserInput
            this.txtUserInput.Location = new System.Drawing.Point(12, 380);
            this.txtUserInput.Multiline = true;
            this.txtUserInput.Name = "txtUserInput";
            this.txtUserInput.Size = new System.Drawing.Size(450, 60);
            this.txtUserInput.TabIndex = 1;
            this.txtUserInput.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtUserInput_KeyDown);

            // btnSend
            this.btnSend.Location = new System.Drawing.Point(470, 380);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(142, 60);
            this.btnSend.TabIndex = 2;
            this.btnSend.Text = "Gönder (Enter)";
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);

            // lblStatus
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(12, 450);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(35, 13);
            this.lblStatus.TabIndex = 3;
            this.lblStatus.Text = "Hazır";

            // cmbModel
            this.cmbModel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbModel.FormattingEnabled = true;
            this.cmbModel.Location = new System.Drawing.Point(12, 40);
            this.cmbModel.Name = "cmbModel";
            this.cmbModel.Size = new System.Drawing.Size(200, 21);
            this.cmbModel.TabIndex = 4;
            this.cmbModel.SelectedIndexChanged += new System.EventHandler(this.cmbModel_SelectedIndexChanged);

            // label1
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(39, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Model:";

            // label2
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(12, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 20);
            this.label2.TabIndex = 7;
            this.label2.Text = "LLM Chatbot";

            // txtApiKey
            this.txtApiKey.Location = new System.Drawing.Point(220, 40);
            this.txtApiKey.Name = "txtApiKey";
            this.txtApiKey.PasswordChar = '*';
            this.txtApiKey.Size = new System.Drawing.Size(300, 20);
            this.txtApiKey.TabIndex = 6;

            // btnClear
            this.btnClear.Location = new System.Drawing.Point(470, 12);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(142, 30);
            this.btnClear.TabIndex = 8;
            this.btnClear.Text = "Konuşmayı Temizle";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // btnToggleKey
            this.btnToggleKey.Location = new System.Drawing.Point(525, 40);
            this.btnToggleKey.Name = "btnToggleKey";
            this.btnToggleKey.Size = new System.Drawing.Size(87, 23);
            this.btnToggleKey.TabIndex = 9;
            this.btnToggleKey.Text = "👁️ Göster";
            this.btnToggleKey.Click += new System.EventHandler(this.btnToggleKey_Click); // BU SATIR ÖNEMLİ!

            // Form1
            this.ClientSize = new System.Drawing.Size(624, 471);
            this.Controls.Add(this.btnToggleKey);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.txtApiKey);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbModel);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnSend);
            this.Controls.Add(this.txtUserInput);
            this.Controls.Add(this.txtConversation);
            this.Text = "Gemini AI Chatbot";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.RichTextBox txtConversation;
        private System.Windows.Forms.TextBox txtUserInput;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbModel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtApiKey;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnToggleKey;
    }
}