namespace Inventory
{
    partial class frmAddProduct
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
            this.label1 = new System.Windows.Forms.Label();
            this._ProductName = new System.Windows.Forms.Label();
            this._Category = new System.Windows.Forms.Label();
            this._MfgDate = new System.Windows.Forms.Label();
            this._ExpDate = new System.Windows.Forms.Label();
            this._Quantity = new System.Windows.Forms.Label();
            this._SellPrice = new System.Windows.Forms.Label();
            this._Description = new System.Windows.Forms.Label();
            this.txtProductName = new System.Windows.Forms.TextBox();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.txtSellPrice = new System.Windows.Forms.TextBox();
            this.cbCategory = new System.Windows.Forms.ComboBox();
            this.dtPickerMfgDate = new System.Windows.Forms.DateTimePicker();
            this.dtPickerExpDate = new System.Windows.Forms.DateTimePicker();
            this.richTxtDescription = new System.Windows.Forms.RichTextBox();
            this.btnAddProduct = new System.Windows.Forms.Button();
            this.gridViewProductList = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewProductList)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.Highlight;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(34, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(174, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "Add Product";
            // 
            // _ProductName
            // 
            this._ProductName.AutoSize = true;
            this._ProductName.Location = new System.Drawing.Point(52, 100);
            this._ProductName.Name = "_ProductName";
            this._ProductName.Size = new System.Drawing.Size(44, 13);
            this._ProductName.TabIndex = 1;
            this._ProductName.Text = "Product";
            // 
            // _Category
            // 
            this._Category.AutoSize = true;
            this._Category.Location = new System.Drawing.Point(52, 133);
            this._Category.Name = "_Category";
            this._Category.Size = new System.Drawing.Size(49, 13);
            this._Category.TabIndex = 2;
            this._Category.Text = "Category";
            // 
            // _MfgDate
            // 
            this._MfgDate.AutoSize = true;
            this._MfgDate.Location = new System.Drawing.Point(52, 167);
            this._MfgDate.Name = "_MfgDate";
            this._MfgDate.Size = new System.Drawing.Size(54, 13);
            this._MfgDate.TabIndex = 3;
            this._MfgDate.Text = "Mfg. Date";
            // 
            // _ExpDate
            // 
            this._ExpDate.AutoSize = true;
            this._ExpDate.Location = new System.Drawing.Point(52, 200);
            this._ExpDate.Name = "_ExpDate";
            this._ExpDate.Size = new System.Drawing.Size(54, 13);
            this._ExpDate.TabIndex = 4;
            this._ExpDate.Text = "Exp. Date";
            // 
            // _Quantity
            // 
            this._Quantity.AutoSize = true;
            this._Quantity.Location = new System.Drawing.Point(52, 237);
            this._Quantity.Name = "_Quantity";
            this._Quantity.Size = new System.Drawing.Size(26, 13);
            this._Quantity.TabIndex = 5;
            this._Quantity.Text = "Qty.";
            // 
            // _SellPrice
            // 
            this._SellPrice.AutoSize = true;
            this._SellPrice.Location = new System.Drawing.Point(52, 270);
            this._SellPrice.Name = "_SellPrice";
            this._SellPrice.Size = new System.Drawing.Size(51, 13);
            this._SellPrice.TabIndex = 6;
            this._SellPrice.Text = "Sell Price";
            // 
            // _Description
            // 
            this._Description.AutoSize = true;
            this._Description.Location = new System.Drawing.Point(383, 100);
            this._Description.Name = "_Description";
            this._Description.Size = new System.Drawing.Size(60, 13);
            this._Description.TabIndex = 7;
            this._Description.Text = "Description";
            // 
            // txtProductName
            // 
            this.txtProductName.Location = new System.Drawing.Point(111, 97);
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Size = new System.Drawing.Size(161, 20);
            this.txtProductName.TabIndex = 8;
            // 
            // txtQuantity
            // 
            this.txtQuantity.Location = new System.Drawing.Point(111, 230);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(161, 20);
            this.txtQuantity.TabIndex = 9;
            // 
            // txtSellPrice
            // 
            this.txtSellPrice.Location = new System.Drawing.Point(111, 263);
            this.txtSellPrice.Name = "txtSellPrice";
            this.txtSellPrice.Size = new System.Drawing.Size(161, 20);
            this.txtSellPrice.TabIndex = 10;
            // 
            // cbCategory
            // 
            this.cbCategory.FormattingEnabled = true;
            this.cbCategory.Location = new System.Drawing.Point(111, 130);
            this.cbCategory.Name = "cbCategory";
            this.cbCategory.Size = new System.Drawing.Size(161, 21);
            this.cbCategory.TabIndex = 11;
            // 
            // dtPickerMfgDate
            // 
            this.dtPickerMfgDate.Location = new System.Drawing.Point(111, 161);
            this.dtPickerMfgDate.Name = "dtPickerMfgDate";
            this.dtPickerMfgDate.Size = new System.Drawing.Size(161, 20);
            this.dtPickerMfgDate.TabIndex = 12;
            // 
            // dtPickerExpDate
            // 
            this.dtPickerExpDate.Location = new System.Drawing.Point(111, 194);
            this.dtPickerExpDate.Name = "dtPickerExpDate";
            this.dtPickerExpDate.Size = new System.Drawing.Size(161, 20);
            this.dtPickerExpDate.TabIndex = 13;
            // 
            // richTxtDescription
            // 
            this.richTxtDescription.Location = new System.Drawing.Point(386, 130);
            this.richTxtDescription.Name = "richTxtDescription";
            this.richTxtDescription.Size = new System.Drawing.Size(250, 153);
            this.richTxtDescription.TabIndex = 14;
            this.richTxtDescription.Text = "";
            // 
            // btnAddProduct
            // 
            this.btnAddProduct.BackColor = System.Drawing.Color.Yellow;
            this.btnAddProduct.Location = new System.Drawing.Point(547, 289);
            this.btnAddProduct.Name = "btnAddProduct";
            this.btnAddProduct.Size = new System.Drawing.Size(89, 22);
            this.btnAddProduct.TabIndex = 15;
            this.btnAddProduct.Text = "Add Product";
            this.btnAddProduct.UseVisualStyleBackColor = false;
            this.btnAddProduct.Click += new System.EventHandler(this.btnAddProduct_Click);
            // 
            // gridViewProductList
            // 
            this.gridViewProductList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridViewProductList.Location = new System.Drawing.Point(12, 332);
            this.gridViewProductList.Name = "gridViewProductList";
            this.gridViewProductList.Size = new System.Drawing.Size(624, 106);
            this.gridViewProductList.TabIndex = 16;
            // 
            // frmAddProduct
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Highlight;
            this.ClientSize = new System.Drawing.Size(651, 450);
            this.Controls.Add(this.gridViewProductList);
            this.Controls.Add(this.btnAddProduct);
            this.Controls.Add(this.richTxtDescription);
            this.Controls.Add(this.dtPickerExpDate);
            this.Controls.Add(this.dtPickerMfgDate);
            this.Controls.Add(this.cbCategory);
            this.Controls.Add(this.txtSellPrice);
            this.Controls.Add(this.txtQuantity);
            this.Controls.Add(this.txtProductName);
            this.Controls.Add(this._Description);
            this.Controls.Add(this._SellPrice);
            this.Controls.Add(this._Quantity);
            this.Controls.Add(this._ExpDate);
            this.Controls.Add(this._MfgDate);
            this.Controls.Add(this._Category);
            this.Controls.Add(this._ProductName);
            this.Controls.Add(this.label1);
            this.Name = "frmAddProduct";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridViewProductList)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label _ProductName;
        private System.Windows.Forms.Label _Category;
        private System.Windows.Forms.Label _MfgDate;
        private System.Windows.Forms.Label _ExpDate;
        private System.Windows.Forms.Label _Quantity;
        private System.Windows.Forms.Label _SellPrice;
        private System.Windows.Forms.Label _Description;
        private System.Windows.Forms.TextBox txtProductName;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.TextBox txtSellPrice;
        private System.Windows.Forms.ComboBox cbCategory;
        private System.Windows.Forms.DateTimePicker dtPickerMfgDate;
        private System.Windows.Forms.DateTimePicker dtPickerExpDate;
        private System.Windows.Forms.RichTextBox richTxtDescription;
        private System.Windows.Forms.Button btnAddProduct;
        private System.Windows.Forms.DataGridView gridViewProductList;
    }
}

