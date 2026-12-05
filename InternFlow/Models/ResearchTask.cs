namespace InternFlow.Models
{
    public class ResearchTask : InternTask
    {
        public string ResearchTopic { get; set; }

        public ResearchTask(
            string internName,
            int taskId,
            string title,
            string description,
            string researchTopic)
            : base(internName, taskId, title, description)
        {
            ResearchTopic = researchTopic;
        }

        public override string GetTaskDetails()
        {
            return Description +
                   " Research Topic: " + ResearchTopic;
        }
    }
}
