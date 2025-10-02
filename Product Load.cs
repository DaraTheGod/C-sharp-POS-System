using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static TheArtOfDevHtmlRenderer.Adapters.RGraphicsPath;

namespace Mobile_Cafe
{
    public partial class Product_Load : Form
    {
        public Product_Load()
        {
            InitializeComponent();
            this.FormClosing += new FormClosingEventHandler(Product_Load_FormClosing);
        }
        DataClasses1DataContext db = new DataClasses1DataContext();
        private void Product_Load_Load(object sender, EventArgs e)
        {
            var pr = db.tbl_products.ToList();
            int c = 0, r = 0;
            foreach (var item in pr)
            {
                var pro = new Products(this);
                layout_load.Controls.Add(pro, c, r);
                pro.item = item.Product_Name;
                pro.Price = "$" + item.Price.ToString();
                pro.proid = item.Product_ID;
            }
            fnbindteodered();
        }

        public void fnbindteodered()
        {
            var pro = db.orders.ToList();
            int c = 0, r = 0;
            layout_cart.Controls.Clear();
            foreach (var item in pro)
            {
                var list = new Cart(this);
                layout_cart.Controls.Add(list, c, r);
                list.proid = item.SaleDetail_ID;
                list.item = item.Product_Name;
                list.price = item.Price.ToString();
                list.qty = item.QTY.ToString();
            }
        }
        private void Product_Load_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Clear the layout_cart
            layout_cart.Controls.Clear();
        }

        private void btn_refresh_Click(object sender, EventArgs e)
        {
            fnbindteodered();
        }

        private void btn_order_Click(object sender, EventArgs e)
        {
            tbl_sale t = new tbl_sale();
            t.Sale_ID = AutoID();
            t.Inc_NO = AutoInvoice();
            t.Print_Date = DateTime.Now;
            t.Customer_ID = -2;
            db.tbl_sales.InsertOnSubmit(t);
            db.SubmitChanges();

            fnbindteodered();
            PrintReciept(AutoInvoice());
        }
        public long AutoID()
        {
            string id = DateTime.Now.ToString("yyyyMMddHHmmssff");
            return long.Parse(id);
        }
        public string AutoInvoice()
        {
            int i = 0;
            int checkInvoice = db.tbl_sales.Count();
            if (checkInvoice == 0)
            {
                i = 1;
            }
            else
            {
                string lastInvoice = db.tbl_sales
                    .OrderByDescending(x => x.Print_Date)
                    .FirstOrDefault().Inc_NO;
                i = int.Parse(lastInvoice);
                i++;
            }
            return i.ToString("000000");
        }
        private Image imageToPrint;
        string InvoiceNo;
        public void PrintReciept(string incNo)
        {
            InvoiceNo = incNo;
            PrintDialog printDlg = new PrintDialog();
            PrintDocument printDoc = new PrintDocument();
            imageToPrint = Properties.Resources.profile;
            printDoc.DocumentName = "PrintReciept";
            printDlg.Document = printDoc;
            printDlg.AllowSelection = false;
            printDlg.AllowSomePages = false;
            printDoc.PrintPage += new PrintPageEventHandler(pd_PrintPage);
            printDoc.Print();
        }

        private void pd_PrintPage(object sender, PrintPageEventArgs ev)
        {
            // Draw profile image
            ev.Graphics.DrawImage(Properties.Resources.Untitled_1, 10, 8, 85, 100);

            // Shop information
            string name = "Mobile Caffee";
            Font fontTitle = new Font("Consolas", 20);
            ev.Graphics.DrawString(name, fontTitle, Brushes.Black, 110, 12);

            string address = "#118, National Road 5, Ruessei Kaev,\nPhnom Penh, Telegram: 096 641 5153\nEmail: Chhinchheangdara123@gmail.com";
            Font fontInfo = new Font("Consolas", 8);
            ev.Graphics.DrawString(address, fontInfo, Brushes.Black, 110, 55);

            ev.Graphics.DrawLine(Pens.Black, 0, 110, 370, 110);

            // Seller information
            Font fontBold = new Font("Consolas", 9, FontStyle.Bold);
            string seller = $"Seller: {Environment.UserName} {DateTime.Now:dd-MM-yyyy HH:mm:ss tt}";
            ev.Graphics.DrawString(seller, fontBold, Brushes.Black, 10, 120);

            // Draw line below seller information
            Pen penLine = new Pen(Color.Black, 18);
            ev.Graphics.DrawLine(penLine, 0, 151, 370, 151);

            // Header for product details
            string header = " Product Name".PadRight(26) +
                            "QTY".PadRight(7) +
                            "Price".PadRight(9) +
                            "Dis".PadRight(7) +
                            "Amount".PadRight(5);
            Font fontHeader = new Font("Consolas", 8, FontStyle.Bold);
            ev.Graphics.DrawString(header, fontHeader, Brushes.White, 5, 145);

            // Dynamic Y position for product items
            int yPosition = 172; // Start position for product items
            Font fontNormal = new Font("Arial", 9, FontStyle.Regular);
            float xText = ev.MarginBounds.Left - 100;

            // Get data from the database
            var printData = db.v_print_reciepts.ToList();
            int itemCount = printData.Count(); // Count the number of items
            int i = 0;
            int productItemHeight = 25; // Height for each product row
            double total_paid = 0;
            foreach (var item in printData)
            {
                // Calculate Y position for each product row
                float moveY = yPosition + (i * productItemHeight);

                // Draw product details
                ev.Graphics.DrawString(item.Product_Name, fontNormal, Brushes.Black, xText + 12, moveY);
                ev.Graphics.DrawString(item.qty.ToString(), fontNormal, Brushes.Black, xText + 170, moveY);
                ev.Graphics.DrawString(item.price.ToString(), fontNormal, Brushes.Black, xText + 215, moveY);
                ev.Graphics.DrawString("0%", fontNormal, Brushes.Black, xText + 270, moveY);
                ev.Graphics.DrawString(item.Total.ToString(), fontNormal, Brushes.Black, xText + 320, moveY);
                total_paid += item.Total.Value;
                i++;
            }
            //ev.Graphics.DrawLine(Pens.Black, 0, 110, 370, 110);

            // Draw the footer line dynamically after the last product item
            int footerLineY = yPosition + (itemCount * productItemHeight) + 5; // Adjust 10 for spacing after last item
            ev.Graphics.DrawLine(Pens.Black, 0, footerLineY, 370, footerLineY);

            // Adjust the x-coordinate to only cover the Total and Amount fields
            ev.Graphics.DrawLine(penLine, xText + 250, footerLineY + 17, xText + 370, footerLineY + 17);

            // Draw the total and amount text in the same positions
            ev.Graphics.DrawString("Total : ", fontNormal, Brushes.White, xText + 260, footerLineY + 10);
            ev.Graphics.DrawString(total_paid.ToString("C2"), fontNormal, Brushes.White, xText + 300, footerLineY + 10);

            ev.Graphics.DrawLine(Pens.Black, 0, footerLineY, 370, footerLineY);

            ev.Graphics.DrawLine(Pens.Black, 0, footerLineY+ 35, 370, footerLineY +35);

            // Footer texts (in both Khmer and English)
            footerLineY += 42;
            Font fontKhmer = new Font("Kh Content", 7);
            string khmerText1 = "សូមអរគុណចំពោះការទិញទំនិញនៅហាងរបស់យើងខ្ញុំ សូមអញ្ជើញមកម្តងទៀត";
            ev.Graphics.DrawString(khmerText1, fontKhmer, Brushes.Black, 20, footerLineY);

            footerLineY += 15;
            string englishText1 = "Thank you for shopping with us, please come again!";
            ev.Graphics.DrawString(englishText1, fontKhmer, Brushes.Black, 68, footerLineY);

            footerLineY += 15;
            string khmerText2 = "ទំនិញដែលទិញហើយមិនអាចដូរបានទេ";
            ev.Graphics.DrawString(khmerText2, fontKhmer, Brushes.Black, 93, footerLineY);

            footerLineY += 15;
            string englishText2 = "Goods sold are not returnable";
            ev.Graphics.DrawString(englishText2, fontKhmer, Brushes.Black, 108, footerLineY);



            //// Define fonts and layout settings
            //Font fontNormal = new Font("Arial", 10, FontStyle.Regular);
            //Font fontBold = new Font("Arial", 10, FontStyle.Bold);

            //float marginLeft = ev.MarginBounds.Left - 100;
            //float marginTop = ev.MarginBounds.Top;
            //// Draw image at the top
            //if (imageToPrint != null)
            //{
            //    // Resize and position the image as needed
            //    ev.Graphics.DrawImage(imageToPrint, marginLeft + 70, marginTop, 150, 100); // Adjust the size (100x100)
            //}
            //float y = marginTop + 120;
            //float xtext = marginLeft;

            ////Drawing Line to header column
            //Pen myPen = new Pen(Color.Black, 2);
            //ev.Graphics.DrawRectangle(myPen, 0, 215, 300, 1);
            //ev.Graphics.DrawRectangle(myPen, 0, 240, 300, 1);

            //ev.Graphics.DrawString("Description", fontBold, Brushes.Black, xtext, y);
            //ev.Graphics.DrawString("Qty", fontBold, Brushes.Black, xtext + 110, y);
            //ev.Graphics.DrawString("Price", fontBold, Brushes.Black, xtext + 150, y);
            //ev.Graphics.DrawString("Dis", fontBold, Brushes.Black, xtext + 200, y);
            //ev.Graphics.DrawString("Total", fontBold, Brushes.Black, xtext + 240, y);

            //var printData = db.v_print_reciepts.ToList();
            //int i = 1;
            //int count = printData.Count();
            //int lineFooter = 240;
            //foreach (var item in printData)
            //{
            //    float moveY = y + (i * 25);
            //    ev.Graphics.DrawString(item.Product_Name, fontNormal, Brushes.Black, xtext, moveY);
            //    ev.Graphics.DrawString(item.qty.ToString(), fontNormal, Brushes.Black, xtext + 110, moveY);
            //    ev.Graphics.DrawString(item.price.ToString(), fontNormal, Brushes.Black, xtext + 150, moveY);
            //    ev.Graphics.DrawString("0%", fontNormal, Brushes.Black, xtext + 200, moveY);
            //    ev.Graphics.DrawString(item.Total.ToString(), fontNormal, Brushes.Black, xtext + 240, moveY);

            //    lineFooter = lineFooter + (i * 25);
            //    i++;
            //    if (i == count)
            //    {
            //        ev.Graphics.DrawRectangle(myPen, 0, lineFooter + 250, 300, 1);
            //    }
            //}
        }
    }
}
