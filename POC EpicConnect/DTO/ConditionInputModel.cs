namespace POC_EpicConnect.DTO
{
    public class ConditionInputModel
    {
        public string ClinicalStatus { get; set; } = "active";
        public string VerificationStatus { get; set; } = "provisional";
        public string AssertedDate { get; set; } = "1998-01-10";

        // Category Info
        public string CategoryText { get; set; } = "Problem List Item";

        // Code Info
        public string ConditionText { get; set; } = "Pneumonia";

        // Severity
        public string Severity { get; set; } = "High";

        // Patient Info
        public string PatientId { get; set; } = "eVS5LMY50-DGoWg4t55pfGQ3";
        public string PatientName { get; set; } = "MyChart Teddy";

        // Notes
        public string Note { get; set; } = "This is the text of the note.";
    }
}
