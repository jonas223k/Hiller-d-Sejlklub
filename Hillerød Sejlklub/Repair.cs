using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;


    public class Repair
    {
   
    private string _description;
    private DateTime _date;
    private string _repairId;

    public Repair(string description, DateTime date, string repairId) 
        {
        
        _description = description;
        _date = date;
        _repairId = repairId;
    }
    public override string ToString()
    {
        return 
               $"Description: {_description}\n" +
               $"Date: {_date.ToShortDateString()}\n" +
               $"Repair ID: {_repairId}";
    }
    public bool NeedsRepair()
    {
        return true;
    }
    public string Description { get { return _description; } }
    public DateTime Date { get { return _date; } }

}

