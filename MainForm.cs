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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 log = new Form1();
            log.Show();
            this.Hide();

        }

        private void AddMember_Click(object sender, EventArgs e)
        {
            AddMembers add_Member = new AddMembers();
            add_Member.Show();
            this.Hide();
        }

        private void UpdateMember_Click(object sender, EventArgs e)
        {
            ViewMembers view_Member = new ViewMembers();
            view_Member.Show();
            this.Hide();
        }

        private void DeleteMember_Click(object sender, EventArgs e)
        {
            updatendelete update_deleted = new updatendelete();
            update_deleted.Show();
            this.Hide();
        }

        private void PaymentMember_Click(object sender, EventArgs e)
        {
            payment pay = new payment();
            pay.Show();
            this.Hide();
        }
    }
}
