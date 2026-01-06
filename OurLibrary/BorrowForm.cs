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

namespace OurLibrary
{
    public partial class BorrowForm : Form
    {
        string connectionString = "Data Source= .;Initial Catalog= Library;Integrated Security = True; Encrypt = False";
        int selectedBorrowId = -1;
        public BorrowForm()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void BorrowForm_Load(object sender, EventArgs e)
        {

        }

        private void BorrowForm_Load_1(object sender, EventArgs e)
        {
            LoadMembers();
            LoadBooks();
            loadBorrowings();
        }
        private void LoadMembers()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("select ID, FirstName + ' ' + LastName as FullName from Members", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbMember.DataSource = dt;
                cmbMember.DisplayMember = "FullName";
                cmbMember.ValueMember = "ID";
            }
        }
        private void LoadBooks()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("select ID, title from Books where AvailableCount >0", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbBook.DataSource = dt;
                cmbBook.DisplayMember = "title";
                cmbBook.ValueMember = "ID";
            }
        }
        private void loadBorrowings()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                // b: Borrowing, m: members , bk: books
                SqlDataAdapter da = new SqlDataAdapter(@"select b.ID, m.firstName + ' ' + m.lastName as Member,
                        bk.title As Book, b.BorrowDate, b.returnDate, b.DaysOfBorrows
                        from Borrowings b
                        join Members m on b.MemberId = m.Id
                        join Books bk on b.BookId = bk.Id", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvBorrow.DataSource = dt;
            }
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            int memberId = (int)cmbMember.SelectedValue;
            int bookId = (int)cmbBook.SelectedValue;
            DateTime borrowDate = dtBorrowDate.Value.Date;
            DateTime returnDate = dtReturnDate.Value.Date;
            int days = (returnDate - borrowDate).Days;

            if (days <= 0)
            {
                MessageBox.Show("Return Date must be greather than Borrow Date", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"Insert into Borrowings
                                (BookId, MemberId, BorrowDate, ReturnDate,DaysOfBorrows)
                                 values(@BookId, @MemberId, @BorrowDate,@ReturnDate,@Days)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@BookId", bookId);
                cmd.Parameters.AddWithValue("@MemberId", memberId);
                cmd.Parameters.AddWithValue("@BorrowDate", borrowDate);
                cmd.Parameters.AddWithValue("@ReturnDate", returnDate);
                cmd.Parameters.AddWithValue("@Days", days);
                con.Open();
                cmd.ExecuteNonQuery();
                string queryAvailableCount = "update Books set AvailableCount = AvailableCount - 1 where ID = @BookId";
                SqlCommand updateBook = new SqlCommand(queryAvailableCount, con);
                updateBook.Parameters.AddWithValue("@BookId", bookId);
                updateBook.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Borrowing is successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                loadBorrowings();

            }

        }

        private void dgvBorrow_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (selectedBorrowId == -1)
            {
                MessageBox.Show("Please select a row from Borrowing Table.", "Error", MessageBoxButtons.OK
                    , MessageBoxIcon.Error);
                return;
            }
            int bookId = -1;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("select BookId from Borrowings where ID = @BorrowId", con);
                cmd.Parameters.AddWithValue("@BorrowId", selectedBorrowId);
                con.Open();
                object result = cmd.ExecuteScalar();
                con.Close();

                if (result != null)
                {
                    bookId = Convert.ToInt32(result);
                }
                else
                {
                    MessageBox.Show("We Don't have this borrowing record.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            using (SqlConnection con = new SqlConnection(connectionString))
            {

                con.Open();
                // افزایش تعداد موجودی کتاب
                SqlCommand updateBook = new SqlCommand("Update books set AvailableCount = AvailableCount + 1 where ID = @BookId", con);
                updateBook.Parameters.AddWithValue("@BookId", bookId);
                updateBook.ExecuteNonQuery();

                // حذف از جدول borrowings
                string delQuery = $"delete from Borrowings where Id = @BorrowID";
                SqlCommand deleteBorrow = new SqlCommand(delQuery, con);
                deleteBorrow.Parameters.AddWithValue("@BorrowID", selectedBorrowId);
                deleteBorrow.ExecuteNonQuery();

                con.Close();
                MessageBox.Show("Your book has beed returned.", "Return Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadBooks();
                loadBorrowings();
                ClearForm();
            }

        }
        private void ClearForm()
        {
            cmbMember.SelectedIndex = -1;
            cmbBook.SelectedIndex = -1;
            dtBorrowDate.Value = DateTime.Today;
            dtReturnDate.Value = DateTime.Today;
            selectedBorrowId = -1;
            dgvBorrow.ClearSelection();
        }
        private void dgvBorrow_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvBorrow.Rows[e.RowIndex];
                selectedBorrowId = Convert.ToInt32(row.Cells["ID"].Value);
            }
        }
    }
}
