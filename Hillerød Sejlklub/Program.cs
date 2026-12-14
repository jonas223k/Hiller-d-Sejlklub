// ===== Testdata: medlemmer, event, både og booking =====
Member member1 = new Member(67, "Bodil", "Maglegårdsvej 2", "Bodil@example.com", "43343330");

Member member2 = new Member(68, "Hans", "Maglegårdsvej 3", "Hans@example.com", "42206767");

Event event1 = new Event("standerhejsning", "En fest for alle medlemmer", new DateTime(2026, 7, 1, 18, 0, 0), new DateTime(2026, 7, 2, 22, 0, 0), "Hillerød Sejlklub");
Event event2 = new Event("arbejdsdag", "En spændende sejladskonkurrence", new DateTime(2026, 8, 15, 9, 0, 0), new DateTime(2026, 8, 15, 17, 0, 0), "Hillerød Sejlklub");
Event event3 = new Event("bro-optagning", "En fest for alle medlemmer", new DateTime(2026, 9, 5, 18, 0, 0), new DateTime(2026, 9, 5, 22, 0, 0), "Hillerød Sejlklub");
Event event4 = new Event("sommerfrokost", "En fest for alle medlemmer", new DateTime(2026, 12, 10, 18, 0, 0), new DateTime(2026, 12, 10, 22, 0, 0), "Hillerød Sejlklub");

Boat boat1 = new Boat(1, "Sea Breeze", "Sailboat", "Sun Odyssey 409", 12345, "Yamaha 200HP", 2020);
Boat boat2 = new Boat(2, "Wave Rider", "Motorboat", "Bayliner 175", 67890, "Mercury 150HP", 2018);
// Wave Rider får en skade, så den ikke kan bookes.
boat2.NewRepair("rorpind knækket", new DateTime(2023, 6, 1), "R001");


Boat boat3 = new Boat(3, "Ocean Explorer", "Sailboat", "Beneteau Oceanis 38", 54321, "Yanmar 30HP", 2021);
Boat boat4 = new Boat(4, "River Runner", "Motorboat", "Sea Ray 210", 98765, "Volvo Penta 200HP", 2019);

Booking booking1 = new Booking(101, new DateTime(2026, 12, 1), new DateTime(2027, 1, 31), "standerhejsning", member1, boat1);

// Repositories gemmer vores objekter.
EventRepository eventRepository = new EventRepository();
eventRepository.AddEvent(event1);

MemberRepository memberRepository = new MemberRepository();
memberRepository.Add(member1);
memberRepository.Add(member2);
// Udskriv testdata, når programmet starter.
Console.WriteLine("\n===BOOKINGS===");
Console.WriteLine(booking1);
Console.WriteLine("\n===Alle medlemmer===:");


foreach (Member member in memberRepository.GetAll())
{
    Console.WriteLine(member);
}
Console.WriteLine("\n===Søg efter medlemmer===:");
string searchName = "Bodil";
foreach (Member member in memberRepository.SearchByName(searchName))
{
    Console.WriteLine(member);
}
Console.WriteLine("\n===Alle både===:");
BoatRepository boatRepository = new BoatRepository();
boatRepository.AddBoat(boat1);
boatRepository.AddBoat(boat2);
boatRepository.AddBoat(boat3);
boatRepository.AddBoat(boat4);

foreach (Boat boat in boatRepository.GetAll())
{
    Console.WriteLine(boat);
}

// ===== Menuen =====
// running styrer while-løkken. Når den bliver false, stopper programmet.
bool running = true;
BookingRepository bookingRepository = new BookingRepository();
bookingRepository.AddBooking(booking1);
// while: menuen bliver ved med at køre, så længe running er true.
while (running)
{
    Console.Clear();
    Console.WriteLine("\n===Hillrød Sejlklub ===:");
    Console.WriteLine("1. Tilføj medlem");
    Console.WriteLine("2. Vis alle medlemmer");
    Console.WriteLine("3. Søg efter medlemmer");
    Console.WriteLine("4. Vis alle både");
    Console.WriteLine("5. Vis alle bookings");
    Console.WriteLine("6. Alle events");
    Console.WriteLine("7. Book en båd");

    Console.WriteLine("vælg en mulighed (1-7) eller tryk på 'q' for at afslutte:");
    // int.Parse laver teksten om til et tal.
    int choice = int.Parse(Console.ReadLine());

    // switch vælger hvad der sker ud fra brugerens valg.
    switch (choice)
    {
        // 1: Opret nyt medlem
        case 1:
            Console.WriteLine("opret nyt medlem:");
            Console.WriteLine("indtast navn:");
            string name = Console.ReadLine();

            Console.WriteLine("indtast adresse:");
            string address = Console.ReadLine();

            Console.WriteLine("indtast email:");
            string email = Console.ReadLine();

            Console.WriteLine("indtast telefonnummer:");
            string phone = Console.ReadLine();

            int memberId = memberRepository.GetAll().Count + 1;
            Member newMember = new Member(memberId, name, address, email, phone);

            memberRepository.Add(newMember);

            Console.WriteLine($"nyt medlem oprettet: {newMember}");
            break;

        // 2: Vis alle medlemmer
        case 2:
            Console.WriteLine("alle medlemmer:");
            foreach (Member member in memberRepository.GetAll())
            {
                Console.WriteLine(member);
            }
            break;
        // 3: Søg efter medlemmer
        case 3:
            Console.WriteLine("søg efter medlemmer:");
            string memberSearchName = Console.ReadLine();
            foreach (Member member in memberRepository.SearchByName(memberSearchName))
            {
                Console.WriteLine(member);
            }
            break;

        // 4: Vis alle både
        case 4:
            Console.WriteLine("alle både:");
            foreach (Boat boat in boatRepository.GetAll())
            {
                Console.WriteLine(boat);
            }
            break;
        // 5: Vis bookinger, der er i gang
        case 5:
            Console.WriteLine("alle bookings:");
            foreach (Booking booking in bookingRepository.GetActive())
            {
                Console.WriteLine(booking);
            }
            break;
    
          
        // 6: Vis alle events
        case 6:
            Console.WriteLine("alle events:");
            foreach (Event ev in eventRepository.GetAll())
            {
                Console.WriteLine(ev);
                Console.WriteLine($"Deltagere: {string.Join(", ", ev.GetAttendees().ConvertAll(m => m.Name))}");
            }
            Console.WriteLine("Vil du tilføje en deltager til et event?");
            Console.WriteLine("ja");
            Console.WriteLine("nej");
            break;
        // 7: Book en båd (case 5)
        case 7:
            Console.WriteLine("Book en båd:");
            Console.WriteLine("Tilgængelige både:");

            foreach (Boat boat in boatRepository.GetAll())
            {
                if (boat.IsSailable())
                {
                    Console.WriteLine($"{boat.BoatId}: {boat.Name} - tilgængelige");

                }
                else
                {
                    Console.WriteLine($"{boat.BoatId}: {boat.Name} - ikke tilgængelige");
                }
                foreach (Repair repair in boat.GetMaintenenceLog())
                {
                    Console.WriteLine($" Fejl  - {repair.Description}");
                }
            }


            Console.WriteLine("Indtast Medlem ID for at booke:");
            // Find medlemmet ud fra id.
            int selectedMemberId = int.Parse(Console.ReadLine());

            Member selectedMember = null;

            foreach (Member member in memberRepository.GetAll())
            {
                if (member.MemberId == selectedMemberId)
                {
                    selectedMember = member;
                    break;
                }
            }

            if (selectedMember == null)
            {
                Console.WriteLine("Medlem findes ikke. Kun medlemmer kan booke en båd.");
                break;
            }

            Console.WriteLine($"Valgt medlem: {selectedMember}");

            Console.WriteLine("Indtast Båd ID for at booke:");
            // Find båden ud fra id.
            int selectedBoatId = int.Parse(Console.ReadLine());

            Boat selectedBoat = null;

            foreach (Boat boat in boatRepository.GetAll())
            {
                if (selectedBoatId == null)
                {
                    Console.WriteLine("Båd findes ikke. Kun tilgængelige både kan bookes.");
                    break;
                }
                if (selectedBoat.IsSailable())
                {
                    Console.WriteLine("Båd er ikke tilgængelig. Kun tilgængelige både kan bookes.");
                    break;
                }
                {
                    selectedBoat = boat;
                    break;
                }
            }
            break;




        // 8: Afslut programmet
        case 8:
            running = false;
            break;

    }
    Console.WriteLine("\r\ntryk på en knap for at fortsætte...");
    Console.ReadKey();


}