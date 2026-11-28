namespace Talking_with_Navision
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.buttonSend = new System.Windows.Forms.Button();
            this.textBoxToNav = new System.Windows.Forms.TextBox();
            this.textBoxFromNav = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.mqFromNav = new System.Messaging.MessageQueue();
            this.messageQueue1 = new System.Messaging.MessageQueue();
            this.mqToNav = new System.Messaging.MessageQueue();
            this.messageQueue2 = new System.Messaging.MessageQueue();
            this.labelError = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.buttonRcv = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonSend
            // 
            this.buttonSend.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonSend.Location = new System.Drawing.Point(42, 97);
            this.buttonSend.Name = "buttonSend";
            this.buttonSend.Size = new System.Drawing.Size(75, 23);
            this.buttonSend.TabIndex = 0;
            this.buttonSend.Text = "Send";
            this.buttonSend.UseVisualStyleBackColor = true;
            // 
            // textBoxToNav
            // 
            this.textBoxToNav.Location = new System.Drawing.Point(136, 12);
            this.textBoxToNav.Name = "textBoxToNav";
            this.textBoxToNav.Size = new System.Drawing.Size(100, 20);
            this.textBoxToNav.TabIndex = 1;
            // 
            // textBoxFromNav
            // 
            this.textBoxFromNav.Location = new System.Drawing.Point(136, 50);
            this.textBoxFromNav.Name = "textBoxFromNav";
            this.textBoxFromNav.Size = new System.Drawing.Size(100, 20);
            this.textBoxFromNav.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "To Navision";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(16, 56);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "From Navision";
            // 
            // mqFromNav
            // 
            this.mqFromNav.DefaultPropertiesToSend.AdministrationQueue = this.messageQueue1;
            this.mqFromNav.MessageReadPropertyFilter.LookupId = true;
            this.mqFromNav.Path = "dynamic\\fromnavision";
            this.mqFromNav.SynchronizingObject = this;
            this.mqFromNav.ReceiveCompleted += new System.Messaging.ReceiveCompletedEventHandler(this.mqFromNav_ReceiveCompleted);
            // 
            // messageQueue1
            // 
            this.messageQueue1.MessageReadPropertyFilter.LookupId = true;
            this.messageQueue1.Path = "dynamic\\fromnavision";
            this.messageQueue1.SynchronizingObject = this;
            // 
            // mqToNav
            // 
            this.mqToNav.DefaultPropertiesToSend.AdministrationQueue = this.messageQueue2;
            this.mqToNav.MessageReadPropertyFilter.LookupId = true;
            this.mqToNav.Path = "dynamic\\tonavision";
            this.mqToNav.SynchronizingObject = this;
            // 
            // messageQueue2
            // 
            this.messageQueue2.MessageReadPropertyFilter.LookupId = true;
            this.messageQueue2.Path = "dynamic\\tonavision";
            this.messageQueue2.SynchronizingObject = this;
            // 
            // labelError
            // 
            this.labelError.AutoSize = true;
            this.labelError.Location = new System.Drawing.Point(12, 121);
            this.labelError.Name = "labelError";
            this.labelError.Size = new System.Drawing.Size(0, 13);
            this.labelError.TabIndex = 5;
            // 
            // buttonRcv
            // 
            this.buttonRcv.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonRcv.Location = new System.Drawing.Point(124, 97);
            this.buttonRcv.Name = "buttonRcv";
            this.buttonRcv.Size = new System.Drawing.Size(75, 23);
            this.buttonRcv.TabIndex = 6;
            this.buttonRcv.Text = "Receive";
            this.buttonRcv.UseVisualStyleBackColor = true;
            this.buttonRcv.Click += new System.EventHandler(this.buttonRcv_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(248, 143);
            this.Controls.Add(this.buttonRcv);
            this.Controls.Add(this.labelError);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxFromNav);
            this.Controls.Add(this.textBoxToNav);
            this.Controls.Add(this.buttonSend);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonSend;
        private System.Windows.Forms.TextBox textBoxToNav;
        private System.Windows.Forms.TextBox textBoxFromNav;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Messaging.MessageQueue mqFromNav;
        private System.Messaging.MessageQueue mqToNav;
        private System.Messaging.MessageQueue messageQueue1;
        private System.Messaging.MessageQueue messageQueue2;
        private System.Windows.Forms.Label labelError;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Button buttonRcv;
    }
}

