using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskManagement.Domain.Entities
{
    public class TeamMember : BaseEntity
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        public int TeamId { get; set; }

        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;

        // Navigation Properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("TeamId")]
        public virtual Team Team { get; set; }
    }
}
