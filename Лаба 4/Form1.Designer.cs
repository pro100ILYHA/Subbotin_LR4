namespace Лаба_4
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnGoToSecond;
        private System.Windows.Forms.Button btnShowMessage;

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
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnGoToSecond = new System.Windows.Forms.Button();
            this.btnShowMessage = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(50, 40);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(200, 25);
            this.lblTitle.Text = "Это первая форма";

            // btnGoToSecond
            this.btnGoToSecond.Location = new System.Drawing.Point(50, 100);
            this.btnGoToSecond.Name = "btnGoToSecond";
            this.btnGoToSecond.Size = new System.Drawing.Size(200, 40);
            this.btnGoToSecond.Text = "Перейти на вторую форму";
            this.btnGoToSecond.UseVisualStyleBackColor = true;
            this.btnGoToSecond.Click += new System.EventHandler(this.btnGoToSecond_Click);

            // btnShowMessage
            this.btnShowMessage.Location = new System.Drawing.Point(50, 160);
            this.btnShowMessage.Name = "btnShowMessage";
            this.btnShowMessage.Size = new System.Drawing.Size(200, 40);
            this.btnShowMessage.Text = "Показать сообщение";
            this.btnShowMessage.UseVisualStyleBackColor = true;
            this.btnShowMessage.Click += new System.EventHandler(this.btnShowMessage_Click);

            // Form1
            this.ClientSize = new System.Drawing.Size(320, 240);
            this.Controls.Add(this.btnShowMessage);
            this.Controls.Add(this.btnGoToSecond);
            this.Controls.Add(this.lblTitle);
            this.Name = "Form1";
            this.Text = "Первая форма";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}