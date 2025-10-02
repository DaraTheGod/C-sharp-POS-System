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

namespace Mobile_Cafe
{
    public partial class AdminDashboard : Form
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
        public AdminDashboard(string username)
        {
            InitializeComponent();
            Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 50, 50));
            admin_name.Text = username;
            admin_name.Left = (profile_bar.Width - admin_name.Width) / 2;
            lblDatetimeloading.Text = DateTime.Now.ToString();
            lblDatetimeloading.Left = (profile_bar.Width - lblDatetimeloading.Width) / 2;
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            GetStart frm = new GetStart();
            this.Hide();
            frm.ShowDialog();

            //Application.Exit();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblDatetimeloading.Text = DateTime.Now.ToString();
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            panel_Nav.Visible = false;
            this.panelfromloader.Controls.Clear();
            Home frm = new Home()
            {
                Dock = DockStyle.Fill,
                TopLevel = false,
                TopMost = true
            };
            frm.FormBorderStyle = FormBorderStyle.None;
            this.panelfromloader.Controls.Add(frm);
            frm.Show();
        }


        private void profile_bar_Click(object sender, EventArgs e)
        {
            panel_Nav.Visible = false;
            label_nameloader.Text = "Admin Dashboard";
            label_nameloader.Left = (panel_top.Width - label_nameloader.Width) / 2;
            this.panelfromloader.Controls.Clear();
            Home frm = new Home()
            {
                Dock = DockStyle.Fill,
                TopLevel = false,
                TopMost = true
            };
            frm.FormBorderStyle = FormBorderStyle.None;
            this.panelfromloader.Controls.Add(frm);
            frm.Show();
        }

        private void label_nameloader_Click(object sender, EventArgs e)
        {
            panel_Nav.Visible = false;
            label_nameloader.Text = "Admin Dashboard";
            label_nameloader.Left = (panel_top.Width - label_nameloader.Width) / 2;
            this.panelfromloader.Controls.Clear();
            Home frm = new Home()
            {
                Dock = DockStyle.Fill,
                TopLevel = false,
                TopMost = true
            };
            frm.FormBorderStyle = FormBorderStyle.None;
            this.panelfromloader.Controls.Add(frm);
            frm.Show();
        }

        private void btn_dashboardoverview_Click(object sender, EventArgs e)
        {
            panel_Nav.Visible = true;
            panel_Nav.Height = btn_dashboardoverview.Height;
            panel_Nav.Top = btn_dashboardoverview.Top;
            panel_Nav.Left = btn_dashboardoverview.Left;
            btn_dashboardoverview.BackColor = Color.FromArgb(46, 51, 73);

            label_nameloader.Text = "Dashboard Overview";
            label_nameloader.Left = (panel_top.Width - label_nameloader.Width) / 2;
            this.panelfromloader.Controls.Clear();
            Dashboard_Overview frm = new Dashboard_Overview()
            {
                Dock = DockStyle.Fill,
                TopLevel = false,
                TopMost = true
            };
            frm.FormBorderStyle = FormBorderStyle.None;
            this.panelfromloader.Controls.Add(frm);
            frm.Show();
        }

        private void btn_analytics_reports_Click(object sender, EventArgs e)
        {
            panel_Nav.Visible = true;
            panel_Nav.Height = btn_analytics_reports.Height;
            panel_Nav.Top = btn_analytics_reports.Top;
            panel_Nav.Left = btn_analytics_reports.Left;
            btn_analytics_reports.BackColor = Color.FromArgb(46, 51, 73);

            label_nameloader.Text = "Analytics and Reports";
            label_nameloader.Left = (panel_top.Width - label_nameloader.Width) / 2;
            this.panelfromloader.Controls.Clear();
            Analytics_and_Reports frm = new Analytics_and_Reports()
            {
                Dock = DockStyle.Fill,
                TopLevel = false,
                TopMost = true
            };
            frm.FormBorderStyle = FormBorderStyle.None;
            this.panelfromloader.Controls.Add(frm);
            frm.Show();
        }

        private void btn_content_management_Click(object sender, EventArgs e)
        {
            panel_Nav.Visible = true;
            panel_Nav.Height = btn_content_management.Height;
            panel_Nav.Top = btn_content_management.Top;
            panel_Nav.Left = btn_content_management.Left;
            btn_content_management.BackColor = Color.FromArgb(46, 51, 73);

            label_nameloader.Text = "Content Management";
            label_nameloader.Left = (panel_top.Width - label_nameloader.Width) / 2;
            this.panelfromloader.Controls.Clear();
            Content_Management frm = new Content_Management()
            {
                Dock = DockStyle.Fill,
                TopLevel = false,
                TopMost = true
            };
            frm.FormBorderStyle = FormBorderStyle.None;
            this.panelfromloader.Controls.Add(frm);
            frm.Show();
        }

        private void btn_system_management_Click(object sender, EventArgs e)
        {
            panel_Nav.Visible = true;
            panel_Nav.Height = btn_system_management.Height;
            panel_Nav.Top = btn_system_management.Top;
            panel_Nav.Left = btn_system_management.Left;
            btn_system_management.BackColor = Color.FromArgb(46, 51, 73);

            label_nameloader.Text = "System Management";
            label_nameloader.Left = (panel_top.Width - label_nameloader.Width) / 2;
            this.panelfromloader.Controls.Clear();
            System_Management frm = new System_Management()
            {
                Dock = DockStyle.Fill,
                TopLevel = false,
                TopMost = true
            };
            frm.FormBorderStyle = FormBorderStyle.None;
            this.panelfromloader.Controls.Add(frm);
            frm.Show();
        }

        private void btn_user_managemnt_Click(object sender, EventArgs e)
        {
            panel_Nav.Visible = true;
            panel_Nav.Height = btn_user_managemnt.Height;
            panel_Nav.Top = btn_user_managemnt.Top;
            panel_Nav.Left = btn_user_managemnt.Left;
            btn_user_managemnt.BackColor = Color.FromArgb(46, 51, 73);

            label_nameloader.Text = "User Management";
            label_nameloader.Left = (panel_top.Width - label_nameloader.Width) / 2;
            this.panelfromloader.Controls.Clear();
            User_Management frm = new User_Management()
            {
                Dock = DockStyle.Fill,
                TopLevel = false,
                TopMost = true
            };
            frm.FormBorderStyle = FormBorderStyle.None;
            this.panelfromloader.Controls.Add(frm);
            frm.Show();
        }

        private void btn_custom_modules_Click(object sender, EventArgs e)
        {
            panel_Nav.Visible = true;
            panel_Nav.Height = btn_custom_modules.Height;
            panel_Nav.Top = btn_custom_modules.Top;
            panel_Nav.Left = btn_custom_modules.Left;
            btn_custom_modules.BackColor = Color.FromArgb(46, 51, 73);

            label_nameloader.Text = "Custom Modules";
            label_nameloader.Left = (panel_top.Width - label_nameloader.Width) / 2;
            this.panelfromloader.Controls.Clear();
            Custom_Modules frm = new Custom_Modules()
            {
                Dock = DockStyle.Fill,
                TopLevel = false,
                TopMost = true
            };
            frm.FormBorderStyle = FormBorderStyle.None;
            this.panelfromloader.Controls.Add(frm);
            frm.Show();
        }
    }
}
