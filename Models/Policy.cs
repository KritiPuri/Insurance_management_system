using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InsuranceManagementSystem.Models
{
    public class Policy
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category? Category { get; set; }

        [Required]
        [StringLength(200)]
        public string PolicyName { get; set; } = string.Empty;

        [Required]
        [Range(0, double.MaxValue)]
        public int SumAssurance { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public int Premium { get; set; }

        [Required]
        [Range(1, 100)]
        public int Tenure { get; set; } // Represented in years

        [Required]
        public DateTime CreationDate { get; set; } = DateTime.UtcNow;

        public virtual ICollection<PolicyRecord> PolicyRecords { get; set; } = new List<PolicyRecord>();
    }
}
