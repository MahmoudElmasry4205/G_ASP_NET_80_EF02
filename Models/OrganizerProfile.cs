using System;
using System.Collections.Generic;
using System.Text;

namespace G_ASP_NET_80_EF02.Models
{
    public class OrganizerProfile
    {
        public int Id { get; set; }

        public string Biography { get; set; }

        public string Website { get; set; }

        public string Logo { get; set; }

        public int OrganizerId { get; set; }
        public Organizer Organizer { get; set; }
    }
}