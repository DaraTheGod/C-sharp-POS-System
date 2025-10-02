using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Mobile_Cafe
{
    public partial class SignupForm : Form
    {
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn
        (
            int nLeftRect,
            int nTopRect,
            int nRightRect,
            int nBottomRect,
            int nWidthEllipse,
            int nheightEllipse
        );
        public SignupForm()
        {
            InitializeComponent();
            Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 50, 50));

            Guna2Panel p1 = new Guna2Panel
            {
                Size = new Size(502, 650),
                Location = new Point(-1, 200),
                BorderRadius = 28, // Set the desired radius value
                FillColor = Color.White // Optional: Set the background color
            };

            // Add the panel to the form
            this.Controls.Add(p1);
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            GetStart frm = new GetStart();
            this.Hide();
            frm.ShowDialog();
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            LoginForm frm = new LoginForm();
            this.Hide();
            frm.ShowDialog();
        }

        DataClasses1DataContext signup = new DataClasses1DataContext();
        private void btn_signup_Click(object sender, EventArgs e)
        {
            string username = txt_username.Text;
            string password = txt_password.Text;
            string compassword = txt_compassword.Text;
            
            if (check_privacy.Checked == true)
            {
                if (compassword == password)
                {
                    tbl_customer customer = new tbl_customer();

                    var lastCustomer = signup.tbl_customers.OrderByDescending(c => c.Customer_ID).FirstOrDefault();
                    int newCustomerId = (int)(lastCustomer != null ? lastCustomer.Customer_ID + 1 : 1);

                    customer.Customer_ID = newCustomerId;
                    customer.Customer_Name = username;
                    customer.Customer_Password = password;

                    DialogResult dialogResult = MessageBox.Show("Sign up successful! Opening Customer Dashboard.", "Success", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                    if (dialogResult == DialogResult.Cancel)
                    {
                        Application.Exit();
                    }

                    CustomerDashboard frm = new CustomerDashboard(txt_username.Text);
                    this.Hide();
                    frm.ShowDialog();

                    signup.tbl_customers.InsertOnSubmit(customer);
                    signup.SubmitChanges();
                }
                else
                {
                    txt_username.Clear();
                    txt_password.Clear();
                    txt_compassword.Clear();
                    DialogResult dialogResult = MessageBox.Show($"Please checks Customer password: {password} and comfirm password: {compassword}", "Debug", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogResult == DialogResult.No)
                    {
                        Application.Exit();
                    }
                }
            }
            else
            {
                DialogResult dialogResult = MessageBox.Show("You must agree to the privacy policy before signing up.", "Privacy Policy", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                if (dialogResult == DialogResult.Cancel)
                {
                    Application.Exit();
                }
            }
        }
        private long AutoID()
        {
            string dt = DateTime.Now.ToString("yyyyMMddHHmmssff");
            return long.Parse(dt);
        }
    }
}
