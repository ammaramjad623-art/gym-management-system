using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace GYM_management_system
{
    public partial class ViewMembers : Form
    {
        public ViewMembers()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\User\Documents\GYM.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False");

        private void populate()
        {
            con.Open();
            string query = "select* from MemberTbl";
            SqlDataAdapter sda = new SqlDataAdapter(query,con);
            SqlCommandBuilder builder = new SqlCommandBuilder();
            var ds = new DataSet();
            sda.Fill(ds);
            MembersDGV.DataSource = ds.Tables[0];
            con.Close();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            MainForm mainForm = new MainForm();
            mainForm.Show();
            this.Hide();
        }
        

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ViewMembers_Load(object sender, EventArgs e)
        {
            populate();
        }

        private void MembersDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void SearchTb_TextChanged(object sender, EventArgs e)
        {

        }

        private void Search_By_Name()
        {
            con.Open();
            string query = "select * from MemberTbl where MName='" + SearchTb.Text + "'";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            SqlCommandBuilder builder = new SqlCommandBuilder();
            var ds = new DataSet();
            sda.Fill(ds);
            MembersDGV.DataSource = ds.Tables[0];
            con.Close();
        }
        private void SearchBtn_Click(object sender, EventArgs e)
        {
            Search_By_Name();
            SearchTb.Text = "";
        }

        private void RefreshBtn_Click(object sender, EventArgs e)
        {
            populate();
        }
    }
}
