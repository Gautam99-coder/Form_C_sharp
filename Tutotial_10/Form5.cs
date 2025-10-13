using System;
using System.Net;
using System.Net.Mail;
using System.Windows.Forms;

namespace Gautam_23SOEIT11603_LL5.Tutotial_10
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            try
            {
                string fromAddress = txtFrom.Text;
                string toAddress = txtTo.Text;
                string messageBody = txtMessage.Text;

                MailMessage mail = new MailMessage(fromAddress, toAddress);
                mail.Subject = "Test Mail from WinForms App";
                mail.Body = messageBody;

                // configure SMTP
                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential(fromAddress, "qyop eiqh qgnx eqkn ");
                smtp.EnableSsl = true;
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;

                smtp.Send(mail);

                MessageBox.Show("Mail sent successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
