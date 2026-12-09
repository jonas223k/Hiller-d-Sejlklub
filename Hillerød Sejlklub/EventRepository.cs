using System;
using System.Collections.Generic;
using System.Text;


    public class EventRepository
    {
    private List<Event> _events = new List<Event>();
    public void AddEvent(Event eventObj)
    {
        _events.Add(eventObj);
    }
    public List<Event> GetAll()
    {
        return _events;
    }
}

