using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OurLibrary
{
    public partial class BookForm : Form
    {
        string connectionString = "Data Source= .;Initial Catalog= Library;Integrated Security = True; Encrypt = False";
        int selectedBookId = -1;
        public BookForm()
        {
            InitializeComponent();
        }

        private void BookForm_Load(object sender, EventArgs e)
        {
            LoadBooks();
        }
        private void LoadBooks()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("select * from Books", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dvgBooks.DataSource = dt;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "Insert into Books (Title, Author, PublishYear, Genre, AvailableCount)" +
                    "values (@Title, @Author, @PublishYear, @Genre, @Count)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Title", txtTitle.Text);
                cmd.Parameters.AddWithValue("@Author", txtAuthor.Text);
                cmd.Parameters.AddWithValue("@PublishYear", int.Parse(txtYear.Text));
                cmd.Parameters.AddWithValue("@Genre", txtGenre.Text);
                cmd.Parameters.AddWithValue("@Count", (int)numAvailableCount.Value);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                LoadBooks();
                MessageBox.Show("Your Book Added.", "Add Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedBookId == -1)
            {
                MessageBox.Show("Please select a book to delete.", "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            DialogResult result = MessageBox.Show
                ("Are you sure you want to delete this book?", "Delete Confirmation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "Delete From Books Where ID = @Id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Id", selectedBookId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Your Book Deleted.", "Delete Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBooks();
                    ClearForm();
                }
            }
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedBookId == -1)
            {
                MessageBox.Show("Please select a book to Update.", "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "Update Books Set Title = @Title , Author = @Author," +
                    "PublishYear= @Year, Genre = @Genre, AvailableCount = @Count" +
                    " where ID = @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Title", txtTitle.Text);
                cmd.Parameters.AddWithValue("@Author", txtAuthor.Text);
                cmd.Parameters.AddWithValue("@Year", int.Parse(txtYear.Text));
                cmd.Parameters.AddWithValue("@Genre", txtGenre.Text);
                cmd.Parameters.AddWithValue("@Count", (int)numAvailableCount.Value);
                cmd.Parameters.AddWithValue("@Id", selectedBookId);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Your Book Updated.", "Update Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadBooks();
                ClearForm();
            }
        }
        public void ClearForm()
        {
            txtTitle.Clear();
            txtAuthor.Clear();
            txtYear.Clear();
            txtGenre.Clear();
            numAvailableCount.Value = 0;
            selectedBookId = -1;
        }

        private void dvgBooks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dvgBooks.Rows[e.RowIndex];
                selectedBookId = Convert.ToInt32(row.Cells["Id"].Value);
                txtTitle.Text = row.Cells["Title"].Value.ToString();
                txtAuthor.Text = row.Cells["Author"].Value.ToString();
                txtYear.Text = row.Cells["PublishYear"].Value.ToString();
                txtGenre.Text = row.Cells["Genre"].Value.ToString();
                numAvailableCount.Value = Convert.ToInt32(row.Cells["AvailableCount"].Value);
            }
        }

        private void dvgBooks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void numAvailableCount_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
