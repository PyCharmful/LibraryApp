namespace LibraryWinFormsApp
{
    partial class FormLibrary
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            buttonAddBook = new Button();
            buttonDeleteBook = new Button();
            menuStripPanel = new MenuStrip();
            файлToolStripMenuItem = new ToolStripMenuItem();
            выходToolStripMenuItem = new ToolStripMenuItem();
            видToolStripMenuItem = new ToolStripMenuItem();
            отчетыToolStripMenuItem = new ToolStripMenuItem();
            справкаToolStripMenuItem = new ToolStripMenuItem();
            оПрограммеToolStripMenuItem = new ToolStripMenuItem();
            tabControlLibrary = new TabControl();
            tabPageBooks = new TabPage();
            buttonStatisticBook = new Button();
            groupBoxBookFind = new GroupBox();
            textBoxGenre = new TextBox();
            labelGenre = new Label();
            textBoxPublicationYear = new TextBox();
            labelPublicationYear = new Label();
            textBoxBookPublisher = new TextBox();
            labelBookPublisher = new Label();
            textBoxBookAuthor = new TextBox();
            labelBookAuthor = new Label();
            buttonBookFind = new Button();
            textBoxBookName = new TextBox();
            labelBookName = new Label();
            textBoxBookInvNumber = new TextBox();
            labelBookInvNumber = new Label();
            dataGridBooks = new DataGridView();
            idDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            invNumberDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            bookNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            bookAuthorDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            bookPublisherDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            publicationYearDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            genreDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            ActionEditBook = new DataGridViewLinkColumn();
            bookBindingSource = new BindingSource(components);
            tabPageStuff = new TabPage();
            groupBoxStuffFind = new GroupBox();
            textBoxStuffEmail = new TextBox();
            labelStuffEmail = new Label();
            buttonStuffFind = new Button();
            textBoxStuffPhoneNumber = new TextBox();
            labelStuffPhoneNumber = new Label();
            textBoxStuffJobRole = new TextBox();
            labelStuffJobRole = new Label();
            textBoxStuffBirthDate = new TextBox();
            labelStuffBirthDate = new Label();
            textBoxStuffThirdName = new TextBox();
            labelStuffThirdName = new Label();
            textBoxStuffFirstName = new TextBox();
            labelStuffFirstName = new Label();
            textBoxStuffSecondName = new TextBox();
            labelStuffSecondName = new Label();
            buttonAddStuff = new Button();
            buttonDeleteStuff = new Button();
            dataGridStuff = new DataGridView();
            idDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            secondNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            firstNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            thirdNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            birthDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            jobRoleDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            phoneNumberDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            emailDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            ActionEditStuff = new DataGridViewLinkColumn();
            stuffBindingSource = new BindingSource(components);
            tabPageCustomers = new TabPage();
            groupBoxCustomerFind = new GroupBox();
            textBoxCustomerEmail = new TextBox();
            labelCustomerEmail = new Label();
            buttonCustomerFind = new Button();
            textBoxCustomerPhoneNumber = new TextBox();
            labelCustomerPhoneNumber = new Label();
            textBoxCustomerAddress = new TextBox();
            labelCustomerAddress = new Label();
            textBoxCustomerBirthDate = new TextBox();
            labelCustomerBirthDate = new Label();
            textBoxCustomerThirdName = new TextBox();
            labelCustomerThirdName = new Label();
            textBoxCustomerFirstName = new TextBox();
            labelCustomerFirstName = new Label();
            textBoxCustomerSecondName = new TextBox();
            labelCustomerSecondName = new Label();
            buttonAddCustomer = new Button();
            buttonDeleteCustomer = new Button();
            dataGridCustomers = new DataGridView();
            idDataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            secondNameDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            firstNameDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            thirdNameDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            birthDateDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            addressDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            phoneNumberDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            ActionEditCustomer = new DataGridViewLinkColumn();
            customerBindingSource = new BindingSource(components);
            tabPageBookExchange = new TabPage();
            groupBoxOperationFind = new GroupBox();
            comboBoxOperationName = new ComboBox();
            labelOperationDate = new Label();
            textBoxOperationCustomerID = new TextBox();
            labelOperationCustomerID = new Label();
            textBoxOperationStuffID = new TextBox();
            labelOperationStuffID = new Label();
            textBoxOperationBookID = new TextBox();
            labelOperationBookInvNumber = new Label();
            dateTimePickerOperationDate = new DateTimePicker();
            buttonOperationFind = new Button();
            labelOperationName = new Label();
            labelOperationID = new Label();
            textBoxOperationID = new TextBox();
            buttonAddOperation = new Button();
            buttonDeleteOperation = new Button();
            dataGridOperations = new DataGridView();
            idDataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            operationNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            BookId = new DataGridViewTextBoxColumn();
            stuffIdDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            customerIdDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            dateOperationDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            ActionEditOperation = new DataGridViewLinkColumn();
            bookExchangeBindingSource = new BindingSource(components);
            menuStripPanel.SuspendLayout();
            tabControlLibrary.SuspendLayout();
            tabPageBooks.SuspendLayout();
            groupBoxBookFind.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridBooks).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bookBindingSource).BeginInit();
            tabPageStuff.SuspendLayout();
            groupBoxStuffFind.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridStuff).BeginInit();
            ((System.ComponentModel.ISupportInitialize)stuffBindingSource).BeginInit();
            tabPageCustomers.SuspendLayout();
            groupBoxCustomerFind.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridCustomers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)customerBindingSource).BeginInit();
            tabPageBookExchange.SuspendLayout();
            groupBoxOperationFind.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridOperations).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bookExchangeBindingSource).BeginInit();
            SuspendLayout();
            // 
            // buttonAddBook
            // 
            buttonAddBook.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonAddBook.Font = new Font("Segoe UI", 10F);
            buttonAddBook.Location = new Point(8, 461);
            buttonAddBook.Name = "buttonAddBook";
            buttonAddBook.Size = new Size(109, 35);
            buttonAddBook.TabIndex = 3;
            buttonAddBook.Text = "Добавить";
            buttonAddBook.UseVisualStyleBackColor = true;
            buttonAddBook.Click += buttonAddBook_Click;
            // 
            // buttonDeleteBook
            // 
            buttonDeleteBook.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonDeleteBook.Font = new Font("Segoe UI", 10F);
            buttonDeleteBook.Location = new Point(123, 461);
            buttonDeleteBook.Name = "buttonDeleteBook";
            buttonDeleteBook.Size = new Size(109, 35);
            buttonDeleteBook.TabIndex = 4;
            buttonDeleteBook.Text = "Удалить";
            buttonDeleteBook.UseVisualStyleBackColor = true;
            buttonDeleteBook.Click += buttonDeleteBook_Click;
            // 
            // menuStripPanel
            // 
            menuStripPanel.Items.AddRange(new ToolStripItem[] { файлToolStripMenuItem, видToolStripMenuItem, справкаToolStripMenuItem });
            menuStripPanel.Location = new Point(0, 0);
            menuStripPanel.Name = "menuStripPanel";
            menuStripPanel.Size = new Size(1356, 24);
            menuStripPanel.TabIndex = 5;
            menuStripPanel.Text = "menuStrip1";
            // 
            // файлToolStripMenuItem
            // 
            файлToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { выходToolStripMenuItem });
            файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            файлToolStripMenuItem.Size = new Size(48, 20);
            файлToolStripMenuItem.Text = "Файл";
            // 
            // выходToolStripMenuItem
            // 
            выходToolStripMenuItem.Name = "выходToolStripMenuItem";
            выходToolStripMenuItem.Size = new Size(108, 22);
            выходToolStripMenuItem.Text = "Выход";
            выходToolStripMenuItem.Click += выходToolStripMenuItem_Click;
            // 
            // видToolStripMenuItem
            // 
            видToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { отчетыToolStripMenuItem });
            видToolStripMenuItem.Name = "видToolStripMenuItem";
            видToolStripMenuItem.Size = new Size(39, 20);
            видToolStripMenuItem.Text = "Вид";
            // 
            // отчетыToolStripMenuItem
            // 
            отчетыToolStripMenuItem.Name = "отчетыToolStripMenuItem";
            отчетыToolStripMenuItem.Size = new Size(174, 22);
            отчетыToolStripMenuItem.Text = "Отчёты FastReport";
            отчетыToolStripMenuItem.Click += отчетыToolStripMenuItem_Click;
            // 
            // справкаToolStripMenuItem
            // 
            справкаToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { оПрограммеToolStripMenuItem });
            справкаToolStripMenuItem.Name = "справкаToolStripMenuItem";
            справкаToolStripMenuItem.Size = new Size(65, 20);
            справкаToolStripMenuItem.Text = "Справка";
            // 
            // оПрограммеToolStripMenuItem
            // 
            оПрограммеToolStripMenuItem.Name = "оПрограммеToolStripMenuItem";
            оПрограммеToolStripMenuItem.Size = new Size(149, 22);
            оПрограммеToolStripMenuItem.Text = "О программе";
            оПрограммеToolStripMenuItem.Click += оПрограммеToolStripMenuItem_Click;
            // 
            // tabControlLibrary
            // 
            tabControlLibrary.Controls.Add(tabPageBooks);
            tabControlLibrary.Controls.Add(tabPageStuff);
            tabControlLibrary.Controls.Add(tabPageCustomers);
            tabControlLibrary.Controls.Add(tabPageBookExchange);
            tabControlLibrary.Location = new Point(0, 27);
            tabControlLibrary.Name = "tabControlLibrary";
            tabControlLibrary.SelectedIndex = 0;
            tabControlLibrary.Size = new Size(1353, 530);
            tabControlLibrary.TabIndex = 6;
            // 
            // tabPageBooks
            // 
            tabPageBooks.Controls.Add(buttonStatisticBook);
            tabPageBooks.Controls.Add(groupBoxBookFind);
            tabPageBooks.Controls.Add(dataGridBooks);
            tabPageBooks.Controls.Add(buttonAddBook);
            tabPageBooks.Controls.Add(buttonDeleteBook);
            tabPageBooks.Location = new Point(4, 24);
            tabPageBooks.Name = "tabPageBooks";
            tabPageBooks.Padding = new Padding(3);
            tabPageBooks.Size = new Size(1345, 502);
            tabPageBooks.TabIndex = 0;
            tabPageBooks.Text = "Книги";
            tabPageBooks.UseVisualStyleBackColor = true;
            tabPageBooks.Click += tabPageBooks_Click;
            // 
            // buttonStatisticBook
            // 
            buttonStatisticBook.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonStatisticBook.Location = new Point(238, 461);
            buttonStatisticBook.Name = "buttonStatisticBook";
            buttonStatisticBook.Size = new Size(109, 35);
            buttonStatisticBook.TabIndex = 7;
            buttonStatisticBook.Text = "Статистика";
            buttonStatisticBook.UseVisualStyleBackColor = true;
            buttonStatisticBook.Click += buttonStatisticBook_Click;
            // 
            // groupBoxBookFind
            // 
            groupBoxBookFind.Controls.Add(textBoxGenre);
            groupBoxBookFind.Controls.Add(labelGenre);
            groupBoxBookFind.Controls.Add(textBoxPublicationYear);
            groupBoxBookFind.Controls.Add(labelPublicationYear);
            groupBoxBookFind.Controls.Add(textBoxBookPublisher);
            groupBoxBookFind.Controls.Add(labelBookPublisher);
            groupBoxBookFind.Controls.Add(textBoxBookAuthor);
            groupBoxBookFind.Controls.Add(labelBookAuthor);
            groupBoxBookFind.Controls.Add(buttonBookFind);
            groupBoxBookFind.Controls.Add(textBoxBookName);
            groupBoxBookFind.Controls.Add(labelBookName);
            groupBoxBookFind.Controls.Add(textBoxBookInvNumber);
            groupBoxBookFind.Controls.Add(labelBookInvNumber);
            groupBoxBookFind.Font = new Font("Segoe UI", 12F);
            groupBoxBookFind.Location = new Point(1053, 6);
            groupBoxBookFind.Name = "groupBoxBookFind";
            groupBoxBookFind.Size = new Size(286, 449);
            groupBoxBookFind.TabIndex = 6;
            groupBoxBookFind.TabStop = false;
            groupBoxBookFind.Text = "Поиск";
            // 
            // textBoxGenre
            // 
            textBoxGenre.Font = new Font("Segoe UI", 10F);
            textBoxGenre.Location = new Point(24, 303);
            textBoxGenre.Name = "textBoxGenre";
            textBoxGenre.Size = new Size(236, 25);
            textBoxGenre.TabIndex = 22;
            // 
            // labelGenre
            // 
            labelGenre.AutoSize = true;
            labelGenre.Font = new Font("Segoe UI", 11F);
            labelGenre.Location = new Point(24, 280);
            labelGenre.Name = "labelGenre";
            labelGenre.Size = new Size(48, 20);
            labelGenre.TabIndex = 21;
            labelGenre.Text = "Жанр";
            // 
            // textBoxPublicationYear
            // 
            textBoxPublicationYear.Font = new Font("Segoe UI", 10F);
            textBoxPublicationYear.Location = new Point(24, 252);
            textBoxPublicationYear.Name = "textBoxPublicationYear";
            textBoxPublicationYear.Size = new Size(236, 25);
            textBoxPublicationYear.TabIndex = 20;
            // 
            // labelPublicationYear
            // 
            labelPublicationYear.AutoSize = true;
            labelPublicationYear.Font = new Font("Segoe UI", 11F);
            labelPublicationYear.Location = new Point(24, 229);
            labelPublicationYear.Name = "labelPublicationYear";
            labelPublicationYear.Size = new Size(121, 20);
            labelPublicationYear.TabIndex = 19;
            labelPublicationYear.Text = "Год публикации";
            // 
            // textBoxBookPublisher
            // 
            textBoxBookPublisher.Font = new Font("Segoe UI", 10F);
            textBoxBookPublisher.Location = new Point(24, 201);
            textBoxBookPublisher.Name = "textBoxBookPublisher";
            textBoxBookPublisher.Size = new Size(236, 25);
            textBoxBookPublisher.TabIndex = 18;
            // 
            // labelBookPublisher
            // 
            labelBookPublisher.AutoSize = true;
            labelBookPublisher.Font = new Font("Segoe UI", 11F);
            labelBookPublisher.Location = new Point(24, 178);
            labelBookPublisher.Name = "labelBookPublisher";
            labelBookPublisher.Size = new Size(103, 20);
            labelBookPublisher.TabIndex = 17;
            labelBookPublisher.Text = "Издательство";
            // 
            // textBoxBookAuthor
            // 
            textBoxBookAuthor.Font = new Font("Segoe UI", 10F);
            textBoxBookAuthor.Location = new Point(24, 150);
            textBoxBookAuthor.Name = "textBoxBookAuthor";
            textBoxBookAuthor.Size = new Size(236, 25);
            textBoxBookAuthor.TabIndex = 16;
            // 
            // labelBookAuthor
            // 
            labelBookAuthor.AutoSize = true;
            labelBookAuthor.Font = new Font("Segoe UI", 11F);
            labelBookAuthor.Location = new Point(24, 127);
            labelBookAuthor.Name = "labelBookAuthor";
            labelBookAuthor.Size = new Size(95, 20);
            labelBookAuthor.TabIndex = 15;
            labelBookAuthor.Text = "Автор книги";
            // 
            // buttonBookFind
            // 
            buttonBookFind.Location = new Point(24, 410);
            buttonBookFind.Name = "buttonBookFind";
            buttonBookFind.Size = new Size(236, 33);
            buttonBookFind.TabIndex = 14;
            buttonBookFind.Text = "Найти";
            buttonBookFind.UseVisualStyleBackColor = true;
            buttonBookFind.Click += buttonBookFind_Click;
            // 
            // textBoxBookName
            // 
            textBoxBookName.Font = new Font("Segoe UI", 10F);
            textBoxBookName.Location = new Point(24, 99);
            textBoxBookName.Name = "textBoxBookName";
            textBoxBookName.Size = new Size(236, 25);
            textBoxBookName.TabIndex = 5;
            // 
            // labelBookName
            // 
            labelBookName.AutoSize = true;
            labelBookName.Font = new Font("Segoe UI", 11F);
            labelBookName.Location = new Point(24, 76);
            labelBookName.Name = "labelBookName";
            labelBookName.Size = new Size(90, 20);
            labelBookName.TabIndex = 4;
            labelBookName.Text = "Назв. книги";
            // 
            // textBoxBookInvNumber
            // 
            textBoxBookInvNumber.Font = new Font("Segoe UI", 10F);
            textBoxBookInvNumber.Location = new Point(24, 48);
            textBoxBookInvNumber.Name = "textBoxBookInvNumber";
            textBoxBookInvNumber.Size = new Size(236, 25);
            textBoxBookInvNumber.TabIndex = 3;
            // 
            // labelBookInvNumber
            // 
            labelBookInvNumber.AutoSize = true;
            labelBookInvNumber.Font = new Font("Segoe UI", 11F);
            labelBookInvNumber.Location = new Point(24, 25);
            labelBookInvNumber.Name = "labelBookInvNumber";
            labelBookInvNumber.Size = new Size(90, 20);
            labelBookInvNumber.TabIndex = 2;
            labelBookInvNumber.Text = "Инв. номер";
            // 
            // dataGridBooks
            // 
            dataGridBooks.AutoGenerateColumns = false;
            dataGridBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridBooks.BackgroundColor = Color.PeachPuff;
            dataGridBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridBooks.Columns.AddRange(new DataGridViewColumn[] { idDataGridViewTextBoxColumn, invNumberDataGridViewTextBoxColumn, bookNameDataGridViewTextBoxColumn, bookAuthorDataGridViewTextBoxColumn, bookPublisherDataGridViewTextBoxColumn, publicationYearDataGridViewTextBoxColumn, genreDataGridViewTextBoxColumn, ActionEditBook });
            dataGridBooks.DataSource = bookBindingSource;
            dataGridBooks.Location = new Point(6, 6);
            dataGridBooks.Name = "dataGridBooks";
            dataGridBooks.ReadOnly = true;
            dataGridBooks.Size = new Size(1041, 449);
            dataGridBooks.TabIndex = 5;
            dataGridBooks.CellContentClick += dataGridBooks_CellContentClick;
            // 
            // idDataGridViewTextBoxColumn
            // 
            idDataGridViewTextBoxColumn.DataPropertyName = "Id";
            idDataGridViewTextBoxColumn.HeaderText = "ID";
            idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
            idDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // invNumberDataGridViewTextBoxColumn
            // 
            invNumberDataGridViewTextBoxColumn.DataPropertyName = "InvNumber";
            invNumberDataGridViewTextBoxColumn.HeaderText = "Инв. номер";
            invNumberDataGridViewTextBoxColumn.Name = "invNumberDataGridViewTextBoxColumn";
            invNumberDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // bookNameDataGridViewTextBoxColumn
            // 
            bookNameDataGridViewTextBoxColumn.DataPropertyName = "BookName";
            bookNameDataGridViewTextBoxColumn.HeaderText = "Назв. книги";
            bookNameDataGridViewTextBoxColumn.Name = "bookNameDataGridViewTextBoxColumn";
            bookNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // bookAuthorDataGridViewTextBoxColumn
            // 
            bookAuthorDataGridViewTextBoxColumn.DataPropertyName = "BookAuthor";
            bookAuthorDataGridViewTextBoxColumn.HeaderText = "Автор";
            bookAuthorDataGridViewTextBoxColumn.Name = "bookAuthorDataGridViewTextBoxColumn";
            bookAuthorDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // bookPublisherDataGridViewTextBoxColumn
            // 
            bookPublisherDataGridViewTextBoxColumn.DataPropertyName = "BookPublisher";
            bookPublisherDataGridViewTextBoxColumn.HeaderText = "Издатель";
            bookPublisherDataGridViewTextBoxColumn.Name = "bookPublisherDataGridViewTextBoxColumn";
            bookPublisherDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // publicationYearDataGridViewTextBoxColumn
            // 
            publicationYearDataGridViewTextBoxColumn.DataPropertyName = "PublicationYear";
            publicationYearDataGridViewTextBoxColumn.HeaderText = "Год";
            publicationYearDataGridViewTextBoxColumn.Name = "publicationYearDataGridViewTextBoxColumn";
            publicationYearDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // genreDataGridViewTextBoxColumn
            // 
            genreDataGridViewTextBoxColumn.DataPropertyName = "Genre";
            genreDataGridViewTextBoxColumn.HeaderText = "Жанр";
            genreDataGridViewTextBoxColumn.Name = "genreDataGridViewTextBoxColumn";
            genreDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // ActionEditBook
            // 
            ActionEditBook.DataPropertyName = "Id";
            ActionEditBook.HeaderText = "Редактирование";
            ActionEditBook.Name = "ActionEditBook";
            ActionEditBook.ReadOnly = true;
            ActionEditBook.Text = "Редактировать";
            ActionEditBook.UseColumnTextForLinkValue = true;
            // 
            // bookBindingSource
            // 
            bookBindingSource.DataSource = typeof(Data.Book);
            // 
            // tabPageStuff
            // 
            tabPageStuff.Controls.Add(groupBoxStuffFind);
            tabPageStuff.Controls.Add(buttonAddStuff);
            tabPageStuff.Controls.Add(buttonDeleteStuff);
            tabPageStuff.Controls.Add(dataGridStuff);
            tabPageStuff.Location = new Point(4, 24);
            tabPageStuff.Name = "tabPageStuff";
            tabPageStuff.Padding = new Padding(3);
            tabPageStuff.Size = new Size(1345, 502);
            tabPageStuff.TabIndex = 1;
            tabPageStuff.Text = "Сотрудники";
            tabPageStuff.UseVisualStyleBackColor = true;
            // 
            // groupBoxStuffFind
            // 
            groupBoxStuffFind.Controls.Add(textBoxStuffEmail);
            groupBoxStuffFind.Controls.Add(labelStuffEmail);
            groupBoxStuffFind.Controls.Add(buttonStuffFind);
            groupBoxStuffFind.Controls.Add(textBoxStuffPhoneNumber);
            groupBoxStuffFind.Controls.Add(labelStuffPhoneNumber);
            groupBoxStuffFind.Controls.Add(textBoxStuffJobRole);
            groupBoxStuffFind.Controls.Add(labelStuffJobRole);
            groupBoxStuffFind.Controls.Add(textBoxStuffBirthDate);
            groupBoxStuffFind.Controls.Add(labelStuffBirthDate);
            groupBoxStuffFind.Controls.Add(textBoxStuffThirdName);
            groupBoxStuffFind.Controls.Add(labelStuffThirdName);
            groupBoxStuffFind.Controls.Add(textBoxStuffFirstName);
            groupBoxStuffFind.Controls.Add(labelStuffFirstName);
            groupBoxStuffFind.Controls.Add(textBoxStuffSecondName);
            groupBoxStuffFind.Controls.Add(labelStuffSecondName);
            groupBoxStuffFind.Font = new Font("Segoe UI", 12F);
            groupBoxStuffFind.Location = new Point(1053, 6);
            groupBoxStuffFind.Name = "groupBoxStuffFind";
            groupBoxStuffFind.Size = new Size(286, 449);
            groupBoxStuffFind.TabIndex = 9;
            groupBoxStuffFind.TabStop = false;
            groupBoxStuffFind.Text = "Поиск";
            // 
            // textBoxStuffEmail
            // 
            textBoxStuffEmail.Font = new Font("Segoe UI", 10F);
            textBoxStuffEmail.Location = new Point(24, 354);
            textBoxStuffEmail.Name = "textBoxStuffEmail";
            textBoxStuffEmail.Size = new Size(236, 25);
            textBoxStuffEmail.TabIndex = 16;
            // 
            // labelStuffEmail
            // 
            labelStuffEmail.AutoSize = true;
            labelStuffEmail.Font = new Font("Segoe UI", 11F);
            labelStuffEmail.Location = new Point(24, 331);
            labelStuffEmail.Name = "labelStuffEmail";
            labelStuffEmail.Size = new Size(143, 20);
            labelStuffEmail.TabIndex = 15;
            labelStuffEmail.Text = "Электронная почта";
            // 
            // buttonStuffFind
            // 
            buttonStuffFind.Location = new Point(23, 410);
            buttonStuffFind.Name = "buttonStuffFind";
            buttonStuffFind.Size = new Size(236, 33);
            buttonStuffFind.TabIndex = 14;
            buttonStuffFind.Text = "Найти";
            buttonStuffFind.UseVisualStyleBackColor = true;
            buttonStuffFind.Click += buttonStuffFind_Click;
            // 
            // textBoxStuffPhoneNumber
            // 
            textBoxStuffPhoneNumber.Font = new Font("Segoe UI", 10F);
            textBoxStuffPhoneNumber.Location = new Point(23, 303);
            textBoxStuffPhoneNumber.Name = "textBoxStuffPhoneNumber";
            textBoxStuffPhoneNumber.Size = new Size(236, 25);
            textBoxStuffPhoneNumber.TabIndex = 13;
            // 
            // labelStuffPhoneNumber
            // 
            labelStuffPhoneNumber.AutoSize = true;
            labelStuffPhoneNumber.Font = new Font("Segoe UI", 11F);
            labelStuffPhoneNumber.Location = new Point(23, 280);
            labelStuffPhoneNumber.Name = "labelStuffPhoneNumber";
            labelStuffPhoneNumber.Size = new Size(148, 20);
            labelStuffPhoneNumber.TabIndex = 12;
            labelStuffPhoneNumber.Text = "Телефонный номер";
            // 
            // textBoxStuffJobRole
            // 
            textBoxStuffJobRole.Font = new Font("Segoe UI", 10F);
            textBoxStuffJobRole.Location = new Point(23, 252);
            textBoxStuffJobRole.Name = "textBoxStuffJobRole";
            textBoxStuffJobRole.Size = new Size(236, 25);
            textBoxStuffJobRole.TabIndex = 11;
            // 
            // labelStuffJobRole
            // 
            labelStuffJobRole.AutoSize = true;
            labelStuffJobRole.Font = new Font("Segoe UI", 11F);
            labelStuffJobRole.Location = new Point(23, 229);
            labelStuffJobRole.Name = "labelStuffJobRole";
            labelStuffJobRole.Size = new Size(86, 20);
            labelStuffJobRole.TabIndex = 10;
            labelStuffJobRole.Text = "Должность";
            // 
            // textBoxStuffBirthDate
            // 
            textBoxStuffBirthDate.Font = new Font("Segoe UI", 10F);
            textBoxStuffBirthDate.Location = new Point(23, 201);
            textBoxStuffBirthDate.Name = "textBoxStuffBirthDate";
            textBoxStuffBirthDate.Size = new Size(236, 25);
            textBoxStuffBirthDate.TabIndex = 9;
            // 
            // labelStuffBirthDate
            // 
            labelStuffBirthDate.AutoSize = true;
            labelStuffBirthDate.Font = new Font("Segoe UI", 11F);
            labelStuffBirthDate.Location = new Point(23, 178);
            labelStuffBirthDate.Name = "labelStuffBirthDate";
            labelStuffBirthDate.Size = new Size(116, 20);
            labelStuffBirthDate.TabIndex = 8;
            labelStuffBirthDate.Text = "Дата рождения";
            // 
            // textBoxStuffThirdName
            // 
            textBoxStuffThirdName.Font = new Font("Segoe UI", 10F);
            textBoxStuffThirdName.Location = new Point(23, 150);
            textBoxStuffThirdName.Name = "textBoxStuffThirdName";
            textBoxStuffThirdName.Size = new Size(236, 25);
            textBoxStuffThirdName.TabIndex = 7;
            // 
            // labelStuffThirdName
            // 
            labelStuffThirdName.AutoSize = true;
            labelStuffThirdName.Font = new Font("Segoe UI", 11F);
            labelStuffThirdName.Location = new Point(23, 127);
            labelStuffThirdName.Name = "labelStuffThirdName";
            labelStuffThirdName.Size = new Size(72, 20);
            labelStuffThirdName.TabIndex = 6;
            labelStuffThirdName.Text = "Отчество";
            // 
            // textBoxStuffFirstName
            // 
            textBoxStuffFirstName.Font = new Font("Segoe UI", 10F);
            textBoxStuffFirstName.Location = new Point(23, 99);
            textBoxStuffFirstName.Name = "textBoxStuffFirstName";
            textBoxStuffFirstName.Size = new Size(236, 25);
            textBoxStuffFirstName.TabIndex = 5;
            // 
            // labelStuffFirstName
            // 
            labelStuffFirstName.AutoSize = true;
            labelStuffFirstName.Font = new Font("Segoe UI", 11F);
            labelStuffFirstName.Location = new Point(23, 76);
            labelStuffFirstName.Name = "labelStuffFirstName";
            labelStuffFirstName.Size = new Size(39, 20);
            labelStuffFirstName.TabIndex = 4;
            labelStuffFirstName.Text = "Имя";
            // 
            // textBoxStuffSecondName
            // 
            textBoxStuffSecondName.Font = new Font("Segoe UI", 10F);
            textBoxStuffSecondName.Location = new Point(23, 48);
            textBoxStuffSecondName.Name = "textBoxStuffSecondName";
            textBoxStuffSecondName.Size = new Size(236, 25);
            textBoxStuffSecondName.TabIndex = 3;
            // 
            // labelStuffSecondName
            // 
            labelStuffSecondName.AutoSize = true;
            labelStuffSecondName.Font = new Font("Segoe UI", 11F);
            labelStuffSecondName.Location = new Point(23, 25);
            labelStuffSecondName.Name = "labelStuffSecondName";
            labelStuffSecondName.Size = new Size(73, 20);
            labelStuffSecondName.TabIndex = 2;
            labelStuffSecondName.Text = "Фамилия";
            // 
            // buttonAddStuff
            // 
            buttonAddStuff.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonAddStuff.Font = new Font("Segoe UI", 10F);
            buttonAddStuff.Location = new Point(8, 461);
            buttonAddStuff.Name = "buttonAddStuff";
            buttonAddStuff.Size = new Size(109, 35);
            buttonAddStuff.TabIndex = 7;
            buttonAddStuff.Text = "Добавить";
            buttonAddStuff.UseVisualStyleBackColor = true;
            buttonAddStuff.Click += buttonAddStuff_Click;
            // 
            // buttonDeleteStuff
            // 
            buttonDeleteStuff.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonDeleteStuff.Font = new Font("Segoe UI", 10F);
            buttonDeleteStuff.Location = new Point(123, 461);
            buttonDeleteStuff.Name = "buttonDeleteStuff";
            buttonDeleteStuff.Size = new Size(109, 35);
            buttonDeleteStuff.TabIndex = 8;
            buttonDeleteStuff.Text = "Удалить";
            buttonDeleteStuff.UseVisualStyleBackColor = true;
            buttonDeleteStuff.Click += buttonDeleteStuff_Click;
            // 
            // dataGridStuff
            // 
            dataGridStuff.AutoGenerateColumns = false;
            dataGridStuff.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridStuff.BackgroundColor = SystemColors.ScrollBar;
            dataGridStuff.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridStuff.Columns.AddRange(new DataGridViewColumn[] { idDataGridViewTextBoxColumn1, secondNameDataGridViewTextBoxColumn, firstNameDataGridViewTextBoxColumn, thirdNameDataGridViewTextBoxColumn, birthDateDataGridViewTextBoxColumn, jobRoleDataGridViewTextBoxColumn, phoneNumberDataGridViewTextBoxColumn, emailDataGridViewTextBoxColumn, ActionEditStuff });
            dataGridStuff.DataSource = stuffBindingSource;
            dataGridStuff.Location = new Point(6, 6);
            dataGridStuff.Name = "dataGridStuff";
            dataGridStuff.ReadOnly = true;
            dataGridStuff.Size = new Size(1041, 449);
            dataGridStuff.TabIndex = 6;
            dataGridStuff.CellContentClick += dataGridStuff_CellContentClick;
            // 
            // idDataGridViewTextBoxColumn1
            // 
            idDataGridViewTextBoxColumn1.DataPropertyName = "Id";
            idDataGridViewTextBoxColumn1.HeaderText = "ID";
            idDataGridViewTextBoxColumn1.Name = "idDataGridViewTextBoxColumn1";
            idDataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // secondNameDataGridViewTextBoxColumn
            // 
            secondNameDataGridViewTextBoxColumn.DataPropertyName = "SecondName";
            secondNameDataGridViewTextBoxColumn.HeaderText = "Фамилия";
            secondNameDataGridViewTextBoxColumn.Name = "secondNameDataGridViewTextBoxColumn";
            secondNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // firstNameDataGridViewTextBoxColumn
            // 
            firstNameDataGridViewTextBoxColumn.DataPropertyName = "FirstName";
            firstNameDataGridViewTextBoxColumn.HeaderText = "Имя";
            firstNameDataGridViewTextBoxColumn.Name = "firstNameDataGridViewTextBoxColumn";
            firstNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // thirdNameDataGridViewTextBoxColumn
            // 
            thirdNameDataGridViewTextBoxColumn.DataPropertyName = "ThirdName";
            thirdNameDataGridViewTextBoxColumn.HeaderText = "Отчество";
            thirdNameDataGridViewTextBoxColumn.Name = "thirdNameDataGridViewTextBoxColumn";
            thirdNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // birthDateDataGridViewTextBoxColumn
            // 
            birthDateDataGridViewTextBoxColumn.DataPropertyName = "BirthDate";
            birthDateDataGridViewTextBoxColumn.HeaderText = "Дата рождения";
            birthDateDataGridViewTextBoxColumn.Name = "birthDateDataGridViewTextBoxColumn";
            birthDateDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // jobRoleDataGridViewTextBoxColumn
            // 
            jobRoleDataGridViewTextBoxColumn.DataPropertyName = "JobRole";
            jobRoleDataGridViewTextBoxColumn.HeaderText = "Должность";
            jobRoleDataGridViewTextBoxColumn.Name = "jobRoleDataGridViewTextBoxColumn";
            jobRoleDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // phoneNumberDataGridViewTextBoxColumn
            // 
            phoneNumberDataGridViewTextBoxColumn.DataPropertyName = "PhoneNumber";
            phoneNumberDataGridViewTextBoxColumn.HeaderText = "Номер телефона";
            phoneNumberDataGridViewTextBoxColumn.Name = "phoneNumberDataGridViewTextBoxColumn";
            phoneNumberDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // emailDataGridViewTextBoxColumn
            // 
            emailDataGridViewTextBoxColumn.DataPropertyName = "Email";
            emailDataGridViewTextBoxColumn.HeaderText = "Эл. почта";
            emailDataGridViewTextBoxColumn.Name = "emailDataGridViewTextBoxColumn";
            emailDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // ActionEditStuff
            // 
            ActionEditStuff.DataPropertyName = "Id";
            ActionEditStuff.HeaderText = "Редактирование";
            ActionEditStuff.Name = "ActionEditStuff";
            ActionEditStuff.ReadOnly = true;
            ActionEditStuff.Text = "Редактировать";
            ActionEditStuff.UseColumnTextForLinkValue = true;
            // 
            // stuffBindingSource
            // 
            stuffBindingSource.DataSource = typeof(Data.Stuff);
            // 
            // tabPageCustomers
            // 
            tabPageCustomers.Controls.Add(groupBoxCustomerFind);
            tabPageCustomers.Controls.Add(buttonAddCustomer);
            tabPageCustomers.Controls.Add(buttonDeleteCustomer);
            tabPageCustomers.Controls.Add(dataGridCustomers);
            tabPageCustomers.Location = new Point(4, 24);
            tabPageCustomers.Name = "tabPageCustomers";
            tabPageCustomers.Size = new Size(1345, 502);
            tabPageCustomers.TabIndex = 2;
            tabPageCustomers.Text = "Клиенты";
            tabPageCustomers.UseVisualStyleBackColor = true;
            // 
            // groupBoxCustomerFind
            // 
            groupBoxCustomerFind.Controls.Add(textBoxCustomerEmail);
            groupBoxCustomerFind.Controls.Add(labelCustomerEmail);
            groupBoxCustomerFind.Controls.Add(buttonCustomerFind);
            groupBoxCustomerFind.Controls.Add(textBoxCustomerPhoneNumber);
            groupBoxCustomerFind.Controls.Add(labelCustomerPhoneNumber);
            groupBoxCustomerFind.Controls.Add(textBoxCustomerAddress);
            groupBoxCustomerFind.Controls.Add(labelCustomerAddress);
            groupBoxCustomerFind.Controls.Add(textBoxCustomerBirthDate);
            groupBoxCustomerFind.Controls.Add(labelCustomerBirthDate);
            groupBoxCustomerFind.Controls.Add(textBoxCustomerThirdName);
            groupBoxCustomerFind.Controls.Add(labelCustomerThirdName);
            groupBoxCustomerFind.Controls.Add(textBoxCustomerFirstName);
            groupBoxCustomerFind.Controls.Add(labelCustomerFirstName);
            groupBoxCustomerFind.Controls.Add(textBoxCustomerSecondName);
            groupBoxCustomerFind.Controls.Add(labelCustomerSecondName);
            groupBoxCustomerFind.Font = new Font("Segoe UI", 12F);
            groupBoxCustomerFind.Location = new Point(1054, 6);
            groupBoxCustomerFind.Name = "groupBoxCustomerFind";
            groupBoxCustomerFind.Size = new Size(286, 449);
            groupBoxCustomerFind.TabIndex = 12;
            groupBoxCustomerFind.TabStop = false;
            groupBoxCustomerFind.Text = "Поиск";
            // 
            // textBoxCustomerEmail
            // 
            textBoxCustomerEmail.Font = new Font("Segoe UI", 10F);
            textBoxCustomerEmail.Location = new Point(23, 354);
            textBoxCustomerEmail.Name = "textBoxCustomerEmail";
            textBoxCustomerEmail.Size = new Size(236, 25);
            textBoxCustomerEmail.TabIndex = 16;
            // 
            // labelCustomerEmail
            // 
            labelCustomerEmail.AutoSize = true;
            labelCustomerEmail.Font = new Font("Segoe UI", 11F);
            labelCustomerEmail.Location = new Point(23, 331);
            labelCustomerEmail.Name = "labelCustomerEmail";
            labelCustomerEmail.Size = new Size(143, 20);
            labelCustomerEmail.TabIndex = 15;
            labelCustomerEmail.Text = "Электронная почта";
            // 
            // buttonCustomerFind
            // 
            buttonCustomerFind.Location = new Point(23, 410);
            buttonCustomerFind.Name = "buttonCustomerFind";
            buttonCustomerFind.Size = new Size(236, 33);
            buttonCustomerFind.TabIndex = 14;
            buttonCustomerFind.Text = "Найти";
            buttonCustomerFind.UseVisualStyleBackColor = true;
            buttonCustomerFind.Click += buttonCustomerFind_Click;
            // 
            // textBoxCustomerPhoneNumber
            // 
            textBoxCustomerPhoneNumber.Font = new Font("Segoe UI", 10F);
            textBoxCustomerPhoneNumber.Location = new Point(23, 303);
            textBoxCustomerPhoneNumber.Name = "textBoxCustomerPhoneNumber";
            textBoxCustomerPhoneNumber.Size = new Size(236, 25);
            textBoxCustomerPhoneNumber.TabIndex = 13;
            // 
            // labelCustomerPhoneNumber
            // 
            labelCustomerPhoneNumber.AutoSize = true;
            labelCustomerPhoneNumber.Font = new Font("Segoe UI", 11F);
            labelCustomerPhoneNumber.Location = new Point(23, 280);
            labelCustomerPhoneNumber.Name = "labelCustomerPhoneNumber";
            labelCustomerPhoneNumber.Size = new Size(148, 20);
            labelCustomerPhoneNumber.TabIndex = 12;
            labelCustomerPhoneNumber.Text = "Телефонный номер";
            // 
            // textBoxCustomerAddress
            // 
            textBoxCustomerAddress.Font = new Font("Segoe UI", 10F);
            textBoxCustomerAddress.Location = new Point(23, 252);
            textBoxCustomerAddress.Name = "textBoxCustomerAddress";
            textBoxCustomerAddress.Size = new Size(236, 25);
            textBoxCustomerAddress.TabIndex = 11;
            // 
            // labelCustomerAddress
            // 
            labelCustomerAddress.AutoSize = true;
            labelCustomerAddress.Font = new Font("Segoe UI", 11F);
            labelCustomerAddress.Location = new Point(24, 229);
            labelCustomerAddress.Name = "labelCustomerAddress";
            labelCustomerAddress.Size = new Size(51, 20);
            labelCustomerAddress.TabIndex = 10;
            labelCustomerAddress.Text = "Адрес";
            // 
            // textBoxCustomerBirthDate
            // 
            textBoxCustomerBirthDate.Font = new Font("Segoe UI", 10F);
            textBoxCustomerBirthDate.Location = new Point(23, 201);
            textBoxCustomerBirthDate.Name = "textBoxCustomerBirthDate";
            textBoxCustomerBirthDate.Size = new Size(236, 25);
            textBoxCustomerBirthDate.TabIndex = 9;
            // 
            // labelCustomerBirthDate
            // 
            labelCustomerBirthDate.AutoSize = true;
            labelCustomerBirthDate.Font = new Font("Segoe UI", 11F);
            labelCustomerBirthDate.Location = new Point(23, 178);
            labelCustomerBirthDate.Name = "labelCustomerBirthDate";
            labelCustomerBirthDate.Size = new Size(116, 20);
            labelCustomerBirthDate.TabIndex = 8;
            labelCustomerBirthDate.Text = "Дата рождения";
            // 
            // textBoxCustomerThirdName
            // 
            textBoxCustomerThirdName.Font = new Font("Segoe UI", 10F);
            textBoxCustomerThirdName.Location = new Point(23, 150);
            textBoxCustomerThirdName.Name = "textBoxCustomerThirdName";
            textBoxCustomerThirdName.Size = new Size(236, 25);
            textBoxCustomerThirdName.TabIndex = 7;
            // 
            // labelCustomerThirdName
            // 
            labelCustomerThirdName.AutoSize = true;
            labelCustomerThirdName.Font = new Font("Segoe UI", 11F);
            labelCustomerThirdName.Location = new Point(23, 127);
            labelCustomerThirdName.Name = "labelCustomerThirdName";
            labelCustomerThirdName.Size = new Size(72, 20);
            labelCustomerThirdName.TabIndex = 6;
            labelCustomerThirdName.Text = "Отчество";
            // 
            // textBoxCustomerFirstName
            // 
            textBoxCustomerFirstName.Font = new Font("Segoe UI", 10F);
            textBoxCustomerFirstName.Location = new Point(23, 99);
            textBoxCustomerFirstName.Name = "textBoxCustomerFirstName";
            textBoxCustomerFirstName.Size = new Size(236, 25);
            textBoxCustomerFirstName.TabIndex = 5;
            // 
            // labelCustomerFirstName
            // 
            labelCustomerFirstName.AutoSize = true;
            labelCustomerFirstName.Font = new Font("Segoe UI", 11F);
            labelCustomerFirstName.Location = new Point(23, 76);
            labelCustomerFirstName.Name = "labelCustomerFirstName";
            labelCustomerFirstName.Size = new Size(39, 20);
            labelCustomerFirstName.TabIndex = 4;
            labelCustomerFirstName.Text = "Имя";
            // 
            // textBoxCustomerSecondName
            // 
            textBoxCustomerSecondName.Font = new Font("Segoe UI", 10F);
            textBoxCustomerSecondName.Location = new Point(23, 48);
            textBoxCustomerSecondName.Name = "textBoxCustomerSecondName";
            textBoxCustomerSecondName.Size = new Size(236, 25);
            textBoxCustomerSecondName.TabIndex = 3;
            // 
            // labelCustomerSecondName
            // 
            labelCustomerSecondName.AutoSize = true;
            labelCustomerSecondName.Font = new Font("Segoe UI", 11F);
            labelCustomerSecondName.Location = new Point(23, 25);
            labelCustomerSecondName.Name = "labelCustomerSecondName";
            labelCustomerSecondName.Size = new Size(73, 20);
            labelCustomerSecondName.TabIndex = 2;
            labelCustomerSecondName.Text = "Фамилия";
            // 
            // buttonAddCustomer
            // 
            buttonAddCustomer.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonAddCustomer.Font = new Font("Segoe UI", 10F);
            buttonAddCustomer.Location = new Point(8, 461);
            buttonAddCustomer.Name = "buttonAddCustomer";
            buttonAddCustomer.Size = new Size(109, 35);
            buttonAddCustomer.TabIndex = 10;
            buttonAddCustomer.Text = "Добавить";
            buttonAddCustomer.UseVisualStyleBackColor = true;
            buttonAddCustomer.Click += buttonAddCustomer_Click;
            // 
            // buttonDeleteCustomer
            // 
            buttonDeleteCustomer.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonDeleteCustomer.Font = new Font("Segoe UI", 10F);
            buttonDeleteCustomer.Location = new Point(123, 461);
            buttonDeleteCustomer.Name = "buttonDeleteCustomer";
            buttonDeleteCustomer.Size = new Size(109, 35);
            buttonDeleteCustomer.TabIndex = 11;
            buttonDeleteCustomer.Text = "Удалить";
            buttonDeleteCustomer.UseVisualStyleBackColor = true;
            buttonDeleteCustomer.Click += buttonDeleteCustomer_Click;
            // 
            // dataGridCustomers
            // 
            dataGridCustomers.AutoGenerateColumns = false;
            dataGridCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridCustomers.BackgroundColor = Color.CadetBlue;
            dataGridCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridCustomers.Columns.AddRange(new DataGridViewColumn[] { idDataGridViewTextBoxColumn2, secondNameDataGridViewTextBoxColumn1, firstNameDataGridViewTextBoxColumn1, thirdNameDataGridViewTextBoxColumn1, birthDateDataGridViewTextBoxColumn1, addressDataGridViewTextBoxColumn1, phoneNumberDataGridViewTextBoxColumn1, ActionEditCustomer });
            dataGridCustomers.DataSource = customerBindingSource;
            dataGridCustomers.Location = new Point(6, 6);
            dataGridCustomers.Name = "dataGridCustomers";
            dataGridCustomers.ReadOnly = true;
            dataGridCustomers.Size = new Size(1042, 449);
            dataGridCustomers.TabIndex = 9;
            dataGridCustomers.CellContentClick += dataGridCustomers_CellContentClick;
            // 
            // idDataGridViewTextBoxColumn2
            // 
            idDataGridViewTextBoxColumn2.DataPropertyName = "Id";
            idDataGridViewTextBoxColumn2.HeaderText = "ID";
            idDataGridViewTextBoxColumn2.Name = "idDataGridViewTextBoxColumn2";
            idDataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // secondNameDataGridViewTextBoxColumn1
            // 
            secondNameDataGridViewTextBoxColumn1.DataPropertyName = "SecondName";
            secondNameDataGridViewTextBoxColumn1.HeaderText = "Фамилия";
            secondNameDataGridViewTextBoxColumn1.Name = "secondNameDataGridViewTextBoxColumn1";
            secondNameDataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // firstNameDataGridViewTextBoxColumn1
            // 
            firstNameDataGridViewTextBoxColumn1.DataPropertyName = "FirstName";
            firstNameDataGridViewTextBoxColumn1.HeaderText = "Имя";
            firstNameDataGridViewTextBoxColumn1.Name = "firstNameDataGridViewTextBoxColumn1";
            firstNameDataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // thirdNameDataGridViewTextBoxColumn1
            // 
            thirdNameDataGridViewTextBoxColumn1.DataPropertyName = "ThirdName";
            thirdNameDataGridViewTextBoxColumn1.HeaderText = "Отчество";
            thirdNameDataGridViewTextBoxColumn1.Name = "thirdNameDataGridViewTextBoxColumn1";
            thirdNameDataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // birthDateDataGridViewTextBoxColumn1
            // 
            birthDateDataGridViewTextBoxColumn1.DataPropertyName = "BirthDate";
            birthDateDataGridViewTextBoxColumn1.HeaderText = "Дата рождения";
            birthDateDataGridViewTextBoxColumn1.Name = "birthDateDataGridViewTextBoxColumn1";
            birthDateDataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // addressDataGridViewTextBoxColumn1
            // 
            addressDataGridViewTextBoxColumn1.DataPropertyName = "Address";
            addressDataGridViewTextBoxColumn1.HeaderText = "Адрес";
            addressDataGridViewTextBoxColumn1.Name = "addressDataGridViewTextBoxColumn1";
            addressDataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // phoneNumberDataGridViewTextBoxColumn1
            // 
            phoneNumberDataGridViewTextBoxColumn1.DataPropertyName = "PhoneNumber";
            phoneNumberDataGridViewTextBoxColumn1.HeaderText = "Номер телефона";
            phoneNumberDataGridViewTextBoxColumn1.Name = "phoneNumberDataGridViewTextBoxColumn1";
            phoneNumberDataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // ActionEditCustomer
            // 
            ActionEditCustomer.DataPropertyName = "Id";
            ActionEditCustomer.HeaderText = "Редактирование";
            ActionEditCustomer.Name = "ActionEditCustomer";
            ActionEditCustomer.ReadOnly = true;
            ActionEditCustomer.Text = "Редактировать";
            ActionEditCustomer.UseColumnTextForLinkValue = true;
            // 
            // customerBindingSource
            // 
            customerBindingSource.DataSource = typeof(Data.Customer);
            // 
            // tabPageBookExchange
            // 
            tabPageBookExchange.Controls.Add(groupBoxOperationFind);
            tabPageBookExchange.Controls.Add(buttonAddOperation);
            tabPageBookExchange.Controls.Add(buttonDeleteOperation);
            tabPageBookExchange.Controls.Add(dataGridOperations);
            tabPageBookExchange.Location = new Point(4, 24);
            tabPageBookExchange.Name = "tabPageBookExchange";
            tabPageBookExchange.Size = new Size(1345, 502);
            tabPageBookExchange.TabIndex = 3;
            tabPageBookExchange.Text = "Операции";
            tabPageBookExchange.UseVisualStyleBackColor = true;
            // 
            // groupBoxOperationFind
            // 
            groupBoxOperationFind.Controls.Add(comboBoxOperationName);
            groupBoxOperationFind.Controls.Add(labelOperationDate);
            groupBoxOperationFind.Controls.Add(textBoxOperationCustomerID);
            groupBoxOperationFind.Controls.Add(labelOperationCustomerID);
            groupBoxOperationFind.Controls.Add(textBoxOperationStuffID);
            groupBoxOperationFind.Controls.Add(labelOperationStuffID);
            groupBoxOperationFind.Controls.Add(textBoxOperationBookID);
            groupBoxOperationFind.Controls.Add(labelOperationBookInvNumber);
            groupBoxOperationFind.Controls.Add(dateTimePickerOperationDate);
            groupBoxOperationFind.Controls.Add(buttonOperationFind);
            groupBoxOperationFind.Controls.Add(labelOperationName);
            groupBoxOperationFind.Controls.Add(labelOperationID);
            groupBoxOperationFind.Controls.Add(textBoxOperationID);
            groupBoxOperationFind.Font = new Font("Segoe UI", 12F);
            groupBoxOperationFind.Location = new Point(1054, 6);
            groupBoxOperationFind.Name = "groupBoxOperationFind";
            groupBoxOperationFind.Size = new Size(286, 449);
            groupBoxOperationFind.TabIndex = 15;
            groupBoxOperationFind.TabStop = false;
            groupBoxOperationFind.Text = "Поиск";
            // 
            // comboBoxOperationName
            // 
            comboBoxOperationName.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxOperationName.FormattingEnabled = true;
            comboBoxOperationName.Items.AddRange(new object[] { "Выдача", "Возврат" });
            comboBoxOperationName.Location = new Point(24, 95);
            comboBoxOperationName.Name = "comboBoxOperationName";
            comboBoxOperationName.Size = new Size(236, 29);
            comboBoxOperationName.TabIndex = 24;
            // 
            // labelOperationDate
            // 
            labelOperationDate.AutoSize = true;
            labelOperationDate.Font = new Font("Segoe UI", 11F);
            labelOperationDate.Location = new Point(24, 280);
            labelOperationDate.Name = "labelOperationDate";
            labelOperationDate.Size = new Size(115, 20);
            labelOperationDate.TabIndex = 23;
            labelOperationDate.Text = "Дата операции";
            // 
            // textBoxOperationCustomerID
            // 
            textBoxOperationCustomerID.Font = new Font("Segoe UI", 10F);
            textBoxOperationCustomerID.Location = new Point(24, 252);
            textBoxOperationCustomerID.Name = "textBoxOperationCustomerID";
            textBoxOperationCustomerID.Size = new Size(236, 25);
            textBoxOperationCustomerID.TabIndex = 22;
            // 
            // labelOperationCustomerID
            // 
            labelOperationCustomerID.AutoSize = true;
            labelOperationCustomerID.Font = new Font("Segoe UI", 11F);
            labelOperationCustomerID.Location = new Point(24, 229);
            labelOperationCustomerID.Name = "labelOperationCustomerID";
            labelOperationCustomerID.Size = new Size(83, 20);
            labelOperationCustomerID.TabIndex = 21;
            labelOperationCustomerID.Text = "ID клиента";
            // 
            // textBoxOperationStuffID
            // 
            textBoxOperationStuffID.Font = new Font("Segoe UI", 10F);
            textBoxOperationStuffID.Location = new Point(24, 201);
            textBoxOperationStuffID.Name = "textBoxOperationStuffID";
            textBoxOperationStuffID.Size = new Size(236, 25);
            textBoxOperationStuffID.TabIndex = 20;
            // 
            // labelOperationStuffID
            // 
            labelOperationStuffID.AutoSize = true;
            labelOperationStuffID.Font = new Font("Segoe UI", 11F);
            labelOperationStuffID.Location = new Point(24, 178);
            labelOperationStuffID.Name = "labelOperationStuffID";
            labelOperationStuffID.Size = new Size(107, 20);
            labelOperationStuffID.TabIndex = 19;
            labelOperationStuffID.Text = "ID сотрудника";
            // 
            // textBoxOperationBookID
            // 
            textBoxOperationBookID.Font = new Font("Segoe UI", 10F);
            textBoxOperationBookID.Location = new Point(24, 150);
            textBoxOperationBookID.Name = "textBoxOperationBookID";
            textBoxOperationBookID.Size = new Size(236, 25);
            textBoxOperationBookID.TabIndex = 18;
            // 
            // labelOperationBookInvNumber
            // 
            labelOperationBookInvNumber.AutoSize = true;
            labelOperationBookInvNumber.Font = new Font("Segoe UI", 11F);
            labelOperationBookInvNumber.Location = new Point(24, 127);
            labelOperationBookInvNumber.Name = "labelOperationBookInvNumber";
            labelOperationBookInvNumber.Size = new Size(200, 20);
            labelOperationBookInvNumber.TabIndex = 17;
            labelOperationBookInvNumber.Text = "Инвентарный номер книги";
            // 
            // dateTimePickerOperationDate
            // 
            dateTimePickerOperationDate.Location = new Point(24, 303);
            dateTimePickerOperationDate.Name = "dateTimePickerOperationDate";
            dateTimePickerOperationDate.Size = new Size(236, 29);
            dateTimePickerOperationDate.TabIndex = 15;
            // 
            // buttonOperationFind
            // 
            buttonOperationFind.Location = new Point(24, 410);
            buttonOperationFind.Name = "buttonOperationFind";
            buttonOperationFind.Size = new Size(236, 33);
            buttonOperationFind.TabIndex = 14;
            buttonOperationFind.Text = "Найти";
            buttonOperationFind.UseVisualStyleBackColor = true;
            buttonOperationFind.Click += buttonOperationFind_Click;
            // 
            // labelOperationName
            // 
            labelOperationName.AutoSize = true;
            labelOperationName.Font = new Font("Segoe UI", 11F);
            labelOperationName.Location = new Point(24, 76);
            labelOperationName.Name = "labelOperationName";
            labelOperationName.Size = new Size(80, 20);
            labelOperationName.TabIndex = 2;
            labelOperationName.Text = "Операция";
            // 
            // labelOperationID
            // 
            labelOperationID.AutoSize = true;
            labelOperationID.Font = new Font("Segoe UI", 11F);
            labelOperationID.Location = new Point(24, 25);
            labelOperationID.Name = "labelOperationID";
            labelOperationID.Size = new Size(98, 20);
            labelOperationID.TabIndex = 1;
            labelOperationID.Text = "ID операции";
            // 
            // textBoxOperationID
            // 
            textBoxOperationID.Font = new Font("Segoe UI", 10F);
            textBoxOperationID.Location = new Point(24, 48);
            textBoxOperationID.Name = "textBoxOperationID";
            textBoxOperationID.Size = new Size(236, 25);
            textBoxOperationID.TabIndex = 0;
            // 
            // buttonAddOperation
            // 
            buttonAddOperation.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonAddOperation.Font = new Font("Segoe UI", 10F);
            buttonAddOperation.Location = new Point(8, 461);
            buttonAddOperation.Name = "buttonAddOperation";
            buttonAddOperation.Size = new Size(109, 35);
            buttonAddOperation.TabIndex = 13;
            buttonAddOperation.Text = "Добавить";
            buttonAddOperation.UseVisualStyleBackColor = true;
            buttonAddOperation.Click += buttonAddOperation_Click;
            // 
            // buttonDeleteOperation
            // 
            buttonDeleteOperation.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonDeleteOperation.Font = new Font("Segoe UI", 10F);
            buttonDeleteOperation.Location = new Point(123, 461);
            buttonDeleteOperation.Name = "buttonDeleteOperation";
            buttonDeleteOperation.Size = new Size(109, 35);
            buttonDeleteOperation.TabIndex = 14;
            buttonDeleteOperation.Text = "Удалить";
            buttonDeleteOperation.UseVisualStyleBackColor = true;
            buttonDeleteOperation.Click += buttonDeleteOperation_Click;
            // 
            // dataGridOperations
            // 
            dataGridOperations.AutoGenerateColumns = false;
            dataGridOperations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridOperations.BackgroundColor = Color.Tan;
            dataGridOperations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridOperations.Columns.AddRange(new DataGridViewColumn[] { idDataGridViewTextBoxColumn3, operationNameDataGridViewTextBoxColumn, BookId, stuffIdDataGridViewTextBoxColumn, customerIdDataGridViewTextBoxColumn, dateOperationDataGridViewTextBoxColumn, ActionEditOperation });
            dataGridOperations.DataSource = bookExchangeBindingSource;
            dataGridOperations.Location = new Point(6, 6);
            dataGridOperations.Name = "dataGridOperations";
            dataGridOperations.ReadOnly = true;
            dataGridOperations.Size = new Size(1042, 449);
            dataGridOperations.TabIndex = 12;
            dataGridOperations.CellContentClick += dataGridOperations_CellContentClick;
            // 
            // idDataGridViewTextBoxColumn3
            // 
            idDataGridViewTextBoxColumn3.DataPropertyName = "Id";
            idDataGridViewTextBoxColumn3.HeaderText = "ID";
            idDataGridViewTextBoxColumn3.Name = "idDataGridViewTextBoxColumn3";
            idDataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // operationNameDataGridViewTextBoxColumn
            // 
            operationNameDataGridViewTextBoxColumn.DataPropertyName = "OperationName";
            operationNameDataGridViewTextBoxColumn.HeaderText = "Операция";
            operationNameDataGridViewTextBoxColumn.Name = "operationNameDataGridViewTextBoxColumn";
            operationNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // BookId
            // 
            BookId.DataPropertyName = "BookId";
            BookId.HeaderText = "ID книги";
            BookId.Name = "BookId";
            BookId.ReadOnly = true;
            // 
            // stuffIdDataGridViewTextBoxColumn
            // 
            stuffIdDataGridViewTextBoxColumn.DataPropertyName = "StuffId";
            stuffIdDataGridViewTextBoxColumn.HeaderText = "ID сотрудника";
            stuffIdDataGridViewTextBoxColumn.Name = "stuffIdDataGridViewTextBoxColumn";
            stuffIdDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // customerIdDataGridViewTextBoxColumn
            // 
            customerIdDataGridViewTextBoxColumn.DataPropertyName = "CustomerId";
            customerIdDataGridViewTextBoxColumn.HeaderText = "ID клиента";
            customerIdDataGridViewTextBoxColumn.Name = "customerIdDataGridViewTextBoxColumn";
            customerIdDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // dateOperationDataGridViewTextBoxColumn
            // 
            dateOperationDataGridViewTextBoxColumn.DataPropertyName = "DateOperation";
            dateOperationDataGridViewTextBoxColumn.HeaderText = "Дата";
            dateOperationDataGridViewTextBoxColumn.Name = "dateOperationDataGridViewTextBoxColumn";
            dateOperationDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // ActionEditOperation
            // 
            ActionEditOperation.DataPropertyName = "Id";
            ActionEditOperation.HeaderText = "Редактирование";
            ActionEditOperation.Name = "ActionEditOperation";
            ActionEditOperation.ReadOnly = true;
            ActionEditOperation.Text = "Редактировать";
            ActionEditOperation.UseColumnTextForLinkValue = true;
            // 
            // bookExchangeBindingSource
            // 
            bookExchangeBindingSource.DataSource = typeof(Data.BookExchange);
            // 
            // FormLibrary
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1356, 567);
            Controls.Add(tabControlLibrary);
            Controls.Add(menuStripPanel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MainMenuStrip = menuStripPanel;
            MaximumSize = new Size(1372, 606);
            MinimumSize = new Size(1372, 606);
            Name = "FormLibrary";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Библиотека";
            FormClosing += FormLibrary_FormClosing;
            Load += FormLibrary_Load;
            menuStripPanel.ResumeLayout(false);
            menuStripPanel.PerformLayout();
            tabControlLibrary.ResumeLayout(false);
            tabPageBooks.ResumeLayout(false);
            groupBoxBookFind.ResumeLayout(false);
            groupBoxBookFind.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridBooks).EndInit();
            ((System.ComponentModel.ISupportInitialize)bookBindingSource).EndInit();
            tabPageStuff.ResumeLayout(false);
            groupBoxStuffFind.ResumeLayout(false);
            groupBoxStuffFind.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridStuff).EndInit();
            ((System.ComponentModel.ISupportInitialize)stuffBindingSource).EndInit();
            tabPageCustomers.ResumeLayout(false);
            groupBoxCustomerFind.ResumeLayout(false);
            groupBoxCustomerFind.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridCustomers).EndInit();
            ((System.ComponentModel.ISupportInitialize)customerBindingSource).EndInit();
            tabPageBookExchange.ResumeLayout(false);
            groupBoxOperationFind.ResumeLayout(false);
            groupBoxOperationFind.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridOperations).EndInit();
            ((System.ComponentModel.ISupportInitialize)bookExchangeBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button buttonAddBook;
        private Button buttonDeleteBook;
        private MenuStrip menuStripPanel;
        private ToolStripMenuItem файлToolStripMenuItem;
        private ToolStripMenuItem видToolStripMenuItem;
        private ToolStripMenuItem отчетыToolStripMenuItem;
        private ToolStripMenuItem справкаToolStripMenuItem;
        private TabControl tabControlLibrary;
        private TabPage tabPageBooks;
        private TabPage tabPageStuff;
        private TabPage tabPageCustomers;
        private TabPage tabPageBookExchange;
        private DataGridView dataGridBooks;
        private DataGridView dataGridStuff;
        private Button buttonAddStuff;
        private Button buttonDeleteStuff;
        private Button buttonAddCustomer;
        private Button buttonDeleteCustomer;
        private DataGridView dataGridCustomers;
        private Button buttonAddOperation;
        private Button buttonDeleteOperation;
        private DataGridView dataGridOperations;
        private GroupBox groupBoxBookFind;
        private Label labelBookName;
        private TextBox textBoxBookInvNumber;
        private Label labelBookInvNumber;
        private TextBox textBoxBookName;
        private Button buttonBookFind;
        private GroupBox groupBoxStuffFind;
        private Button buttonStuffFind;
        private TextBox textBoxStuffPhoneNumber;
        private Label labelStuffPhoneNumber;
        private TextBox textBoxStuffJobRole;
        private Label labelStuffJobRole;
        private TextBox textBoxStuffBirthDate;
        private Label labelStuffBirthDate;
        private TextBox textBoxStuffThirdName;
        private Label labelStuffThirdName;
        private TextBox textBoxStuffFirstName;
        private Label labelStuffFirstName;
        private TextBox textBoxStuffSecondName;
        private Label labelStuffSecondName;
        private TextBox textBoxStuffEmail;
        private Label labelStuffEmail;
        private GroupBox groupBoxCustomerFind;
        private TextBox textBoxCustomerEmail;
        private Label labelCustomerEmail;
        private Button buttonCustomerFind;
        private TextBox textBoxCustomerPhoneNumber;
        private Label labelCustomerPhoneNumber;
        private TextBox textBoxCustomerAddress;
        private Label labelCustomerAddress;
        private TextBox textBoxCustomerBirthDate;
        private Label labelCustomerBirthDate;
        private TextBox textBoxCustomerThirdName;
        private Label labelCustomerThirdName;
        private TextBox textBoxCustomerFirstName;
        private Label labelCustomerFirstName;
        private TextBox textBoxCustomerSecondName;
        private Label labelCustomerSecondName;
        private GroupBox groupBoxOperationFind;
        private TextBox textBoxOperationBookID;
        private Label labelOperationDate;
        private Button buttonOperationFind;
        private TextBox textBox2;
        private Label label2;
        private TextBox textBox3;
        private Label label3;
        private TextBox textBox4;
        private Label label4;
        private TextBox textBox5;
        private Label label5;
        private TextBox textBox6;
        private Label label6;
        private TextBox textBox7;
        private Label labelOperationName;
        private Label labelOperationID;
        private TextBox textBoxOperationID;
        private DateTimePicker dateTimePickerOperationDate;
        private Label labelOperationBookInvNumber;
        private TextBox textBoxOperationStuffID;
        private Label labelOperationStuffID;
        private Label labelOperationCustomerID;
        private TextBox textBoxOperationCustomerID;
        private ToolStripMenuItem оПрограммеToolStripMenuItem;
        private BindingSource bookBindingSource;
        private ToolStripMenuItem выходToolStripMenuItem;
        private BindingSource stuffBindingSource;
        private BindingSource customerBindingSource;
        private BindingSource bookExchangeBindingSource;
        private ComboBox comboBoxOperationName;
        private Label labelBookAuthor;
        private TextBox textBoxGenre;
        private Label labelGenre;
        private TextBox textBoxPublicationYear;
        private Label labelPublicationYear;
        private TextBox textBoxBookPublisher;
        private Label labelBookPublisher;
        private TextBox textBoxBookAuthor;
        private DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn invNumberDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn bookNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn bookAuthorDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn bookPublisherDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn publicationYearDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn genreDataGridViewTextBoxColumn;
        private DataGridViewLinkColumn ActionEditBook;
        private DataGridViewTextBoxColumn idDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn secondNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn firstNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn thirdNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn birthDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn jobRoleDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn phoneNumberDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn emailDataGridViewTextBoxColumn;
        private DataGridViewLinkColumn ActionEditStuff;
        private DataGridViewTextBoxColumn idDataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn secondNameDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn firstNameDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn thirdNameDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn birthDateDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn addressDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn phoneNumberDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn emailDataGridViewTextBoxColumn1;
        private DataGridViewLinkColumn ActionEditCustomer;
        private DataGridViewTextBoxColumn bookIdDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn idDataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn operationNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn BookId;
        private DataGridViewTextBoxColumn stuffIdDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn customerIdDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn dateOperationDataGridViewTextBoxColumn;
        private DataGridViewLinkColumn ActionEditOperation;
        private Button buttonStatisticBook;
    }
}
