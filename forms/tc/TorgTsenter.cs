using anashcr.DB;
using anashcr.forms.tc;
using System;
using System.Linq;
using System.Windows.Forms;

namespace YourProject
{
    public partial class TorgTsentr : Form
    {
        Model2 db = new Model2();

        public TorgTsentr()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            mallDataGridView.DataSource = db.Malls.ToList();

            mallDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            mallDataGridView.MultiSelect = false;
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            TorgTsentrChange form = new TorgTsentrChange();

            if (form.ShowDialog() == DialogResult.OK)
                LoadData();
        }

        private void buttonChange_Click(object sender, EventArgs e)
        {
            if (mallDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Выберите торговый центр!");
                return;
            }

            Mall selectedMall = (Mall)mallDataGridView.CurrentRow.DataBoundItem;

            TorgTsentrChange form = new TorgTsentrChange(selectedMall.ID);

            if (form.ShowDialog() == DialogResult.OK)
                LoadData();
        }

        private void buttonDell_Click(object sender, EventArgs e)
        {
            if (mallDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Сначала выберите строку!");
                return;
            }

            Mall mall = (Mall)mallDataGridView.CurrentRow.DataBoundItem;

            if (MessageBox.Show("Удалить выбранный ТЦ?", "Подтверждение",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                db.Malls.Remove(mall);
                db.SaveChanges();
                LoadData();
            }
        }

        private void buttonRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
