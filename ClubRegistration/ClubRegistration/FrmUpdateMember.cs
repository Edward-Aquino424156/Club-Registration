using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ClubRegistration
{
    public partial class FrmUpdateMember : Form
    {
        private ClubUpdateQuery clubUpdateQuery;
        private int Age;
        private string FirstName, MiddleName, LastName, Gender, Program;
        public FrmUpdateMember()
        {
            InitializeComponent();
        }

        private void FrmUpdateMember_Load(object sender, EventArgs e)
        {
            int q = 0;

            Debug.WriteLine("FrmUpdateMember has loaded");

            clubUpdateQuery = new ClubUpdateQuery();

            clubUpdateQuery.DisplayStudentId();

            foreach (Object obj in clubUpdateQuery.listOfStudentId)
            {

                string StudentId = clubUpdateQuery.listOfStudentId[q].ToString();
                cmbStudentID.Items.Add(StudentId);

                q++;
            }

            string[] ListOfProgram = new string[]{ "BS Information Technology",
                "BS Computer Science", "BS Information Systems", "BS in Accountancy",
                "BS in Hospitality Management", "BS in Tourism Management"
            };

            for (int i = 0; i < 6; i++)
            {
                cmbProgram.Items.Add(ListOfProgram[i].ToString());
            }

            string[] ListOfGender = new string[] { "Male", "Female", "Prefer not to say" };

            for (int j = 0; j < 3; j++)
            {
                cmbGender.Items.Add(ListOfGender[j].ToString());
            }

        }

        private void cmbStudentID_SelectedIndexChanged(object sender, EventArgs e)
        {
            clubUpdateQuery.DisplayStudentInfo(Convert.ToInt64(cmbStudentID.Text));

            txtLastName.Text = clubUpdateQuery.LastName;
            txtFirstName.Text = clubUpdateQuery.FirstName;
            txtMiddleName.Text = clubUpdateQuery.MiddleName;
            txtAge.Text = clubUpdateQuery.Age;
            cmbGender.Text = clubUpdateQuery.Gender;
            cmbProgram.Text = clubUpdateQuery.Program;

        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {

            FirstName = txtFirstName.Text;
            MiddleName = txtMiddleName.Text;
            LastName = txtLastName.Text;
            Age = int.Parse(txtAge.Text);
            Gender = cmbGender.Text;
            Program = cmbProgram.Text;

            clubUpdateQuery.UpdateStudent(Convert.ToInt64(cmbStudentID.Text), FirstName, MiddleName, LastName, Age, Gender, Program);

            MessageBox.Show("Update Complete");
            this.Close();
        }
    }
}
