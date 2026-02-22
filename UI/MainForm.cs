using InventoryManagementSystem.BLL;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.UI;
using System;
using System.Drawing;
using System.Windows.Forms;


namespace InventoryManagementSystem
{
    public partial class MainForm : Form
    {
        ProductManager manager = new ProductManager();
        private int selectedProductId;

        public MainForm()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Product p = new Product
            {
                ProductName = txtName.Text,
                Quantity = int.Parse(txtQuantity.Text),
                Price = decimal.Parse(txtPrice.Text),
                SupplierId = 1
            };

            manager.AddProduct(p);
            LoadProducts();
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            selectedProductId = (int)dgvProducts.Rows[e.RowIndex].Cells["ProductId"].Value;

            txtName.Text = dgvProducts.Rows[e.RowIndex].Cells["ProductName"].Value.ToString();
            txtQuantity.Text = dgvProducts.Rows[e.RowIndex].Cells["Quantity"].Value.ToString();
            txtPrice.Text = dgvProducts.Rows[e.RowIndex].Cells["Price"].Value.ToString();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProductId == 0)
            {
                MessageBox.Show("Select a product first");
                return;
            }

            manager.DeleteProduct(selectedProductId);
            LoadProducts();
        }

        private void dgvProducts_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            int qty = (int)dgvProducts.Rows[e.RowIndex].Cells["Quantity"].Value;

            if (qty < 5)
            {
                dgvProducts.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Yellow;
            }
        }


        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedProductId == 0)
            {
                MessageBox.Show("Select a product first");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int qty) ||
                !decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Invalid quantity or price");
                return;
            }

            Product updatedProduct = new Product
            {
                ProductId = selectedProductId,
                ProductName = txtName.Text,
                Quantity = qty,
                Price = price,
                SupplierId = 1
            };

            manager.UpdateProduct(updatedProduct);
            LoadProducts();
        }


        private void LoadProducts()
        {
            dgvProducts.DataSource = manager.GetProducts();
        }


        private void btnReport_Click(object sender, EventArgs e)
        {
            ReportForm rf = new ReportForm();
            rf.Show();
        }

        private void btnTransaction_Click(object sender, EventArgs e)
        {
            TransactionForm tf = new TransactionForm();
            tf.ShowDialog();
            LoadProducts(); // refresh stock after transactions
        }


    }

}
