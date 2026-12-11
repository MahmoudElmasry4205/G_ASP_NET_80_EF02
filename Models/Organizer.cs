using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace G_ASP_NET_80_EF02.Models
{
    [Table("EventOrganizers")]
    public class Organizer
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(150)]
        public string CompanyName { get; set; }

        public bool IsVerified { get; set; }

        public OrganizerProfile OrganizerProfile { get; set; }

        public ICollection<Event> Events { get; set; } = new List<Event>();
    }
}