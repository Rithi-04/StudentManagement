namespace StudentManagement.ModelsDTO
{
    public class TeacherCreateDTO
    {
        public string TeacherName { get; set; }
        public int BranchID { get; set; }
        public int AddressID { get; set; }
        public List<int> SubjectIds { get; set; }
    }
}
