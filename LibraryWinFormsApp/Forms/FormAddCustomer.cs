using LibraryWinFormsApp.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryWinFormsApp
{
    public partial class FormAddCustomer : Form
    {
        private LibraryContext _context;
        public FormAddCustomer(LibraryContext context)
        {
            InitializeComponent();
            _context = context;
        }

        private void buttonCancelAddCustomer_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormAddCustomer_Load(object sender, EventArgs e)
        {

        }

        private void buttonConfirmAddCustomer_Click(object sender, EventArgs e)
        {
            if (textBoxCustomerSecondName.Text.Trim() == string.Empty || textBoxCustomerFirstName.Text.Trim() == string.Empty || textBoxCustomerThirdName.Text.Trim() == string.Empty ||
                textBoxCustomerBirthDate.Text.Trim() == string.Empty || textBoxCustomerAddress.Text.Trim() == string.Empty || textBoxCustomerPhoneNumber.Text.Trim() == string.Empty ||
                textBoxCustomerEmail.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Введите все данные");
                return;
            }
            try
            {
                var customer = new Customer
                {
                    SecondName = textBoxCustomerSecondName.Text.Trim(),
                    FirstName = textBoxCustomerFirstName.Text.Trim(),
                    ThirdName = textBoxCustomerThirdName.Text.Trim(),
                    BirthDate = Convert.ToDateTime(textBoxCustomerBirthDate.Text.Trim()),
                    Address = textBoxCustomerAddress.Text.Trim(),
                    PhoneNumber = textBoxCustomerPhoneNumber.Text.Trim(),
                    Email = textBoxCustomerEmail.Text.Trim()
                };
                _context.Customers.Add(customer);
                _context.SaveChanges();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetType().ToString() + "\n" + "Некорректный ввод данных");
            }
            
        }
        ~FormAddCustomer()
        {
            _context.Dispose();
        }
    }
}
