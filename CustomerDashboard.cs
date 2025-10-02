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
    public partial class CustomerDashboard : Form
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
        public CustomerDashboard(string username)
        {
            InitializeComponent();
            Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 50, 50));
            customer_name.Text = username;
            customer_name.Left = (profile_bar.Width - customer_name.Width) / 2;
            lblDatetimeloading.Text = DateTime.Now.ToString();
            lblDatetimeloading.Left = (profile_bar.Width - lblDatetimeloading.Width) / 2;
        }

        private void btn_closeC_Click(object sender, EventArgs e)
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

        private void CustomerDashboard_Load_1(object sender, EventArgs e)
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
            label_nameloader.Text = "Customer Dashboard";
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
            label_nameloader.Text = "Customer Dashboard";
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

        private void btn_all_products_Click(object sender, EventArgs e)
        {
            panel_Nav.Visible = true;
            panel_Nav.Height = btn_all_products.Height;
            panel_Nav.Top = btn_all_products.Top;
            panel_Nav.Left = btn_all_products.Left;
            btn_all_products.BackColor = Color.FromArgb(46, 51, 73);

            label_nameloader.Text = "All Products";
            label_nameloader.Left = (panel_top.Width - label_nameloader.Width) / 2;
            this.panelfromloader.Controls.Clear();
            Product_Load frm = new Product_Load()
            {
                Dock = DockStyle.Fill,
                TopLevel = false,
                TopMost = true
            };
            frm.FormBorderStyle = FormBorderStyle.None;
            this.panelfromloader.Controls.Add(frm);
            frm.Show();
        }

        private void btn_asian_foods_Click(object sender, EventArgs e)
        {
            panel_Nav.Visible = true;
            panel_Nav.Height = btn_asian_foods.Height;
            panel_Nav.Top = btn_asian_foods.Top;
            panel_Nav.Left = btn_asian_foods.Left;
            btn_asian_foods.BackColor = Color.FromArgb(46, 51, 73);

            label_nameloader.Text = "Asian Foods";
            label_nameloader.Left = (panel_top.Width - label_nameloader.Width) / 2;
            this.panelfromloader.Controls.Clear();
            Product_Load frm = new Product_Load()
            {
                Dock = DockStyle.Fill,
                TopLevel = false,
                TopMost = true
            };
            frm.FormBorderStyle = FormBorderStyle.None;
            this.panelfromloader.Controls.Add(frm);
            frm.Show();
        }

        private void btn_beverages_Click(object sender, EventArgs e)
        {
            panel_Nav.Visible = true;
            panel_Nav.Height = btn_beverages.Height;
            panel_Nav.Top = btn_beverages.Top;
            panel_Nav.Left = btn_beverages.Left;
            btn_beverages.BackColor = Color.FromArgb(46, 51, 73);

            label_nameloader.Text = "Beverages";
            label_nameloader.Left = (panel_top.Width - label_nameloader.Width) / 2;
            this.panelfromloader.Controls.Clear();
            Product_Load frm = new Product_Load()
            {
                Dock = DockStyle.Fill,
                TopLevel = false,
                TopMost = true
            };
            frm.FormBorderStyle = FormBorderStyle.None;
            this.panelfromloader.Controls.Add(frm);
            frm.Show();
        }

        private void btn_beer_Click(object sender, EventArgs e)
        {
            panel_Nav.Visible = true;
            panel_Nav.Height = btn_beer.Height;
            panel_Nav.Top = btn_beer.Top;
            panel_Nav.Left = btn_beer.Left;
            btn_beer.BackColor = Color.FromArgb(46, 51, 73);

            label_nameloader.Text = "Beer";
            label_nameloader.Left = (panel_top.Width - label_nameloader.Width) / 2;
            this.panelfromloader.Controls.Clear();
            Product_Load frm = new Product_Load()
            {
                Dock = DockStyle.Fill,
                TopLevel = false,
                TopMost = true
            };
            frm.FormBorderStyle = FormBorderStyle.None;
            this.panelfromloader.Controls.Add(frm);
            frm.Show();
        }

        private void btn_snacks_Click(object sender, EventArgs e)
        {
            panel_Nav.Visible = true;
            panel_Nav.Height = btn_snacks.Height;
            panel_Nav.Top = btn_snacks.Top;
            panel_Nav.Left = btn_snacks.Left;
            btn_snacks.BackColor = Color.FromArgb(46, 51, 73);

            label_nameloader.Text = "Snacks";
            label_nameloader.Left = (panel_top.Width - label_nameloader.Width) / 2;
            this.panelfromloader.Controls.Clear();
            Product_Load frm = new Product_Load()
            {
                Dock = DockStyle.Fill,
                TopLevel = false,
                TopMost = true
            };
            frm.FormBorderStyle = FormBorderStyle.None;
            this.panelfromloader.Controls.Add(frm);
            frm.Show();
        }

        private void btn_ice_cream_Click(object sender, EventArgs e)
        {
            panel_Nav.Visible = true;
            panel_Nav.Height = btn_ice_cream.Height;
            panel_Nav.Top = btn_ice_cream.Top;
            panel_Nav.Left = btn_ice_cream.Left;
            btn_ice_cream.BackColor = Color.FromArgb(46, 51, 73);

            label_nameloader.Text = "Ice Cream";
            label_nameloader.Left = (panel_top.Width - label_nameloader.Width) / 2;
            this.panelfromloader.Controls.Clear();
            Product_Load frm = new Product_Load()
            {
                Dock = DockStyle.Fill,
                TopLevel = false,
                TopMost = true
            };
            frm.FormBorderStyle = FormBorderStyle.None;
            this.panelfromloader.Controls.Add(frm);
            frm.Show();
        }

        private void btn_fast_foods_Click(object sender, EventArgs e)
        {
            panel_Nav.Visible = true;
            panel_Nav.Height = btn_fast_foods.Height;
            panel_Nav.Top = btn_fast_foods.Top;
            panel_Nav.Left = btn_fast_foods.Left;
            btn_fast_foods.BackColor = Color.FromArgb(46, 51, 73);

            label_nameloader.Text = "Fast Foods";
            label_nameloader.Left = (panel_top.Width - label_nameloader.Width) / 2;
            this.panelfromloader.Controls.Clear();
            Product_Load frm = new Product_Load()
            {
                Dock = DockStyle.Fill,
                TopLevel = false,
                TopMost = true
            };
            frm.FormBorderStyle = FormBorderStyle.None;
            this.panelfromloader.Controls.Add(frm);
            frm.Show();
        }

        private void btn_desserts_Click(object sender, EventArgs e)
        {
            panel_Nav.Visible = true;
            panel_Nav.Height = btn_desserts.Height;
            panel_Nav.Top = btn_desserts.Top;
            panel_Nav.Left = btn_desserts.Left;
            btn_desserts.BackColor = Color.FromArgb(46, 51, 73);

            label_nameloader.Text = "Desserts";
            label_nameloader.Left = (panel_top.Width - label_nameloader.Width) / 2;
            this.panelfromloader.Controls.Clear();
            Product_Load frm = new Product_Load()
            {
                Dock = DockStyle.Fill,
                TopLevel = false,
                TopMost = true
            };
            frm.FormBorderStyle = FormBorderStyle.None;
            this.panelfromloader.Controls.Add(frm);
            frm.Show();
        }

        private void btn_caffees_Click(object sender, EventArgs e)
        {
            panel_Nav.Visible = true;
            panel_Nav.Height = btn_caffees.Height;
            panel_Nav.Top = btn_caffees.Top;
            panel_Nav.Left = btn_caffees.Left;
            btn_caffees.BackColor = Color.FromArgb(46, 51, 73);

            label_nameloader.Text = "Caffees";
            label_nameloader.Left = (panel_top.Width - label_nameloader.Width) / 2;
            this.panelfromloader.Controls.Clear();
            Product_Load frm = new Product_Load()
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
