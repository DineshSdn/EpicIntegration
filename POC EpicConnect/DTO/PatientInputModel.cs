namespace POC_EpicConnect.DTO
{
    public class PatientInputModel
    {
        public string FamilyName { get; set; }
        public string GivenName { get; set; }

        public string Phone { get; set; }
        public string Email { get; set; } 

        public string Gender { get; set; }
        public string BirthDate { get; set; } 

        public string MaritalStatus { get; set; }
    }
}
