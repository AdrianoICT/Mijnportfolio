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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            InitializeSmartPhonesList();

            UpdateListBox();
        }

        private List<SmartPhone> smartPhonesList = new List<SmartPhone>();

        private void InitializeSmartPhonesList()
        {
            SmartPhone samplePhone = new SmartPhone(0, "SamSang", "Blackhole E55", 128000, 128.92, 2);
            smartPhonesList.Add(samplePhone);
        }

        private void btnAddPhone_Click(object sender, EventArgs e)
        {
            formAddPhone addPhoneForm = new formAddPhone();

            if (addPhoneForm.ShowDialog() == DialogResult.OK)
            {
                SmartPhone newPhone = addPhoneForm.NewSmartPhone;

                newPhone.Id = smartPhonesList.Count + 1;

                smartPhonesList.Add(newPhone);

                UpdateListBox();
            }
        }

        private void UpdateListBox()
        {
            listPhones.Items.Clear();

            foreach (SmartPhone phone in smartPhonesList)
            {
                listPhones.Items.Add($"{phone.Brand} {phone.Model}");
            }
        }

        private void btnModify_Click(object sender, EventArgs e)
        {
            if (listPhones.SelectedIndex >= 0)
            {
                SmartPhone phone = smartPhonesList[listPhones.SelectedIndex];

                formAddPhone modifiedphone = new formAddPhone(phone);

                DialogResult result = modifiedphone.ShowDialog();

                if (result == DialogResult.OK)
                {
                    smartPhonesList[listPhones.SelectedIndex] = modifiedphone.NewSmartPhone;
                    UpdateListBox();
                }
            }
        }
    }
}