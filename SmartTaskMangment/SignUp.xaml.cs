using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace SmartTaskMangment
{
    /// <summary>
    /// Interaction logic for SignUp.xaml
    /// </summary>
    public partial class SignUp : Window
    {
        public SignUp()
        {
            InitializeComponent();
        }

        private void signUpButton_Click(object sender, RoutedEventArgs e)
        {
            if (!EmailBox.Text.Contains("@") || !EmailBox.Text.Contains("."))
            {
                MessageBox.Show("Email must contain @ and .");
                return;
            }
            if (string.IsNullOrEmpty(EmailBox.Text))

            {
                MessageBox.Show("Please input the Email ");
                return;
            }
            if (string.IsNullOrEmpty(Phone.Text))

            {
                MessageBox.Show("Please input your Phone ");
                return;
            }
            if (Phone.Text.Length != 10 || !Phone.Text.StartsWith("07")  || !Phone.Text.All(char.IsDigit))
            {
                MessageBox.Show("invalid Phone");
                return;

            }
            if (string.IsNullOrEmpty(passwordBox.Password)  )

            {
                MessageBox.Show("Please input your password ");
                return;
            }
            if (string.IsNullOrEmpty(confirmeBox.Password))

            {
                MessageBox.Show("Please input your password ");
                return;
            }
            if (passwordBox.Password != confirmeBox.Password)
            {
                MessageBox.Show("Passwords are not the same");
                return;
            }


            try
            {
                using (SqlConnection conn = new SqlConnection(Config.ConnectionString))
                {
                    conn.Open();

                    string q = "INSERT INTO Users (Email, PasswordHash,Phone) " +
                               "VALUES (@Email, @PasswordHash,@Phone); " +
                               "SELECT SCOPE_IDENTITY();";
                    using (SqlCommand cmd = new SqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", EmailBox.Text);
                        cmd.Parameters.AddWithValue("@PasswordHash", passwordBox.Password);
                        cmd.Parameters.AddWithValue("@Phone", Phone.Text);

                        int userID = Convert.ToInt32(cmd.ExecuteScalar());

                        MessageBox.Show("Sign up Successfully!");
                        Home homeWindow = new Home(userID);
                        homeWindow.Show();
                        this.Close();


                    }  }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }




        }
    }
    }
