using System;
using System.Collections.Generic;
using System.Text;


// MemberRepository = holder styr på alle medlemmer.
public class MemberRepository
{
    private List<Member> _members = new List<Member>();

    // Tilføjer et medlem.
    public void Add(Member member)
    {
        _members.Add(member);
    }

    // Giver alle medlemmer.
    public List<Member> GetAll()
    {
        return _members;
    }

    // Søger efter medlemmer. ToLower gør at store/små bogstaver er ligegyldige.
    public List<Member> SearchByName(string name)
    {
        List<Member> foundMembers = new List<Member>();

        foreach (Member member in _members)
        {
            if (member.Name.ToLower().Contains(name.ToLower()))
            {
                foundMembers.Add(member);
            }
        }

        return foundMembers;
    }
}