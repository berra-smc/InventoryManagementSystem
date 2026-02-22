using InventoryManagementSystem.BLL;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace InventoryManagementSystem.UI
{
    public partial class ReportForm : Form
    {
        TransactionManager manager = new TransactionManager();

        public ReportForm()
        {
            InitializeComponent();
            LoadSummaryReport();
        }

        private void LoadSummaryReport()
        {
            dgvReport.DataSource = manager.GetInventorySummaryReport();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void dgvReport_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            // 1️⃣ Format TotalProfit column
            dgvReport.Columns["TotalProfit"].DefaultCellStyle.Font =
                new Font(dgvReport.Font, FontStyle.Bold);

            dgvReport.Columns["TotalProfit"].DefaultCellStyle.Format = "C2";

            // 2️⃣ Color rows based on profit/loss
            foreach (DataGridViewRow row in dgvReport.Rows)
            {
                if (row.Cells["TotalProfit"].Value == null)
                    continue;

                decimal profit = Convert.ToDecimal(row.Cells["TotalProfit"].Value);

                if (profit > 0)
                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                else if (profit < 0)
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                else
                    row.DefaultCellStyle.BackColor = Color.LightGray;
            }
        }



    }
}
