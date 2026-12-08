using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;


    public class BookingRepository
    {
    private List<Booking> _bookings = new List<Booking>();
    public void AddBooking(Booking booking)
    {
        _bookings.Add(booking);
    }
    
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



