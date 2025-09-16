using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VaultyX
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text;
            string pass = txtPass.Text;

            if (Accesso.VerificaAccesso(user, pass))
            {
                MessageBox.Show("Accesso Riuscito!");
                this.Hide();
                // Form2 form2 = new Form2();
                // form2.Show();
            }
            else
            {
                MessageBox.Show("Accesso Negato!");
                txtUser.Clear();
                txtPass.Clear();
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text;
            string pass = txtPass.Text;

            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Username e Password non possono essere vuoti!");
                return;
            }

            if (Accesso.RegistraUtente(user, pass))
            {
                MessageBox.Show("Registrazione Riuscita!");
            }
            else
            {
                MessageBox.Show("Utente già esistente!");
            }
        }
    }
}
