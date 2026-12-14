using System;
using System.Collections.Generic;
using System.Text;


public class Booking
{
    private int _bookingId;
    private DateTime _startDate;
    private DateTime _endDate;
    private string _destination;
    private Member _member;
    private Boat _boat;

    public Booking(int bookingId, DateTime startDate, DateTime endDate, string destination, Member member, Boat boat)
    {
        _bookingId = bookingId;
        _startDate = startDate;
        _endDate = endDate;
        _destination = destination;
        _member = member;
        _boat = boat;
    }
    public bool IsActive()
    {
        DateTime currentDate = DateTime.Now;
        return currentDate >= _startDate && currentDate <= _endDate;
    }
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

