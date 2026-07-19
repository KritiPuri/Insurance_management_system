using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InsuranceManagementSystem.Models
{
    public class Customer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey("UserId")]
        public virtual ApplicationUser? User { get; set; }

        [Required]
        [StringLength(40)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Mobile { get; set; } = string.Empty;

        [StringLength(255)]
        public string? ProfilePic { get; set; }

        public virtual ICollection<PolicyRecord> PolicyRecords { get; set; } = new List<PolicyRecord>();
        public virtual ICollection<Question> Questions { get; set; } = new List<Question>();

        [NotMapped]
        public string Name => User != null ? $"{User.FirstName} {User.LastName}" : "Customer";
    }
}
