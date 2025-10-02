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
    public partial class GetStart : Form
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

        public GetStart()
        {
            InitializeComponent();
            Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 50, 50));

            Guna2Panel p1 = new Guna2Panel
            {
                Size = new Size(502, 500),
                Location = new Point(-1, 350),
                BorderRadius = 28, // Set the desired radius value
                FillColor = Color.FromArgb(3, 5, 48) // Optional: Set the background color
            };

            // Add the panel to the form
            this.Controls.Add(p1);
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            LoginForm frm = new LoginForm();
            this.Hide();
            frm.ShowDialog();
        }

        private void btn_signup_Click(object sender, EventArgs e)
        {
            SignupForm frm = new SignupForm();
            this.Hide();
            frm.ShowDialog();
        }
    }
}
