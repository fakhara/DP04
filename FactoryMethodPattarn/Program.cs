namespace DP04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Användning
            var vehicle1 = VehicleFactory.CreateVehicle("car");
            vehicle1.Drive();
            var vehicle2 = VehicleFactory.CreateVehicle("bike");
            vehicle2.Drive();
        }

    }
    // Product
    interface IVehicle { void Drive(); }

    // Concrete Products
    class Car : IVehicle { public void Drive() => Console.WriteLine("Kör bil"); }
    class Bike : IVehicle { public void Drive() => Console.WriteLine("Cyklar"); }

    // Factory
    class VehicleFactory
    {
        public static IVehicle CreateVehicle(string type) => type.ToLower() switch
        {
            "car" => new Car(),
            "bike" => new Bike(),
            _ => throw new ArgumentException("Okänd typ")
        };
    }


}
