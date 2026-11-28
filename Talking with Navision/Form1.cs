using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Talking_with_Navision
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            this.Text = "Send MSG";
            mqFromNav.Formatter = new
                System.Messaging.XmlMessageFormatter(new Type[] {typeof (String)});

            buttonSend.Click += new EventHandler(buttonSend_Click);
            
        }

        void buttonSend_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBoxToNav.Text != "")
                    mqToNav.Send(textBoxToNav.Text, "Navision MSMQ-BA");
               
            }
            catch (Exception exc)
            {
                labelError.Text = exc.ToString();
                
            }
            
        }

        private void mqFromNav_ReceiveCompleted(object sender, System.Messaging.ReceiveCompletedEventArgs e)
        {
            try
            {
                System.Messaging.Message m =
                    mqFromNav.EndReceive(e.AsyncResult);
                m.Dispose();

                textBoxFromNav.Text = (string) m.Body;
            } catch(Exception exception)
            {
                labelError.Text = exception.ToString();
            }

        }

        private void buttonRcv_Click(object sender, EventArgs e)
        {
            mqFromNav.BeginReceive(new System.TimeSpan(0, 0, 0, 0, 500));
        }

    }
}
