Member member1 = new Member(67, "Bodil", "Maglegårdsvej 2", "Bodil@example.com", "43343330");
Console.WriteLine(member1);
Member member2 = new Member(68, "Hans", "Maglegårdsvej 3", "Hans@example.com", "42206767");
Console.WriteLine(member2);

Boat boat1 = new Boat(1, "Sea Breeze", "Sailboat", "Sun Odyssey 409", 12345, "Yamaha 200HP", 2020);
Console.WriteLine(boat1);

Booking booking1 = new Booking(101, new DateTime(2026, 7, 1), new DateTime(2026, 7, 15), "Mediterranean ", member1, boat1);
Console.WriteLine(booking1);

Console.WriteLine($"er denne booking tilgængelig? {booking1.IsActive()}");

MemberRepository memberRepository = new MemberRepository();
memberRepository.Add(member1);
memberRepository.Add(member2);
Console.WriteLine("\n===BOOKINGS===");
Console.WriteLine(booking1);
Console.WriteLine("\n===Alle medlemmer===:");


foreach (Member member in memberRepository.GetAll())
{
    Console.WriteLine(member);
}
Console.WriteLine("\n===Søg efter medlemmer===:");
string searchName = "Lejali";
foreach (Member member in memberRepository.SearchByName(searchName))
{
    Console.WriteLine(member);
}
Console.WriteLine("\n===Alle både===:");
BoatRepository boatRepository = new BoatRepository();   
foreach (Boat boat in boatRepository.GetAll())
{
    Console.WriteLine(boat);
}