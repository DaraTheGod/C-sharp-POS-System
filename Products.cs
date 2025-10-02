using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mobile_Cafe
{
    public partial class Products : UserControl
    {
        private Product_Load frmMain;
        DataClasses1DataContext db = new DataClasses1DataContext();
        public Products(Product_Load _Main)
        {
            InitializeComponent();
            lbl_name.Left = (panel_text.Width - lbl_name.Width) / 2;
            lbl_price.Left = (panel_text.Width - lbl_price.Width) / 2;
            frmMain = _Main;
        }

        private void Products_Load(object sender, EventArgs e)
        {
            lbl_name.Left = (panel_text.Width - lbl_name.Width) / 2;
            lbl_price.Left = (panel_text.Width - lbl_price.Width) / 2;
        }

        private void panel_text_Paint_1(object sender, PaintEventArgs e)
        {
            lbl_name.Left = (panel_text.Width - lbl_name.Width) / 2;
            lbl_price.Left = (panel_text.Width - lbl_price.Width) / 2;
        }

        int i = 0;

        private void num_qty_ValueChanged_1(object sender, EventArgs e)
        {
            // Get the current value of NumericUpDown
            int currentQty = (int)num_qty.Value;
            var check = db.tbl_saledetails.Where(x => x.Product_ID == proid && x.Sale_ID == -2).FirstOrDefault();

            // If the product doesn't exist in the order details and the quantity is greater than 0, add it
            if (check == null && currentQty > 0)
            {
                tbl_saledetail t = new tbl_saledetail();
                t.Sale_ID = -2;
                t.Product_ID = proid;
                t.QTY = currentQty; // Set the quantity from NumericUpDown
                //t.is_status = "temp";
                db.tbl_saledetails.InsertOnSubmit(t);
                db.SubmitChanges();
            }
            else if (check != null)
            {
                // If the product exists and the quantity is positive, update the quantity
                if (currentQty > 0)
                {
                    check.QTY = currentQty;
                    db.SubmitChanges();
                }
                // If the quantity is 0 or less, remove the product from the order
                else if (currentQty == 0)
                {
                    db.tbl_saledetails.DeleteOnSubmit(check);
                    db.SubmitChanges();
                }
            }
            // Refresh the order details on the main form
            frmMain.fnbindteodered();
        }
    }
}
