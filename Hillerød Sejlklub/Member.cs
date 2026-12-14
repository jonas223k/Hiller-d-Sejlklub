using System;
using System.Collections.Generic;
using System.Text;


    public class Member
    {
        private int _memberId;
        private string _name;
    public int MemberId { get { return _memberId; } }
        private string _address;
        private string _email;
        private string _phoneNumber;
    public string Name { get { return _name; } }
    public Member(int memberId, string name, string address, string email, string phoneNumber)
        {
            _memberId = memberId;
            _name = name;
            _address = address;
            _email = email;
            _phoneNumber = phoneNumber;
        }
    
   
        
        public override string ToString()
        {
            return $"Member ID: {_memberId}, Name: {_name}, Address: {_address}, Email: {_email}, Phone Number: {_phoneNumber}";
        }
    }


