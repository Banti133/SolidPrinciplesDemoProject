// See https://aka.ms/new-console-template for more information
using SolidPrinciplesDemoProject;

//Console.WriteLine("Hello, World!");

//Single Responsibility
//SingleResponsibility();
static void SingleResponsibility()
{
    BankAccount johnsAccount = new BankAccount(123456);
    johnsAccount.Deposit(500);
    johnsAccount.Withdraw(100);

    StatementPrinter printer = new StatementPrinter();
    printer.Print(johnsAccount);

}

//Open-Closed
//OpenClosed();
static void OpenClosed()
{
    var calculator = new DiscountCalculator();

    double price = 100;

    IDiscount regular = new RegularDiscount();
    IDiscount premium = new PremiumDiscount();
    IDiscount newbie = new NewCustomerDiscount();

    Console.WriteLine("Discount Price for Regular Customer");
    Console.WriteLine(calculator.CalculateDiscount(price, regular));
    Console.WriteLine("Discount Price for Premium Customer");
    Console.WriteLine(calculator.CalculateDiscount(price, premium));
    Console.WriteLine("Discount Price for New Customer");
    Console.WriteLine(calculator.CalculateDiscount(price, newbie));  

}

//Liskov Substitution
//LiskovSubstitution();
static void LiskovSubstitution()
{
    Vehicle vehicle = new GasolineVehicle();
    vehicle.StartEngine();

    vehicle = new ElectricVehicle();
    vehicle.StartEngine();
}


//Interface Segregation
//InterfaceSegregation();
static void InterfaceSegregation()
{
    Console.WriteLine("Librarian:");
    Librarian librarian = new Librarian();
    Book book = new Book()
    {
        BookId = "BK-10001",
        Title = "SOLID Principle using C#",
        Author = "Pranaya Rout",
        ISBN = "ISBN-Demo"
    };
    librarian.AddBook(book);
    librarian.BorrowBook(book.BookId);
    librarian.SearchCatalog("SOLID");
    librarian.ReturnBook(book.BookId);
    librarian.RemoveBook(book.BookId);

    Console.WriteLine("\nMember:");
    Member member = new Member();
    member.BorrowBook(book.BookId);
    member.SearchCatalog("SOLID");
    member.ReturnBook(book.BookId);

    Console.WriteLine("\nGuest:");
    Guest guest = new Guest();
    guest.SearchCatalog("SOLID");
 
}


//Dependency Inversion
DependencyInversion();
static void DependencyInversion()
{
    var local = new LocalStorage();
    var playerFromLocal = new MusicPlayer(local);
    playerFromLocal.Play("SongA.mp3");

    var streaming = new StreamingService();
    var playerFromStreaming = new MusicPlayer(streaming);
    playerFromStreaming.Play("SongB");

    var radio = new RadioStation();
    var radioPlayer = new MusicPlayer(radio);
    radioPlayer.Play("Jazz FM");
  
}