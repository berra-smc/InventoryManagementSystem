using InventoryManagementSystem.BLL;
using System;
using System.Windows.Forms;

namespace InventoryManagementSystem.UI
{
    public partial class TransactionForm : Form
    {
        TransactionManager transactionManager = new TransactionManager();
        ProductManager productManager = new ProductManager();

        public TransactionForm()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            cmbProduct.DataSource = productManager.GetProducts();
            cmbProduct.DisplayMember = "ProductName";
            cmbProduct.ValueMember = "ProductId";
        }

        private void btnPurchase_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtQuantity.Text, out int qty))
            {
                MessageBox.Show("Invalid quantity");
                return;
            }

            int productId = (int)cmbProduct.SelectedValue;

            transactionManager.RecordPurchase(productId, qty);

            MessageBox.Show("Purchase recorded");
        }

        private void btnSale_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtQuantity.Text, out int qty))
            {
                MessageBox.Show("Invalid quantity");
                return;
            }

            int productId = (int)cmbProduct.SelectedValue;

            try
            {
                transactionManager.RecordSale(productId, qty);
                MessageBox.Show("Sale recorded");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}
