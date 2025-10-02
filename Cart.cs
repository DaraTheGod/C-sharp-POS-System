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
    public partial class Cart : UserControl
    {
        private Product_Load frmMain;
        public Cart(Product_Load _Main)
        {
            InitializeComponent();
            frmMain = _Main;
        }

        private void tbl_price_Click(object sender, EventArgs e)
        {

        }

        private void lbl_description_Click(object sender, EventArgs e)
        {

        }

        private void tbl_name_Click(object sender, EventArgs e)
        {

        }

        private void num_qty_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btn_delete_Click(object sender, EventArgs e)
        {

        }
        DataClasses1DataContext db = new DataClasses1DataContext();
        private void btn_delete_Click_1(object sender, EventArgs e)
        {
            //var t = db.tbl_saledetails.Where(x => x.Sale_ID == -2).FirstOrDefault();
            //db.tbl_saledetails.DeleteOnSubmit(t);
            //db.SubmitChanges();

            var delete = db.tbl_saledetails.Where(x => x.SaleDetail_ID == _id && x.Sale_ID == -2).FirstOrDefault();
            if (delete != null)
            {
                db.tbl_saledetails.DeleteOnSubmit(delete);
                db.SubmitChanges();
                // Refresh the order details on the main form
                frmMain.fnbindteodered();
            }
            else
            {
                // Handle the case where no record was found
                MessageBox.Show("No matching record found to delete.");
            }

        }
        private void num_qty_ValueChanged_1(object sender, EventArgs e)
        {
        }
    }
}
