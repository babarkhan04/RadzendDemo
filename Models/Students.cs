using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RadzendDemo.Models
{
    [Table("Students")]
    public class Students
    {
        [Key]
        public int ID { get; set; }
        public string Name { get; set; }
        public string StudentID { get; set; }
        public DateTime? DOB { get; set; }
        public string GradeLevel { get; set; }
        public string Email { get; set; }
        public string GuardianName { get; set; }
        public string GuardianContact { get; set; }
    }
}
