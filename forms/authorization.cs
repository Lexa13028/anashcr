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
    public partial class authorization: Form
    {
        public authorization()
        {
            InitializeComponent();
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string login = textBoxLogin.Text;
            string password = textBoxPassword.Text;

            using (var db = new Model2())
            {
                var user = db.Workers
                    .FirstOrDefault(w => w.Login == login && w.Password == password);
                if (user != null)
                {
                    MessageBox.Show("Вход выполнен!");
                    MessageBox.Show("Роль пользователя: " + user.Role);
                    if (user.Role == "Администратор")
                    {
                        administrator f = new administrator(user);
                        f.Show();
                        this.Hide();
                    }
                    else if (user.Role == "Менеджер А" || user.Role == "Менеджер С")
                    {
                        manager f = new manager(user);
                        f.Show();
                        this.Hide();
                    }
                    else if (user.Role == "Удалён")
                    {
                        MessageBox.Show("Доступ заблокирован!");
                    }
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль!");
                }
               
            }
        }
    }
}
