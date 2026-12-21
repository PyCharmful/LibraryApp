using LibraryWinFormsApp.Data;
using Microsoft.EntityFrameworkCore;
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
    public partial class FormAddStuff : Form
    {
        private LibraryContext _context;
        public FormAddStuff(LibraryContext context)
        {
            InitializeComponent();
            _context = context;
        }

        private void buttonCancelAddStuff_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormAddStuff_Load(object sender, EventArgs e)
        {

        }

        private void buttonConfirmAddStuff_Click(object sender, EventArgs e)
        {
            if (textBoxStuffSecondName.Text.Trim() == string.Empty || textBoxStuffFirstName.Text.Trim() == string.Empty || textBoxStuffThirdName.Text.Trim() == string.Empty ||
                textBoxStuffBirthDate.Text.Trim() == string.Empty || textBoxStuffJobRole.Text.Trim() == string.Empty || textBoxStuffPhoneNumber.Text.Trim() == string.Empty ||
                textBoxStuffEmail.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Введите все данные");
                return;
            }
            try 
            {
                var stuff = new Stuff
                {
                    SecondName = textBoxStuffSecondName.Text.Trim(),
                    FirstName = textBoxStuffFirstName.Text.Trim(),
                    ThirdName = textBoxStuffThirdName.Text.Trim(),
                    BirthDate = DateOnly.FromDateTime(Convert.ToDateTime(textBoxStuffBirthDate.Text.Trim())),
                    JobRole = textBoxStuffJobRole.Text.Trim(),
                    PhoneNumber = textBoxStuffPhoneNumber.Text.Trim(),
                    Email = textBoxStuffEmail.Text.Trim()
                };
                _context.Stuff.Add(stuff);
                _context.SaveChanges();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetType().ToString() + "\n" + "Некорректный ввод данных");
            }
            
        }
        ~FormAddStuff()
        {
            _context.Dispose();
        }
    }
}
