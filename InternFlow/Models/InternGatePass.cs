
namespace InternFlow.Models
{
    public class InternGatePass : GatePass
    {
        public int InternId { get; set; }

        public InternGatePass(
            int requestId,
            string purpose,
            int internId
        ) : base(requestId, purpose)
        {
            InternId = internId;
        }

        // Implementing the abstract method
        public override string GetPassType()
        {
            return "Intern Gate Pass";
        }
    }
}
