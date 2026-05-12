using SmartTaskMangment;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace SmartTaskMangment
{
    public partial class Home : Window
    {
        private int _userID;
        private int _taskid;

        public Home(int userID)
        {
            InitializeComponent();
            _userID = userID;

        }




        private void ViewTask_Click(object sender, RoutedEventArgs e)
        {



            if (AddTaskElement.Visibility == Visibility.Visible)
            {
                AddTaskElement.Visibility = Visibility.Collapsed;


            }


            if (AddTask.Visibility == Visibility.Collapsed)
            {
                AddTask.Visibility = Visibility.Visible;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(Config.ConnectionString))
                {
                    conn.Open();

                    string q = "select * from Tasks where UserID =@Userid ";
                    using (SqlCommand cmd = new SqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@Userid", _userID);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);//لما يكون سيليكت  وبترجع اكثر من قيمة 
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        TasksGrid.ItemsSource = dt.DefaultView;


                    }



                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }





        }



        private void AddTaskButton_Click(object sender, RoutedEventArgs e)
        {
            if (AddTask.Visibility == Visibility.Visible)
            {
                AddTask.Visibility = Visibility.Collapsed;
            }


            if (AddTaskElement.Visibility == Visibility.Collapsed)
            {
                AddTaskElement.Visibility = Visibility.Visible;


            }

        }

        private void SubmitButton_Click(object sender, RoutedEventArgs e)
        {



            if (!Deadline.SelectedDate.HasValue)
            {
                MessageBox.Show("Please select the deadline");

                return;
            }
            if (Deadline.SelectedDate < DateTime.Today)
            {
                MessageBox.Show("the deadline in the past ,try again");
                return;
            }

            if (string.IsNullOrEmpty(Title.Text))

            {
                MessageBox.Show("Please input the title ");
                return;
            }
            string t = Title.Text; ;
            string d = Description.Text;
            DateTime deadline = Deadline.SelectedDate.Value;

            try
            {
                using (SqlConnection conn = new SqlConnection(Config.ConnectionString))
                {
                    conn.Open();

                    string q = "INSERT INTO Tasks(Title ,Description ,Deadline,UserID) VALUES (@Title ,@Description,@Deadline,@UserID)";
                    using (SqlCommand cmd = new SqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@Title", t);
                        cmd.Parameters.AddWithValue("@Description", d);
                        cmd.Parameters.AddWithValue("@Deadline", deadline);
                        cmd.Parameters.AddWithValue("@UserID", _userID);
                        int row = cmd.ExecuteNonQuery();
                        if (row > 0)
                        {
                            MessageBox.Show("Task added Successfully ");
                        }
                        else
                            MessageBox.Show("Task is not  added ");


                    }



                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            Title.Clear();


            Description.Clear();
            Deadline.SelectedDate = null;
            AddTaskElement.Visibility = Visibility.Collapsed;

        }

        private void EditeButton_Click(object sender, RoutedEventArgs e)
        {
            AddTask.Visibility = Visibility.Collapsed;  

            Button btn = (Button)sender;
            DataRowView row = (DataRowView)btn.DataContext;
            int taskID = (int)row["TaskID"];
            _taskid = taskID;
            if (EditTaskElement.Visibility==Visibility.Collapsed)

            {
                EditTaskElement.Visibility = Visibility.Visible;    
            }

            EditTitle.Text = row["Title"].ToString();
            EditDescription.Text = row["Description"].ToString();

            EditDeadline.SelectedDate = Convert.ToDateTime(row["Deadline"]);
           



          



        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)

        {
            try
            {
                using (SqlConnection conn = new SqlConnection(Config.ConnectionString))
                {
                    conn.Open();

                    string q = "UPDATE Tasks SET Title=@Title, Description=@Description, Deadline=@Deadline WHERE TaskID=@TaskID";
                    using (SqlCommand cmd = new SqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@TaskID", _taskid);
                        cmd.Parameters.AddWithValue("@Title", EditTitle.Text);
                        cmd.Parameters.AddWithValue("@Description", EditDescription.Text);
                        cmd.Parameters.AddWithValue("@Deadline", EditDeadline.SelectedDate.Value);

                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Task updated successfully!");
                            EditTaskElement.Visibility = Visibility.Collapsed;

                            ViewTask_Click(null, null);

                        }
                    }



                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }



        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            Button btn =(Button) sender;//تحديد البوتون الي  حدده اليوزر 
            DataRowView row = (DataRowView)btn.DataContext;//تحديد الصف كامل الي تم تحديده
            int taskId = (int)row["TaskID"];//تحديد الاي دي تاع التاسك 

            try
            {
                using (SqlConnection conn = new SqlConnection(Config.ConnectionString))
                {
                    conn.Open();

                    string q = "DELETE FROM Tasks WHERE TaskID = @TaskID";
                    using (SqlCommand cmd = new SqlCommand(q, conn))
                    {

                        cmd.Parameters.AddWithValue("@TaskID", taskId);
                        int result = cmd.ExecuteNonQuery();//لما يكون ديليت او انسيرت 
                        if (result > 0)// عدد الصفوف الي تاثرت
                        {
                            MessageBox.Show("Task deleted successfully!");
                            ViewTask_Click(null, null); // تحديث الجدول
                        }

                    }



                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}

