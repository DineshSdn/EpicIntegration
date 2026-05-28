namespace POC_EpicConnect.DTO
{
    public class ConditionDto
    {
        public string ConditionId { get; set; }
        public string ClinicalStatus { get; set; }
        public string VerificationStatus { get; set; }
        public string Code { get; set; }
        public string OnsetDate { get; set; }
        public string Severity { get; set; }
        public string Note { get; set; }

        // Optional but useful
        public string SubjectId { get; set; }
    }
}
