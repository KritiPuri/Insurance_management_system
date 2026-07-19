using System.ComponentModel.DataAnnotations;

namespace InsuranceManagementSystem.ViewModels
{
    public class QuestionViewModel
    {
        [Required(ErrorMessage = "Please enter a description for your query.")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; } = string.Empty;
    }
}
