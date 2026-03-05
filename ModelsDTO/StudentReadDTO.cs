namespace StudentManagement.ModelsDTO
{
    public class StudentReadDTO
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public int BranchID { get; set; }
        public string BranchName { get; set; } // Added this
        public int AddressID { get; set; }
        public string City { get; set; }       // Added this
        public List<string> CourseNames { get; set; } // Optional: display courses too
    }
}
