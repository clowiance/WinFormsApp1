using System.ComponentModel.DataAnnotations;

public class Teacher
{
    [Key]
    public int Id { get; set; }
    [Required]
    [MaxLength(100)]
    public string Name { get; set; }
    [Required]
    [Range(0, 60)]
    public int ExperienceYears { get; set; }
    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public string Email { get; set; }

    public List<Course> courses { get; set; } = new();
}
