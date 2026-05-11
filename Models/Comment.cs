using System.ComponentModel.DataAnnotations;

namespace ZealEducationManager.Models
{
    public class Comment
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        [Display(Name = "Your Name")]
        public string Name { get; set; }

        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
        [Display(Name = "Email (Optional)")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Comment is required")]
        [StringLength(1000, ErrorMessage = "Comment cannot exceed 1000 characters")]
        [Display(Name = "Comment / Suggestion")]
        public string CommentText { get; set; }

        [Display(Name = "Comment Date")]
        public DateTime CommentDate { get; set; } = DateTime.Now;

        [Display(Name = "Is Approved?")]
        public bool IsApproved { get; set; } = false;
    }
}