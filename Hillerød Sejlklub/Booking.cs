using System;
using System.Collections.Generic;
using System.Text;


// Booking = et medlem booker en båd fra start til slut.
public class Booking
{
    private int _bookingId;
    private DateTime _startDate;
    private DateTime _endDate;
    private string _destination;
    private Member _member;
    private Boat _boat;
    public Member Member { get { return _member; } }
    public Boat Boat { get { return _boat; } }
    public DateTime StartDate { get { return _startDate; } }
    public DateTime EndDate { get { return _endDate; } }

    // Konstruktør
    public Booking(int bookingId, DateTime startDate, DateTime endDate, string destination, Member member, Boat boat)
    {
        _bookingId = bookingId;
        _startDate = startDate;
        _endDate = endDate;
        _destination = destination;
        _member = member;
        _boat = boat;
    }
    // Er bookingen i gang lige nu?
    public bool IsActive()
    {
        DateTime currentDate = DateTime.Now;
        return currentDate >= _startDate && currentDate <= _endDate;
    }
    // ToString: viser alle oplysninger om bookingen.
    public override string ToString()
    {
        return 
           $"Booking ID: {_bookingId}\n" +
           $"Start Date: {_startDate:dd-MM-yyyy}\n" +
           $"End Date: {_endDate:dd-MM-yyyy}\n" +
           $"Destination: {_destination}\n" +
           $"Member: {_member.Name}\n" +
           $"Boat: {_boat}\n" +
           $"Active: {IsActive()}";
    }

}

