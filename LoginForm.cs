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

namespace Mobile_Cafe
{
    public partial class LoginForm : Form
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
        public LoginForm()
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

        private void btn_signup_Click(object sender, EventArgs e)
        {
            SignupForm frm = new SignupForm();
            this.Hide();
            frm.ShowDialog();
        }

        private void btn_login_Click_1(object sender, EventArgs e)
        {
            string username = txt_username.Text;
            string password = txt_password.Text;

            if (check_admin.Checked == true)
            {
                DataClasses1DataContext Admin = new DataClasses1DataContext();
                var admin = Admin.tbl_users.FirstOrDefault();
                //var admin = Admin.tbl_users.FirstOrDefault();

                if (admin.Username == username && admin.Password == password)
                {
                    MessageBox.Show("Login successful! Opening Admin Dashboard.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    AdminDashboard frm = new AdminDashboard(txt_username.Text);
                    this.Hide();
                    frm.ShowDialog();
                }
                else if (admin.Username != username && admin.Password == password)
                {
                    DialogResult dialogResult = MessageBox.Show($"Please checks Admin username: {username}", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                    if (dialogResult == DialogResult.Cancel)
                    {
                        Application.Exit();
                    }
                }
                else if (admin.Username == username && admin.Password != password)
                {
                    DialogResult dialogResult = MessageBox.Show($"Please checks Admin password: {password}", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                    if (dialogResult == DialogResult.Cancel)
                    {
                        Application.Exit();
                    }
                }
                else
                {
                    DialogResult dialogResult = MessageBox.Show($"Please checks Admin username: {username} and password: {password}", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                    if (dialogResult == DialogResult.Cancel)
                    {
                        Application.Exit();
                    }
                }
            }
            else
            {
                DataClasses1DataContext Customer = new DataClasses1DataContext();
                var customer = Customer.tbl_customers.Where(c => c.Customer_Name == username).FirstOrDefault();
                //var customer = Customer.tbl_customers.FirstOrDefault();

                if (customer.Customer_Name == username && customer.Customer_Password == password)
                {
                    MessageBox.Show("Login successful! Opening Customer Dashboard.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CustomerDashboard frm = new CustomerDashboard(txt_username.Text);
                    frm.ShowDialog();
                    this.Hide();
                }
                else if (customer.Customer_Name != username && customer.Customer_Password == password)
                {
                    DialogResult dialogResult = MessageBox.Show($"Please checks Customer username: {username}", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                    if (dialogResult == DialogResult.Cancel)
                    {
                        Application.Exit();
                    }
                }
                else if (customer.Customer_Name == username && customer.Customer_Password != password)
                {
                    DialogResult dialogResult = MessageBox.Show($"Please checks Customer password: {password}", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                    if (dialogResult == DialogResult.Cancel)
                    {
                        Application.Exit();
                    }
                }
                else
                {
                    DialogResult dialogResult = MessageBox.Show($"Please checks Customer username: {username} and password: {password}", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                    if (dialogResult == DialogResult.Cancel)
                    {
                        Application.Exit();
                    }
                }
            }

        }
    }
}
