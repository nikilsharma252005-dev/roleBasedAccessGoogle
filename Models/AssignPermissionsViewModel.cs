using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace roleBasedAccessGoogle.Models
{
    public class AssignPermissionsViewModel
    {
        [Required]
        public int SelectedUserId { get; set; }

        public List<int> SelectedDashboardIds { get; set; } = new List<int>();

        [Required]
        public List<User> Users { get; set; } = new List<User>();

        [Required]
        public List<Dashboard> Dashboards { get; set; } = new List<Dashboard>();
    }
}
