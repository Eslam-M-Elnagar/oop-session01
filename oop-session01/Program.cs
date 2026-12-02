
// =====================================================================
//  OOP 01 - Smart Delivery Management System
// =====================================================================

#region Part 01 : Theoretical Questions

#region Question 1
/*
 Code:
     public struct DeliveryAddress { public string City; public string Street; }
     public class Customer { public string Name; }

 a) What happens when a DeliveryAddress variable is copied into another
    variable and the copy is modified?

    DeliveryAddress is a struct, i.e. a VALUE type. Assigning it to another
    variable copies all of its data into a new, separate piece of memory.
    The two variables are completely independent, so modifying the copy
    does NOT change the original.

 b) What happens when a Customer variable is copied into another variable
    and one variable modifies the object?

    Customer is a class, i.e. a REFERENCE type. Assigning it copies only the
    reference (the address), not the object. Both variables point to the
    SAME object on the heap, so a change made through one variable is
    visible through the other.
*/
#endregion

#region Question 2
/*
 Code:
     public class Shipment
     {
         public string Description;
         public double Weight;
         public decimal DeliveryFee;
     }

 a) Problems from an encapsulation perspective:
    1. All fields are public, so any code can read or change the internal
       state directly.
    2. There is no validation: Description can be null/empty/whitespace,
       and Weight or DeliveryFee can be zero or negative.
    3. There is no access control: nothing can be read-only or have a
       restricted setter (e.g. DeliveryFee should change only through a
       method that checks the rules).
    4. The internal representation is exposed, so changing a field's type
       or storage later breaks every class that uses it.

 b) How private fields and public properties improve the design:
    - The data is hidden in private fields and reached only through
      properties.
    - A setter can validate and keep the previous valid value, so the object
      is never in an invalid state.
    - A property can be get-only or have a private set (different access
      levels for reading and writing).
    - Calculated values (like EstimatedCost) can be exposed without storing
      them in a field.
    - The internals can change without breaking the code that uses the class.
*/
#endregion

#endregion

#region Part 02 : Practical

#region 1) DeliveryAddress (struct)
public struct DeliveryAddress
{
    public string City;
    public string Street;
    public int BuildingNumber;

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public string GetFullAddress()
    {
        return $"{BuildingNumber} {Street}, {City}";
    }
}
#endregion

#region 2 + 3 + 4) Shipment (class)
public class Shipment
{
    #region 2) Private fields and public properties (encapsulation)

    private readonly string _trackingCode;
    private string _description = "Unknown";
    private double _weight = 1;
    private decimal _deliveryFee = 50;

  
    public string TrackingCode
    {
        get { return _trackingCode; }
    }

    
    public string Description
    {
        get { return _description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _description = value;
        }
    }


    public double Weight
    {
        get { return _weight; }
        set
        {
            if (value > 0)
                _weight = value;
        }
    }

    
    public decimal DeliveryFee
    {
        get { return _deliveryFee; }
        private set
        {
            if (value > 0)
                _deliveryFee = value;
        }
    }

   
    public DeliveryAddress Destination { get; set; }

    
    public decimal EstimatedCost
    {
        get { return DeliveryFee + (decimal)(Weight * 5); }
    }

    #endregion

    #region 3) Constructors (overloading)

    
    public Shipment(string trackingCode)
        : this(trackingCode, "Unknown", 1, 50m,
               new DeliveryAddress("Unknown", "Unknown", 0))
    {
    }

    
    public Shipment(string trackingCode, string description, double weight,
                    decimal deliveryFee, DeliveryAddress destination)
    {
        
        if (string.IsNullOrWhiteSpace(trackingCode))
            throw new ArgumentException(
                "TrackingCode cannot be null, empty, or whitespace.",
                nameof(trackingCode));

        _trackingCode = trackingCode;

       
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    #endregion

    #region 4) Methods

   
    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
            DeliveryFee = newFee;
    }

    public void PrintShipment()
    {
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight} KG");
        Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
        Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }

    #endregion
}
#endregion

#region 5) DeliveryCenter (class)
public class DeliveryCenter
{
    private const int MaxShipments = 10;
    private readonly Shipment?[] _shipments = new Shipment?[MaxShipments];

    
    public Shipment? this[int index]
    {
        get
        {
            if (index < 0 || index >= _shipments.Length)
                return null;

            return _shipments[index];
        }
        set
        {
            if (index >= 0 && index < _shipments.Length)
                _shipments[index] = value;
        }
    }

   
    public Shipment? this[string trackingCode]
    {
        get
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                return null;

            foreach (Shipment? shipment in _shipments)
            {
                if (shipment != null &&
                    string.Equals(shipment.TrackingCode, trackingCode,
                                  StringComparison.OrdinalIgnoreCase))
                {
                    return shipment;
                }
            }

            return null;
        }
    }

    
    public bool AddShipment(Shipment shipment)
    {
        if (shipment == null)
            return false;

        for (int i = 0; i < _shipments.Length; i++)
        {
            if (_shipments[i] == null)
            {
                _shipments[i] = shipment;
                return true;
            }
        }

        return false;
    }
}
#endregion

#region 6) Main (console application)
public class Program
{
    public static void Main(string[] args)
    {
       

        // a) Create a DeliveryCenter object
        DeliveryCenter center = new DeliveryCenter();

        // b) + c) Read data for three shipments, create each one, add it
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"Enter Shipment {i} Data");

            string trackingCode = ReadText("Tracking Code");
            string description = ReadText("Description");
            double weight = ReadPositiveDouble("Weight");
            decimal deliveryFee = ReadPositiveDecimal("Delivery Fee");
            string city = ReadText("City");
            string street = ReadText("Street");
            int buildingNumber = ReadPositiveInt("Building Number");

            DeliveryAddress destination =
                new DeliveryAddress(city, street, buildingNumber);

            Shipment shipment = new Shipment(
                trackingCode, description, weight, deliveryFee, destination);

            if (center.AddShipment(shipment))
                Console.WriteLine("Shipment added successfully.");
            else
                Console.WriteLine("Delivery center is full.");

            Console.WriteLine();
        }

        // d) Print the three shipments using the integer indexer
        Console.WriteLine("--- All Shipments ---");
        for (int i = 0; i < 3; i++)
        {
            Shipment? shipment = center[i];

            if (shipment != null)
            {
                shipment.PrintShipment();
                Console.WriteLine();
            }
        }

        // e) Ask the user to enter a tracking code
        Console.Write("Enter a tracking code to search: ");
        string searchCode = (Console.ReadLine() ?? "").Trim();

        // f) Search for the shipment using the string indexer
        Shipment? found = center[searchCode];

        // g) Print the shipment when found, or "Shipment not found."
        if (found != null)
            Console.WriteLine($"Shipment found: {found.TrackingCode} - {found.Description}");
        else
            Console.WriteLine("Shipment not found.");

        Console.WriteLine();

        // h) Demonstrate the DeliveryAddress struct copy behavior
        Console.WriteLine("--- Struct Copy Test ---");

        DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);
        DeliveryAddress copy = original;           
        copy.Street = "Makram Ebeid Street";       
        copy.BuildingNumber = 20;

        Console.WriteLine($"Original Address: {original.GetFullAddress()}");
        Console.WriteLine($"Copied Address: {copy.GetFullAddress()}");
    }

    #region Input helpers (keep asking until the value is valid)

    private static string ReadText(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            string? input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();

            Console.WriteLine("  Value cannot be empty. Try again.");
        }
    }

    private static double ReadPositiveDouble(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");

            if (double.TryParse(Console.ReadLine(), out double value) && value > 0)
                return value;

            Console.WriteLine("  Enter a number greater than 0.");
        }
    }

    private static decimal ReadPositiveDecimal(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");

            if (decimal.TryParse(Console.ReadLine(), out decimal value) && value > 0)
                return value;

            Console.WriteLine("  Enter a number greater than 0.");
        }
    }

    private static int ReadPositiveInt(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");

            if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
                return value;

            Console.WriteLine("  Enter a whole number greater than 0.");
        }
    }

    #endregion
}
#endregion

#endregion
