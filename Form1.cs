using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GYM_management_system
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void ResetBtn_Click(object sender, EventArgs e)
        {
            UsernameTb.Text = "";
            PasswordTb.Text = "";
        }

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            if(UsernameTb.Text==""|| PasswordTb.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else if (UsernameTb.Text == "admin" || PasswordTb.Text == "admin")
            {
                MainForm main = new MainForm();
                main.Show();
                this.Hide();
            }
        }
    }
}
