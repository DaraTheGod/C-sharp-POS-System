namespace Mobile_Cafe
{
    partial class AdminDashboard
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
            this.btn_closeA = new Guna.UI2.WinForms.Guna2ControlBox();
            this.label_nameloader = new System.Windows.Forms.Label();
            this.profile_bar = new Guna.UI2.WinForms.Guna2Panel();
            this.lblDatetimeloading = new System.Windows.Forms.Label();
            this.admin_name = new System.Windows.Forms.Label();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.panel_Nav = new System.Windows.Forms.Panel();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.panelfromloader = new System.Windows.Forms.Panel();
            this.btn_dashboard_overview = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button6 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button7 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button4 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button8 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button5 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button9 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button2 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button10 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button3 = new Guna.UI2.WinForms.Guna2Button();
            this.panel_top = new Guna.UI2.WinForms.Guna2Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btn_logout = new Guna.UI2.WinForms.Guna2Button();
            this.btn_settings = new Guna.UI2.WinForms.Guna2Button();
            this.btn_supports = new Guna.UI2.WinForms.Guna2Button();
            this.btn_notification = new Guna.UI2.WinForms.Guna2Button();
            this.btn_custom_modules = new Guna.UI2.WinForms.Guna2Button();
            this.btn_user_managemnt = new Guna.UI2.WinForms.Guna2Button();
            this.btn_system_management = new Guna.UI2.WinForms.Guna2Button();
            this.btn_analytics_reports = new Guna.UI2.WinForms.Guna2Button();
            this.btn_content_management = new Guna.UI2.WinForms.Guna2Button();
            this.btn_dashboardoverview = new Guna.UI2.WinForms.Guna2Button();
            this.guna2CirclePictureBox1 = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.profile_bar.SuspendLayout();
            this.guna2Panel1.SuspendLayout();
            this.panelfromloader.SuspendLayout();
            this.panel_top.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_closeA
            // 
            this.btn_closeA.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_closeA.FillColor = System.Drawing.Color.Red;
            this.btn_closeA.IconColor = System.Drawing.Color.White;
            this.btn_closeA.Location = new System.Drawing.Point(1630, 0);
            this.btn_closeA.Name = "btn_closeA";
            this.btn_closeA.PressedColor = System.Drawing.Color.Red;
            this.btn_closeA.Size = new System.Drawing.Size(70, 50);
            this.btn_closeA.TabIndex = 3;
            this.btn_closeA.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // label_nameloader
            // 
            this.label_nameloader.AutoSize = true;
            this.label_nameloader.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F);
            this.label_nameloader.ForeColor = System.Drawing.Color.White;
            this.label_nameloader.Location = new System.Drawing.Point(520, 5);
            this.label_nameloader.Name = "label_nameloader";
            this.label_nameloader.Size = new System.Drawing.Size(290, 39);
            this.label_nameloader.TabIndex = 5;
            this.label_nameloader.Text = "Admin Dashboard";
            this.label_nameloader.Click += new System.EventHandler(this.label_nameloader_Click);
            // 
            // profile_bar
            // 
            this.profile_bar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(30)))), ((int)(((byte)(57)))));
            this.profile_bar.Controls.Add(this.lblDatetimeloading);
            this.profile_bar.Controls.Add(this.admin_name);
            this.profile_bar.Controls.Add(this.guna2CirclePictureBox1);
            this.profile_bar.Location = new System.Drawing.Point(0, 0);
            this.profile_bar.Name = "profile_bar";
            this.profile_bar.Size = new System.Drawing.Size(300, 210);
            this.profile_bar.TabIndex = 6;
            this.profile_bar.Click += new System.EventHandler(this.profile_bar_Click);
            // 
            // lblDatetimeloading
            // 
            this.lblDatetimeloading.AutoSize = true;
            this.lblDatetimeloading.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.lblDatetimeloading.ForeColor = System.Drawing.Color.White;
            this.lblDatetimeloading.Location = new System.Drawing.Point(77, 170);
            this.lblDatetimeloading.Name = "lblDatetimeloading";
            this.lblDatetimeloading.Size = new System.Drawing.Size(145, 24);
            this.lblDatetimeloading.TabIndex = 2;
            this.lblDatetimeloading.Text = "Datetimeloading";
            // 
            // admin_name
            // 
            this.admin_name.AutoSize = true;
            this.admin_name.Font = new System.Drawing.Font("Microsoft Sans Serif", 22F);
            this.admin_name.ForeColor = System.Drawing.Color.White;
            this.admin_name.Location = new System.Drawing.Point(100, 125);
            this.admin_name.Name = "admin_name";
            this.admin_name.Size = new System.Drawing.Size(100, 36);
            this.admin_name.TabIndex = 1;
            this.admin_name.Text = "Admin";
            this.admin_name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(30)))), ((int)(((byte)(57)))));
            this.guna2Panel1.Controls.Add(this.panel_Nav);
            this.guna2Panel1.Controls.Add(this.btn_logout);
            this.guna2Panel1.Controls.Add(this.btn_settings);
            this.guna2Panel1.Controls.Add(this.btn_supports);
            this.guna2Panel1.Controls.Add(this.btn_notification);
            this.guna2Panel1.Controls.Add(this.btn_custom_modules);
            this.guna2Panel1.Controls.Add(this.btn_user_managemnt);
            this.guna2Panel1.Controls.Add(this.btn_system_management);
            this.guna2Panel1.Controls.Add(this.btn_analytics_reports);
            this.guna2Panel1.Controls.Add(this.btn_content_management);
            this.guna2Panel1.Controls.Add(this.btn_dashboardoverview);
            this.guna2Panel1.Location = new System.Drawing.Point(0, 215);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(300, 635);
            this.guna2Panel1.TabIndex = 7;
            // 
            // panel_Nav
            // 
            this.panel_Nav.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.panel_Nav.Location = new System.Drawing.Point(0, 0);
            this.panel_Nav.Name = "panel_Nav";
            this.panel_Nav.Size = new System.Drawing.Size(5, 63);
            this.panel_Nav.TabIndex = 21;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // panelfromloader
            // 
            this.panelfromloader.Controls.Add(this.pictureBox1);
            this.panelfromloader.Controls.Add(this.btn_dashboard_overview);
            this.panelfromloader.Controls.Add(this.guna2Button6);
            this.panelfromloader.Controls.Add(this.guna2Button7);
            this.panelfromloader.Controls.Add(this.guna2Button4);
            this.panelfromloader.Controls.Add(this.guna2Button8);
            this.panelfromloader.Controls.Add(this.guna2Button5);
            this.panelfromloader.Controls.Add(this.guna2Button9);
            this.panelfromloader.Controls.Add(this.guna2Button2);
            this.panelfromloader.Controls.Add(this.guna2Button10);
            this.panelfromloader.Controls.Add(this.guna2Button3);
            this.panelfromloader.Location = new System.Drawing.Point(300, 50);
            this.panelfromloader.Name = "panelfromloader";
            this.panelfromloader.Size = new System.Drawing.Size(1400, 800);
            this.panelfromloader.TabIndex = 9;
            // 
            // btn_dashboard_overview
            // 
            this.btn_dashboard_overview.BorderColor = System.Drawing.Color.Aqua;
            this.btn_dashboard_overview.BorderRadius = 20;
            this.btn_dashboard_overview.BorderThickness = 3;
            this.btn_dashboard_overview.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_dashboard_overview.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_dashboard_overview.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_dashboard_overview.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_dashboard_overview.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btn_dashboard_overview.ForeColor = System.Drawing.Color.White;
            this.btn_dashboard_overview.Location = new System.Drawing.Point(19, 133);
            this.btn_dashboard_overview.Name = "btn_dashboard_overview";
            this.btn_dashboard_overview.Size = new System.Drawing.Size(280, 50);
            this.btn_dashboard_overview.TabIndex = 18;
            this.btn_dashboard_overview.Text = "Dashboard Overview";
            // 
            // guna2Button6
            // 
            this.guna2Button6.BorderColor = System.Drawing.Color.Aqua;
            this.guna2Button6.BorderRadius = 20;
            this.guna2Button6.BorderThickness = 3;
            this.guna2Button6.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button6.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button6.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button6.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button6.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.guna2Button6.ForeColor = System.Drawing.Color.White;
            this.guna2Button6.Location = new System.Drawing.Point(19, 676);
            this.guna2Button6.Name = "guna2Button6";
            this.guna2Button6.Size = new System.Drawing.Size(280, 50);
            this.guna2Button6.TabIndex = 17;
            this.guna2Button6.Text = "Logout";
            // 
            // guna2Button7
            // 
            this.guna2Button7.BorderColor = System.Drawing.Color.Aqua;
            this.guna2Button7.BorderRadius = 20;
            this.guna2Button7.BorderThickness = 3;
            this.guna2Button7.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button7.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button7.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button7.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button7.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.guna2Button7.ForeColor = System.Drawing.Color.White;
            this.guna2Button7.Location = new System.Drawing.Point(19, 436);
            this.guna2Button7.Name = "guna2Button7";
            this.guna2Button7.Size = new System.Drawing.Size(280, 50);
            this.guna2Button7.TabIndex = 16;
            this.guna2Button7.Text = "Custom Modules";
            // 
            // guna2Button4
            // 
            this.guna2Button4.BorderColor = System.Drawing.Color.Aqua;
            this.guna2Button4.BorderRadius = 20;
            this.guna2Button4.BorderThickness = 3;
            this.guna2Button4.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button4.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button4.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button4.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.guna2Button4.ForeColor = System.Drawing.Color.White;
            this.guna2Button4.Location = new System.Drawing.Point(19, 196);
            this.guna2Button4.Name = "guna2Button4";
            this.guna2Button4.Size = new System.Drawing.Size(280, 50);
            this.guna2Button4.TabIndex = 11;
            this.guna2Button4.Text = "Analytics and Reports";
            // 
            // guna2Button8
            // 
            this.guna2Button8.BorderColor = System.Drawing.Color.Aqua;
            this.guna2Button8.BorderRadius = 20;
            this.guna2Button8.BorderThickness = 3;
            this.guna2Button8.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button8.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button8.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button8.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button8.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.guna2Button8.ForeColor = System.Drawing.Color.White;
            this.guna2Button8.Location = new System.Drawing.Point(19, 616);
            this.guna2Button8.Name = "guna2Button8";
            this.guna2Button8.Size = new System.Drawing.Size(280, 50);
            this.guna2Button8.TabIndex = 15;
            this.guna2Button8.Text = "Settings";
            // 
            // guna2Button5
            // 
            this.guna2Button5.BorderColor = System.Drawing.Color.Aqua;
            this.guna2Button5.BorderRadius = 20;
            this.guna2Button5.BorderThickness = 3;
            this.guna2Button5.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button5.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button5.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button5.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button5.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.guna2Button5.ForeColor = System.Drawing.Color.White;
            this.guna2Button5.Location = new System.Drawing.Point(19, 316);
            this.guna2Button5.Name = "guna2Button5";
            this.guna2Button5.Size = new System.Drawing.Size(280, 50);
            this.guna2Button5.TabIndex = 12;
            this.guna2Button5.Text = "System Managemnt";
            // 
            // guna2Button9
            // 
            this.guna2Button9.BorderColor = System.Drawing.Color.Aqua;
            this.guna2Button9.BorderRadius = 20;
            this.guna2Button9.BorderThickness = 3;
            this.guna2Button9.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button9.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button9.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button9.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button9.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.guna2Button9.ForeColor = System.Drawing.Color.White;
            this.guna2Button9.Location = new System.Drawing.Point(19, 556);
            this.guna2Button9.Name = "guna2Button9";
            this.guna2Button9.Size = new System.Drawing.Size(280, 50);
            this.guna2Button9.TabIndex = 14;
            this.guna2Button9.Text = "Supports";
            // 
            // guna2Button2
            // 
            this.guna2Button2.BorderColor = System.Drawing.Color.Aqua;
            this.guna2Button2.BorderRadius = 20;
            this.guna2Button2.BorderThickness = 3;
            this.guna2Button2.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button2.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button2.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button2.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.guna2Button2.ForeColor = System.Drawing.Color.White;
            this.guna2Button2.Location = new System.Drawing.Point(19, 376);
            this.guna2Button2.Name = "guna2Button2";
            this.guna2Button2.Size = new System.Drawing.Size(280, 50);
            this.guna2Button2.TabIndex = 9;
            this.guna2Button2.Text = "User Managemnet";
            // 
            // guna2Button10
            // 
            this.guna2Button10.BorderColor = System.Drawing.Color.Aqua;
            this.guna2Button10.BorderRadius = 20;
            this.guna2Button10.BorderThickness = 3;
            this.guna2Button10.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button10.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button10.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button10.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button10.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.guna2Button10.ForeColor = System.Drawing.Color.White;
            this.guna2Button10.Location = new System.Drawing.Point(19, 496);
            this.guna2Button10.Name = "guna2Button10";
            this.guna2Button10.Size = new System.Drawing.Size(280, 50);
            this.guna2Button10.TabIndex = 13;
            this.guna2Button10.Text = "Notification";
            // 
            // guna2Button3
            // 
            this.guna2Button3.BorderColor = System.Drawing.Color.Aqua;
            this.guna2Button3.BorderRadius = 20;
            this.guna2Button3.BorderThickness = 3;
            this.guna2Button3.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button3.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button3.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button3.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.guna2Button3.ForeColor = System.Drawing.Color.White;
            this.guna2Button3.Location = new System.Drawing.Point(19, 256);
            this.guna2Button3.Name = "guna2Button3";
            this.guna2Button3.Size = new System.Drawing.Size(280, 50);
            this.guna2Button3.TabIndex = 10;
            this.guna2Button3.Text = "Content Management";
            // 
            // panel_top
            // 
            this.panel_top.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(30)))), ((int)(((byte)(57)))));
            this.panel_top.Controls.Add(this.label_nameloader);
            this.panel_top.Location = new System.Drawing.Point(300, 0);
            this.panel_top.Name = "panel_top";
            this.panel_top.Size = new System.Drawing.Size(1330, 50);
            this.panel_top.TabIndex = 7;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.ForeColor = System.Drawing.Color.Chocolate;
            this.panel1.Location = new System.Drawing.Point(0, 210);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(300, 5);
            this.panel1.TabIndex = 8;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Mobile_Cafe.Properties.Resources.IMG_2562;
            this.pictureBox1.Location = new System.Drawing.Point(300, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(800, 800);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 20;
            this.pictureBox1.TabStop = false;
            // 
            // btn_logout
            // 
            this.btn_logout.BorderColor = System.Drawing.Color.Aqua;
            this.btn_logout.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_logout.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_logout.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_logout.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_logout.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(30)))), ((int)(((byte)(57)))));
            this.btn_logout.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btn_logout.ForeColor = System.Drawing.Color.White;
            this.btn_logout.Image = global::Mobile_Cafe.Properties.Resources.logout_4210118;
            this.btn_logout.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_logout.ImageOffset = new System.Drawing.Point(15, 0);
            this.btn_logout.ImageSize = new System.Drawing.Size(40, 40);
            this.btn_logout.Location = new System.Drawing.Point(0, 567);
            this.btn_logout.Name = "btn_logout";
            this.btn_logout.Size = new System.Drawing.Size(300, 63);
            this.btn_logout.TabIndex = 17;
            this.btn_logout.Text = "Logout";
            this.btn_logout.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_logout.TextOffset = new System.Drawing.Point(25, 0);
            // 
            // btn_settings
            // 
            this.btn_settings.BorderColor = System.Drawing.Color.Aqua;
            this.btn_settings.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_settings.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_settings.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_settings.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_settings.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(30)))), ((int)(((byte)(57)))));
            this.btn_settings.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btn_settings.ForeColor = System.Drawing.Color.White;
            this.btn_settings.Image = global::Mobile_Cafe.Properties.Resources.gear_16151989;
            this.btn_settings.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_settings.ImageOffset = new System.Drawing.Point(15, 0);
            this.btn_settings.ImageSize = new System.Drawing.Size(35, 35);
            this.btn_settings.Location = new System.Drawing.Point(0, 504);
            this.btn_settings.Name = "btn_settings";
            this.btn_settings.Size = new System.Drawing.Size(300, 63);
            this.btn_settings.TabIndex = 16;
            this.btn_settings.Text = "Settings";
            this.btn_settings.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_settings.TextOffset = new System.Drawing.Point(25, 0);
            // 
            // btn_supports
            // 
            this.btn_supports.BorderColor = System.Drawing.Color.Aqua;
            this.btn_supports.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_supports.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_supports.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_supports.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_supports.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(30)))), ((int)(((byte)(57)))));
            this.btn_supports.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btn_supports.ForeColor = System.Drawing.Color.White;
            this.btn_supports.Image = global::Mobile_Cafe.Properties.Resources.help_desk_4961759;
            this.btn_supports.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_supports.ImageOffset = new System.Drawing.Point(15, 0);
            this.btn_supports.ImageSize = new System.Drawing.Size(40, 40);
            this.btn_supports.Location = new System.Drawing.Point(0, 441);
            this.btn_supports.Name = "btn_supports";
            this.btn_supports.Size = new System.Drawing.Size(300, 63);
            this.btn_supports.TabIndex = 15;
            this.btn_supports.Text = "Supports";
            this.btn_supports.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_supports.TextOffset = new System.Drawing.Point(25, 0);
            // 
            // btn_notification
            // 
            this.btn_notification.BorderColor = System.Drawing.Color.Aqua;
            this.btn_notification.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_notification.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_notification.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_notification.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_notification.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(30)))), ((int)(((byte)(57)))));
            this.btn_notification.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btn_notification.ForeColor = System.Drawing.Color.White;
            this.btn_notification.Image = global::Mobile_Cafe.Properties.Resources.notification_bell_4116423;
            this.btn_notification.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_notification.ImageOffset = new System.Drawing.Point(15, 0);
            this.btn_notification.ImageSize = new System.Drawing.Size(40, 40);
            this.btn_notification.Location = new System.Drawing.Point(0, 378);
            this.btn_notification.Name = "btn_notification";
            this.btn_notification.Size = new System.Drawing.Size(300, 63);
            this.btn_notification.TabIndex = 14;
            this.btn_notification.Text = "Notification";
            this.btn_notification.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_notification.TextOffset = new System.Drawing.Point(25, 0);
            // 
            // btn_custom_modules
            // 
            this.btn_custom_modules.BorderColor = System.Drawing.Color.Aqua;
            this.btn_custom_modules.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_custom_modules.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_custom_modules.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_custom_modules.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_custom_modules.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(30)))), ((int)(((byte)(57)))));
            this.btn_custom_modules.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btn_custom_modules.ForeColor = System.Drawing.Color.White;
            this.btn_custom_modules.Image = global::Mobile_Cafe.Properties.Resources.platform_3681736;
            this.btn_custom_modules.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_custom_modules.ImageOffset = new System.Drawing.Point(15, 0);
            this.btn_custom_modules.ImageSize = new System.Drawing.Size(40, 40);
            this.btn_custom_modules.Location = new System.Drawing.Point(0, 315);
            this.btn_custom_modules.Name = "btn_custom_modules";
            this.btn_custom_modules.Size = new System.Drawing.Size(300, 63);
            this.btn_custom_modules.TabIndex = 13;
            this.btn_custom_modules.Text = "Custom Modules";
            this.btn_custom_modules.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_custom_modules.TextOffset = new System.Drawing.Point(25, 0);
            this.btn_custom_modules.Click += new System.EventHandler(this.btn_custom_modules_Click);
            // 
            // btn_user_managemnt
            // 
            this.btn_user_managemnt.BorderColor = System.Drawing.Color.Aqua;
            this.btn_user_managemnt.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_user_managemnt.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_user_managemnt.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_user_managemnt.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_user_managemnt.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(30)))), ((int)(((byte)(57)))));
            this.btn_user_managemnt.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btn_user_managemnt.ForeColor = System.Drawing.Color.White;
            this.btn_user_managemnt.Image = global::Mobile_Cafe.Properties.Resources.manager_7990962;
            this.btn_user_managemnt.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_user_managemnt.ImageOffset = new System.Drawing.Point(15, 0);
            this.btn_user_managemnt.ImageSize = new System.Drawing.Size(40, 40);
            this.btn_user_managemnt.Location = new System.Drawing.Point(0, 252);
            this.btn_user_managemnt.Name = "btn_user_managemnt";
            this.btn_user_managemnt.Size = new System.Drawing.Size(300, 63);
            this.btn_user_managemnt.TabIndex = 12;
            this.btn_user_managemnt.Text = "User Managemnet";
            this.btn_user_managemnt.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_user_managemnt.TextOffset = new System.Drawing.Point(25, 0);
            this.btn_user_managemnt.Click += new System.EventHandler(this.btn_user_managemnt_Click);
            // 
            // btn_system_management
            // 
            this.btn_system_management.BorderColor = System.Drawing.Color.Aqua;
            this.btn_system_management.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_system_management.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_system_management.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_system_management.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_system_management.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(30)))), ((int)(((byte)(57)))));
            this.btn_system_management.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btn_system_management.ForeColor = System.Drawing.Color.White;
            this.btn_system_management.Image = global::Mobile_Cafe.Properties.Resources.chart_27616401;
            this.btn_system_management.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_system_management.ImageOffset = new System.Drawing.Point(15, 0);
            this.btn_system_management.ImageSize = new System.Drawing.Size(40, 40);
            this.btn_system_management.Location = new System.Drawing.Point(0, 189);
            this.btn_system_management.Name = "btn_system_management";
            this.btn_system_management.Size = new System.Drawing.Size(300, 63);
            this.btn_system_management.TabIndex = 11;
            this.btn_system_management.Text = "System Managemnt";
            this.btn_system_management.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_system_management.TextOffset = new System.Drawing.Point(25, 0);
            this.btn_system_management.Click += new System.EventHandler(this.btn_system_management_Click);
            // 
            // btn_analytics_reports
            // 
            this.btn_analytics_reports.BorderColor = System.Drawing.Color.Aqua;
            this.btn_analytics_reports.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_analytics_reports.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_analytics_reports.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_analytics_reports.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_analytics_reports.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(30)))), ((int)(((byte)(57)))));
            this.btn_analytics_reports.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btn_analytics_reports.ForeColor = System.Drawing.Color.White;
            this.btn_analytics_reports.Image = global::Mobile_Cafe.Properties.Resources.data_analytics_14019365;
            this.btn_analytics_reports.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_analytics_reports.ImageOffset = new System.Drawing.Point(15, 0);
            this.btn_analytics_reports.ImageSize = new System.Drawing.Size(40, 40);
            this.btn_analytics_reports.Location = new System.Drawing.Point(0, 63);
            this.btn_analytics_reports.Name = "btn_analytics_reports";
            this.btn_analytics_reports.Size = new System.Drawing.Size(300, 63);
            this.btn_analytics_reports.TabIndex = 10;
            this.btn_analytics_reports.Text = "Analytics and Reports";
            this.btn_analytics_reports.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_analytics_reports.TextOffset = new System.Drawing.Point(25, 0);
            this.btn_analytics_reports.Click += new System.EventHandler(this.btn_analytics_reports_Click);
            // 
            // btn_content_management
            // 
            this.btn_content_management.BorderColor = System.Drawing.Color.Aqua;
            this.btn_content_management.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_content_management.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_content_management.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_content_management.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_content_management.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(30)))), ((int)(((byte)(57)))));
            this.btn_content_management.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btn_content_management.ForeColor = System.Drawing.Color.White;
            this.btn_content_management.Image = global::Mobile_Cafe.Properties.Resources.ads_4213308;
            this.btn_content_management.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_content_management.ImageOffset = new System.Drawing.Point(15, 0);
            this.btn_content_management.ImageSize = new System.Drawing.Size(40, 40);
            this.btn_content_management.Location = new System.Drawing.Point(0, 126);
            this.btn_content_management.Name = "btn_content_management";
            this.btn_content_management.Size = new System.Drawing.Size(300, 63);
            this.btn_content_management.TabIndex = 9;
            this.btn_content_management.Text = "Content Management";
            this.btn_content_management.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_content_management.TextOffset = new System.Drawing.Point(25, 0);
            this.btn_content_management.Click += new System.EventHandler(this.btn_content_management_Click);
            // 
            // btn_dashboardoverview
            // 
            this.btn_dashboardoverview.BorderColor = System.Drawing.Color.Aqua;
            this.btn_dashboardoverview.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_dashboardoverview.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_dashboardoverview.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_dashboardoverview.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_dashboardoverview.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(30)))), ((int)(((byte)(57)))));
            this.btn_dashboardoverview.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btn_dashboardoverview.ForeColor = System.Drawing.Color.White;
            this.btn_dashboardoverview.Image = global::Mobile_Cafe.Properties.Resources.analysis_7756168;
            this.btn_dashboardoverview.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_dashboardoverview.ImageOffset = new System.Drawing.Point(15, 0);
            this.btn_dashboardoverview.ImageSize = new System.Drawing.Size(40, 40);
            this.btn_dashboardoverview.Location = new System.Drawing.Point(0, 0);
            this.btn_dashboardoverview.Name = "btn_dashboardoverview";
            this.btn_dashboardoverview.Size = new System.Drawing.Size(300, 63);
            this.btn_dashboardoverview.TabIndex = 8;
            this.btn_dashboardoverview.Text = "Dashboard Overview";
            this.btn_dashboardoverview.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_dashboardoverview.TextOffset = new System.Drawing.Point(25, 0);
            this.btn_dashboardoverview.Click += new System.EventHandler(this.btn_dashboardoverview_Click);
            // 
            // guna2CirclePictureBox1
            // 
            this.guna2CirclePictureBox1.Image = global::Mobile_Cafe.Properties.Resources.profile;
            this.guna2CirclePictureBox1.ImageRotate = 0F;
            this.guna2CirclePictureBox1.Location = new System.Drawing.Point(100, 15);
            this.guna2CirclePictureBox1.Name = "guna2CirclePictureBox1";
            this.guna2CirclePictureBox1.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.guna2CirclePictureBox1.Size = new System.Drawing.Size(100, 100);
            this.guna2CirclePictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2CirclePictureBox1.TabIndex = 0;
            this.guna2CirclePictureBox1.TabStop = false;
            // 
            // AdminDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(5)))), ((int)(((byte)(48)))));
            this.ClientSize = new System.Drawing.Size(1700, 850);
            this.Controls.Add(this.panel_top);
            this.Controls.Add(this.panelfromloader);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.guna2Panel1);
            this.Controls.Add(this.profile_bar);
            this.Controls.Add(this.btn_closeA);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "AdminDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AdminDashboard";
            this.Load += new System.EventHandler(this.AdminDashboard_Load);
            this.profile_bar.ResumeLayout(false);
            this.profile_bar.PerformLayout();
            this.guna2Panel1.ResumeLayout(false);
            this.panelfromloader.ResumeLayout(false);
            this.panel_top.ResumeLayout(false);
            this.panel_top.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private Guna.UI2.WinForms.Guna2ControlBox btn_closeA;
        private System.Windows.Forms.Label label_nameloader;
        private Guna.UI2.WinForms.Guna2Panel profile_bar;
        private Guna.UI2.WinForms.Guna2CirclePictureBox guna2CirclePictureBox1;
        private System.Windows.Forms.Label admin_name;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private System.Windows.Forms.Label lblDatetimeloading;
        private System.Windows.Forms.Timer timer1;
        private Guna.UI2.WinForms.Guna2Button btn_dashboardoverview;
        private System.Windows.Forms.Panel panelfromloader;
        private Guna.UI2.WinForms.Guna2Button btn_analytics_reports;
        private Guna.UI2.WinForms.Guna2Button btn_content_management;
        private Guna.UI2.WinForms.Guna2Button btn_logout;
        private Guna.UI2.WinForms.Guna2Button btn_settings;
        private Guna.UI2.WinForms.Guna2Button btn_supports;
        private Guna.UI2.WinForms.Guna2Button btn_notification;
        private Guna.UI2.WinForms.Guna2Button btn_custom_modules;
        private Guna.UI2.WinForms.Guna2Button btn_user_managemnt;
        private Guna.UI2.WinForms.Guna2Button btn_system_management;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Guna.UI2.WinForms.Guna2Panel panel_top;
        private System.Windows.Forms.Panel panel1;
        private Guna.UI2.WinForms.Guna2Button btn_dashboard_overview;
        private Guna.UI2.WinForms.Guna2Button guna2Button6;
        private Guna.UI2.WinForms.Guna2Button guna2Button7;
        private Guna.UI2.WinForms.Guna2Button guna2Button4;
        private Guna.UI2.WinForms.Guna2Button guna2Button8;
        private Guna.UI2.WinForms.Guna2Button guna2Button5;
        private Guna.UI2.WinForms.Guna2Button guna2Button9;
        private Guna.UI2.WinForms.Guna2Button guna2Button2;
        private Guna.UI2.WinForms.Guna2Button guna2Button10;
        private Guna.UI2.WinForms.Guna2Button guna2Button3;
        private System.Windows.Forms.Panel panel_Nav;
    }

}