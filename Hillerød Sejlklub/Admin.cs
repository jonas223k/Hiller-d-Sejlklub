using System;
using System.Collections.Generic;
using System.Text;

    // Admin = en fra bestyrelsen.
    public class Admin
    {
    private int _adminId;

    // Konstruktør
    public Admin(int adminId)
    {
        _adminId = adminId;
    }
    public Event CreateEvent(string title, string description, DateTime startDate, DateTime endDate, string location)
    {
        return new Event(title, description, startDate, endDate, location);
    }
    // ToString: det der skrives, når vi udskriver en admin.
    public override string ToString()
    {
        return $"Admin ID: {_adminId}";
    }
}
