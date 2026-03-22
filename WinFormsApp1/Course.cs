using System.ComponentModel.DataAnnotations;

public class Course
{
    [Key]
    public int Id { get; set; }
    [Required]
    [MaxLength(200)]
    public string Title { get; set; }
    [Required]
    [MaxLength(1000)]
    public string Description { get; set; }
    [Required]
    [Range(0, 100000)]
    public decimal Price { get; set; }
    [Required]
    [Range(1, 500)]
    public int Duration { get; set; }
    [Required]
    public int TeacherId { get; set; }
    public Teacher Teacher { get; set; }

    public List<Enrollment> enrollments { get; set; } = new();
}
