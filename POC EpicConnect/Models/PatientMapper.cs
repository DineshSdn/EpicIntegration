//using POC_EpicConnect.DTO;

//namespace POC_EpicConnect.Models
//{
//    public static class PatientMapper
//    {
//        public static PatientRequest ToRequest(PatientInputModel input)
//        {
//            return new PatientRequest
//            {
//                Name = new List<Name>
//                {
//                    new Name
//                    {
//                        Use = "usual",
//                        Family = input.FamilyName,
//                        Given = new List<string> { input.GivenName }
//                    }
//                },
//                Telecom = new List<Telecom>
//                {
//                    new Telecom { System = "phone", Value = input.Phone, Use = "home" },
//                    new Telecom { System = "email", Value = input.Email }
//                },
//                Gender = input.Gender,
//                BirthDate = input.BirthDate,
//                MaritalStatus = new MaritalStatus
//                {
//                    Text = input.MaritalStatus
//                }
//            };
//        }
//    }
//}
