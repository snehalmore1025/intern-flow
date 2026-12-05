
namespace InternFlow.Models
{
    // Abstract class
    public abstract class GatePass
    {
        // Common properties
        public int RequestId { get; set; }

        public string Purpose { get; set; } = string.Empty;

        public DateTime RequestDate { get; set; }

        // Constructor
        protected GatePass(int requestId, string purpose)
        {
            RequestId = requestId;
            Purpose = purpose;
            RequestDate = DateTime.Today;
        }

        // Abstract method
        // Derived classes must provide their own implementation.
        public abstract string GetPassType();

        // Normal method with implementation
        public string GetRequestSummary()
        {
            return $"Request ID: {RequestId}\n" +
                   $"Purpose: {Purpose}\n" +
                   $"Pass Type: {GetPassType()}\n" +
                   $"Request Date: {RequestDate:d}";
        }
    }
}
