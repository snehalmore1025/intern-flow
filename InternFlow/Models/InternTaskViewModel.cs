
namespace InternFlow.Models
{
    public class InternTaskViewModel
    {
        public string InternName { get; set; } = "";

        public int TaskId { get; set; }

        public string TaskType { get; set; } = "Development";

        public string Title { get; set; } = "";

        public string Description { get; set; } = "";

        public string SpecificDetail { get; set; } = "";

        public InternTask? TaskResult { get; set; }
    }
}
