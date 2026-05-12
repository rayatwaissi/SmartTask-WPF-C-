using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace SmartTaskMangment
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();


        }
      

       
        private void SignUpButton_Click(object sender, RoutedEventArgs e)
        {
            SignUp signup = new SignUp();
            signup.Show();

        }
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(EmailBox.Text))

            {
                MessageBox.Show("Please input the Email ");
                return;
            }
            if (string.IsNullOrEmpty(PasswordBox.Password))

            {
                MessageBox.Show("Please input your password ");
                return;
            }



            try
            {
                using (SqlConnection conn = new SqlConnection(Config.ConnectionString))
                {
                    conn.Open();

                    string q = "SELECT UserID FROM Users WHERE Email = @Email AND PasswordHash = @PasswordHash" ;
                    using (SqlCommand cmd = new SqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", EmailBox.Text);
                        cmd.Parameters.AddWithValue("@PasswordHash", PasswordBox.Password);
                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            int _userID = Convert.ToInt32(result);
                            Home home = new Home(_userID);
                            home.Show();
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Invalid email or password");
                        }





                    }



                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }










        }
        private void ChangeStatus_Click(object sender, RoutedEventArgs e)
        {

        }

    }
}
