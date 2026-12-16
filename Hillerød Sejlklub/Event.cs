using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography.X509Certificates;
using System.Text;


    // Event = en begivenhed i klubben, fx sommerfest.
    public class Event
    {
        // static: tælleren er fælles for alle events, så hvert event får nyt id.
        public static int id;
        private int _id;
        private string _title;
        private string _description;
        private DateTime _startDate;
        private DateTime _endDate;
        private string _location;
        private List<Member> _participants;
    public int Id { get { return _id; } }
    public string Title { get { return _title; } }
    public DateTime startDate { get { return _startDate; } }
    // Konstruktør
    public Event(string title, string description, DateTime startDate, DateTime endDate, string location)
        {
            _id = ++id;
            _title = title;
            _description = description;
            _startDate = startDate;
            _endDate = endDate;
            _location = location;
            _participants = new List<Member>();
        // Slutdatoen må ikke være før startdatoen, ellers kastes en fejl.
        if (_endDate < _startDate)
        {
            Console.WriteLine("Slutdatoen kan ikke ligge før startdatoen.");
            return;
        }

    }

    // Giver en kopi af listen med deltagere.
    public List<Member> GetAttendees()
    {
        return new List<Member>(_participants);
    }

    public Member GetAttendee(int id)
    {
        return _participants[id];
    }

    // Ændrer titlen.
    public void NewTitle(string title)
    {
        _title = title;
    }

    // Tilmeld et medlem.
    public void AddAttendee(Member member)
    {
        foreach (Member Participant in _participants)
        {
            if (Participant.MemberId == member.MemberId)
            {
                Console.WriteLine("Medlem er allerede tilmeldt eventet.");
                return;

            }
        }
        _participants.Add(member);
        Console.WriteLine($"Medlem tilmeldt eventet: {member.Name}");
    }

    // Frameld et medlem.
    public void RemoveAttendee(Member member)
    {
        if (member != null)
        {
            _participants.Remove(member);
        }
    }

    // Ændr startdato (skal være før slutdato).
    public void ChangeStartDate(DateTime newTime)
    {
        if (_endDate > newTime)
        {
            _startDate = newTime;
        }
        else
        {
            Console.WriteLine("kan ikke ændre tid til før startdato " + _startDate);
            return;
        }
    }

    // Ændr slutdato (skal være efter startdato).
    public void ChangeEndDate(DateTime newTime)
    {
        if (_startDate < newTime)
        {
            _endDate = newTime;
        }
        else
        {
            Console.WriteLine("kan ikke ændre tid til før startdato " + _startDate);
            return;
        }
    }
    // Ændrer beskrivelsen, hvis den ikke er tom.
    public void NewDescription(string input)
    {
        if (!string.IsNullOrEmpty(input))
        {
            _description = input;
        }
    }


    // ToString: viser oplysninger om eventet.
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


        