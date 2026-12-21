using LibraryWinFormsApp.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryWinFormsApp
{
    public partial class FormAddBook : Form
    {
        private LibraryContext _context;
        public FormAddBook(LibraryContext context)
        {
            InitializeComponent();
            _context = context;
        }

        private void buttonCancelAddBook_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AddBookForm_Load(object sender, EventArgs e)
        {

        }
        private void buttonConfirmAddBook_Click(object sender, EventArgs e)
        {
            if (textBoxBookInvNumber.Text.Trim() == string.Empty || textBoxBookName.Text.Trim() == string.Empty || textBoxBookAuthor.Text.Trim() == string.Empty || 
                textBoxBookPublisher.Text.Trim() == string.Empty || textBoxBookPublicationYear.Text.Trim() == string.Empty || textBoxBookGenre.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Введите все данные");
                return;
            }
            try
            {
                var book = new Book
                {
                    InvNumber = int.Parse(textBoxBookInvNumber.Text.Trim()),
                    BookName = textBoxBookName.Text.Trim(),
                    BookAuthor = textBoxBookAuthor.Text.Trim(),
                    BookPublisher = textBoxBookPublisher.Text.Trim(),
                    PublicationYear = textBoxBookPublicationYear.Text.Trim(),
                    Genre = textBoxBookGenre.Text.Trim()
                };
                _context.Books.Add(book);
                _context.SaveChanges();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetType().ToString() + "\n" + "Некорректный ввод данных");
            }
        }
        ~FormAddBook()
        {
            _context.Dispose();
        }
    }
}
