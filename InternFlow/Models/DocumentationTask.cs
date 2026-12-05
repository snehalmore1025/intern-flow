namespace InternFlow.Models
{
    public class DocumentationTask : InternTask
    {
        public string DocumentType { get; set; }

        public DocumentationTask(
            string internName,
            int taskId,
            string title,
            string description,
            string documentType)
            : base(internName, taskId, title, description)
        {
            DocumentType = documentType;
        }

        public override string GetTaskDetails()
        {
            return Description +
                   " Document Type: " + DocumentType;
        }
    }
}
