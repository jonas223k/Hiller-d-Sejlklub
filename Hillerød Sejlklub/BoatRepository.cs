using System;
using System.Collections.Generic;
using System.Text;


    // BoatRepository = holder styr på alle bådene.
    public class BoatRepository
{
    // Dictionary: bådens navn er nøglen, båden er værdien.
    Dictionary<string, Boat> _boats = new Dictionary<string, Boat>();
    // Tilføjer en båd.
    public void AddBoat(Boat boat)
    {
        _boats.Add(boat.Name, boat);
    }
    // Giver alle både som en liste.
    public List<Boat> GetAll()
    {
        return _boats.Values.ToList();
    }
}



