using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using System.Windows.Shapes;

namespace SmartTaskMangment
{
    /// <summary>
    /// Interaction logic for ViewTask.xaml
    /// </summary>
    public partial class ViewTask : Window
    {
        public ObservableCollection<TaskItem> tasksReference { get; set; }

        public ViewTask(ObservableCollection<TaskItem> tasks)
        {
            InitializeComponent();
            tasksReference = tasks;

            // ربط مع DataGrid أو ListBox

            MyDataGrid.ItemsSource = tasksReference;
        }
    }
}
