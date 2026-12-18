namespace API_Assignments.Entities
{
    public class Clinic : BaseEntity<int>
    {
        public string Name { get; set; }
        public string Specialty { get; set; }
        public string Location { get; set; }
        public string Phone { get; set; }
        public bool IsActive { get; set; }
    }
}
