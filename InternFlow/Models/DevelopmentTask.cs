namespace InternFlow.Models
{
    public class DevelopmentTask : InternTask
    {
        public string ProgrammingLanguage { get; set; }

        public DevelopmentTask(
            string internName,
            int taskId,
            string title,
            string description,
            string programmingLanguage)
            : base(internName, taskId, title, description)
        {
            ProgrammingLanguage = programmingLanguage;
        }

        public override string GetTaskDetails()
        {
            return Description +
                   " Technology: " + ProgrammingLanguage;
        }
    }
}
