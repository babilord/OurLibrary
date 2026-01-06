using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OurLibrary
{
    public partial class MemberForm : Form
    {
        string connectionString = "Data Source= .;Initial Catalog= Library;Integrated Security = True; Encrypt = False";
        int selectedMemberId = -1;
        public MemberForm()
        {
            InitializeComponent();
        }

        private void MemberForm_Load(object sender, EventArgs e)
        {
            LoadMembers();
        }
        private void LoadMembers()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("select * from members", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvMembers.DataSource = dt;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show
              ("Are you want to Add new Member?", "Member Add",
              MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"insert into Members
                                (FirstName, LastName, NationalCode, PhoneNumber, Email,
                                Address, RegisterDate)
                                Values(@FirstName, @LastName, @NationalCode, @PhoneNumber, @Email,
                                @Address, @RegisterDate)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                    cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
                    cmd.Parameters.AddWithValue("@NationalCode", int.Parse(txtNationalCode.Text));
                    cmd.Parameters.AddWithValue("@PhoneNumber", txtPhoneNumber.Text);
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                    cmd.Parameters.AddWithValue("@RegisterDate", dtRegisterDate.Value);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Member is add", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                }
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if(selectedMemberId == -1)
            {
                MessageBox.Show("You must select a record.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            DialogResult result = MessageBox.Show( "Are you sure delete this Member?", "Attention", MessageBoxButtons.YesNo, MessageBoxIcon.Question );
            if (result == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "Delete from Members where ID = @Id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Id", selectedMemberId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Your Members is deleted.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadMembers();
                    ClearForm();
                }

            }

        }
        private void ClearForm()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtNationalCode.Clear();
            txtPhoneNumber.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            dtRegisterDate.Value = DateTime.Today;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedMemberId == -1)
            {
                MessageBox.Show("You should select a record.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"updage Members set
                                FirstName = @FirstName, LastName=@LastName, NationalCode = @NationalCode,
                                PhoneNumber = @PhoneNumber, Email = @Email, Address = @Address, 
                                RegisterDate = @RegisterDate where ID = @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
                cmd.Parameters.AddWithValue("@NationalCode", int.Parse(txtNationalCode.Text));
                cmd.Parameters.AddWithValue("@PhoneNumber", txtPhoneNumber.Text);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                cmd.Parameters.AddWithValue("@RegisterDate", dtRegisterDate.Value);
                cmd.Parameters.AddWithValue("@Id", selectedMemberId);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Update successfuly", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }

        }

        private void dgvMembers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvMembers.Rows[e.RowIndex];
                selectedMemberId = Convert.ToInt32(row.Cells["ID"].Value);
                txtFirstName.Text = row.Cells["FirstName"].Value.ToString();
                txtLastName.Text = row.Cells["LastName"].Value.ToString();
                txtNationalCode.Text = row.Cells["NationalCode"].Value.ToString();
                txtPhoneNumber.Text = row.Cells["PhoneNumber"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                txtAddress.Text = row.Cells["Address"].Value.ToString();
                dtRegisterDate.Value = Convert.ToDateTime(row.Cells["RegisterDate"].Value);
            }
        }

        private void dgvMembers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
