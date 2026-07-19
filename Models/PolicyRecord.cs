using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InsuranceManagementSystem.Models
{
    public class PolicyRecord
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [ForeignKey("CustomerId")]
        public virtual Customer? Customer { get; set; }

        [Required]
        public int PolicyId { get; set; }

        [ForeignKey("PolicyId")]
        public virtual Policy? Policy { get; set; }

        [Required]
        [StringLength(100)]
        public string Status { get; set; } = "Pending"; // Mapped from default='Pending' in Django

        [Required]
        public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    }
}
