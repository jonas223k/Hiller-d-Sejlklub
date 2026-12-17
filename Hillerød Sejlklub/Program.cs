// ===== Testdata: medlemmer, event, både og booking =====
using System.Globalization;
using System.Runtime;

Member member1 = new Member(67, "Bodil", "Maglegårdsvej 2", "Bodil@example.com", "43343330");
Member member2 = new Member(68, "Hans", "Maglegårdsvej 3", "Hans@example.com", "42206767");

Event event1 = new Event("standerhejsning", "En fest for alle medlemmer", new DateTime(2026, 7, 1, 18, 0, 0), new DateTime(2026, 7, 2, 22, 0, 0), "Hillerød Sejlklub");
Event event2 = new Event("arbejdsdag", "En spændende sejladskonkurrence", new DateTime(2026, 8, 15, 9, 0, 0), new DateTime(2026, 8, 15, 17, 0, 0), "Hillerød Sejlklub");
Event event3 = new Event("bro-optagning", "En fest for alle medlemmer", new DateTime(2026, 9, 5, 18, 0, 0), new DateTime(2026, 9, 5, 22, 0, 0), "Hillerød Sejlklub");
Event event4 = new Event("sommerfrokost", "En fest for alle medlemmer", new DateTime(2026, 12, 10, 18, 0, 0), new DateTime(2026, 12, 10, 22, 0, 0), "Hillerød Sejlklub");

Admin admin1 = new Admin(1);

Boat boat1 = new Boat(1, "Sea Breeze", "Sailboat", "Sun Odyssey 409", 12345, "Yamaha 200HP", 2020, 12.5, 4.2);
Boat boat2 = new Boat(2, "Wave Rider", "Motorboat", "Bayliner 175", 67890, "Mercury 150HP", 2018, 11.0, 3.8);
// Wave Rider får en skade, så den ikke kan bookes.
boat2.NewRepair("rorpind knækket", new DateTime(2023, 6, 1), "R001");

Boat boat3 = new Boat(3, "Ocean Explorer", "Sailboat", "Beneteau Oceanis 38", 54321, "Yanmar 30HP", 2021, 13.0, 4.5);
Boat boat4 = new Boat(4, "River Runner", "Motorboat", "Sea Ray 210", 98765, "Volvo Penta 200HP", 2019, 12.0, 4.0);

Booking booking1 = new Booking(101, new DateTime(2026, 12, 1), new DateTime(2027, 1, 31), "standerhejsning", member1, boat1);

// Repositories gemmer vores objekter.
EventRepository eventRepository = new EventRepository();
eventRepository.AddEvent(event1);

eventRepository.AddEvent(event2);

eventRepository.AddEvent(event3);

eventRepository.AddEvent(event4);

MemberRepository memberRepository = new MemberRepository();
memberRepository.Add(member1);
memberRepository.Add(member2);

Member LoggedInMember = null;

bool isAdmin = false;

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
        // Login vises kun, hvis ingen er logget ind
        if (!isAdmin && LoggedInMember == null)
        {
            Console.Clear();
            Console.WriteLine("=== LOGIN ===");
            Console.WriteLine("1. Log ind som medlem");
            Console.WriteLine("2. Log ind som admin");

            int loginType = int.Parse(Console.ReadLine());

            if (loginType == 1)
            {
                Console.WriteLine("Indtast Medlem ID:");
                int loginId = int.Parse(Console.ReadLine());

                foreach (Member member in memberRepository.GetAll())
                {
                    if (member.MemberId == loginId)
                    {
                        LoggedInMember = member;
                        break;
                    }
                }

                if (LoggedInMember == null)
                {
                    Console.WriteLine("Medlem findes ikke.");
                    Console.ReadKey();
                    continue;
                }
                Console.WriteLine($"Velkommen, {LoggedInMember.Name}!");
            }
            else if (loginType == 2)
            {
                Console.WriteLine("Indtast admin kode:");
                string adminCode = Console.ReadLine();

                if (adminCode != "123")
                {
                    Console.WriteLine("Forkert kode.");
                    Console.ReadKey();
                    continue;
                }
                isAdmin = true;
                Console.WriteLine("Admin logget ind.");
            }
            else
            {
                continue;
            }
        }
        if (isAdmin)
        {
            Console.Clear();
            Console.WriteLine("===ADMIN MENU===:");
            Console.WriteLine("1. opret event");
            Console.WriteLine("2. vis alle events");
            Console.WriteLine("3. se alle medlemmer");
            Console.WriteLine("4. se alle både");
            Console.WriteLine("5. tilføj medlem");
            Console.WriteLine("6. rediger medlem");
            Console.WriteLine("7. opret båd");
            Console.WriteLine("8. registrer bådskade");
            Console.WriteLine("9. log ud");

        int adminChoice = int.Parse(Console.ReadLine());

        // switch vælger hvad der sker i admin-menuen.
        switch (adminChoice)
        {
            // 1: Opret event (Admin opretter eventet med CreateEvent)
            case 1:
                Console.WriteLine("opret event:");
                Console.WriteLine("indtast titel:");
                string title = Console.ReadLine();
                Console.WriteLine("indtast beskrivelse:");
                string description = Console.ReadLine();
                Console.WriteLine("indtast startdato og tid (dd-MM-yyyy):");
                DateTime startDate = DateTime.Parse(Console.ReadLine());


                Console.WriteLine("indtast slutdato og tid (dd-MM-yyyy ):");
                DateTime endDate = DateTime.Parse(Console.ReadLine());


                Console.WriteLine("indtast sted:");
                string location = Console.ReadLine();
                Event newEvent = admin1.CreateEvent(title, description, startDate, endDate, location);
                eventRepository.AddEvent(newEvent);
                Console.WriteLine($"nyt event oprettet: {newEvent}");
                break;
            // 2: Vis alle events
            case 2:
                Console.WriteLine("alle events:");
                foreach (Event ev in eventRepository.GetAll())
                {
                    Console.WriteLine($"Event ID: {ev.Id}, Titel: {ev.Title}");
                }
                break;
            // 3: Vis alle medlemmer
            case 3:
                Console.WriteLine("alle medlemmer:");
                foreach (Member member in memberRepository.GetAll())
                {
                    Console.WriteLine(member);
                }
                break;
            // 4: Vis alle både og deres skader
            case 4:
                Console.WriteLine("alle både:");
                foreach (Boat boat in boatRepository.GetAll())
                {
                    Console.WriteLine(boat);

                    foreach (Repair repair in boat.GetMaintenenceLog())
                    {
                        Console.WriteLine($" Fejl  - {repair.Description}");
                    }
                    Console.WriteLine();
                }
                break;
            // 5: Tilføj nyt medlem
            case 5:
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

            // 6: Rediger et medlems oplysninger
            case 6:
                Console.WriteLine("rediger medlem:");
                int editMemberId = int.Parse(Console.ReadLine());

                Member memberToEdit = null;

                foreach (Member member in memberRepository.GetAll())
                {
                    if (member.MemberId == editMemberId)
                    {
                        memberToEdit = member;
                        break;
                    }
                }
            if (memberToEdit == null)
                {
                    Console.WriteLine("Medlem findes ikke.");
                    break;
                }
                Console.WriteLine(memberToEdit);
                Console.WriteLine("indtast nyt navn:");
                 string newName = Console.ReadLine();

                Console.WriteLine("indtast ny adresse:");
                string newAddress = Console.ReadLine();

                Console.WriteLine("indtast ny email:");
                string newEmail = Console.ReadLine();

                Console.WriteLine("indtast nyt telefonnummer:");
                string newPhone = Console.ReadLine();

                memberToEdit.updateInformation(newName, newAddress, newEmail, newPhone);

                Console.WriteLine($"opdaterer medlem {memberToEdit.MemberId} med ny information...");
               
                break;
            // 7: Opret ny båd
            case 7:
                {
                    Console.WriteLine("opret ny båd:");
                    Console.WriteLine("indtast bådens navn:");
                    string boatName = Console.ReadLine();
                    Console.WriteLine("indtast bådens type:");
                    string boatType = Console.ReadLine();
                    Console.WriteLine("indtast bådens model:");
                    string boatModel = Console.ReadLine();
                    Console.WriteLine("indtast bådens sail nummer:");
                    int sailNumber = int.Parse(Console.ReadLine());
                    Console.WriteLine("indtast bådens motor info:");
                    string motorInfo = Console.ReadLine();
                    Console.WriteLine("indtast bådens byggeår:");
                    int buildYear = int.Parse(Console.ReadLine());
                    Console.WriteLine("indtast bådens længde (i meter):");
                    double length = double.Parse(Console.ReadLine());
                    Console.WriteLine("indtast bådens bredde (i meter):");
                    double width = double.Parse(Console.ReadLine());
                    int newBoatId = boatRepository.GetAll().Count + 1;
                    Boat newBoat = new Boat(newBoatId, boatName, boatType, boatModel, sailNumber, motorInfo, buildYear, length, width);
                    boatRepository.AddBoat(newBoat);
                    Console.WriteLine($"Ny båd oprettet: {newBoat}");
                }
                break;
            // 8: Registrer en skade på en båd
            case 8:
                {
                    foreach (Boat boat in boatRepository.GetAll())
                    {
                        Console.WriteLine($"{boat.BoatId}: {boat.Name}" );
                    }
                Console.WriteLine("indtast bådens ID for at registrere en skade:");
                    int repairBoatId = int.Parse(Console.ReadLine());

                    Boat boatToRepair = null;

                    foreach (Boat boat in boatRepository.GetAll())
                    {
                        if (boat.BoatId == repairBoatId)
                        {
                            boatToRepair = boat;
                            break;
                        }
                    }
                    if (boatToRepair == null)
                    {
                        Console.WriteLine("Båd findes ikke.");
                        break;
                    }
                    Console.WriteLine("indtast beskrivelse af skaden:");
                    string repairDescription = Console.ReadLine();

                    Console.WriteLine("indtast skade ID:");
                    string repairId = Console.ReadLine();

                    boatToRepair.NewRepair(repairDescription, DateTime.Now, repairId);

                    Console.WriteLine($"Ny skade registreret på båd {boatToRepair.Name}: {repairDescription}");
                }
                break;

            // 9: Log ud, så login kommer frem igen
            case 9:
                {
                    Console.WriteLine("log ud");
                    isAdmin = false;
                    LoggedInMember = null;
                }
                break;

        } 
        Console.WriteLine("\r\ntryk på en knap for at fortsætte...");
        Console.ReadKey();
        continue;
    }
            Console.Clear();
            Console.WriteLine("\n===Hillrød Sejlklub ===:");
            Console.WriteLine($"Logget ind som: {LoggedInMember.Name}");
            Console.WriteLine("1. Vis alle både");
            Console.WriteLine("2. Vis alle bookings");
            Console.WriteLine("3. Alle events");
            Console.WriteLine("4. Book en båd");
            Console.WriteLine("5. Log ud");

    Console.WriteLine("vælg en mulighed (1-5) eller tryk på 'q' for at afslutte:");
            // int.Parse laver teksten om til et tal.
            int choice = int.Parse(Console.ReadLine());

            // switch vælger hvad der sker ud fra brugerens valg.
            switch (choice)
            {

                // 1: Vis alle både
                case 1:
                    Console.WriteLine("alle både:");
                    foreach (Boat boat in boatRepository.GetAll())
                    {
                        Console.WriteLine(boat);
                    }
                    break;
                // 2: Vis bookinger, der er i gang
                case 2:
                    Console.WriteLine("alle bookings:");
                    foreach (Booking booking in bookingRepository.GetActive())
                    {
                        Console.WriteLine(booking);
                    }
                    break;


                // 3: Vis alle events
                case 3:
                    Console.WriteLine("ALLE EVENTS:");
                    foreach (Event ev in eventRepository.GetAll())
                    {
                        Console.WriteLine($"Event ID: {ev.Id}, Titel: {ev.Title}");
                    }
                    Console.WriteLine("Indtast Event ID for at tilføje en deltager:");
                    int eventChoiceId = int.Parse(Console.ReadLine());
                    Event selected = eventRepository.GetAll()[eventChoiceId - 1];
                    Console.WriteLine(selected);
                    Console.WriteLine("Vil du tilmelde dig eventet?");
                    Console.WriteLine("ja");
                    Console.WriteLine("nej");
                    string eventChoice = Console.ReadLine();
                    if (eventChoice == "ja")
                    {
                Member selecetedEventMember = LoggedInMember;

                Event seleceted = eventRepository.GetAll()[eventChoiceId - 1];
                seleceted.AddAttendee(selecetedEventMember);
                        Console.WriteLine();
                        Console.WriteLine($"Valgt event: {seleceted.Title}");
                        Console.WriteLine($"deltagere: {string.Join(", ", seleceted.GetAttendees().ConvertAll(m => m.Name))}");
                        
                        
                break;
                    }
                    break;
                // 4: Book en båd (case 4)
                case 4:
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
                   
                {
                        foreach (Booking booking in bookingRepository.GetAll())
                    {
                        if (booking.Boat == boat && booking.EndDate >= DateTime.Now)
                        {
                            Console.WriteLine($" Båd er booket fra {booking.StartDate} til {booking.EndDate}");
                           
                        }
                    }
                }
            }


                    Member selectedMember = LoggedInMember;


                    Console.WriteLine("Indtast Båd ID for at booke:");
                    // Find båden ud fra id.
                    int selectedBoatId = int.Parse(Console.ReadLine());

                    Boat selectedBoat = null;

                    foreach (Boat boat in boatRepository.GetAll())
                    {
                        if (boat.BoatId == selectedBoatId)
                        {
                            selectedBoat = boat;
                            break;
                        }

                    }
                    Console.WriteLine("Valgt båd:");
                    Console.WriteLine(selectedBoat);
                    Console.WriteLine();

                    if (selectedBoat == null)
                    {
                        Console.WriteLine("Båd findes ikke. Kun tilgængelige både kan bookes.");
                        break;
                    }
                    if (selectedBoat.IsSailable() == false)
                    {
                        Console.WriteLine("Båd er ikke tilgængelig. Kun tilgængelige både kan bookes.");
                        break;
                    }
                    {
                        Console.WriteLine("hvor ville du sejle hen?");
                        string destination = Console.ReadLine();



                        Console.WriteLine("Indtast startdato og tid :");
                        DateTime startDate = DateTime.Parse(Console.ReadLine());

                        Console.WriteLine("Indtast slutdato og tid :");
                        DateTime endDate = DateTime.Parse(Console.ReadLine());

                        if (bookingRepository.IsBoatBooked(selectedBoat, startDate, endDate))
                        {
                            Console.WriteLine("Båd er allerede booket i det ønskede tidsrum.");
                            break;
                        }

                        Booking booking = new Booking(bookingRepository.GetActive().Count + 1, startDate, endDate, destination, selectedMember, selectedBoat);
                        bookingRepository.AddBooking(booking);
                        Console.WriteLine($"Booking oprettet: {booking}");

                        break;
                    }


        case 5:
            {
                Console.WriteLine("log ud");
                isAdmin = false;
                LoggedInMember = null;
            }
            break;

        // 5: Afslut programmet
        case 6:
                    running = false;
                    break;

            }
            Console.WriteLine("\r\ntryk på en knap for at fortsætte...");
            Console.ReadKey();
        }
    
    

