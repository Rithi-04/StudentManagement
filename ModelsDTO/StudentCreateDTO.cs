namespace StudentManagement.ModelsDTO
{
    public class StudentCreateDTO
    {
        public string StudentName { get; set; }
        public string BranchName { get; set; }
        public string City { get; set; }
        public List<string> CourseNames { get; set; }
    }
}
