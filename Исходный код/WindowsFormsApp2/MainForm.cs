using System;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            this.MaximizeBox = false;
            this.MinimizeBox = true;
            this.ResizeRedraw = true;
        }

        private void btnBatchCalc_Click(object sender, EventArgs e)
        {
            OpenForm(new BatchCalculationForm());
        }

        private void btnProductionCalc_Click(object sender, EventArgs e)
        {
            OpenForm(new ProductionCalculationForm());
        }

        private void btnMaterials_Click(object sender, EventArgs e)
        {
            OpenForm(new MaterialsForm());
        }

        private void btnSuppliers_Click(object sender, EventArgs e)
        {
            OpenForm(new SuppliersForm());
        }

        private void btnWarehouse_Click(object sender, EventArgs e)
        {
            OpenForm(new WarehouseForm());
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void OpenForm(Form form)
        {
            form.Show();
            this.Hide();
            form.FormClosed += (s, args) => this.Show();
        }
    }
}