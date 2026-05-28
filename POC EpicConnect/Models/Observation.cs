using Newtonsoft.Json;

namespace POC_EpicConnect.Models
{
    public class Observation
    {
        [JsonProperty("resourceType")]
        public string ResourceType { get; set; } = "Observation";

        [JsonProperty("category")]
        public Category[] Category { get; set; } = new Category[]
        {
        new Category
        {
            Coding = new[]
            {
                new Coding
                {
                    System = "http://hl7.org/fhir/observation-category",
                    Code = "vital-signs",
                    Display = "Vital Signs"
                }
            },
            Text = "Vital Signs"
        }
        };

        [JsonProperty("code")]
        public Code Code { get; set; } = new Code
        {
            Coding = new[]
            {
            new Coding
            {
                System = "urn:oid:1.2.840.114350.1.13.0.1.7.2.707679",
                Code = "14",
                Display = "Weight"
            }
        },
            Text = "Weight"
        };

        [JsonProperty("encounter")]
        public Encounter Encounter { get; set; } = new Encounter
        {
            Reference = "Encounter/es09oReoYsZk20hcbnd7r4A3"
        };

        [JsonProperty("subject")]
        public Subject Subject { get; set; } = new Subject
        {
            Reference = "Patient/eAB3mDIBBcyUKviyzrxsnAw3",
            Display = "Desiree Powell"
        };

        [JsonProperty("effectiveDateTime")]
        public DateTime EffectiveDateTime { get; set; } = new DateTime(2019, 7, 29, 12, 30, 0);

        [JsonProperty("valueQuantity")]
        public ValueQuantity ValueQuantity { get; set; } = new ValueQuantity
        {
            Value = 65,
            Unit = "kg"
        };

        [JsonProperty("note")]
        public Note[] Note { get; set; } = new Note[]
        {
        new Note { Text = "Filed via FHIR" }
        };
    }

    public class Category
    {
        [JsonProperty("coding")]
        public Coding[] Coding { get; set; }
        [JsonProperty("text")]
        public string Text { get; set; }
    }

 

    public class Code
    {
        [JsonProperty("coding")]
        public Coding[] Coding { get; set; }
        [JsonProperty("text")]
        public string Text { get; set; }
    }

    public class Encounter
    {
        [JsonProperty("reference")]
        public string Reference { get; set; }
    }

    public class Subject
    {
        [JsonProperty("reference")]
        public string Reference { get; set; }
        [JsonProperty("display")]
        public string Display { get; set; }
    }

    public class ValueQuantity
    {
        [JsonProperty("value")]
        public double Value { get; set; }
        [JsonProperty("unit")]
        public string Unit { get; set; }
    }

    public class Note
    {
        [JsonProperty("text")]
        public string Text { get; set; }
    }

}
