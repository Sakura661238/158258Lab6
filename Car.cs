using System;
// Car class: encapsulates car properties and behaviors
public class Car
{
    // 1. Private data members (encapsulation: cannot be directly accessed externally)
    private string _make;          // Brand
    private string _model;         // Model
    private string _colour;        // Color
    private string _registrationNumber; // License plate number

    // 2. Parameterized constructor: initializes all data members
    public Car(string make, string model, string colour, string registrationNumber)
    {
        _make = make;
        _model = model;
        _colour = colour;
        _registrationNumber = registrationNumber;
    }

    // 3. Read-only property: RegistrationNumber (only get accessor)
    public string RegistrationNumber
    {
        get { return _registrationNumber; }
        // No set accessor → external code cannot modify the license plate number
    }

    // 4. Validated property: Make (only allow setting when input is non-empty)
    public string Make
    {
        get { return _make; }
        set
        {
            // Validation: only assign when input has actual value (not null/empty string)
            if (!string.IsNullOrEmpty(value))
            {
                _make = value;
            }
            else
            {
                Console.WriteLine("Brand name cannot be empty!");
            }
        }
    }

    // 5. Ordinary properties: Model and Colour (read-write permissions)
    public string Model
    {
        get { return _model; }
        set { _model = value; }
    }

    public string Colour
    {
        get { return _colour; }
        set { _colour = value; }
    }

    // 6. Method: output complete car information
    public string GetCarInfo()
    {
        return $"Car Information:\nBrand: {_make}\nModel: {_model}\nColor: {_colour}\nLicense Plate: {_registrationNumber}";
    }

    // Test the Car class
    public static void Main()
    {
        // Create a Car object (initialized via parameterized constructor)
        Car myCar = new Car("Toyota", "Camry", "White", "A12345");

        // Read read-only property (normal)
        Console.WriteLine("License Plate: " + myCar.RegistrationNumber);

        // Modify Make property (non-empty input, normal)
        myCar.Make = "Honda";
        // Modify Make property (empty input, trigger validation prompt)
        myCar.Make = "";

        // Output complete information
        Console.WriteLine("\n" + myCar.GetCarInfo());
    }
}