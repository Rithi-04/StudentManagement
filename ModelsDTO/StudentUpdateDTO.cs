namespace StudentManagement.ModelsDTO
{
    public class StudentUpdateDTO
    {
        public int StudentId { get; set; } // Required to identify the record
        public string StudentName { get; set; }
        public int BranchID { get; set; }
        public int AddressID { get; set; }
        public List<int> CourseIds { get; set; }
    }
}
