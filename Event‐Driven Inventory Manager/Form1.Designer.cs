using System;
using System.Drawing;
using System.Windows.Forms;

namespace Event_Driven_Inventory_Manager
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

    private TextBox txtSKU;
        private TextBox txtName;
        private ComboBox cmbCategory;
        private NumericUpDown nudQuantity;

        private Button btnAddProduct;
        private Button btnUpdateStock;
        private Button btnRemoveSelected;
        private Button btnClearAll;

        private CheckBox chkConfirmDelete;

        private ComboBox cmbFilterCategory;
        private TextBox txtSearch;
        private Button btnApplyFilter;
        private Button btnResetFilter;

        private DataGridView dgInventory;

        private Label lblTotalQty;
        private Label lblStatus;

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.txtSKU = new TextBox();
            this.txtName = new TextBox();
            this.cmbCategory = new ComboBox();
            this.nudQuantity = new NumericUpDown();

            this.btnAddProduct = new Button();
            this.btnUpdateStock = new Button();
            this.btnRemoveSelected = new Button();
            this.btnClearAll = new Button();

            this.chkConfirmDelete = new CheckBox();

            this.cmbFilterCategory = new ComboBox();
            this.txtSearch = new TextBox();
            this.btnApplyFilter = new Button();
            this.btnResetFilter = new Button();

            this.dgInventory = new DataGridView();

            this.lblTotalQty = new Label();
            this.lblStatus = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgInventory)).BeginInit();

            this.SuspendLayout();
            this.txtSKU.Location = new Point(20, 20);
            this.txtSKU.Size = new Size(150, 22);
            this.txtSKU.Name = "txtSKU";
            this.txtName.Location = new Point(20, 60);
            this.txtName.Size = new Size(200, 22);
            this.txtName.Name = "txtName";
            this.cmbCategory.Location = new Point(20, 100);
            this.cmbCategory.Size = new Size(150, 24);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            this.nudQuantity.Location = new Point(20, 140);
            this.nudQuantity.Maximum = 100000;
            this.nudQuantity.Minimum = 0;
            this.nudQuantity.Name = "nudQuantity";
            this.nudQuantity.Size = new Size(100, 22);
            this.btnAddProduct.Location = new Point(20, 180);
            this.btnAddProduct.Name = "btnAddProduct";
            this.btnAddProduct.Size = new Size(120, 30);
            this.btnAddProduct.Text = "Add Product";
            this.btnUpdateStock.Location = new Point(150, 180);
            this.btnUpdateStock.Name = "btnUpdateStock";
            this.btnUpdateStock.Size = new Size(120, 30);
            this.btnUpdateStock.Text = "Update Stock";
            this.btnRemoveSelected.Location = new Point(20, 220);
            this.btnRemoveSelected.Name = "btnRemoveSelected";
            this.btnRemoveSelected.Size = new Size(150, 30);
            this.btnRemoveSelected.Text = "Remove Selected";
            this.btnClearAll.Location = new Point(180, 220);
            this.btnClearAll.Name = "btnClearAll";
            this.btnClearAll.Size = new Size(90, 30);
            this.btnClearAll.Text = "Clear All";
            this.chkConfirmDelete.Location = new Point(20, 260);
            this.chkConfirmDelete.Name = "chkConfirmDelete";
            this.chkConfirmDelete.Size = new Size(200, 24);
            this.chkConfirmDelete.Text = "Confirm before deletion";
            this.cmbFilterCategory.Location = new Point(300, 20);
            this.cmbFilterCategory.Size = new Size(150, 24);
            this.cmbFilterCategory.Name = "cmbFilterCategory";
            this.txtSearch.Location = new Point(300, 60);
            this.txtSearch.Size = new Size(200, 22);
            this.txtSearch.Name = "txtSearch";
            this.btnApplyFilter.Location = new Point(300, 100);
            this.btnApplyFilter.Name = "btnApplyFilter";
            this.btnApplyFilter.Size = new Size(120, 30);
            this.btnApplyFilter.Text = "Apply Filter";
            this.btnResetFilter.Location = new Point(430, 100);
            this.btnResetFilter.Name = "btnResetFilter";
            this.btnResetFilter.Size = new Size(120, 30);
            this.btnResetFilter.Text = "Reset Filter";
            this.dgInventory.Location = new Point(300, 150);
            this.dgInventory.Name = "dgInventory";
            this.dgInventory.Size = new Size(500, 250);
            this.dgInventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgInventory.ReadOnly = true;
            this.dgInventory.AllowUserToAddRows = false;
            this.dgInventory.Columns.Add("colSKU", "SKU");
            this.dgInventory.Columns.Add("colName", "Name");
            this.dgInventory.Columns.Add("colCategory", "Category");
            this.dgInventory.Columns.Add("colQty", "Quantity");
            this.lblTotalQty.Location = new Point(20, 300);
            this.lblTotalQty.Size = new Size(200, 23);
            this.lblTotalQty.Text = "Total Quantity: 0";
            this.lblStatus.Location = new Point(20, 330);
            this.lblStatus.Size = new Size(500, 23);
            this.lblStatus.Text = "Ready";
            this.ClientSize = new Size(850, 430);
            this.Controls.Add(txtSKU);
            this.Controls.Add(txtName);
            this.Controls.Add(cmbCategory);
            this.Controls.Add(nudQuantity);
            this.Controls.Add(btnAddProduct);
            this.Controls.Add(btnUpdateStock);
            this.Controls.Add(btnRemoveSelected);
            this.Controls.Add(btnClearAll);
            this.Controls.Add(chkConfirmDelete);
            this.Controls.Add(cmbFilterCategory);
            this.Controls.Add(txtSearch);
            this.Controls.Add(btnApplyFilter);
            this.Controls.Add(btnResetFilter);
            this.Controls.Add(dgInventory);
            this.Controls.Add(lblTotalQty);
            this.Controls.Add(lblStatus);
            this.Name = "Form1";
            this.Text = "Event Driven Inventory Manager";

            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgInventory)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

            SetPlaceholder(txtSKU, "SKU");
            SetPlaceholder(txtName, "Product Name");
            SetPlaceholder(txtSearch, "Search by SKU/Name");
        }

        private void SetPlaceholder(TextBox textBox, string placeholder)
        {
            textBox.Text = placeholder;
            textBox.ForeColor = Color.Gray;

            textBox.GotFocus += (s, e) =>
            {
                if (textBox.Text == placeholder)
                {
                    textBox.Text = "";
                    textBox.ForeColor = Color.Black;
                }
            };

            textBox.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.Text = placeholder;
                    textBox.ForeColor = Color.Gray;
                }
            };
        }
    }
}
