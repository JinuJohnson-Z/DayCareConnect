namespace DayCareConnect.API.Models
{
    public class Child
    {
        public int ChildId { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }

        public string Allergies { get; set; } = string.Empty;

        public string MedicalNotes { get; set; } = string.Empty;

        public int ParentId { get; set; }
    }
}

