using System;
using System.Linq;
using System.Windows.Forms;

namespace Mobile_Cafe
{
    public partial class Analytics_and_Reports : Form
    {
        DataClasses1DataContext data = new DataClasses1DataContext();
        private int selectedRowIndex = -1; // Initialize with -1 to indicate no row is selected

        public Analytics_and_Reports()
        {
            InitializeComponent();
        }

        private void Analytics_and_Reports_Load(object sender, EventArgs e)
        {
            BindData();
            dgv_load.RowTemplate.Height = 40;
            dgv_load.Columns["Product_Name"].Width = 250;
            //dgv_load.Columns["Product_ID"].Visible = false;
        }

        private void BindData()
        {
            var products = data.tbl_products.ToList();
            dgv_load.DataSource = products;

            if (!string.IsNullOrEmpty(txt_search.Text))
            {
                var filteredProducts = products
                    .Where(x => x.Product_Name.Contains(txt_search.Text))
                    .OrderBy(x => x.Product_Name)
                    .ToList();
                dgv_load.DataSource = filteredProducts;
            }
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (selectedRowIndex >= 0) // Update the existing row if a row is selected
            {
                long productId = (long)dgv_load.Rows[selectedRowIndex].Cells["Product_ID"].Value;
                var product = data.tbl_products.SingleOrDefault(p => p.Product_ID == productId);
                if (product != null)
                {
                    UpdateProduct(product);
                    data.SubmitChanges();
                }
            }
            else // Insert a new record
            {
                tbl_product newProduct = new tbl_product();
                UpdateProduct(newProduct);
                data.tbl_products.InsertOnSubmit(newProduct);
                data.SubmitChanges();
            }

            BindData();
            ClearTextBoxes();
            ResetState();
        }

        private void UpdateProduct(tbl_product product)
        {
            product.Product_Name = txt_name.Text;
            product.QTY = int.TryParse(txt_qty.Text, out int qty) ? qty : 0;
            product.Cost = double.TryParse(txt_cost.Text, out double cost) ? cost : 0;
            product.Price = double.TryParse(txt_price.Text, out double price) ? price : 0;
            product.Stock = int.TryParse(txt_stock.Text, out int stock) ? stock : 0;
            product.Category_ID = int.TryParse(txt_category.Text, out int categoryId) ? categoryId : 0;
            product.Discount = double.TryParse(txt_dis.Text, out double discount) ? discount : 0;
            product.Description = txt_des.Text;
        }


        private void dgv_load_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            selectedRowIndex = e.RowIndex;
            if (selectedRowIndex >= 0)
            {
                var ch = dgv_load.Rows[selectedRowIndex];
                txt_name.Text = GetCellValue(ch.Cells["Product_Name"], "0");
                txt_qty.Text = GetCellValue(ch.Cells["QTY"], "0");
                txt_cost.Text = GetCellValue(ch.Cells["Cost"], "0");
                txt_price.Text = GetCellValue(ch.Cells["Price"], "0");
                txt_stock.Text = GetCellValue(ch.Cells["Stock"], "0");
                txt_category.Text = GetCellValue(ch.Cells["Category_ID"], "0");
                txt_dis.Text = GetCellValue(ch.Cells["Discount"], "0");
                txt_des.Text = GetCellValue(ch.Cells["Description"], "0");

                btn_save.Text = "Update";
                btn_cancel.Text = "Delete";
            }
        }

        private string GetCellValue(DataGridViewCell cell, string defaultValue)
        {
            return cell.Value == null || string.IsNullOrEmpty(cell.Value.ToString())
                ? defaultValue
                : cell.Value.ToString();
        }


        private void btn_cancel_Click(object sender, EventArgs e)
        {
            if (selectedRowIndex >= 0)
            {
                long productId = (long)dgv_load.Rows[selectedRowIndex].Cells["Product_ID"].Value;
                var product = data.tbl_products.SingleOrDefault(p => p.Product_ID == productId);
                if (product != null)
                {
                    data.tbl_products.DeleteOnSubmit(product);
                    data.SubmitChanges();
                    BindData();
                    ClearTextBoxes();
                    ResetState();
                }
            }
        }

        private void ClearTextBoxes()
        {
            txt_name.Text = string.Empty;
            txt_qty.Text = string.Empty;
            txt_cost.Text = string.Empty;
            txt_price.Text = string.Empty;
            txt_stock.Text = string.Empty;
            txt_category.Text = string.Empty;
            txt_dis.Text = string.Empty;
            txt_des.Text = string.Empty;
        }

        private void ResetState()
        {
            btn_save.Text = "Save"; // Reset button text
            btn_cancel.Text = "Cancel"; // Reset button text
            selectedRowIndex = -1; // Reset selected row index
        }

        private void txt_search_KeyUp(object sender, KeyEventArgs e)
        {
            BindData(txt_search.Text);
        }

        private void BindData(string searchTerm = "")
        {
            // Assuming `tbl_products` is a collection or can be queried
            var products = data.tbl_products.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower(); // Convert once to lower case
                products = products
                    .Where(x => x.Product_Name != null && x.Product_Name.ToLower().Contains(searchTerm)) // Ensure Product_Name is not null
                    .OrderBy(x => x.Product_Name);
            }

            dgv_load.DataSource = products.ToList();
            dgv_load.Refresh(); // Ensure the data grid view is refreshed
        }

    }
}
