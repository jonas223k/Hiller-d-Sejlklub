using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;


    // Repair = en skade på en båd, fx "rorpind knækket".
    public class Repair
    {
   
    private string _description;
    private DateTime _date;
    private string _repairId;

    // Konstruktør
    public Repair(string description, DateTime date, string repairId) 
        {
        
        _description = description;
        _date = date;
        _repairId = repairId;
    }
    // ToString: viser beskrivelse, dato og id.
    public override string ToString()
    {
        return 
               $"Description: {_description}\n" +
               $"Date: {_date.ToShortDateString()}\n" +
               $"Repair ID: {_repairId}";
    }
    // Siger om skaden skal repareres.
    public bool NeedsRepair()
    {
        return true;
    }
    // Properties så andre klasser kan læse beskrivelse og dato.
    public string Description { get { return _description; } }
    public DateTime Date { get { return _date; } }

}

