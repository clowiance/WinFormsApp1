using System.ComponentModel.DataAnnotations;

public class Enrollment
{
    [Key]
    public int Id { get; set; }
    [Required]
    public int StudentId { get; set; }
    public Student Student { get; set; }
    [Required]
    public int CourseId { get; set; }
    public Course Course { get; set; }
    [Required]
    public DateTime EnrollmentDate { get; set; }
    [Required]
    [Range(0, 100)]
    public int Progress { get; set; }
}
