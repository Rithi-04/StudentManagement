using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagement.Models
{
    public class Teacher
    {
        public int TeacherId { get; set; }
        public string TeacherName { get; set; }

        public int BranchID { get; set; }
        public Branch Branch { get; set; }

        public int AddressID { get; set; }
        [ForeignKey("AddressID")]
        public Address Address { get; set; }

        public ICollection<Subject> Subjects { get; set; }
    }
}
