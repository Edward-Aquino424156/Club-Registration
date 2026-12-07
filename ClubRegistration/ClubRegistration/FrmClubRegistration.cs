using System.Diagnostics;

namespace ClubRegistration
{
    public partial class FrmClubRegistration : Form
    {
        private ClubRegistrationQuery clubRegistrationQuery;
        private int ID, Age, count;
        private string FirstName, MiddleName, LastName, Gender, Program;
        private long StudentId;

        public FrmClubRegistration()
        {
            InitializeComponent();
        }

        public void RefreshListOfClubMembers()
        {
            clubRegistrationQuery = new ClubRegistrationQuery();

            clubRegistrationQuery.DisplayList();
            dataGridView1.DataSource = clubRegistrationQuery.bindingSource;
        }

        public int RegistrationID()
        {
            count++;
            return count;
        }


        public void FrmClubRegistration_Load_1(object sender, EventArgs e)
        {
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

            RefreshListOfClubMembers();

        }

        public void btnRegister_Click(object sender, EventArgs e)
        {
            StudentId = long.Parse(txtStudentID.Text);
            FirstName = txtFirstName.Text;
            MiddleName = txtMiddleName.Text;
            LastName = txtLastName.Text;
            Age = int.Parse(txtAge.Text);
            Gender = cmbGender.Text;
            Program = cmbProgram.Text;

            clubRegistrationQuery.RegisterStudent(RegistrationID(), StudentId, FirstName, MiddleName, LastName, Age, Gender, Program);

        }

        public void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshListOfClubMembers();
        }

        public void btnUpdate_Click(object sender, EventArgs e)
        {
            var update = new FrmUpdateMember();
            update.ShowDialog();
        }
    }
}
