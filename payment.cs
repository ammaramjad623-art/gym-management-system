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
    public partial class payment : Form
    {
        public payment()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\User\Documents\GYM.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False");

        private void FillName()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("select MName from MemberTbl", con);
            SqlDataReader dr;
            dr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("MName", typeof(string));
            dt.Load(dr);
            NameCB.ValueMember = "MName";
            NameCB.DataSource = dt;
            con.Close();
        }


        private void Search_By_Name()
        {
            con.Open();
            string query = "select * from PaymentTbl where PMember='"+SearchTb.Text+"'";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            SqlCommandBuilder builder = new SqlCommandBuilder();
            var ds = new DataSet();
            sda.Fill(ds);
            PaymentDGV.DataSource = ds.Tables[0];
            con.Close();
        }
        private void populate()
        {
            con.Open();
            string query = "select * from PaymentTbl";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            SqlCommandBuilder builder = new SqlCommandBuilder();
            var ds = new DataSet();
            sda.Fill(ds);
            PaymentDGV.DataSource = ds.Tables[0];
            con.Close();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ResetBtn_Click(object sender, EventArgs e)
        {
            Reset_AllBoxes();
        }

        private void Reset_AllBoxes()
        {
            NameCB.Text = "";
            AmountTb.Text = "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MainForm mainForm = new MainForm();
            mainForm.Show();
            this.Hide();
        }

        private void payment_Load(object sender, EventArgs e)
        {
            FillName();
            populate();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if(NameCB.Text=="" || AmountTb.Text == "")
            {
                MessageBox.Show("missing information");
            }
            else
            {
                string paymentperiod = PaymentDate.Value.Month.ToString() + PaymentDate.Value.Year.ToString();
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter("select count(*) from PaymentTbl where PMember='"+NameCB.SelectedValue.ToString()+"'and PMonth='"+PaymentDate+"'",con);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                if (dt.Rows[0][0].ToString() == "1")
                {
                    MessageBox.Show("already paid for this month");
                }
                else
                {
                    string query = "insert into PaymentTbl values('" + paymentperiod + "', '" + NameCB.SelectedValue.ToString() + "'," + AmountTb.Text + ")";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("amount paid successfully");
                }
                con.Close();
                populate();
                Reset_AllBoxes();
            }
        }

        private void MembersDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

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
