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
        labelReport = new Label();
        comboBoxReport = new ComboBox();
        buttonCreateReport = new Button();
        labelStatus = new Label();
        SuspendLayout();
        // 
        // labelReport
        // 
        labelReport.AutoSize = true;
        labelReport.Font = new Font("Segoe UI", 10F);
        labelReport.Location = new Point(24, 22);
        labelReport.Name = "labelReport";
        labelReport.Size = new Size(112, 19);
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
        comboBoxReport.SelectedIndex = 0;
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
        labelStatus.Size = new Size(145, 15);
        labelStatus.TabIndex = 3;
        labelStatus.Text = "Отчёт ещё не сформирован.";
        // 
        // FormReport
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(492, 185);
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
        ResumeLayout(false);
        PerformLayout();
    }
}
