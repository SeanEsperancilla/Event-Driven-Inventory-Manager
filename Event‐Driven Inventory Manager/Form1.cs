using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Event_Driven_Inventory_Manager
{
    public partial class Form1 : Form
    {
        private readonly List<Product> _catalog = new List<Product>();
        private bool _sortAscending = true;

        public Form1()
        {
            InitializeComponent();
            InitializeCategoryLists();
            UpdateTotals();
            lblStatus.Text = "Ready";
        }

        private void InitializeCategoryLists()
        {
            string[] categories = { "Food", "Beverage", "Household", "Stationery", "Misc" };

            cmbCategory.Items.AddRange(categories);

            cmbFilterCategory.Items.Add("All");
            cmbFilterCategory.Items.AddRange(categories);
            cmbFilterCategory.SelectedIndex = 0;
        }

        private void RenderInventory(IEnumerable<Product> list = null)
        {
            dgInventory.Rows.Clear();

            var source = list ?? _catalog;

            foreach (var p in source)
            {
                dgInventory.Rows.Add(p.SKU, p.Name, p.Category, p.Quantity);
            }

            UpdateTotals(source);
        }

        private void UpdateTotals(IEnumerable<Product> list = null)
        {
            var source = list ?? _catalog;
            lblTotalQty.Text = "Total Quantity: " + source.Sum(p => p.Quantity);
        }

        // --- FIXED VALIDATION ---
        private bool ValidateInputs()
        {
            bool validSKU = !string.IsNullOrWhiteSpace(txtSKU.Text) && txtSKU.ForeColor != Color.Gray;
            bool validName = !string.IsNullOrWhiteSpace(txtName.Text) && txtName.ForeColor != Color.Gray;
            bool validCategory = cmbCategory.SelectedIndex >= 0;

            return validSKU && validName && validCategory;
        }

        
        // ADD PRODUCT
        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
            {
                lblStatus.Text = "Please enter valid SKU, Name, and Category.";
                return;
            }

            if (_catalog.Any(p => p.SKU == txtSKU.Text))
            {
                lblStatus.Text = "Duplicate SKU — cannot add.";
                return;
            }

            var product = new Product
            {
                SKU = txtSKU.Text,
                Name = txtName.Text,
                Category = cmbCategory.Text,
                Quantity = (int)nudQuantity.Value
            };

            _catalog.Add(product);

            lblStatus.Text = "Product added.";
            ClearInputs();
            RenderInventory();
        }
        // UPDATE STOCK
        private void btnUpdateStock_Click(object sender, EventArgs e)
        {
            var product = _catalog.FirstOrDefault(p => p.SKU == txtSKU.Text);

            if (product == null)
            {
                lblStatus.Text = "Product not found.";
                return;
            }

            product.Quantity = (int)nudQuantity.Value;
            lblStatus.Text = "Stock updated.";

            RenderInventory();
        }

        // REMOVE SELECTED
        private void btnRemoveSelected_Click(object sender, EventArgs e)
        {
            if (dgInventory.SelectedRows.Count == 0)
            {
                lblStatus.Text = "No item selected.";
                return;
            }

            if (chkConfirmDelete.Checked)
            {
                var confirm = MessageBox.Show("Are you sure you want to delete?",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirm == DialogResult.No) return;
            }

            foreach (DataGridViewRow row in dgInventory.SelectedRows)
            {
                string sku = row.Cells[0].Value.ToString();
                var product = _catalog.First(p => p.SKU == sku);
                _catalog.Remove(product);
            }

            lblStatus.Text = "Product removed.";
            RenderInventory();
        }

        // CLEAR ALL
       
        private void btnClearAll_Click(object sender, EventArgs e)
        {
            if (_catalog.Count > 0)
            {
                var confirm = MessageBox.Show("Clear entire inventory?",
                    "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirm == DialogResult.No) return;
            }

            _catalog.Clear();
            lblStatus.Text = "Inventory cleared.";
            RenderInventory();
        }

        // APPLY FILTER
        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            IEnumerable<Product> filtered = _catalog;

            if (cmbFilterCategory.Text != "All")
                filtered = filtered.Where(p => p.Category == cmbFilterCategory.Text);

            if (!string.IsNullOrWhiteSpace(txtSearch.Text) && txtSearch.ForeColor != Color.Gray)
            {
                string search = txtSearch.Text.ToLower();

                filtered = filtered.Where(p =>
                    p.SKU.ToLower().Contains(search) ||
                    p.Name.ToLower().Contains(search)
                );
            }

            RenderInventory(filtered);
            lblStatus.Text = "Filter applied.";
        }

        private void btnResetFilter_Click(object sender, EventArgs e)
        {
            cmbFilterCategory.SelectedIndex = 0;
            txtSearch.Clear();
            RenderInventory();
            lblStatus.Text = "Filter reset.";
        }

        // SELECTION CHANGED
        private void dgInventory_SelectionChanged(object sender, EventArgs e)
        {
            if (dgInventory.SelectedRows.Count == 0) return;

            var row = dgInventory.SelectedRows[0];
            lblStatus.Text =
                $"{row.Cells[0].Value} | {row.Cells[1].Value} | {row.Cells[2].Value} | Qty: {row.Cells[3].Value}";
        }

        // INPUT ENABLEMENT
        private void InputChanged(object sender, EventArgs e)
        {
            btnAddProduct.Enabled = ValidateInputs();
            btnUpdateStock.Enabled = !string.IsNullOrWhiteSpace(txtSKU.Text) && txtSKU.ForeColor != Color.Gray;
        }

        private void ClearInputs()
        {
            txtSKU.Clear();
            txtName.Clear();
            cmbCategory.SelectedIndex = -1;
            nudQuantity.Value = 0;

            // Reset placeholders
            SetPlaceholder(txtSKU, "SKU");
            SetPlaceholder(txtName, "Product Name");
        }
    }
}
