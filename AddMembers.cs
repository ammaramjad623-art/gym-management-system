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
    public partial class AddMembers : Form
    {
        public AddMembers()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\User\Documents\GYM.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False");
        private void AddMembers_Load(object sender, EventArgs e)
        {

        }

        private void AddMemberBtn_Click(object sender, EventArgs e)
        {

            if (NameTb.Text == "" || PhoneTb.Text == "" || AgeTb.Text == "" || GenderCB.SelectedItem == null || TimingCB.SelectedItem == null)
            {
                MessageBox.Show("missing information");
            }
            else
            {
                try
                {
                    if (con.State == ConnectionState.Open)
                        con.Close();

                    con.Open();

                    int age;

                    if (!int.TryParse(AgeTb.Text, out age))
                    {
                        MessageBox.Show("Enter valid Age");
                        return;
                    }

                    string query = "INSERT INTO MemberTbl (MName, MPhone, MGen, MAge, MTiming) VALUES ('"
                    + NameTb.Text + "','"
                    + PhoneTb.Text + "','"
                    + GenderCB.SelectedItem.ToString() + "',"
                    + age + ",'"
                    + TimingCB.SelectedItem.ToString() + "')";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("member successfully entered");
                    Reset_All_Textboxes();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
                finally
                {
                    if (con.State == ConnectionState.Open)
                        con.Close();
                }
            }



        }

        private void ResetBtn_Click(object sender, EventArgs e)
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
        private void ExitBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BackBtn_Click(object sender, EventArgs e)
        {
            MainForm mainForm = new MainForm();
            mainForm.Show();
            this.Hide();
        }
    }
    }

