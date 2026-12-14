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
    // ToString: det der skrives, når vi udskriver en admin.
    public override string ToString()
    {
        return $"Admin ID: {_adminId}";
    }
}
