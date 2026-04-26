using anashcr.DB;
using anashcr.forms;
using System;
using System.ComponentModel;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;

namespace anashcr
{
    public partial class tenants : Form
    {
        public static Model2 DB = new Model2();

        public tenants()
        {
            InitializeComponent();
        }

        public void RefreshGrid()
        {
            tenantDataGridView.DataSource = DB.Tenants.ToList();
        }

        private void tenants_Load(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        protected override void OnActivated(EventArgs e)
        {
            RefreshGrid();
            base.OnActivated(e);
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            TenantsADD f = new TenantsADD();
            f.Show();
        }

        private void buttonChange_Click(object sender, EventArgs e)
        {
            if (tenantDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Выберите строку для изменения!");
                return;
            }

            int tenantID = Convert.ToInt32(tenantDataGridView.CurrentRow.Cells[0].Value);

            TenantsChange f = new TenantsChange(tenantID);
            f.Show();
        }

        private void buttonDell_Click(object sender, EventArgs e)
        {
            if (tenantDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Выберите строку для удаления!");
                return;
            }

            int ID = (int)tenantDataGridView.CurrentRow.Cells[0].Value;
            Tenant currentTenant = DB.Tenants.Find(ID);

            if (currentTenant == null)
            {
                MessageBox.Show("Объект не найден!");
                return;
            }

            DialogResult res = MessageBox.Show(
                $@"Удалить арендатора с ID = {currentTenant.ID}?",
                "Удаление",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (res == DialogResult.Yes)
            {
                try
                {
                    DB.Tenants.Remove(currentTenant);
                    DB.SaveChanges();

                    MessageBox.Show("Арендатор удалён!");
                    RefreshGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при удалении: " + ex.Message);
                }
            }
        }
    }
}
