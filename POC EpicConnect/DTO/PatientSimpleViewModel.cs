namespace POC_EpicConnect.DTO
{
    public class PatientSimpleViewModel
    {
        public string PatientId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string DateOfBirth { get; set; }  // ISO string
        public string Gender { get; set; }
        public string PhoneNumber { get; set; }
        public string EmailAddress { get; set; }
        public string StreetAddress { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
        public string MaritalStatus { get; set; }
        public string ManagingOrganization { get; set; }
        public string GeneralPractitioner { get; set; }
    }
}
