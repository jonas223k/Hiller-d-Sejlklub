using System;
using System.Collections.Generic;
using System.Text;


public class MemberRepository
{
    private List<Member> _members = new List<Member>();

    public void Add(Member member)
    {
        _members.Add(member);
    }

    public List<Member> GetAll()
    {
        return _members;
    }

    public List<Member> SearchByName(string name)
    {
        List<Member> foundMembers = new List<Member>();

        foreach (Member member in _members)
        {
            if (member.name.ToLower().Contains(name.ToLower()))
            {
                foundMembers.Add(member);
            }
        }

        return foundMembers;
    }
}