using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SQLBernabe
{
    public partial class FrmUpdateMember : Form
    {
        private ClubRegistrationQuery clubQuery;
        public FrmUpdateMember()
        {
            InitializeComponent();
            clubQuery = new ClubRegistrationQuery();
            LoadStudentIDs();
            PopulateGenderComboBox();
            PopulateProgramComboBox();
        }
        private void LoadStudentIDs()
        {
            DataTable dt = clubQuery.DisplayList();
            comboBox3.Items.Clear();
            foreach (DataRow row in dt.Rows)
            {
                comboBox3.Items.Add(row["StudentID"].ToString());
            }
        }
        private void PopulateGenderComboBox()
        {
            comboBox2.Items.Add("Male");
            comboBox2.Items.Add("Female");
        }
        private void PopulateProgramComboBox()
        {
            comboBox3.Items.Add("BSIT");
            comboBox3.Items.Add("BSCS");
            comboBox3.Items.Add("BS in Computer Science");
            comboBox3.Items.Add("BS in Hospitality Management");
            comboBox3.Items.Add("BS in Cons");
            comboBox3.Items.Add("ACT");
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex != -1)
            {
                LoadMemberData(comboBox1.Text);
            }
        }
        private void LoadMemberData(string studentID)
        {
            DataTable dt = clubQuery.DisplayList();
            DataRow[] rows = dt.Select($"StudentID = '{studentID}'");

            if (rows.Length > 0)
            {
                DataRow row = rows[0];
                textBox1.Text = row["LastName"].ToString().Trim();
                textBox2.Text = row["FirstName"].ToString().Trim();
                textBox3.Text = row["MiddleName"].ToString().Trim();
                textBox4.Text = row["Age"].ToString();
                comboBox2.Text = row["Gender"].ToString().Trim();
                comboBox3.Text = row["Program"].ToString().Trim();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateInput())
                {
                    clubQuery.UpdateMember(
                        long.Parse(comboBox1.Text),
                        textBox1.Text,
                        textBox2.Text,
                        textBox3.Text,
                        int.Parse(textBox4.Text),
                        comboBox2.Text,
                        comboBox3.Text
                    );
                    MessageBox.Show("Member updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadStudentIDs();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private bool ValidateInput()
        {
            if (comboBox3.SelectedIndex == -1)
            {
                MessageBox.Show("Please select Student ID", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox1.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Please enter Last Name", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Please enter First Name", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Please enter Middle Name", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("Please enter Age", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox4.Focus();
                return false;
            }
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Please select Gender", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox1.Focus();
                return false;
            }
            if (comboBox2.SelectedIndex == -1)
            {
                MessageBox.Show("Please select Program", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox2.Focus();
                return false;
            }
            return true;
        }
        private void ClearFields()
        {
            comboBox1.SelectedIndex = -1;
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            comboBox3.Focus();
        }
    }
}
