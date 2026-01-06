namespace OurLibrary
{
    partial class BorrowForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtDays = new TextBox();
            dtBorrowDate = new DateTimePicker();
            dtReturnDate = new DateTimePicker();
            cmbMember = new ComboBox();
            cmbBook = new ComboBox();
            dgvBorrow = new DataGridView();
            btnBorrow = new Button();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvBorrow).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(57, 43);
            label1.Name = "label1";
            label1.Size = new Size(65, 20);
            label1.TabIndex = 0;
            label1.Text = "Member";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(57, 115);
            label2.Name = "label2";
            label2.Size = new Size(43, 20);
            label2.TabIndex = 1;
            label2.Text = "Book";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(57, 186);
            label3.Name = "label3";
            label3.Size = new Size(93, 20);
            label3.TabIndex = 2;
            label3.Text = "Borrow Date";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(57, 276);
            label4.Name = "label4";
            label4.Size = new Size(88, 20);
            label4.TabIndex = 3;
            label4.Text = "Return Date";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(57, 359);
            label5.Name = "label5";
            label5.Size = new Size(93, 20);
            label5.TabIndex = 4;
            label5.Text = "Days Borrow";
            // 
            // txtDays
            // 
            txtDays.Location = new Point(179, 352);
            txtDays.Name = "txtDays";
            txtDays.Size = new Size(151, 27);
            txtDays.TabIndex = 7;
            // 
            // dtBorrowDate
            // 
            dtBorrowDate.Format = DateTimePickerFormat.Short;
            dtBorrowDate.Location = new Point(179, 186);
            dtBorrowDate.Name = "dtBorrowDate";
            dtBorrowDate.Size = new Size(151, 27);
            dtBorrowDate.TabIndex = 8;
            // 
            // dtReturnDate
            // 
            dtReturnDate.Format = DateTimePickerFormat.Short;
            dtReturnDate.Location = new Point(179, 276);
            dtReturnDate.Name = "dtReturnDate";
            dtReturnDate.Size = new Size(151, 27);
            dtReturnDate.TabIndex = 9;
            // 
            // cmbMember
            // 
            cmbMember.FormattingEnabled = true;
            cmbMember.Location = new Point(179, 40);
            cmbMember.Name = "cmbMember";
            cmbMember.Size = new Size(151, 28);
            cmbMember.TabIndex = 10;
            // 
            // cmbBook
            // 
            cmbBook.FormattingEnabled = true;
            cmbBook.Location = new Point(179, 112);
            cmbBook.Name = "cmbBook";
            cmbBook.Size = new Size(151, 28);
            cmbBook.TabIndex = 11;
            // 
            // dgvBorrow
            // 
            dgvBorrow.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBorrow.Location = new Point(352, 40);
            dgvBorrow.Name = "dgvBorrow";
            dgvBorrow.RowHeadersWidth = 51;
            dgvBorrow.Size = new Size(582, 339);
            dgvBorrow.TabIndex = 12;
            dgvBorrow.CellClick += dgvBorrow_CellClick;
            dgvBorrow.CellContentClick += dgvBorrow_CellContentClick;
            // 
            // btnBorrow
            // 
            btnBorrow.BackColor = Color.ForestGreen;
            btnBorrow.Location = new Point(427, 403);
            btnBorrow.Name = "btnBorrow";
            btnBorrow.Size = new Size(94, 29);
            btnBorrow.TabIndex = 13;
            btnBorrow.Text = "Borrow";
            btnBorrow.UseVisualStyleBackColor = false;
            btnBorrow.Click += btnBorrow_Click;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.ActiveCaption;
            button2.Location = new Point(699, 403);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 14;
            button2.Text = "Return";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // BorrowForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(977, 457);
            Controls.Add(button2);
            Controls.Add(btnBorrow);
            Controls.Add(dgvBorrow);
            Controls.Add(cmbBook);
            Controls.Add(cmbMember);
            Controls.Add(dtReturnDate);
            Controls.Add(dtBorrowDate);
            Controls.Add(txtDays);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "BorrowForm";
            Text = "BorrowForm";
            Load += BorrowForm_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgvBorrow).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtDays;
        private DateTimePicker dtBorrowDate;
        private DateTimePicker dtReturnDate;
        private ComboBox cmbMember;
        private ComboBox cmbBook;
        private DataGridView dgvBorrow;
        private Button btnBorrow;
        private Button button2;
    }
}