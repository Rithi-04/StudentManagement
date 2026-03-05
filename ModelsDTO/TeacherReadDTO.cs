namespace StudentManagement.ModelsDTO
{
    public class TeacherReadDTO
    {
        public int TeacherId { get; set; }
        public string TeacherName { get; set; }
        public int BranchID { get; set; }
        public string BranchName { get; set; }
        public int AddressID { get; set; }
        public string City { get; set; }
        public List<string> SubjectNames { get; set; }
    }
}
