using System.ComponentModel.DataAnnotations;

namespace InsuranceManagementSystem.ViewModels
{
    public class CategoryViewModel
    {
        [Required(ErrorMessage = "Category Name is required.")]
        [StringLength(20, ErrorMessage = "Category Name cannot exceed 20 characters.")]
        [Display(Name = "Category Name")]
        public string CategoryName { get; set; } = string.Empty;
    }
}
