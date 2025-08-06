using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GrowlogsApp.Models
{
    public class GrowSession
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public required string Name { get; set; }

        public DateTime StartDate { get; set; } = DateTime.UtcNow;

        public DateTime? EndDate { get; set; }

        [Required]
        public string Status { get; set; } = "Aktiv"; // z. B. "Aktiv", "Abgeschlossen"

        // Beziehung zum Benutzer
        [Required]
        public required Guid UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual required User User { get; set; }

        // Beziehung zu Pflanzen
        public virtual ICollection<Plant> Plants { get; set; } = new List<Plant>();

        public string? Notes { get; set; } // optionales Freitextfeld
    }
}
