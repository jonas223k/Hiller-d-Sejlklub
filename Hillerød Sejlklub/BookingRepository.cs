using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;


    // BookingRepository = holder styr på alle bookinger.
    public class BookingRepository
    {
    private List<Booking> _bookings = new List<Booking>();
    // Gemmer en booking i listen.
    public void AddBooking(Booking booking)
    {
        _bookings.Add(booking);
    }
    // Giver alle bookinger.
    public List<Booking> GetAll()
    {
        return _bookings;
    }

       // Finder de bookinger, der er i gang lige nu.
       public List <Booking> GetActive()
    {
        List<Booking> activeBookings = new List<Booking>();
        foreach (Booking booking in _bookings)
        {
            if (booking.IsActive())
            {
                activeBookings.Add(booking);
            }
        }
        return activeBookings;
    }
public bool IsBoatBooked(Boat boat, DateTime startDate, DateTime endDate)
    {
        foreach (Booking booking in _bookings)
        {
            if (booking.Boat == boat &&
                ((startDate >= booking.StartDate && startDate <= booking.EndDate) ||
                 (endDate >= booking.StartDate && endDate <= booking.EndDate) ||
                 (startDate <= booking.StartDate && endDate >= booking.EndDate)))
            {
                return true; // Båden er allerede booket i det ønskede tidsrum.
            }
        }
        return false; // Båden er ledig i det ønskede tidsrum.
    }
}



