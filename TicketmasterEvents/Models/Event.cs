using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicketmasterEvents.Models;
public class Event
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
    public string LocalDate { get; set; }
    public string LocalTime { get; set; }
    public string VenueName { get; set; }
    public string City { get; set; }
    public string Genre { get; set; }
    public string Segment { get; set; }
    public string PriceRange { get; set; }
    public string Url { get; set; }


    // formatage de la date et de l'heure pour l'affichage
    public string DisplayDateTime => $"{LocalDate} · {LocalTime}";

}
