namespace InternFlow.Models
{
    public class InternTask
    {
        public string InternName { get; set; }
        public int TaskId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        public InternTask(
            string internName,
            int taskId,
            string title,
            string description)
        {
            InternName = internName;
            TaskId = taskId;
            Title = title;
            Description = description;
        }

        public virtual string GetTaskDetails()
        {
            return Description;
        }
    }
}
