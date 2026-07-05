using System;

namespace ProductivityDashboard
{
    public class TaskItem
    {
        public TaskItem(string title, string priority)
        {
            Title = title;
            Priority = priority;
            CreatedAt = DateTime.Now;
        }

        public string Title { get; private set; }
        public string Priority { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public bool IsDone { get; private set; }

        public void MarkDone()
        {
            IsDone = true;
        }
    }
}
