using System.ComponentModel.DataAnnotations;

public class Student
{
    [Key]
    public int Id { get; set; }
    [Required]
    [MaxLength(50)]
    public string FirstName { get; set; }
    [Required]
    [MaxLength(50)]
    public string LastName { get; set; }
    [EmailAddress]
    public string Email { get; set; }
    public DateTime BirthDate { get; set; }

    public List<Enrollment> enrollments { get; set; }

}
