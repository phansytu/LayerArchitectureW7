
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentAPIw6.Model
{
    [Table("Classes")]
    public class Classes
    {

        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("ClassCode")]

        public string ClassCode { get; set; } = string.Empty;
        [Column("ClassName")]
        public required string ClassName { get; set; }
        [Column("chuyenNganh")]
        public required string ChuyenNganh { get; set; }


        [Column("SubjectId")]
        public int SubjectId { get; set; }
        [ForeignKey("SubjectId")]
        public Subject? Subject { get; set; }
        public ICollection<Student>? Students { get; set; }
    }
}