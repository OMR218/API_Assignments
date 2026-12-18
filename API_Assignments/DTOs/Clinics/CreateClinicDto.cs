namespace API_Assignments.DTOs.Clinics
{
    public class CreateClinicDto
    {
        public string Name { get; set; }
        public string Specialty { get; set; }
        public string Location { get; set; }
        public string Phone { get; set; }
        public bool IsActive = true;
    }
}
