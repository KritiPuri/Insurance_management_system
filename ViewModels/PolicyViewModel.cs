using System.ComponentModel.DataAnnotations;

namespace InsuranceManagementSystem.ViewModels
{
    public class PolicyViewModel
    {
        [Required(ErrorMessage = "Please select a Category.")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Policy Name is required.")]
        [StringLength(200, ErrorMessage = "Policy Name cannot exceed 200 characters.")]
        [Display(Name = "Policy Name")]
        public string PolicyName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sum Assurance is required.")]
        [Range(0, int.MaxValue, ErrorMessage = "Sum Assurance must be a positive integer.")]
        [Display(Name = "Sum Assurance")]
        public int SumAssurance { get; set; }

        [Required(ErrorMessage = "Premium is required.")]
        [Range(0, int.MaxValue, ErrorMessage = "Premium must be a positive integer.")]
        public int Premium { get; set; }

        [Required(ErrorMessage = "Tenure is required.")]
        [Range(1, 100, ErrorMessage = "Tenure must be between 1 and 100 years.")]
        public int Tenure { get; set; } // Represented in years
    }
}
