using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography.X509Certificates;
using System.Text;


    public class Event
    {
        public static int id;
        private int _id;
        private string _title;
        private string _description;
        private DateTime _startDate;
        private DateTime _endDate;
        private string _location;
        private List<Member> _participants;
    public int Id { get { return _id; } }
    public Event(string title, string description, DateTime startDate, DateTime endDate, string location)
        {
            _id = ++id;
            _title = title;
            _description = description;
            _startDate = startDate;
            _endDate = endDate;
            _location = location;
            _participants = new List<Member>();
        if (_endDate < _startDate)
        {
            throw new ArgumentException("Slutdatoen kan ikke ligge før startdatoen.");
        }
      
    }

    public List<Member> GetAttendees()
    {
        return new List<Member>(_participants);
    }

    public Member GetAttendee(int id)
    {
        return _participants[id];
    }

    public void NewTitle(string title)
    {
        _title = title;
    }

    public void AddAttendee(Member member)
    {
        _participants.Add(member);
    }

    public void RemoveAttendee(Member member)
    {
        if (member != null)
        {
            _participants.Remove(member);
        }
    }

    public void ChangeStartDate(DateTime newTime)
    {
        if (_endDate > newTime)
        {
            _startDate = newTime;
        }
        else
        {
            throw new ArgumentException("Can not change time to after end date must be earliere than " + _endDate);
        }
    }

    public void ChangeEndDate(DateTime newTime)
    {
        if (_startDate < newTime)
        {
            _endDate = newTime;
        }
        else
        {
            throw new ArgumentException("Can not change time to before start date " + _startDate);
        }
    }
    public void NewDescription(string input)
    {
        if (!string.IsNullOrEmpty(input))
        {
            _description = input;
        }
    }


    public override string ToString()
    {
        return $"ID: {_id}\n" +
               $"Titel: {_title}\n" +
               $"Beskrivelse: {_description}\n" +
               $"Start: {_startDate}\n" +
               $"Slut: {_endDate}\n" +
               $"Antal deltagere: {_participants.Count}";
    }
}


        