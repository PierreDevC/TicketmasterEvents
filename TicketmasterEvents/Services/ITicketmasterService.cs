using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicketmasterEvents.Models;

namespace TicketmasterEvents.Services;
public interface ITicketmasterService
{
    Task<List<Event>> GetEventsAsync(string segmentName = null, string keyword = null, string city = null, int page = 0, int size = 20);
    void ClearCache();
}
