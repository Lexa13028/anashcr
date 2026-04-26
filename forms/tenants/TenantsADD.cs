using anashcr.DB;
using System;
using System.Data.Entity;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace anashcr.forms
{
    public partial class TenantsADD : Form
    {
        private Model2 DB = new Model2(); 

        public TenantsADD()
        {
            InitializeComponent();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(adressTextBox.Text) ||
                string.IsNullOrWhiteSpace(nameTextBox.Text) ||
                string.IsNullOrWhiteSpace(phoneTextBox.Text))
            {
                MessageBox.Show("Все поля обязательны!");
                return;
            }


            string phone = phoneTextBox.Text;
            if (!phone.All(char.IsDigit))
            {
                MessageBox.Show("Телефон должен содержать только цифры!");
                return;
            }

           
            Tenant newTenant = new Tenant
            {
                ID = GetNewCustomerId(),
                Adress = adressTextBox.Text, 
                Name = nameTextBox.Text,
                Phone = phone
            };


            try
            {
                DB.Tenants.Add(newTenant);
                DB.SaveChanges(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении: " + ex.Message);
                return;
            }

            MessageBox.Show("Данные успешно добавлены!");


            adressTextBox.Clear();
            nameTextBox.Clear();
            phoneTextBox.Clear();
        }

        private int GetNewCustomerId()
        {
            if (!DB.Tenants.Any())
                return 1;
            return DB.Tenants.Max(c => c.ID) + 1;
        }


        tenants f = new tenants();
        private void buttonback_Click(object sender, EventArgs e)
        {
            tenants f = new tenants();
            f.Show();
            this.Close();
        }
    }
}
