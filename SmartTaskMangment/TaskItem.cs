using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SmartTaskMangment
{
    public class TaskItem
    {
       public static int count = 1;
        public int Taskid {  get; set; }
        public string Title {  get; set; }
        public string Description {  get; set; }
        public DateTime Deadline {  get; set; }
        public string status { get; set; } = "pending";
        public TaskItem ( string title ,string description , DateTime deadline)
        {


            Taskid = count;
            count++;
            Title = title;
            Description=description;
            Deadline=deadline;


        }
        
    }
}
