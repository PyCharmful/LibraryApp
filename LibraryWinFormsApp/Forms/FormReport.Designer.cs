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

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        labelReport = new System.Windows.Forms.Label();
        comboBoxReport = new System.Windows.Forms.ComboBox();
        buttonCreateReport = new System.Windows.Forms.Button();
        labelStatus = new System.Windows.Forms.Label();
        comboBoxCustomerFilter = new System.Windows.Forms.ComboBox();
        bookExchangeBindingSource = new System.Windows.Forms.BindingSource(components);
        labelFilter = new System.Windows.Forms.Label();
        labelCustomer = new System.Windows.Forms.Label();
        labelStuff = new System.Windows.Forms.Label();
        comboBoxStuffFilter = new System.Windows.Forms.ComboBox();
        labelBook = new System.Windows.Forms.Label();
        comboBoxBookFilter = new System.Windows.Forms.ComboBox();
        labelOperationType = new System.Windows.Forms.Label();
        comboBoxOperationFilter = new System.Windows.Forms.ComboBox();
        labelDate = new System.Windows.Forms.Label();
        comboBoxDateFilter = new System.Windows.Forms.ComboBox();
        buttonClearCustomer = new System.Windows.Forms.Button();
        buttonClearStuff = new System.Windows.Forms.Button();
        buttonClearBook = new System.Windows.Forms.Button();
        buttonClearOperation = new System.Windows.Forms.Button();
        buttonClearDate = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)bookExchangeBindingSource).BeginInit();
        SuspendLayout();
        // 
        // labelReport
        // 
        labelReport.AutoSize = true;
        labelReport.Font = new System.Drawing.Font("Segoe UI", 10F);
        labelReport.Location = new System.Drawing.Point(24, 22);
        labelReport.Name = "labelReport";
        labelReport.Size = new System.Drawing.Size(82, 19);
        labelReport.TabIndex = 0;
        labelReport.Text = "Вид отчёта:";
        // 
        // comboBoxReport
        // 
        comboBoxReport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        comboBoxReport.Font = new System.Drawing.Font("Segoe UI", 10F);
        comboBoxReport.FormattingEnabled = true;
        comboBoxReport.Items.AddRange(new object[] { "Книги (Books)", "Операции книгообмена (BookExchange)" });
        comboBoxReport.Location = new System.Drawing.Point(24, 46);
        comboBoxReport.Name = "comboBoxReport";
        comboBoxReport.Size = new System.Drawing.Size(430, 25);
        comboBoxReport.TabIndex = 1;
        comboBoxReport.SelectedIndexChanged += comboBoxReport_SelectedIndexChanged;
        // 
        // buttonCreateReport
        // 
        buttonCreateReport.Font = new System.Drawing.Font("Segoe UI", 10F);
        buttonCreateReport.Location = new System.Drawing.Point(24, 86);
        buttonCreateReport.Name = "buttonCreateReport";
        buttonCreateReport.Size = new System.Drawing.Size(190, 35);
        buttonCreateReport.TabIndex = 2;
        buttonCreateReport.Text = "Сформировать PDF";
        buttonCreateReport.UseVisualStyleBackColor = true;
        buttonCreateReport.Click += buttonCreateReport_Click;
        // 
        // labelStatus
        // 
        labelStatus.AutoEllipsis = true;
        labelStatus.AutoSize = true;
        labelStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
        labelStatus.ForeColor = System.Drawing.Color.DimGray;
        labelStatus.Location = new System.Drawing.Point(24, 138);
        labelStatus.MaximumSize = new System.Drawing.Size(430, 0);
        labelStatus.Name = "labelStatus";
        labelStatus.Size = new System.Drawing.Size(165, 15);
        labelStatus.TabIndex = 3;
        labelStatus.Text = "Отчёт ещё не сформирован.";
        // 
        // comboBoxCustomerFilter
        // 
        comboBoxCustomerFilter.DataSource = bookExchangeBindingSource;
        comboBoxCustomerFilter.DisplayMember = "CustomerId";
        comboBoxCustomerFilter.FormattingEnabled = true;
        comboBoxCustomerFilter.Location = new System.Drawing.Point(192, 202);
        comboBoxCustomerFilter.Name = "comboBoxCustomerFilter";
        comboBoxCustomerFilter.Size = new System.Drawing.Size(121, 23);
        comboBoxCustomerFilter.TabIndex = 5;
        comboBoxCustomerFilter.ValueMember = "CustomerId";
        // 
        // bookExchangeBindingSource
        // 
        bookExchangeBindingSource.DataSource = typeof(LibraryWinFormsApp.Data.BookExchange);
        // 
        // labelFilter
        // 
        labelFilter.AutoSize = true;
        labelFilter.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        labelFilter.Location = new System.Drawing.Point(12, 169);
        labelFilter.Name = "labelFilter";
        labelFilter.Size = new System.Drawing.Size(118, 25);
        labelFilter.TabIndex = 6;
        labelFilter.Text = "Фильтрация";
        // 
        // labelCustomer
        // 
        labelCustomer.AutoSize = true;
        labelCustomer.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        labelCustomer.Location = new System.Drawing.Point(24, 204);
        labelCustomer.Name = "labelCustomer";
        labelCustomer.Size = new System.Drawing.Size(136, 21);
        labelCustomer.TabIndex = 7;
        labelCustomer.Text = "Фамилия клиента";
        // 
        // labelStuff
        // 
        labelStuff.AutoSize = true;
        labelStuff.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        labelStuff.Location = new System.Drawing.Point(24, 236);
        labelStuff.Name = "labelStuff";
        labelStuff.Size = new System.Drawing.Size(162, 21);
        labelStuff.TabIndex = 8;
        labelStuff.Text = "Фамилия сотрудника";
        // 
        // comboBoxStuffFilter
        // 
        comboBoxStuffFilter.DataSource = bookExchangeBindingSource;
        comboBoxStuffFilter.DisplayMember = "StuffId";
        comboBoxStuffFilter.FormattingEnabled = true;
        comboBoxStuffFilter.Location = new System.Drawing.Point(192, 236);
        comboBoxStuffFilter.Name = "comboBoxStuffFilter";
        comboBoxStuffFilter.Size = new System.Drawing.Size(121, 23);
        comboBoxStuffFilter.TabIndex = 9;
        comboBoxStuffFilter.ValueMember = "StuffId";
        // 
        // labelBook
        // 
        labelBook.AutoSize = true;
        labelBook.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        labelBook.Location = new System.Drawing.Point(26, 267);
        labelBook.Name = "labelBook";
        labelBook.Size = new System.Drawing.Size(92, 21);
        labelBook.TabIndex = 10;
        labelBook.Text = "Назв. книги";
        // 
        // comboBoxBookFilter
        // 
        comboBoxBookFilter.DataSource = bookExchangeBindingSource;
        comboBoxBookFilter.DisplayMember = "BookId";
        comboBoxBookFilter.FormattingEnabled = true;
        comboBoxBookFilter.Location = new System.Drawing.Point(192, 265);
        comboBoxBookFilter.Name = "comboBoxBookFilter";
        comboBoxBookFilter.Size = new System.Drawing.Size(121, 23);
        comboBoxBookFilter.TabIndex = 11;
        comboBoxBookFilter.ValueMember = "BookId";
        // 
        // labelOperationType
        // 
        labelOperationType.AutoSize = true;
        labelOperationType.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        labelOperationType.Location = new System.Drawing.Point(26, 298);
        labelOperationType.Name = "labelOperationType";
        labelOperationType.Size = new System.Drawing.Size(111, 21);
        labelOperationType.TabIndex = 12;
        labelOperationType.Text = "Тип операции";
        // 
        // comboBoxOperationFilter
        // 
        comboBoxOperationFilter.DataSource = bookExchangeBindingSource;
        comboBoxOperationFilter.DisplayMember = "OperationName";
        comboBoxOperationFilter.FormattingEnabled = true;
        comboBoxOperationFilter.Location = new System.Drawing.Point(192, 296);
        comboBoxOperationFilter.Name = "comboBoxOperationFilter";
        comboBoxOperationFilter.Size = new System.Drawing.Size(121, 23);
        comboBoxOperationFilter.TabIndex = 13;
        comboBoxOperationFilter.ValueMember = "OperationName";
        // 
        // labelDate
        // 
        labelDate.AutoSize = true;
        labelDate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        labelDate.Location = new System.Drawing.Point(26, 327);
        labelDate.Name = "labelDate";
        labelDate.Size = new System.Drawing.Size(44, 21);
        labelDate.TabIndex = 15;
        labelDate.Text = "Дата";
        // 
        // comboBoxDateFilter
        // 
        comboBoxDateFilter.DataSource = bookExchangeBindingSource;
        comboBoxDateFilter.DisplayMember = "DateOperation";
        comboBoxDateFilter.FormattingEnabled = true;
        comboBoxDateFilter.Location = new System.Drawing.Point(192, 325);
        comboBoxDateFilter.Name = "comboBoxDateFilter";
        comboBoxDateFilter.Size = new System.Drawing.Size(121, 23);
        comboBoxDateFilter.TabIndex = 16;
        comboBoxDateFilter.ValueMember = "DateOperation";
        // 
        // buttonClearCustomer
        // 
        buttonClearCustomer.Location = new System.Drawing.Point(324, 202);
        buttonClearCustomer.Name = "buttonClearCustomer";
        buttonClearCustomer.Size = new System.Drawing.Size(75, 23);
        buttonClearCustomer.TabIndex = 17;
        buttonClearCustomer.Text = "Очистить";
        buttonClearCustomer.UseVisualStyleBackColor = true;
        buttonClearCustomer.Click += buttonClearCustomer_Click;
        // 
        // buttonClearStuff
        // 
        buttonClearStuff.Location = new System.Drawing.Point(324, 236);
        buttonClearStuff.Name = "buttonClearStuff";
        buttonClearStuff.Size = new System.Drawing.Size(75, 23);
        buttonClearStuff.TabIndex = 18;
        buttonClearStuff.Text = "Очистить";
        buttonClearStuff.UseVisualStyleBackColor = true;
        buttonClearStuff.Click += buttonClearStuff_Click;
        // 
        // buttonClearBook
        // 
        buttonClearBook.Location = new System.Drawing.Point(324, 267);
        buttonClearBook.Name = "buttonClearBook";
        buttonClearBook.Size = new System.Drawing.Size(75, 23);
        buttonClearBook.TabIndex = 19;
        buttonClearBook.Text = "Очистить";
        buttonClearBook.UseVisualStyleBackColor = true;
        buttonClearBook.Click += buttonClearBook_Click;
        // 
        // buttonClearOperation
        // 
        buttonClearOperation.Location = new System.Drawing.Point(324, 296);
        buttonClearOperation.Name = "buttonClearOperation";
        buttonClearOperation.Size = new System.Drawing.Size(75, 23);
        buttonClearOperation.TabIndex = 20;
        buttonClearOperation.Text = "Очистить";
        buttonClearOperation.UseVisualStyleBackColor = true;
        buttonClearOperation.Click += buttonClearOperation_Click;
        // 
        // buttonClearDate
        // 
        buttonClearDate.Location = new System.Drawing.Point(324, 325);
        buttonClearDate.Name = "buttonClearDate";
        buttonClearDate.Size = new System.Drawing.Size(75, 23);
        buttonClearDate.TabIndex = 21;
        buttonClearDate.Text = "Очистить";
        buttonClearDate.UseVisualStyleBackColor = true;
        buttonClearDate.Click += buttonClearDate_Click;
        // 
        // FormReport
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(523, 363);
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
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Отчёты FastReport";
        ((System.ComponentModel.ISupportInitialize)bookExchangeBindingSource).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
    private System.Windows.Forms.ComboBox comboBoxCustomerFilter;
    private Label labelFilter;
    private BindingSource bookExchangeBindingSource;
    private System.Windows.Forms.Label labelCustomer;
    private System.Windows.Forms.Label labelStuff;
    private System.Windows.Forms.ComboBox comboBoxStuffFilter;
    private System.Windows.Forms.Label labelBook;
    private System.Windows.Forms.ComboBox comboBoxBookFilter;
    private System.Windows.Forms.Label labelOperationType;
    private System.Windows.Forms.ComboBox comboBoxOperationFilter;
    private System.Windows.Forms.Label labelDate;
    private System.Windows.Forms.ComboBox comboBoxDateFilter;
    private System.Windows.Forms.Button buttonClearCustomer;
    private System.Windows.Forms.Button buttonClearStuff;
    private System.Windows.Forms.Button buttonClearBook;
    private System.Windows.Forms.Button buttonClearOperation;
    private System.Windows.Forms.Button buttonClearDate;
}
