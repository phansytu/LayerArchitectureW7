
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentAPIw6.Model
{
    [Table("Student")]
    public class Student
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        [Column("msv")]
        public string StudentCode { get; set; } = string.Empty;
        [Column("Name")]
        public required string Name { get; set; }
        [Column("Gender")]
        public bool Gender { get; set; }
        [Column("DateOfBirth")]
        public DateOnly DateOfBirth { get; set; }
        [Column("email")]
        public required string Email { get; set; }
        [Column("diemTb")]
        public decimal DiemTB { get; set; }
        [Column("ClassesId")]
        public required int ClassesId { get; set; }
        [ForeignKey("ClassesId")]
        public Classes? Classes { get; set; }

    }
}