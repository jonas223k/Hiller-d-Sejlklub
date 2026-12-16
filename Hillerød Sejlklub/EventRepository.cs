using System;
using System.Collections.Generic;
using System.Text;


    // EventRepository = holder styr på alle begivenheder.
    public class EventRepository
    {
    private List<Event> _events = new List<Event>();
    // Tilføjer en begivenhed.
    public void AddEvent(Event eventObj)
    {
        _events.Add(eventObj);
    }
    // Giver alle begivenheder.
    public List<Event> GetAll()
    {
        return _events;
    }
}

