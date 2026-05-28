using Newtonsoft.Json.Linq;
using POC_EpicConnect.DTO;
using POC_EpicConnect.Models;
using System;

namespace POC_EpicConnect.Mappers
{
    public static class PatientMapper
    {
        public static Patient MapToFhirPatient(PatientRegistrationDto dto)
        {
            var random = new Random();
            return new Patient
            {
                ResourceType = "Patient",
                Identifier = new List<Identifier>
            {
                new Identifier
                {
                    Use = "usual",
                    System = "urn:oid:1.2.840.114350.1.13.861.1.7.5.737384.27000",
                    Value = random.Next(1000, 9999).ToString() // default MRN
                },
                new Identifier
                {
                    Use = "usual",
                    System = "urn:oid:2.16.840.1.113883.4.1",
                    Value = "484-76-"+random.Next(1000, 9999).ToString() // default Insurance ID
                }
            },
                Name = new List<Name>
            {
                new Name
                {
                    Use = "official",
                    Family = dto.LastName,                     // Default
                    Given = new List<string> { dto.FirstName },    // Default
                    Suffix = new List<string> { "" } 
                }
            },
                Telecom = new List<Telecom>
            {
                new Telecom { System = "phone", Value = dto.PhoneNumber, Use = "home" },
                new Telecom { System = "email", Value = dto.EmailAddress }
            },
                Gender = dto.Gender?.ToLower(),
                BirthDate = dto.DateOfBirth.ToString("yyyy-MM-dd"),
                Address = new List<Address>
            {
                new Address
                {
                    Use = "home",
                    Line = new List<string> { dto.StreetAddress },
                    City = dto.City,
                    State = dto.State,
                    PostalCode = dto.ZipCode,
                    Country = "USA"
                }
            },
                MaritalStatus = new MaritalStatus { Text = "Single" },
                GeneralPractitioner = new List<GeneralPractitioner>
            {
                new GeneralPractitioner
                {
                    Display = "Amber Hxl, MD",
                    Reference = "https://hostname/instance/api/FHIR/R4/Practitioner/e4ZKPXZ0ux4Z80UHywzHyHg3"
                }
            },
                Extension = new List<Extension>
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
                }
            }
            };
        }
    }

}
