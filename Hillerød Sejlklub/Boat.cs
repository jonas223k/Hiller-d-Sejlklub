using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;


public class Boat
{
    private int _boatId;
    private string _name;
    private string _boatType;
    private string _model;
    private int _sailNumber;
    private string _motorInfo;
    private int _buildYear;
    private List<Repair> _maintenenceLog = new List<Repair>();
    public string Name { get { return _name; } }
    public int BoatId { get { return _boatId; } }

    public Boat(int boatId, string name, string boatType, string model, int sailNumber, string motorInfo, int buildYear)
    {
        _boatId = boatId;
        _name = name;
        _boatType = boatType;
        _model = model;
        _sailNumber = sailNumber;
        _motorInfo = motorInfo;
        _buildYear = buildYear;
    }

    public override string ToString()
    {
        return $"Boat ID: {_boatId}, Name: {_name}, Type: {_boatType}, Model: {_model}, Sail Number: {_sailNumber}, Motor Info: {_motorInfo}, Build Year: {_buildYear}";
    }

    public bool IsSailable()
    {
        if (_maintenenceLog.Count > 0)
        {
            return false;
        }
        return true;
    }

    public void NewRepair(string description, DateTime date, string repairId)
    {
        Repair repair = new Repair(description, date, repairId);
        _maintenenceLog.Add(repair);
    }

    public List<Repair> GetMaintenenceLog()
    {
        return new List<Repair>(_maintenenceLog);
    }
}


   

