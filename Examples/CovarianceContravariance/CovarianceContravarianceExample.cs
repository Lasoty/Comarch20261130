namespace DotNet10ExamplesStarter.Examples.CovarianceContravariance;

internal static class CovarianceContravarianceExample
{
    public static void Run()
    {
        IEnumerable<Car> cars = [new Audi()];
        IEnumerable<Vehicle> vehicles = cars; // IEnumerable<out T> jest kowariantne

        IComparer<Vehicle> vehicleComparer = Comparer<Vehicle>.Create(
            (a, b) => string.Compare(a.Name, b.Name, StringComparison.Ordinal));

        IComparer<Car> carComparer = vehicleComparer; // IComparer<in T> jest kontrwariantnes

        Console.WriteLine(vehicles.First().Name);
        Console.WriteLine(carComparer.Compare(new Car(), new Audi()));
    }

    private class Vehicle
    {
        public virtual string Name => "vehicle";
    };

    private class Car : Vehicle
    {
        public override string Name => "car";
    }

    private sealed class Audi : Car
    {
        public override string Name => "audi";
    }
}
