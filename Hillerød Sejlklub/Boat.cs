using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;


// Boat = en båd i sejlklubben.
public class Boat
{
    private int _boatId;
    private string _name;
    private string _boatType;
    private string _model;
    private int _sailNumber;
    private string _motorInfo;
    private int _buildYear;
    // Bådens mål i meter (længde og bredde).
    private double _length;
    private double _width;
    // Liste med skader på båden (vedligeholdelseslog).
    private List<Repair> _maintenenceLog = new List<Repair>();
    // Properties så andre klasser kan læse navn og id.
    public string Name { get { return _name; } }
    public int BoatId { get { return _boatId; } }

    // Konstruktør
    public Boat(int boatId, string name, string boatType, string model, int sailNumber, string motorInfo, int buildYear, double length, double width)
    {
        _boatId = boatId;
        _name = name;
        _boatType = boatType;
        _model = model;
        _sailNumber = sailNumber;
        _motorInfo = motorInfo;
        _buildYear = buildYear;
        _length = length;
        _width = width;
    }

    // ToString: viser alle bådens oplysninger.
    public override string ToString()
    {
        return $"Båd ID: {_boatId}, Navn: {_name}, Type: {_boatType}, Model: {_model}, Sail Nummer: {_sailNumber}, Motor Info: {_motorInfo}, Byggeår: {_buildYear}, Længde: {_length}, Bredde: {_width}";
    }

    // Kan båden sejle? Nej, hvis der er en skade i loggen.
    public bool IsSailable()
    {
        if (_maintenenceLog.Count > 0)
        {
            return false;
        }
        return true;
    }

    // Tilføjer en ny skade til båden.
    public void NewRepair(string description, DateTime date, string repairId)
    {
        Repair repair = new Repair(description, date, repairId);
        _maintenenceLog.Add(repair);
    }

    // Giver en kopi af listen med skader.
    public List<Repair> GetMaintenenceLog()
    {
        return new List<Repair>(_maintenenceLog);
    }
}


   

