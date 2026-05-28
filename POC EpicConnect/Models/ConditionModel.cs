//namespace POC_EpicConnect.Models
//{
//    public class ConditionModel
//    {
//        public string resourceType { get; set; } = "Condition";
//        public string clinicalStatus { get; set; } = "active";
//        public string verificationStatus { get; set; } = "provisional";
//        public string assertedDate { get; set; } = "1998-01-10";

//        public List<Category> category { get; set; } = new List<Category>
//        {
//            new Category
//            {
//                text = "Problem List Item",
//                coding = new List<Coding>
//                {
//                    new Coding
//                    {
//                        system = "http://hl7.org/fhir/condition-category",
//                        code = "problem-list-item",
//                        display = "Problem List Item"
//                    }
//                }
//            }
//        };

//        public Severity severity { get; set; } = new Severity { text = "High" };

//        public Code code { get; set; } = new Code
//        {
//            text = "Pneumonia",
//            coding = new List<Coding>
//            {
//                new Coding { system = "http://hl7.org/fhir/sid/icd-10-cm", code = "5518" },
//                new Coding { system = "http://snomed.info/sct", code = "5518" }
//            }
//        };

//        public Subject subject { get; set; } = new Subject
//        {
//            reference = "Patient/eVS5LMY50-DGoWg4t55pfGQ3",
//            display = "MyChart Teddy"
//        };

//        public List<Note> note { get; set; } = new List<Note>
//        {
//            new Note { text = "This is the text of the note." }
//        };
//    }

//    public class Category
//    {
//        public string text { get; set; }
//        public List<Coding> coding { get; set; }
//    }

//    public class Coding
//    {
//        public string system { get; set; }
//        public string code { get; set; }
//        public string display { get; set; }
//    }

//    public class Severity
//    {
//        public string text { get; set; }
//    }

//    public class Code
//    {
//        public string text { get; set; }
//        public List<Coding> coding { get; set; }
//    }

//    public class Subject
//    {
//        public string reference { get; set; }
//        public string display { get; set; }
//    }

//    public class Note
//    {
//        public string text { get; set; }
//    }
//}
