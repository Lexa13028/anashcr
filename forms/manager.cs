using anashcr.DB;
using anashcr.forms.tc;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using YourProject;

namespace anashcr
{
    public partial class manager: Form
    {
        private Worker currentUser;
        public manager(Worker user)
        {
            InitializeComponent();
            currentUser = user;
            loadWorkerFio();

        }

        private void loadWorkerFio()
        {
            labelname.Text = $"{currentUser.Second_Name} {currentUser.First_Name} {currentUser.Middle_Name}";
            labelrole.Text = $"{currentUser.Role}";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            TorgTsentr f = new TorgTsentr();
            f.Show();
            this.Close();
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            authorization f = new authorization();
            f.Show();
            this.Close();
        }
    }
}
