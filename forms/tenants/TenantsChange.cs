using anashcr.DB;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;

namespace anashcr.forms
{
    public partial class TenantsChange : Form
    {
        private Tenant tenantToEdit;
        private Model2 db;

        public TenantsChange(int tenantID)
        {
            InitializeComponent();

            db = new Model2();
            tenantToEdit = db.Tenants.Find(tenantID);

            if (tenantToEdit == null)
            {
                MessageBox.Show("Арендатор не найден!");
                this.Close();
                return;
            }

            adressTextBox.Text = tenantToEdit.Adress;
            nameTextBox.Text = tenantToEdit.Name;
            phoneTextBox.Text = tenantToEdit.Phone;
        }

        private void ButtonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(adressTextBox.Text) ||
                string.IsNullOrWhiteSpace(nameTextBox.Text) ||
                string.IsNullOrWhiteSpace(phoneTextBox.Text))
            {
                MessageBox.Show("Все поля обязательны!");
                return;
            }

            if (!phoneTextBox.Text.All(char.IsDigit))
            {
                MessageBox.Show("Телефон должен содержать только цифры!");
                return;
            }

            tenantToEdit.Adress = adressTextBox.Text;
            tenantToEdit.Name = nameTextBox.Text;
            tenantToEdit.Phone = phoneTextBox.Text;

            try
            {
                db.Entry(tenantToEdit).State = EntityState.Modified;
                db.SaveChanges();

                MessageBox.Show("Данные успешно изменены!");


                tenants.DB.Dispose();
                tenants.DB = new Model2();


                foreach (Form f in Application.OpenForms)
                {
                    if (f is tenants main)
                    {
                        main.RefreshGrid();
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }


        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            db.Dispose();
            base.OnFormClosed(e);
        }

        private void buttonBack_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
