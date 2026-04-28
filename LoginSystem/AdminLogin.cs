using MySql.Data.MySqlClient;
using Org.BouncyCastle.Pqc.Crypto.Lms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LoginSystem
{
    public partial class AdminLogin : Form
    {
        private object txtPassword;
        private object txtAdmninPass;

        public AdminLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string connStr = "server=localhost;user id=root;password=;database=hotel_system;";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                try
                {
                    conn.Open();


                    string query = "SELECT * FROM users WHERE email=@em AND password=@pw AND role='admin'";
                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@em", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@pw", txtAdminPass.Text);

                    MySqlDataReader reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        MessageBox.Show("Admin Login Successful!");
                        
                        GuestForm guest = new GuestForm();
                        guest.Show();
                        this.Close(); // para magsara admin form

                        
                    }
                    else
                    {
                        MessageBox.Show("Invalid Admin Account");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}
