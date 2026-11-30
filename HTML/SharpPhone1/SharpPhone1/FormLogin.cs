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
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        public int tries = 2;

        private void button1_Click(object sender, EventArgs e)
        {
            string PasswordInput = txtPassword.Text;

            string UsernameInput = txtUsername.Text;
            
            string Password = "192275";

            Form1 MainScreen = new Form1();

            FormLogin LoginScreen = new FormLogin();

            if (string.IsNullOrEmpty(UsernameInput))
            {
                MessageBox.Show("Type in your Username", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (PasswordInput == Password)
            {
                LoginScreen.Close();
                MainScreen.ShowDialog();  
            }
            if (Password != PasswordInput & tries == 2)
            {
                MessageBox.Show("Incorrect Password. 2 tries left", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tries = tries - 1;
                txtPassword.Clear();
                return;
            }       
            if (tries == 1) 
            {
                MessageBox.Show("Incorrect Password. 1 try left.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tries = tries - 1;
                txtPassword.Clear();
                return;
            }
            if (tries == 0)
            {
                Application.Exit();
            }
        }
    }
}
