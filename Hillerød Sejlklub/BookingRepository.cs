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

}



