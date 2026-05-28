namespace POC_EpicConnect.Models
{
    public class Patient
    {
        public string ResourceType { get; set; } = "Patient";
        public List<Identifier> Identifier { get; set; } = new List<Identifier>
        {
            new Identifier
            {
                Use = "usual",
                System = "urn:oid:1.2.840.114350.1.13.861.1.7.5.737384.27000",
                Value = "8512"
            },
            new Identifier
            {
                Use = "usual",
                System = "urn:oid:2.16.840.1.113883.4.1",
                Value = "484-76-6669"
            }
        };
        public List<Name> Name { get; set; } = new List<Name>
        {
            new Name
            {
                Use = "official",
                Family = "Patient",
                Given = new List<string>{ "Juhi" },
                Suffix = new List<string>{ "Rohit" }
            }
        };
        public List<Telecom> Telecom { get; set; } = new List<Telecom>
        {
            new Telecom { System = "phone", Value = "336-544-1111", Use = "home" },
            new Telecom { System = "email", Value = "sakikolu.fhir@gmail.com" }
        };
        public string Gender { get; set; } = "female";
        public string BirthDate { get; set; } = "1994-07-20";
        public List<Address> Address { get; set; } = new List<Address>
        {
            new Address
            {
                Use = "home",
                Line = new List<string>{ "100 Milky Way", "Learning Campus" },
                City = "Verona",
                State = "WI",
                PostalCode = "53593",
                Country = "USA"
            }
        };
        public MaritalStatus MaritalStatus { get; set; } = new MaritalStatus { Text = "Single" };
        public List<GeneralPractitioner> GeneralPractitioner { get; set; } = new List<GeneralPractitioner>
        {
            new GeneralPractitioner
            {
                Display = "Amber Hxl, MD",
                Reference = "https://hostname/instance/api/FHIR/R4/Practitioner/e4ZKPXZ0ux4Z80UHywzHyHg3"
            }
        };
        public List<Extension> Extension { get; set; } = new List<Extension>
        {
            new Extension
            {
                Url = "http://open.epic.com/FHIR/R4/StructureDefinition/patient-preferred-provider-language",
                ValueCodeableConcept = new ValueCodeableConcept
                {
                    Coding = new List<Coding>
                    {
                        new Coding { System = "urn:oid:2.16.840.1.113883.6.99", Code = "ja" }
                    },
                    Text = "Japanese"
                }
            },
            new Extension
            {
                Url = "http://open.epic.com/FHIR/R4/StructureDefinition/patient-preferred-provider-sex",
                ValueCode = "female"
            },
            new Extension
            {
                Url = "http://hl7.org/fhir/StructureDefinition/patient-genderIdentity",
                ValueCodeableConcept = new ValueCodeableConcept
                {
                    Coding = new List<Coding>
                    {
                        new Coding
                        {
                            System = "urn:oid:1.2.840.114350.1.13.5325.1.7.10.698084.131.657370.1194",
                            Code = "female"
                        }
                    }
                }
            }
        };
    }

    public class Identifier
    {
        public string Use { get; set; }
        public string System { get; set; }
        public string Value { get; set; }
    }

    public class Name
    {
        public string Use { get; set; }
        public string Family { get; set; }
        public List<string> Given { get; set; }
        public List<string> Suffix { get; set; }
    }

    public class Telecom
    {
        public string System { get; set; }
        public string Value { get; set; }
        public string Use { get; set; }
    }

    public class Address
    {
        public string Use { get; set; }
        public List<string> Line { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PostalCode { get; set; }
        public string Country { get; set; }
    }

    public class MaritalStatus
    {
        public string Text { get; set; }
    }

    public class GeneralPractitioner
    {
        public string Display { get; set; }
        public string Reference { get; set; }
    }

    public class Extension
    {
        public string Url { get; set; }
        public string ValueCode { get; set; }
        public ValueCodeableConcept ValueCodeableConcept { get; set; }
    }

    public class ValueCodeableConcept
    {
        public List<Coding> Coding { get; set; }
        public string Text { get; set; }
    }

    public class Coding
    {
        public string System { get; set; }
        public string Code { get; set; }

        public string Display { get; set; }
    }
}
