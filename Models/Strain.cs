using System.ComponentModel.DataAnnotations.Schema;

namespace GrowlogsApp.Models
{
    public class Strain
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int FloweringTimeDays { get; set; }
        public string Notes { get; set; } = string.Empty;
        public int IndicaRatio { get; set; }
        public int SativaRatio { get; set; }
        public double THC { get; set; }
        public double CBD { get; set; }
        public List<string>? Effects { get; set; } = new();

        [Column("Flavors")]
        public string? FlavorsRaw { get; set; } // DB: einfaches Textfeld

        [NotMapped]
        public List<string> Flavors
        {
            get => FlavorsRaw?.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList() ?? new();
            set => FlavorsRaw = string.Join(",", value ?? new());
        }

        public Guid CreatedByUserId { get; set; }

    }

}
