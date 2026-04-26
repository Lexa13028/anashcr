using anashcr.DB;
using System;
using System.Linq;
using System.Windows.Forms;
using YourProject;

namespace anashcr.forms.tc
{
    public partial class TorgTsentrChange : Form
    {
        private int _mallId;


        public TorgTsentrChange()
        {
            InitializeComponent();
            _mallId = 0;
        }


        public TorgTsentrChange(int id)
        {
            InitializeComponent();
            _mallId = id;
        }

        private void TorgTsentrChange_Load(object sender, EventArgs e)
        {
            if (_mallId == 0) return; 

            using (Model2 db = new Model2())
            {
                var mall = db.Malls.FirstOrDefault(m => m.ID == _mallId);

                if (mall == null)
                {
                    MessageBox.Show("ТЦ не найден");
                    Close();
                    return;
                }

                nameTextBox.Text = mall.Name;
                townTextBox.Text = mall.Town;
                statusTextBox.Text = mall.Status;
                floorTextBox.Text = mall.Floor.ToString();
                amount_PTextBox.Text = mall.Amount_P.ToString();
                coeff_costTextBox.Text = mall.Coeff_cost.ToString();
                costTextBox.Text = mall.Cost.ToString();
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(nameTextBox.Text) ||
                string.IsNullOrWhiteSpace(townTextBox.Text) ||
                string.IsNullOrWhiteSpace(statusTextBox.Text))
            {
                MessageBox.Show("Заполните текстовые поля");
                return;
            }

            if (!int.TryParse(floorTextBox.Text, out int floor))
            {
                MessageBox.Show("Этаж — должен быть числом");
                return;
            }

            if (!int.TryParse(amount_PTextBox.Text, out int amount))
            {
                MessageBox.Show("Количество — должно быть числом");
                return;
            }

            if (!double.TryParse(coeff_costTextBox.Text.Replace('.', ','), out double coeff))
            {
                MessageBox.Show("Коэффициент — должен быть числом");
                return;
            }

            if (!decimal.TryParse(costTextBox.Text.Replace('.', ','), out decimal cost))
            {
                MessageBox.Show("Стоимость — должна быть числом");
                return;
            }

            try
            {
                using (Model2 db = new Model2())
                {
                    Mall mall;


                    if (_mallId != 0)
                    {
                        mall = db.Malls.FirstOrDefault(m => m.ID == _mallId);

                        if (mall == null)
                        {
                            MessageBox.Show("ТЦ не найден в БД");
                            return;
                        }
                    }

                    else
                    {
                        mall = new Mall();
                        db.Malls.Add(mall);
                    }

                    mall.Name = nameTextBox.Text;
                    mall.Town = townTextBox.Text;
                    mall.Status = statusTextBox.Text;
                    mall.Floor = floor;
                    mall.Amount_P = amount;
                    mall.Coeff_cost = coeff;
                    mall.Cost = cost;

                    db.SaveChanges();
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void buttonback_Click(object sender, EventArgs e)
        {
            TorgTsentr f = new TorgTsentr();
            f.Show();
            this.Close();
        }
    }
}
