using anashcr.DB;
using System;
using System.Linq;
using System.Windows.Forms;

namespace anashcr.forms.tc
{
    public partial class TorgtsentADD : Form
    {
        private Model2 DB = new Model2();

        public TorgtsentADD()
        {
            InitializeComponent();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            Mall newMall = new Mall
            {
                Name = nameTextBox.Text,
                Town = townTextBox.Text,
                Status = statusTextBox.Text,
                Floor = int.Parse(floorTextBox.Text),
                Amount_P = int.Parse(amount_PTextBox.Text),
                Coeff_cost = double.Parse(coeff_costTextBox.Text),
                Cost = decimal.Parse(costTextBox.Text)
            };

            DB.Malls.Add(newMall);
            DB.SaveChanges();

            MessageBox.Show("Торговый центр успешно добавлен!");

            this.Close();
        }
    }
}
