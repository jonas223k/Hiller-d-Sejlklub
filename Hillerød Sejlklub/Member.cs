using System;
using System.Collections.Generic;
using System.Text;


    // Member = et medlem af sejlklubben.
    public class Member
    {
        // Private felter: kan kun bruges inde i klassen.
        private int _memberId;
        private string _name;
    // Property: så andre klasser kan læse medlemmets id.
    public int MemberId { get { return _memberId; } }
        private string _address;
        private string _email;
        private string _phoneNumber;
    // Property: så andre klasser kan læse navnet.
    public string Name { get { return _name; } }
    // Konstruktør: køres når vi laver et nyt medlem med new Member(...).
    public Member(int memberId, string name, string address, string email, string phoneNumber)
        {
            _memberId = memberId;
            _name = name;
            _address = address;
            _email = email;
            _phoneNumber = phoneNumber;
        }
    // Retter medlemmets oplysninger.
    public void updateInformation(string name, string address, string email, string phoneNumber)
    {
        _name = name;
        _address = address;
        _email = email;
        _phoneNumber = phoneNumber;
    }


    // ToString: bestemmer hvad der skrives, når vi udskriver et medlem.
    public override string ToString()
        {
            return $"Member ID: {_memberId}, Name: {_name}, Address: {_address}, Email: {_email}, Phone Number: {_phoneNumber}";
        }
    }


