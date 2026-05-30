using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POSSystem
{
    public partial class work_station : Form
    {
        public work_station()
        {
            InitializeComponent();
        }

        private void work_station_Load(object sender, EventArgs e)
        {

            dgvProducts.Rows.Add("#1001", "Product 1", "Description here", "Category A", 10.00, 30);
            dgvProducts.Rows.Add("#1002", "Product 2", "Description here", "Category B", 20.00, 15);
            dgvProducts.Rows.Add("#1003", "Product 3", "Description here", "Category C", 5.00, 50);
            dgvProducts.Rows.Add("#1001", "Product 1", "Description here", "Category A", 10.00, 30);
            dgvProducts.Rows.Add("#1002", "Product 2", "Description here", "Category B", 20.00, 15);
            dgvProducts.Rows.Add("#1003", "Product 3", "Description here", "Category C", 5.00, 50);

        }

      
    }
}
