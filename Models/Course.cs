namespace StudentManagement.Models
{
    public class Course
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }

        public List<Student> students { get; set; }
        public List<Subject> subjects { get; set; }
    }
}
