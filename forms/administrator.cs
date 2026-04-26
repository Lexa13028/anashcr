using anashcr.DB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace anashcr
{
    public partial class administrator: Form
    {
        private Worker currentUser;
        public administrator(Worker user)
        {
            InitializeComponent();
            currentUser = user;
            loadWorkerFio();
        }
        
        

        private void loadWorkerFio()
        {
            labelname.Text = $"{currentUser.Second_Name} {currentUser.First_Name} {currentUser.Middle_Name}";
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            tenants f = new tenants();
            f.Show();
            this.Hide();
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            authorization f = new authorization();
            f.Show();
            this.Close();
        }
    }
}
