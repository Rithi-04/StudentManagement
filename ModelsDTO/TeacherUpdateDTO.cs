namespace StudentManagement.ModelsDTO
{
    public class TeacherUpdateDTO
    {
        public int TeacherId { get; set; }
        public string TeacherName { get; set; }
        public int BranchID { get; set; }
        public int AddressID { get; set; }
        public List<int> SubjectIds { get; set; }
    }
}
