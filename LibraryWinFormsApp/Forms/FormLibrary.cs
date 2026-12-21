using LibraryWinFormsApp.Data;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Net;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace LibraryWinFormsApp
{
    public partial class FormLibrary : Form
    {
        private List<Book> _books;
        private LibraryContext _context;
        // Практическая работа №4
        public FormLibrary()
        {
            InitializeComponent();
            _context = new LibraryContext();
            LoadBooks();
            LoadStuff();
            LoadCustomers();
            LoadBookExchange();
        }
        private void labelBookName_Click(object sender, EventArgs e)
        {

        }

        private void buttonSave_Click(object sender, EventArgs e)
        {

        }

        private void tabPageBooks_Click(object sender, EventArgs e)
        {

        }
        private void buttonAddBook_Click(object sender, EventArgs e)
        {
            //FormAddBook addBook = new FormAddBook(_context);
            //addBook.Owner = this;
            //addBook.ShowDialog();
            var form = new FormAddBook(_context);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadBooks();
            }
        }

        private void buttonAddStuff_Click(object sender, EventArgs e)
        {
            var form = new FormAddStuff(_context);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadStuff();
            }
        }

        private void buttonStuffFind_Click(object sender, EventArgs e)
        {
            try
            {
                var query = _context.Stuff.AsEnumerable();
                if (!string.IsNullOrWhiteSpace(textBoxStuffSecondName.Text.Trim()))
                {
                    query = query.Where(x => x.SecondName.ToLower().Contains(textBoxStuffSecondName.Text.ToLower().Trim()));
                }
                if (!string.IsNullOrWhiteSpace(textBoxStuffFirstName.Text.Trim()))
                {
                    query = query.Where(x => x.FirstName.ToLower().Contains(textBoxStuffSecondName.Text.ToLower().Trim()));
                }
                if (!string.IsNullOrWhiteSpace(textBoxStuffThirdName.Text.Trim()))
                {
                    query = query.Where(x => x.ThirdName.ToLower().Contains(textBoxStuffThirdName.Text.ToLower().Trim()));
                }
                if (!string.IsNullOrWhiteSpace(textBoxStuffBirthDate.Text.Trim()))
                {
                    query = query.Where(x => x.BirthDate == DateOnly.FromDateTime(Convert.ToDateTime(textBoxStuffBirthDate.Text.Trim())));
                }
                if (!string.IsNullOrWhiteSpace(textBoxStuffJobRole.Text.Trim()))
                {
                    query = query.Where(x => x.JobRole.ToLower().Contains(textBoxStuffJobRole.Text.ToLower().Trim()));
                }
                if (!string.IsNullOrWhiteSpace(textBoxStuffPhoneNumber.Text.Trim()))
                {
                    query = query.Where(x => x.PhoneNumber == textBoxStuffPhoneNumber.Text.Trim());
                }
                if (!string.IsNullOrWhiteSpace(textBoxStuffEmail.Text.Trim()))
                {
                    query = query.Where(x => x.Email == textBoxStuffEmail.Text.Trim());
                }
                var stuff = query.ToList();
                stuffBindingSource.DataSource = stuff;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Некорректные данные", "Ошибка", MessageBoxButtons.OK);
            }
        }
        // Практическая работа №3
        private void FormLibrary_Load(object sender, EventArgs e)
        {
            LoadBooks();
            LoadStuff();
            LoadCustomers();
            LoadBookExchange();
        }
        private void LoadBooks()
        {
            bookBindingSource.DataSource = _context.Books.ToList();
        }
        private void LoadCustomers()
        {
            customerBindingSource.DataSource = _context.Customers.ToList();
        }
        private void LoadStuff()
        {
            stuffBindingSource.DataSource = _context.Stuff.ToList();
        }
        private void LoadBookExchange()
        {
            bookExchangeBindingSource.DataSource = _context.BookExchange.ToList();
        }
        private void buttonAddCustomer_Click(object sender, EventArgs e)
        {
            var form = new FormAddCustomer(_context);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadCustomers();
            }
        }

        private void buttonAddOperation_Click(object sender, EventArgs e)
        {
            var form = new FormAddOperation(_context);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadBookExchange();
            }
        }

        private void buttonDeleteCustomer_Click(object sender, EventArgs e)
        {
            if (customerBindingSource.Current == null)
            {
                MessageBox.Show("Выберите запись для удаления.");
                return;
            }
            var result = MessageBox.Show(
                "Удалить выбранную запись",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (result != DialogResult.Yes)
                return;
            var stuff = (Customer)customerBindingSource.Current;
            _context.Customers.Remove(stuff);
            _context.SaveChanges();
            LoadCustomers();
        }

        private void buttonDeleteOperation_Click(object sender, EventArgs e)
        {
            if (bookExchangeBindingSource.Current == null)
            {
                MessageBox.Show("Выберите запись для удаления.");
                return;
            }
            var result = MessageBox.Show(
                "Удалить выбранную запись",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (result != DialogResult.Yes)
                return;
            var bookEx = (BookExchange)bookExchangeBindingSource.Current;
            _context.BookExchange.Remove(bookEx);
            _context.SaveChanges();
            LoadBookExchange();
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.Owner = this;
            formAbout.ShowDialog();
        }

        private void отчетыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var formReport = new FormReport(_context);
            formReport.ShowDialog(this);
        }
        // Поиск книги
        private void buttonBookFind_Click(object sender, EventArgs e)
        {
            try
            {
                var query = _context.Books.AsEnumerable();
                if (!string.IsNullOrWhiteSpace(textBoxBookInvNumber.Text.Trim()))
                {
                    query = query.Where(x => x.InvNumber == Convert.ToInt32(textBoxBookInvNumber.Text.Trim()));
                }
                if (!string.IsNullOrWhiteSpace(textBoxBookName.Text.Trim()))
                {
                    query = query.Where(x => x.BookName.ToLower().Trim().Contains(textBoxBookName.Text.ToLower().Trim()));
                }
                if (!string.IsNullOrWhiteSpace(textBoxBookAuthor.Text.Trim()))
                {
                    query = query.Where(x => x.BookAuthor.ToLower().Trim().Contains(textBoxBookAuthor.Text.ToLower().Trim()));
                }
                if (!string.IsNullOrWhiteSpace(textBoxBookPublisher.Text.Trim()))
                {
                    query = query.Where(x => x.BookPublisher.ToLower().Trim().Contains(textBoxBookPublisher.Text.ToLower().Trim()));
                }
                if (!string.IsNullOrWhiteSpace(textBoxPublicationYear.Text.Trim()))
                {
                    query = query.Where(x => x.PublicationYear.ToLower().Trim().Contains(textBoxPublicationYear.Text.ToLower().Trim()));
                }
                if (!string.IsNullOrWhiteSpace(textBoxGenre.Text.Trim()))
                {
                    query = query.Where(x => x.Genre.ToLower().Trim().Contains(textBoxGenre.Text.ToLower().Trim()));
                }
                var book = query.ToList();
                bookBindingSource.DataSource = book;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Некорректные данные", "Ошибка", MessageBoxButtons.OK);
            }
        }
        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void FormLibrary_FormClosing(object sender, FormClosingEventArgs e)
        {
            _context.Dispose();
        }

        private void buttonDeleteBook_Click(object sender, EventArgs e)
        {
            if (bookBindingSource.Current == null)
            {
                MessageBox.Show("Выберите запись для удаления.");
                return;
            }
            var result = MessageBox.Show(
                "Удалить выбранную запись",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (result != DialogResult.Yes)
                return;
            var book = (Book)bookBindingSource.Current;
            _context.Books.Remove(book);
            _context.SaveChanges();
            LoadBooks();
        }

        private void dataGridStuff_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            var stuff = (Stuff)stuffBindingSource[e.RowIndex];
            var formAdd = new FormEditStuff(_context, stuff.Id);
            //if (dataGridStuff.Columns[e.RowIndex].Name == "ActionEditStuff")
            //{
            //    if (formAdd.ShowDialog() == DialogResult.OK)
            //    {
            //        LoadStuff();
            //    }
            //}
            if (dataGridStuff.Columns[e.ColumnIndex].Name == "ActionEditStuff")
            {
                formAdd.Owner = this;
                formAdd.ShowDialog();
                LoadStuff();
            }
        }

        private void dataGridCustomers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            var customer = (Customer)customerBindingSource[e.RowIndex];
            var formAdd = new FormEditCustomer(_context, customer.Id);
            //if (dataGridCustomers.Columns[e.RowIndex].Name == "ActionEditCustomer")
            //{
            //    if (formAdd.ShowDialog() == DialogResult.OK)
            //    {
            //        LoadCustomers();
            //    }
            //}
            if (dataGridCustomers.Columns[e.ColumnIndex].Name == "ActionEditCustomer")
            {
                formAdd.Owner = this;
                formAdd.ShowDialog();
                LoadCustomers();
            }
        }

        private void dataGridBooks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            var book = (Book)bookBindingSource[e.RowIndex];
            var formAdd = new FormEditBook(_context, book.Id);
            //if (dataGridBooks.Columns[e.RowIndex].Name == "ActionEditBook")
            //{
            //    if (formAdd.ShowDialog() == DialogResult.OK)
            //    {
            //        LoadBooks();
            //    }
            //}
            if (dataGridBooks.Columns[e.ColumnIndex].Name == "ActionEditBook")
            {
                formAdd.Owner = this;
                formAdd.ShowDialog();
                LoadBooks();
            }
        }

        private void buttonDeleteStuff_Click(object sender, EventArgs e)
        {
            if (stuffBindingSource.Current == null)
            {
                MessageBox.Show("Выберите запись для удаления.");
                return;
            }
            var result = MessageBox.Show(
                "Удалить выбранную запись",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (result != DialogResult.Yes)
                return;
            var stuff = (Stuff)stuffBindingSource.Current;
            _context.Stuff.Remove(stuff);
            _context.SaveChanges();
            LoadStuff();
        }

        private void buttonCustomerFind_Click(object sender, EventArgs e)
        {
            try
            {
                var query = _context.Customers.AsEnumerable();
                if (!string.IsNullOrWhiteSpace(textBoxCustomerSecondName.Text.Trim()))
                {
                    query = query.Where(x => x.SecondName.ToLower().Contains(textBoxCustomerSecondName.Text.ToLower().Trim()));
                }
                if (!string.IsNullOrWhiteSpace(textBoxCustomerFirstName.Text.Trim()))
                {
                    query = query.Where(x => x.FirstName.ToLower().Contains(textBoxCustomerFirstName.Text.ToLower().Trim()));
                }
                if (!string.IsNullOrWhiteSpace(textBoxCustomerThirdName.Text.Trim()))
                {
                    query = query.Where(x => x.ThirdName.ToLower().Contains(textBoxCustomerThirdName.Text.ToLower().Trim()));
                }
                if (!string.IsNullOrWhiteSpace(textBoxCustomerBirthDate.Text.Trim()))
                {
                    query = query.Where(x => x.BirthDate == Convert.ToDateTime(textBoxCustomerBirthDate.Text.ToLower().Trim()));
                }
                if (!string.IsNullOrWhiteSpace(textBoxCustomerAddress.Text.Trim()))
                {
                    query = query.Where(x => x.Address.ToLower().Contains(textBoxCustomerAddress.Text.ToLower().Trim()));
                }
                if (!string.IsNullOrWhiteSpace(textBoxCustomerPhoneNumber.Text.Trim()))
                {
                    query = query.Where(x => x.PhoneNumber == textBoxCustomerPhoneNumber.Text.Trim());
                }
                if (!string.IsNullOrWhiteSpace(textBoxCustomerEmail.Text.Trim()))
                {
                    query = query.Where(x => x.Email == textBoxCustomerEmail.Text.Trim());
                }
                var customer = query.ToList();
                customerBindingSource.DataSource = customer;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Некорректные данные", "Ошибка", MessageBoxButtons.OK);
            }
        }

        private void dataGridOperations_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            var operation = (BookExchange)bookExchangeBindingSource[e.RowIndex];
            var formAdd = new FormEditOperation(_context, operation.Id);
            if (dataGridOperations.Columns[e.ColumnIndex].Name == "ActionEditOperation")
            {
                formAdd.Owner = this;
                formAdd.ShowDialog();
                LoadBookExchange();
            }
        }

        private void buttonOperationFind_Click(object sender, EventArgs e)
        {
            try
            {
                var query = _context.BookExchange.Include(p => p.Book).AsQueryable();
                if (!string.IsNullOrWhiteSpace(textBoxOperationID.Text.Trim()))
                {
                    query = query.Where(x => x.Id == Convert.ToInt32(textBoxOperationID.Text.Trim()));
                }
                if (comboBoxOperationName.SelectedItem is not null)
                {
                    query = query.Where(x => x.OperationName == comboBoxOperationName.SelectedItem.ToString());
                }
                if (!string.IsNullOrWhiteSpace(textBoxOperationBookID.Text.Trim()))
                {
                    query = query.Where(x => x.Book.InvNumber == Convert.ToInt32(textBoxOperationBookID.Text.Trim()));
                }
                if (!string.IsNullOrWhiteSpace(textBoxOperationStuffID.Text.Trim()))
                {
                    query = query.Where(x => x.StuffId == Convert.ToInt32(textBoxOperationStuffID.Text.Trim()));
                }
                if (!string.IsNullOrWhiteSpace(textBoxOperationCustomerID.Text.Trim()))
                {
                    query = query.Where(x => x.CustomerId == Convert.ToInt32(textBoxOperationCustomerID.Text.Trim()));
                }
                query = query.Where(x => x.DateOperation == DateOnly.FromDateTime(dateTimePickerOperationDate.Value));
                var operation = query.ToList();
                bookExchangeBindingSource.DataSource = operation;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Некорректные данные", "Ошибка", MessageBoxButtons.OK);
            }
        }
        private void buttonStatisticBook_Click(object sender, EventArgs e)
        {
            var formStats = new FormStatisticBook(_context);
            if (formStats.ShowDialog() == DialogResult.OK)
            {
                LoadBooks();
            }
        }
    }
}
