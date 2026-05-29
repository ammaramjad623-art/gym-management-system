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
    public partial class updatendelete : Form
    {
        public updatendelete()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\User\Documents\GYM.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False");

        private void populate()
        {
            con.Open();
            string query = "select * from MemberTbl";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            SqlCommandBuilder builder = new SqlCommandBuilder();
            var ds = new DataSet();
            sda.Fill(ds);
            MembersDGV.DataSource = ds.Tables[0];
            con.Close();
        }
        private void updatendelete_Load(object sender, EventArgs e)
        {
            populate();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MainForm mainForm = new MainForm();
            mainForm.Show();
            this.Hide();
        }
        int key = 0;
        private void MembersDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            key = Convert.ToInt32(MembersDGV.SelectedRows[0].Cells[0].Value.ToString());
            NameTb.Text = MembersDGV.SelectedRows[0].Cells[1].Value.ToString();
            PhoneTb.Text = MembersDGV.SelectedRows[0].Cells[2].Value.ToString();
            GenderCB.Text = MembersDGV.SelectedRows[0].Cells[3].Value.ToString();
            AgeTb.Text = MembersDGV.SelectedRows[0].Cells[4].Value.ToString();
           // AmountTb.Text = MembersDGV.SelectedRows[0].Cells[4].Value.ToString();
            TimingCB.Text = MembersDGV.SelectedRows[0].Cells[5].Value.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Reset_All_Textboxes();
        }
        private void Reset_All_Textboxes()
        {
            NameTb.Text = "";
            PhoneTb.Text = "";
            AgeTb.Text = "";
            AmountTb.Text = "";
            GenderCB.Text = "";
            TimingCB.Text = "";
        }

        private void ResetBtn_Click(object sender, EventArgs e)
        {
            if (key == 0)
            {
                MessageBox.Show("select the member to be deleted");
            }
            else
            {
                try
                {
                    con.Open();
                    string query = "Delete from MemberTbl where MId=" + key + ";";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("member deleted successfully");
                   
                    Reset_All_Textboxes();
                    con.Close();
                }catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);

                    if (con.State == ConnectionState.Open)
                    {
                        con.Close();
                    }
                    populate();
                }

            }
        }

        private void UpdateMemberBtn_Click(object sender, EventArgs e)
        {
            if (key == 0 || NameTb.Text == "" || PhoneTb.Text == "" || AgeTb.Text == "" || TimingCB.Text=="" || GenderCB.Text=="")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    con.Open();
                    string query = "update MemberTbl set MName='"+ NameTb.Text + "',MPhone='"+PhoneTb.Text+"',MGen='"+GenderCB.Text+"',MAge="+AgeTb.Text+",MTiming='"+TimingCB.Text+"' where MId=" + key + ";";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("member Updated successfully");

                    Reset_All_Textboxes();
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                    if (con.State == ConnectionState.Open)
                    {
                        con.Close();
                    }
                    populate();
                }

            }
        }
    }
    }

