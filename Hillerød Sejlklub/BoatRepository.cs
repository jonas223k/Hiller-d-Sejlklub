using System;
using System.Collections.Generic;
using System.Text;


    public class BoatRepository
    {
    Dictionary<string, Boat> _boats = new Dictionary<string, Boat>();
    public void AddBoat(Boat boat)
    {
        _boats.Add(boat.Name, boat);
    }
    public List<Boat> GetAll()
    {
        return _boats.Values.ToList();
    }
}



