using System;

using System.Collections.Generic;

using System.ComponentModel;

using System.Data;

using System.Drawing;

using System.Linq;

using System.Text;

using System.Text.RegularExpressions;

using System.Threading.Tasks;

using System.Windows.Forms;



namespace Inventory

{

    public partial class frmAddProduct : Form

    {

        private string _ProdutName, _Category, _MfgDate, _ExpDate, _Description;

        private int _Quantity;

        private double _SellPrice;



        private BindingSource showProductList;



        private void btnAddProduct_Click(object sender, EventArgs e)

        {

            _ProductName = Product_Name(txtProductName.Text);

            _Category = cbCategory.Text;

            _MfgDate = dtPickerMfgDate.Value.ToString("yyyy-MM-dd");

            _ExpDate = dtPickerExpDate.Value.ToString("yyyy-MM-dd");

            _Description = richTxtDescription.Text;

            _Quantity = Quantity(txtQuantity.Text);

            _SellPrice = SellingPrice(txtSellPrice.Text);

            showProductList.Add(new ProductClass(_ProductName, _Category, _MfgDate,

            _ExpDate, _SellPrice, _Quantity, _Description));

            gridViewProductList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            gridViewProductList.DataSource = showProductList;







        }

        public frmAddProduct()

        {

            InitializeComponent();

            showProductList = new BindingSource();





        }



        private void Form1_Load(object sender, EventArgs e)

        {

            string[] ListOfProductCategory = new string[]

            {

             "Beverages",

             "Bread/Bakery",

             "Canned/Jarred Goods",

             "Dairy",

             "Frozen Goods",

             "Meat",

             "Personal Care",

             "Other"

            };



            foreach (string category in ListOfProductCategory)

            {

                cbCategory.Items.Add(category);

            }

        }



        class NumberFormatException : Exception

        {

            public NumberFormatException(string message) : base(message) { }

        }



        class StringFormatException : Exception

        {

            public StringFormatException(string message) : base(message) { }

        }



        class CurrencyFormatException : Exception

        {

            public CurrencyFormatException(string message) : base(message) { }

        }







    }



}