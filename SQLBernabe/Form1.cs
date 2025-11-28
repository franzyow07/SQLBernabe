using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SQLBernabe
{
    public partial class Form1 : Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\bernabe.322922\source\repos\SQLBernabe\SQLBernabe\ClubDB.mdf;Integrated Security=True";
        private ClubRegistrationQuery clubQuery;
        private SqlConnection sqlConnection;
        private DataTable dataTable;

        public Form1()
        {
            InitializeComponent();
            clubQuery = new ClubRegistrationQuery();
            sqlConnection = new SqlConnection(connectionString);
            LoadMembers();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateInput())
                {
                    clubQuery.RegisterMember(
                        long.Parse(textBox1.Text),
                        textBox2.Text,
                        textBox3.Text,
                        textBox4.Text,
                        int.Parse(textBox5.Text),
                        comboBox1.Text,
                        comboBox2.Text
                    );
                    MessageBox.Show("Member registered successfully!");
                    LoadMembers();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FrmUpdateMember club = new FrmUpdateMember();
            club.ShowDialog();
            LoadMembers();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            LoadMembers();
            MessageBox.Show("List refreshed!");
        }
        private void LoadMembers()
        {
            dataTable = new DataTable();
            SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM ClubMembers", sqlConnection);
            adapter.Fill(dataTable);
            dataGridView1.DataSource = dataTable;
        }
        private void ClearFields()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
        }
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Please enter Student ID");
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Please enter First Name");
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Please enter Last Name");
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBox5.Text))
            {
                MessageBox.Show("Please enter Age");
                return false;
            }
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Please select Gender");
                return false;
            }
            if (string.IsNullOrWhiteSpace(comboBox2.Text))
            {
                MessageBox.Show("Please enter Program");
                return false;
            }
            return true;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                    textBox1.Text = row.Cells["StudentID"].Value.ToString();
                    textBox2.Text = row.Cells["LastName"].Value.ToString();
                    textBox3.Text = row.Cells["FirstName"].Value.ToString();
                    textBox4.Text = row.Cells["MiddleName"].Value.ToString();
                    textBox5.Text = row.Cells["Age"].Value.ToString();
                    comboBox1.Text = row.Cells["Gender"].Value.ToString();
                    comboBox2.Text = row.Cells["Program"].Value.ToString();
                }

            }
        }
    }
}

