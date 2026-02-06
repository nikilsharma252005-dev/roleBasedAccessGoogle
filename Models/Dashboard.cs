using System.ComponentModel.DataAnnotations;

namespace roleBasedAccessGoogle.Models
{
    public class Dashboard
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(100)]
        public string DashboardName { get; set; } = null!;

        public string DashboardUrl { get; set; } = null!;
    }
}
