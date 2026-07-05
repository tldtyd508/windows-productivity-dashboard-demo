using System.Collections.Generic;

namespace ProductivityDashboard
{
    public class TaskStore
    {
        private readonly List<TaskItem> _items = new List<TaskItem>();

        public IList<TaskItem> Items
        {
            get { return _items.AsReadOnly(); }
        }

        public int Count
        {
            get { return _items.Count; }
        }

        public int DoneCount
        {
            get
            {
                var count = 0;
                foreach (var item in _items)
                {
                    if (item.IsDone) count++;
                }
                return count;
            }
        }

        public int OpenCount
        {
            get { return Count - DoneCount; }
        }

        public void Add(string title, string priority)
        {
            _items.Add(new TaskItem(title, priority));
        }

        public void MarkDone(int index)
        {
            if (index < 0 || index >= _items.Count) return;
            _items[index].MarkDone();
        }
    }
}
