using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SharpPhone1
{
    public partial class formAddPhone : Form
    {
        public formAddPhone()
        {
            InitializeComponent();
        }

        public string Brand => txtBrand.Text;
        public string Model => txtModel.Text;
        public int Size => int.Parse(txtSize.Text);
        public double Price => double.Parse(txtPrice.Text);
        public int Stock => int.Parse(txtVoorraad.Text);

        public formAddPhone(SmartPhone smartphone)
        {
            InitializeComponent();

            txtBrand.Text = smartphone.Brand;
            txtModel.Text = smartphone.Model;
            txtSize.Text = smartphone.StorageSizeMb.ToString();
            txtPrice.Text = smartphone.Price.ToString();
            txtVoorraad.Text = smartphone.Voorraad.ToString();
        }

        public SmartPhone NewSmartPhone
        {
            get
            {
                return new SmartPhone(0, Brand, Model, Size, Price, Stock);
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            double price;

            string brand = txtBrand.Text;
            if (string.IsNullOrEmpty(brand))
            {
                MessageBox.Show("Please enter the brand of the phone.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string model = txtModel.Text;
            if (string.IsNullOrEmpty(model))
            {
                MessageBox.Show("Please enter the model of the phone.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int StorageSizeMb;
            if (!int.TryParse(txtSize.Text, out StorageSizeMb))
            {
                MessageBox.Show("Enter the phone storage.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!double.TryParse(txtPrice.Text, out price))
            {
                MessageBox.Show("Enter the phone price.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; 
            }
            int voorraad;
            if (!int.TryParse(txtVoorraad.Text, out voorraad))
            {
                MessageBox.Show("Enter the stock of the phone.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SmartPhone phone = new SmartPhone(0, brand, model, StorageSizeMb, price);
            phone = phone;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}


