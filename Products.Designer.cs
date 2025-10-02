namespace Mobile_Cafe
{
    partial class Products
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
            this.panel_item = new Guna.UI2.WinForms.Guna2Panel();
            this.panel_text = new System.Windows.Forms.Panel();
            this.lbl_price = new System.Windows.Forms.Label();
            this.lbl_name = new System.Windows.Forms.Label();
            this.num_qty = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.image = new System.Windows.Forms.PictureBox();
            this.panel_item.SuspendLayout();
            this.panel_text.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.num_qty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.image)).BeginInit();
            this.SuspendLayout();
            // 
            // panel_item
            // 
            this.panel_item.BackColor = System.Drawing.Color.Transparent;
            this.panel_item.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.panel_item.BorderRadius = 20;
            this.panel_item.BorderThickness = 3;
            this.panel_item.Controls.Add(this.panel_text);
            this.panel_item.Controls.Add(this.num_qty);
            this.panel_item.Controls.Add(this.image);
            this.panel_item.FillColor = System.Drawing.Color.White;
            this.panel_item.Location = new System.Drawing.Point(0, 0);
            this.panel_item.Name = "panel_item";
            this.panel_item.Size = new System.Drawing.Size(189, 254);
            this.panel_item.TabIndex = 0;
            // 
            // panel_text
            // 
            this.panel_text.Controls.Add(this.lbl_price);
            this.panel_text.Controls.Add(this.lbl_name);
            this.panel_text.Location = new System.Drawing.Point(0, 120);
            this.panel_text.Name = "panel_text";
            this.panel_text.Size = new System.Drawing.Size(189, 70);
            this.panel_text.TabIndex = 8;
            this.panel_text.Paint += new System.Windows.Forms.PaintEventHandler(this.panel_text_Paint_1);
            // 
            // lbl_price
            // 
            this.lbl_price.AutoSize = true;
            this.lbl_price.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.lbl_price.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lbl_price.Location = new System.Drawing.Point(74, 40);
            this.lbl_price.Name = "lbl_price";
            this.lbl_price.Size = new System.Drawing.Size(53, 24);
            this.lbl_price.TabIndex = 8;
            this.lbl_price.Text = "Price";
            // 
            // lbl_name
            // 
            this.lbl_name.AutoSize = true;
            this.lbl_name.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.lbl_name.Location = new System.Drawing.Point(70, 5);
            this.lbl_name.Name = "lbl_name";
            this.lbl_name.Size = new System.Drawing.Size(61, 24);
            this.lbl_name.TabIndex = 7;
            this.lbl_name.Text = "Name";
            this.lbl_name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // num_qty
            // 
            this.num_qty.BackColor = System.Drawing.Color.Transparent;
            this.num_qty.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.num_qty.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.num_qty.Location = new System.Drawing.Point(20, 205);
            this.num_qty.Name = "num_qty";
            this.num_qty.Size = new System.Drawing.Size(150, 30);
            this.num_qty.TabIndex = 7;
            this.num_qty.UpDownButtonFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.num_qty.UpDownButtonForeColor = System.Drawing.Color.Black;
            this.num_qty.ValueChanged += new System.EventHandler(this.num_qty_ValueChanged_1);
            // 
            // image
            // 
            this.image.Image = global::Mobile_Cafe.Properties.Resources.profile;
            this.image.Location = new System.Drawing.Point(45, 15);
            this.image.Name = "image";
            this.image.Size = new System.Drawing.Size(100, 100);
            this.image.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.image.TabIndex = 4;
            this.image.TabStop = false;
            // 
            // Products
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.panel_item);
            this.Name = "Products";
            this.Size = new System.Drawing.Size(189, 254);
            this.Load += new System.EventHandler(this.Products_Load);
            this.panel_item.ResumeLayout(false);
            this.panel_text.ResumeLayout(false);
            this.panel_text.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.num_qty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.image)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel panel_item;

        long _id;
        private System.Windows.Forms.Panel panel_text;
        public System.Windows.Forms.Label lbl_price;
        public System.Windows.Forms.Label lbl_name;
        public Guna.UI2.WinForms.Guna2NumericUpDown num_qty;
        public System.Windows.Forms.PictureBox image;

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
        public string Price
        {
            get => lbl_price.Text; 
            set => lbl_price.Text = value;
        }
        public string qty
        {
            get => num_qty.Text;
            set => num_qty.Text = value;
        }
    }
}
