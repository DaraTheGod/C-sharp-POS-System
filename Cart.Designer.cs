namespace Mobile_Cafe
{
    partial class Cart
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.btn_delete = new Guna.UI2.WinForms.Guna2Button();
            this.num_qty = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.lbl_description = new System.Windows.Forms.Label();
            this.lbl_price = new System.Windows.Forms.Label();
            this.lbl_name = new System.Windows.Forms.Label();
            this.image = new System.Windows.Forms.PictureBox();
            this.guna2Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.num_qty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.image)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2Panel1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.guna2Panel1.BorderRadius = 15;
            this.guna2Panel1.BorderThickness = 3;
            this.guna2Panel1.Controls.Add(this.btn_delete);
            this.guna2Panel1.Controls.Add(this.num_qty);
            this.guna2Panel1.Controls.Add(this.lbl_description);
            this.guna2Panel1.Controls.Add(this.lbl_price);
            this.guna2Panel1.Controls.Add(this.lbl_name);
            this.guna2Panel1.Controls.Add(this.image);
            this.guna2Panel1.FillColor = System.Drawing.Color.White;
            this.guna2Panel1.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(335, 80);
            this.guna2Panel1.TabIndex = 2;
            // 
            // btn_delete
            // 
            this.btn_delete.BorderRadius = 5;
            this.btn_delete.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_delete.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_delete.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_delete.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_delete.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_delete.ForeColor = System.Drawing.Color.White;
            this.btn_delete.Location = new System.Drawing.Point(245, 45);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Size = new System.Drawing.Size(75, 25);
            this.btn_delete.TabIndex = 15;
            this.btn_delete.Text = "Delete";
            this.btn_delete.Click += new System.EventHandler(this.btn_delete_Click_1);
            // 
            // num_qty
            // 
            this.num_qty.BackColor = System.Drawing.Color.Transparent;
            this.num_qty.BorderRadius = 5;
            this.num_qty.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.num_qty.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.num_qty.Location = new System.Drawing.Point(245, 10);
            this.num_qty.Name = "num_qty";
            this.num_qty.Size = new System.Drawing.Size(75, 25);
            this.num_qty.TabIndex = 14;
            this.num_qty.UpDownButtonFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.num_qty.UpDownButtonForeColor = System.Drawing.Color.Black;
            this.num_qty.ValueChanged += new System.EventHandler(this.num_qty_ValueChanged_1);
            // 
            // lbl_description
            // 
            this.lbl_description.AutoSize = true;
            this.lbl_description.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lbl_description.Location = new System.Drawing.Point(85, 55);
            this.lbl_description.Name = "lbl_description";
            this.lbl_description.Size = new System.Drawing.Size(60, 13);
            this.lbl_description.TabIndex = 13;
            this.lbl_description.Text = "Description";
            // 
            // lbl_price
            // 
            this.lbl_price.AutoSize = true;
            this.lbl_price.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_price.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lbl_price.Location = new System.Drawing.Point(85, 33);
            this.lbl_price.Name = "lbl_price";
            this.lbl_price.Size = new System.Drawing.Size(40, 17);
            this.lbl_price.TabIndex = 12;
            this.lbl_price.Text = "Price";
            // 
            // lbl_name
            // 
            this.lbl_name.AutoSize = true;
            this.lbl_name.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_name.Location = new System.Drawing.Point(85, 10);
            this.lbl_name.Name = "lbl_name";
            this.lbl_name.Size = new System.Drawing.Size(45, 17);
            this.lbl_name.TabIndex = 11;
            this.lbl_name.Text = "Name";
            // 
            // image
            // 
            this.image.Image = global::Mobile_Cafe.Properties.Resources.profile;
            this.image.Location = new System.Drawing.Point(10, 10);
            this.image.Name = "image";
            this.image.Size = new System.Drawing.Size(60, 60);
            this.image.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.image.TabIndex = 10;
            this.image.TabStop = false;
            // 
            // Cart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.guna2Panel1);
            this.Name = "Cart";
            this.Size = new System.Drawing.Size(335, 80);
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.num_qty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.image)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2Button btn_delete;
        public Guna.UI2.WinForms.Guna2NumericUpDown num_qty;
        private System.Windows.Forms.Label lbl_description;
        private System.Windows.Forms.Label lbl_price;
        private System.Windows.Forms.Label lbl_name;
        private System.Windows.Forms.PictureBox image;

        long _id;
        public long proid
        {
            get => _id;
            set => _id = value;
        }
        public string item
        {
            get => lbl_name.Text;
            set => lbl_name.Text = value;
        }
        public string price
        {
            get => lbl_price.Text;
            set => lbl_price.Text = value;
        }
        public string qty
        {
            get => num_qty.Text;
            set => num_qty.Text = value;
        }
        //public string total
        //{
        //    get => lbl_name.Text;
        //    set => lbl_name.Text = value;
        //}
    }
}
