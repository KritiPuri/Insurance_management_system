using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace InsuranceManagementSystem.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string CategoryName { get; set; } = string.Empty;

        [Required]
        public DateTime CreationDate { get; set; } = DateTime.UtcNow;

        public virtual ICollection<Policy> Policies { get; set; } = new List<Policy>();
    }
}
