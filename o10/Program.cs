using o10;
internal class Program
{
    private static void Main(string[] args)
    {
        List<Car> garage = new List<Car>();
        garage.Add(new Car("Charger"));
        garage.Add(new Car("Corvette"));
        garage.Add(new Car("Cobra"));

        foreach (Car car in garage)
        {
            Console.WriteLine(car.Model);
        }
    }
}