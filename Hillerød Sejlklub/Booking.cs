using System;
using System.Collections.Generic;
using System.Text;

namespace Hillerød_Sejlklub
{
    public class Booking
    {
        private int _bookingId;
        private DateTime _startDate;
        private DateTime _endDate;
        private string _destination;
        private DateTime

        public Booking(int bookingId, DateTime startDate, DateTime endDate, string destination)
        {
            _bookingId = bookingId;

            _startDate = startDate;
            _endDate = endDate;
            _destination = destination;
        }
    }
}
