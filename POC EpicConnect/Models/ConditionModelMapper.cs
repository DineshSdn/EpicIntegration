//using POC_EpicConnect.DTO;
//using POC_EpicConnect.Models;
//using System.Collections.Generic;

//namespace POC_EpicConnect.Mappers
//{
//    public static class ConditionModelMapper
//    {
//        public static ConditionModel ToRequest(ConditionInputModel input)
//        {
//            return new ConditionModel
//            {
//                resourceType = "Condition",
//                clinicalStatus = input.ClinicalStatus,
//                verificationStatus = input.VerificationStatus,
//                assertedDate = input.AssertedDate,

//                category = new List<Category>
//                {
//                    new Category
//                    {
//                        text = input.CategoryText,
//                        coding = new List<Coding>
//                        {
//                            new Coding
//                            {
//                                system = "http://hl7.org/fhir/condition-category",
//                                display = input.CategoryText
//                            }
//                        }
//                    }
//                },

//                severity = new Severity { text = input.Severity },

//                code = new Code
//                {
//                    text = input.ConditionText,
//                    coding = new List<Coding>
//                    {
//                        new Coding
//                        {
//                            display = input.ConditionText
//                        }
//                    }
//                },

//                subject = new Subject
//                {
//                    reference = $"Patient/{input.PatientId}",
//                    display = input.PatientName
//                },

//                note = new List<Note>
//                {
//                    new Note { text = input.Note }
//                }
//            };
//        }
//    }
//}
