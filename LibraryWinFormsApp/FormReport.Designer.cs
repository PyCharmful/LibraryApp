namespace LibraryWinFormsApp;

partial class FormReport
{
    private System.ComponentModel.IContainer components = null;
    private Label labelReport;
    private ComboBox comboBoxReport;
    private Button buttonCreateReport;
    private Label labelStatus;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        labelReport = new Label();
        comboBoxReport = new ComboBox();
        buttonCreateReport = new Button();
        labelStatus = new Label();
        comboBoxCustomerFilter = new ComboBox();
        bookExchangeBindingSource = new BindingSource(components);
        labelFilter = new Label();
        labelCustomer = new Label();
        labelStuff = new Label();
        comboBoxStuffFilter = new ComboBox();
        labelBook = new Label();
        comboBoxBookFilter = new ComboBox();
        labelOperationType = new Label();
        comboBoxOperationFilter = new ComboBox();
        labelDate = new Label();
        comboBoxDateFilter = new ComboBox();
        buttonClearCustomer = new Button();
        buttonClearStuff = new Button();
        buttonClearBook = new Button();
        buttonClearOperation = new Button();
        buttonClearDate = new Button();
        ((System.ComponentModel.ISupportInitialize)bookExchangeBindingSource).BeginInit();
        SuspendLayout();
        // 
        // labelReport
        // 
        labelReport.AutoSize = true;
        labelReport.Font = new Font("Segoe UI", 10F);
        labelReport.Location = new Point(24, 22);
        labelReport.Name = "labelReport";
        labelReport.Size = new Size(82, 19);
        labelReport.TabIndex = 0;
        labelReport.Text = "Вид отчёта:";
        // 
        // comboBoxReport
        // 
        comboBoxReport.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBoxReport.Font = new Font("Segoe UI", 10F);
        comboBoxReport.FormattingEnabled = true;
        comboBoxReport.Items.AddRange(new object[] { "Книги (Books)", "Операции книгообмена (BookExchange)" });
        comboBoxReport.Location = new Point(24, 46);
        comboBoxReport.Name = "comboBoxReport";
        comboBoxReport.Size = new Size(430, 25);
        comboBoxReport.TabIndex = 1;
        comboBoxReport.SelectedIndexChanged += comboBoxReport_SelectedIndexChanged;
        // 
        // buttonCreateReport
        // 
        buttonCreateReport.Font = new Font("Segoe UI", 10F);
        buttonCreateReport.Location = new Point(24, 86);
        buttonCreateReport.Name = "buttonCreateReport";
        buttonCreateReport.Size = new Size(190, 35);
        buttonCreateReport.TabIndex = 2;
        buttonCreateReport.Text = "Сформировать PDF";
        buttonCreateReport.UseVisualStyleBackColor = true;
        buttonCreateReport.Click += buttonCreateReport_Click;
        // 
        // labelStatus
        // 
        labelStatus.AutoEllipsis = true;
        labelStatus.AutoSize = true;
        labelStatus.Font = new Font("Segoe UI", 9F);
        labelStatus.ForeColor = Color.DimGray;
        labelStatus.Location = new Point(24, 138);
        labelStatus.MaximumSize = new Size(430, 0);
        labelStatus.Name = "labelStatus";
        labelStatus.Size = new Size(165, 15);
        labelStatus.TabIndex = 3;
        labelStatus.Text = "Отчёт ещё не сформирован.";
        // 
        // comboBoxCustomerFilter
        // 
        comboBoxCustomerFilter.DataSource = bookExchangeBindingSource;
        comboBoxCustomerFilter.DisplayMember = "CustomerId";
        comboBoxCustomerFilter.FormattingEnabled = true;
        comboBoxCustomerFilter.Location = new Point(143, 204);
        comboBoxCustomerFilter.Name = "comboBoxCustomerFilter";
        comboBoxCustomerFilter.Size = new Size(121, 23);
        comboBoxCustomerFilter.TabIndex = 5;
        comboBoxCustomerFilter.ValueMember = "CustomerId";
        // 
        // bookExchangeBindingSource
        // 
        bookExchangeBindingSource.DataSource = typeof(Data.BookExchange);
        // 
        // labelFilter
        // 
        labelFilter.AutoSize = true;
        labelFilter.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        labelFilter.Location = new Point(12, 169);
        labelFilter.Name = "labelFilter";
        labelFilter.Size = new Size(118, 25);
        labelFilter.TabIndex = 6;
        labelFilter.Text = "Фильтрация";
        // 
        // labelCustomer
        // 
        labelCustomer.AutoSize = true;
        labelCustomer.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        labelCustomer.Location = new Point(51, 204);
        labelCustomer.Name = "labelCustomer";
        labelCustomer.Size = new Size(86, 21);
        labelCustomer.TabIndex = 7;
        labelCustomer.Text = "ID клиента";
        // 
        // labelStuff
        // 
        labelStuff.AutoSize = true;
        labelStuff.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        labelStuff.Location = new Point(25, 235);
        labelStuff.Name = "labelStuff";
        labelStuff.Size = new Size(112, 21);
        labelStuff.TabIndex = 8;
        labelStuff.Text = "ID сотрудника";
        // 
        // comboBoxStuffFilter
        // 
        comboBoxStuffFilter.DataSource = bookExchangeBindingSource;
        comboBoxStuffFilter.DisplayMember = "StuffId";
        comboBoxStuffFilter.FormattingEnabled = true;
        comboBoxStuffFilter.Location = new Point(143, 237);
        comboBoxStuffFilter.Name = "comboBoxStuffFilter";
        comboBoxStuffFilter.Size = new Size(121, 23);
        comboBoxStuffFilter.TabIndex = 9;
        comboBoxStuffFilter.ValueMember = "StuffId";
        // 
        // labelBook
        // 
        labelBook.AutoSize = true;
        labelBook.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        labelBook.Location = new Point(67, 267);
        labelBook.Name = "labelBook";
        labelBook.Size = new Size(70, 21);
        labelBook.TabIndex = 10;
        labelBook.Text = "ID книги";
        // 
        // comboBoxBookFilter
        // 
        comboBoxBookFilter.DataSource = bookExchangeBindingSource;
        comboBoxBookFilter.DisplayMember = "BookId";
        comboBoxBookFilter.FormattingEnabled = true;
        comboBoxBookFilter.Location = new Point(143, 267);
        comboBoxBookFilter.Name = "comboBoxBookFilter";
        comboBoxBookFilter.Size = new Size(121, 23);
        comboBoxBookFilter.TabIndex = 11;
        comboBoxBookFilter.ValueMember = "BookId";
        // 
        // labelOperationType
        // 
        labelOperationType.AutoSize = true;
        labelOperationType.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        labelOperationType.Location = new Point(26, 299);
        labelOperationType.Name = "labelOperationType";
        labelOperationType.Size = new Size(111, 21);
        labelOperationType.TabIndex = 12;
        labelOperationType.Text = "Тип операции";
        // 
        // comboBoxOperationFilter
        // 
        comboBoxOperationFilter.DataSource = bookExchangeBindingSource;
        comboBoxOperationFilter.DisplayMember = "OperationName";
        comboBoxOperationFilter.FormattingEnabled = true;
        comboBoxOperationFilter.Location = new Point(143, 297);
        comboBoxOperationFilter.Name = "comboBoxOperationFilter";
        comboBoxOperationFilter.Size = new Size(121, 23);
        comboBoxOperationFilter.TabIndex = 13;
        comboBoxOperationFilter.ValueMember = "OperationName";
        // 
        // labelDate
        // 
        labelDate.AutoSize = true;
        labelDate.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        labelDate.Location = new Point(93, 328);
        labelDate.Name = "labelDate";
        labelDate.Size = new Size(44, 21);
        labelDate.TabIndex = 15;
        labelDate.Text = "Дата";
        // 
        // comboBoxDateFilter
        // 
        comboBoxDateFilter.DataSource = bookExchangeBindingSource;
        comboBoxDateFilter.DisplayMember = "DateOperation";
        comboBoxDateFilter.FormattingEnabled = true;
        comboBoxDateFilter.Location = new Point(143, 328);
        comboBoxDateFilter.Name = "comboBoxDateFilter";
        comboBoxDateFilter.Size = new Size(121, 23);
        comboBoxDateFilter.TabIndex = 16;
        comboBoxDateFilter.ValueMember = "DateOperation";
        // 
        // buttonClearCustomer
        // 
        buttonClearCustomer.Location = new Point(270, 204);
        buttonClearCustomer.Name = "buttonClearCustomer";
        buttonClearCustomer.Size = new Size(75, 23);
        buttonClearCustomer.TabIndex = 17;
        buttonClearCustomer.Text = "Очистить";
        buttonClearCustomer.UseVisualStyleBackColor = true;
        buttonClearCustomer.Click += buttonClearCustomer_Click;
        // 
        // buttonClearStuff
        // 
        buttonClearStuff.Location = new Point(270, 237);
        buttonClearStuff.Name = "buttonClearStuff";
        buttonClearStuff.Size = new Size(75, 23);
        buttonClearStuff.TabIndex = 18;
        buttonClearStuff.Text = "Очистить";
        buttonClearStuff.UseVisualStyleBackColor = true;
        buttonClearStuff.Click += buttonClearStuff_Click;
        // 
        // buttonClearBook
        // 
        buttonClearBook.Location = new Point(270, 268);
        buttonClearBook.Name = "buttonClearBook";
        buttonClearBook.Size = new Size(75, 23);
        buttonClearBook.TabIndex = 19;
        buttonClearBook.Text = "Очистить";
        buttonClearBook.UseVisualStyleBackColor = true;
        buttonClearBook.Click += buttonClearBook_Click;
        // 
        // buttonClearOperation
        // 
        buttonClearOperation.Location = new Point(270, 297);
        buttonClearOperation.Name = "buttonClearOperation";
        buttonClearOperation.Size = new Size(75, 23);
        buttonClearOperation.TabIndex = 20;
        buttonClearOperation.Text = "Очистить";
        buttonClearOperation.UseVisualStyleBackColor = true;
        buttonClearOperation.Click += buttonClearOperation_Click;
        // 
        // buttonClearDate
        // 
        buttonClearDate.Location = new Point(270, 329);
        buttonClearDate.Name = "buttonClearDate";
        buttonClearDate.Size = new Size(75, 23);
        buttonClearDate.TabIndex = 21;
        buttonClearDate.Text = "Очистить";
        buttonClearDate.UseVisualStyleBackColor = true;
        buttonClearDate.Click += buttonClearDate_Click;
        // 
        // FormReport
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(523, 363);
        Controls.Add(buttonClearDate);
        Controls.Add(buttonClearOperation);
        Controls.Add(buttonClearBook);
        Controls.Add(buttonClearStuff);
        Controls.Add(buttonClearCustomer);
        Controls.Add(comboBoxDateFilter);
        Controls.Add(labelDate);
        Controls.Add(comboBoxOperationFilter);
        Controls.Add(labelOperationType);
        Controls.Add(comboBoxBookFilter);
        Controls.Add(labelBook);
        Controls.Add(comboBoxStuffFilter);
        Controls.Add(labelStuff);
        Controls.Add(labelCustomer);
        Controls.Add(labelFilter);
        Controls.Add(comboBoxCustomerFilter);
        Controls.Add(labelStatus);
        Controls.Add(buttonCreateReport);
        Controls.Add(comboBoxReport);
        Controls.Add(labelReport);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FormReport";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Отчёты FastReport";
        ((System.ComponentModel.ISupportInitialize)bookExchangeBindingSource).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
    private ComboBox comboBoxCustomerFilter;
    private Label labelFilter;
    private BindingSource bookExchangeBindingSource;
    private Label labelCustomer;
    private Label labelStuff;
    private ComboBox comboBoxStuffFilter;
    private Label labelBook;
    private ComboBox comboBoxBookFilter;
    private Label labelOperationType;
    private ComboBox comboBoxOperationFilter;
    private Label labelDate;
    private ComboBox comboBoxDateFilter;
    private Button buttonClearCustomer;
    private Button buttonClearStuff;
    private Button buttonClearBook;
    private Button buttonClearOperation;
    private Button buttonClearDate;
}
