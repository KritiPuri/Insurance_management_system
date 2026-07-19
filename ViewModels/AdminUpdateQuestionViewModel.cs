using System.ComponentModel.DataAnnotations;

namespace InsuranceManagementSystem.ViewModels
{
    public class AdminUpdateQuestionViewModel
    {
        public int Id { get; set; }

        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please write a response comment.")]
        [StringLength(200, ErrorMessage = "Response comment cannot exceed 200 characters.")]
        [Display(Name = "Admin Response")]
        public string AdminComment { get; set; } = string.Empty;
    }
}
