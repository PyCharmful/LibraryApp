using LibraryWinFormsApp.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryWinFormsApp
{
    public partial class FormEditBook : Form
    {
        private readonly LibraryContext _context;
        private readonly Book _book;
        public FormEditBook(LibraryContext context, int bookId)
        {
            InitializeComponent();
            _context = context;
            _book = _context.Books.FirstOrDefault(x => x.Id == bookId);
        }

        private void buttonCancelEditBook_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormEditBook_Load(object sender, EventArgs e)
        {
            textBoxBookInvNumber.Text = _book.InvNumber.ToString();
            textBoxBookName.Text = _book.BookName;
            textBoxBookAuthor.Text = _book.BookAuthor;
            textBoxBookPublisher.Text = _book.BookPublisher;
            textBoxBookPublicationYear.Text = _book.PublicationYear;
            textBoxBookGenre.Text = _book.Genre;
        }
        private int? ToIntOrNull(string s)
        {
            if (int.TryParse(s, out int result))
            {
                return result;
            }
            return null;
        }
        private void buttonConfirmEditBook_Click(object sender, EventArgs e)
        {
            List<string> errors = new List<string>();
            if (int.TryParse(textBoxBookInvNumber.Text.Trim(), out int a) == false)
            {
                errors.Add("Введите корректный инвентарный номер.");
            }
            if (int.TryParse(textBoxBookPublicationYear.Text.Trim(), out int b) == false)
            {
                errors.Add("Введите корректный год.");
            }
            string message = null;
            message = string.Join("\n", errors);
            if (message.Length > 2)
            {

                MessageBox.Show(message);
                return;
            }
            _book.InvNumber = int.Parse(textBoxBookInvNumber.Text.Trim());
            _book.BookName = textBoxBookName.Text.Trim();
            _book.BookAuthor = textBoxBookAuthor.Text.Trim();
            _book.BookPublisher = textBoxBookPublisher.Text.Trim();
            _book.PublicationYear = textBoxBookPublicationYear.Text.Trim();
            _book.Genre = textBoxBookGenre.Text.Trim();
            _context.Books.Update(_book);
            _context.SaveChanges();
            DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
