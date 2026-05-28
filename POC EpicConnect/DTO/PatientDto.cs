namespace POC_EpicConnect.DTO
{
    public class PatientDto
    {
        public string Id { get; set; }
        public bool Active { get; set; }
        public string Gender { get; set; }
        public string BirthDate { get; set; }
        public bool? DeceasedBoolean { get; set; }
        public string MaritalStatus { get; set; }

        public List<IdentifierDto> Identifiers { get; set; }
        public List<NameDto> Names { get; set; }
        public List<TelecomDto> Telecoms { get; set; }
    }

    public class IdentifierDto
    {
        public string Use { get; set; }
        public string System { get; set; }
        public string Value { get; set; }
        public string TypeText { get; set; }
    }

    public class NameDto
    {
        public string Use { get; set; }
        public string Text { get; set; }
        public string Family { get; set; }
        public List<string> Given { get; set; }
    }

    public class TelecomDto
    {
        public string System { get; set; }
        public string Value { get; set; }
        public string Use { get; set; }
        public int? Rank { get; set; }
    }

}
