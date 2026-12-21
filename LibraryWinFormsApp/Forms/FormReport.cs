using FastReport;
using FastReport.Export.PdfSimple;
using LibraryWinFormsApp.Data;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace LibraryWinFormsApp;

public partial class FormReport : Form
{
    private readonly LibraryContext _context;

    public FormReport(LibraryContext context)
    {
        InitializeComponent();
        _context = context;
        //bookExchangeBindingSource.DataSource = _context.BookExchange.ToList();
        // Убираем дубликаты из списка
        comboBoxCustomerFilter.DataSource = _context.Customers.Select(x => x.SecondName).Distinct().ToList();
        comboBoxStuffFilter.DataSource = _context.Stuff.Select(x => x.SecondName).Distinct().ToList();
        comboBoxBookFilter.DataSource = _context.Books.Select(x => x.BookName).Distinct().ToList();
        comboBoxOperationFilter.DataSource = _context.BookExchange.Select(x => x.OperationName).Distinct().ToList();
        comboBoxDateFilter.DataSource = _context.BookExchange.Select(x => x.DateOperation).Distinct().ToList();

        // Начальные значения
        comboBoxCustomerFilter.SelectedIndex = -1;
        comboBoxStuffFilter.SelectedIndex = -1;
        comboBoxBookFilter.SelectedIndex = -1;
        comboBoxOperationFilter.SelectedIndex = -1;
        comboBoxDateFilter.SelectedIndex = -1;

    }

    private sealed class BookReportRow
    {
        public int Id { get; init; }
        public int InvNumber { get; init; }
        public string BookName { get; init; } = string.Empty;
        public string BookAuthor { get; init; } = string.Empty;
        public string BookPublisher { get; init; } = string.Empty;
        public string PublicationYear { get; init; } = string.Empty;
        public string Genre { get; init; } = string.Empty;
    }

    private sealed class BookExchangeReportRow
    {
        public int Id { get; init; }
        public string OperationName { get; init; } = string.Empty;
        public int BookInvNumber { get; init; }
        public string BookName { get; init; } = string.Empty;
        public string CustomerName { get; init; } = string.Empty;
        public string StuffName { get; init; } = string.Empty;
        public string DateOperation { get; init; } = string.Empty;
    }

    private void buttonCreateReport_Click(object sender, EventArgs e)
    {
        if (comboBoxReport.SelectedIndex < 0)
        {
            MessageBox.Show("Выберите вид отчёта.", "FastReport", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            using var report = new Report();
            var reportsDirectory = Path.Combine(AppContext.BaseDirectory, "Reports");
            var pdfDirectory = Path.Combine(AppContext.BaseDirectory, "pdf");
            Directory.CreateDirectory(pdfDirectory);

            var templateName = comboBoxReport.SelectedIndex == 0
                ? "Books.frx"
                : "BookExchange.frx";
            var templatePath = Path.Combine(reportsDirectory, templateName);

            if (!File.Exists(templatePath))
            {
                throw new FileNotFoundException("Не найден шаблон FastReport.", templatePath);
            }

            report.Load(templatePath);

            if (comboBoxReport.SelectedIndex == 0)
            {
                var books = _context.Books
                    .AsNoTracking()
                    .OrderBy(x => x.InvNumber)
                    .Select(x => new BookReportRow
                    {
                        Id = x.Id,
                        InvNumber = x.InvNumber,
                        BookName = x.BookName,
                        BookAuthor = x.BookAuthor,
                        BookPublisher = x.BookPublisher,
                        PublicationYear = x.PublicationYear,
                        Genre = x.Genre
                    })
                    .ToList();

                report.RegisterData(books, "Books");
                report.SetParameterValue("ReportTitle", "Список книг");
            }
            else
            {
                var query = _context.BookExchange
                    .AsNoTracking();
                if (comboBoxCustomerFilter.SelectedIndex != -1)
                {
                    var matchedCustomerId = _context.Customers
                        .FirstOrDefault(x => x.SecondName == comboBoxCustomerFilter.SelectedItem.ToString())?.Id;
                    query = query.Where(x => x.CustomerId == (int)matchedCustomerId);
                }
                if (comboBoxStuffFilter.SelectedIndex != -1) 
                {
                    var matchedStuffId = _context.Stuff
                        .FirstOrDefault(x => x.SecondName == comboBoxStuffFilter.SelectedItem.ToString())?.Id;
                    query = query.Where(x => x.StuffId == (int)matchedStuffId);
                }
                if (comboBoxBookFilter.SelectedIndex != -1)
                {
                    var matchedBookId = _context.Books
                        .FirstOrDefault(x => x.BookName == comboBoxBookFilter.SelectedItem.ToString())?.Id;
                    query = query.Where(x => x.BookId == (int)matchedBookId);
                }
                if (comboBoxOperationFilter.SelectedIndex != -1)
                {
                    query = query.Where(x => x.OperationName == comboBoxOperationFilter.SelectedValue.ToString());
                }
                if (comboBoxDateFilter.SelectedIndex != -1)
                {
                    query = query.Where(x => x.DateOperation.ToString() == comboBoxDateFilter.SelectedValue);
                }
                var exchanges = query
                    .OrderByDescending(x => x.DateOperation)
                    .ThenBy(x => x.Id)
                    .Select(x => new BookExchangeReportRow
                    {
                        Id = x.Id,
                        OperationName = x.OperationName,
                        BookInvNumber = x.Book.InvNumber,
                        BookName = x.Book.BookName,
                        CustomerName = x.Customer.SecondName + " " + x.Customer.FirstName,
                        StuffName = x.Stuff.SecondName + " " + x.Stuff.FirstName,
                        DateOperation = x.DateOperation.ToString("dd.MM.yyyy")
                    })
                    .ToList();

                report.RegisterData(exchanges, "BookExchange");
                report.SetParameterValue("ReportTitle", "Операции книгообмена");
            }

            report.Prepare();

            var timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss-fff");
            var preparedPath = Path.Combine(pdfDirectory, $"{timestamp}_{templateName[..^4]}.fpx");
            var pdfPath = Path.Combine(pdfDirectory, $"{timestamp}_{templateName[..^4]}.pdf");
            report.SavePrepared(preparedPath);

            using var pdfExport = new PDFSimpleExport();
            pdfExport.Export(report, pdfPath);

            labelStatus.Text = $"Отчёт сохранён: {Path.GetFileName(pdfPath)}";
            Process.Start(new ProcessStartInfo
            {
                FileName = pdfPath,
                UseShellExecute = true
            });
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                $"Не удалось сформировать отчёт:\n{exception.Message}",
                "FastReport",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void comboBoxReport_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (comboBoxReport.SelectedIndex == 0)
        {
            comboBoxCustomerFilter.Enabled = false;
            comboBoxStuffFilter.Enabled = false;
            comboBoxBookFilter.Enabled = false;
            comboBoxOperationFilter.Enabled = false;
            comboBoxDateFilter.Enabled = false;
        }
        else
        {
            comboBoxCustomerFilter.Enabled = true;
            comboBoxStuffFilter.Enabled = true;
            comboBoxBookFilter.Enabled = true;
            comboBoxOperationFilter.Enabled = true;
            comboBoxDateFilter.Enabled = true;
        }
    }

    private void buttonClearCustomer_Click(object sender, EventArgs e)
    {
        comboBoxCustomerFilter.SelectedIndex = -1;
    }

    private void buttonClearStuff_Click(object sender, EventArgs e)
    {
        comboBoxStuffFilter.SelectedIndex = -1;
    }

    private void buttonClearBook_Click(object sender, EventArgs e)
    {
        comboBoxBookFilter.SelectedIndex = -1;
    }

    private void buttonClearOperation_Click(object sender, EventArgs e)
    {
        comboBoxOperationFilter.SelectedIndex = -1;
    }

    private void buttonClearDate_Click(object sender, EventArgs e)
    {
        comboBoxDateFilter.SelectedIndex = -1;
    }
}
