using System;
using System.Collections.Generic;
using System.Text;

    public class Admin
    {
    private int _adminId;

    public Admin(int adminId)
    {
        _adminId = adminId;
    }
    public override string ToString()
    {
        return $"Admin ID: {_adminId}";
    }
}
