using System.ComponentModel.DataAnnotations;


namespace Test2
{
    using NUnit.Framework;
    using RepairShop;

    public class Tests
    {
        private Car car;
        private Garage garage;
        [SetUp]
        public void Setup()
        {
            car = new Car("Car",1);
            garage = new Garage("Garage", 5);
        }

        [Test]
        public void TestGarage_CountCheck()
        {
            garage.AddCar(car);
            Assert.That(garage.CarsInGarage, Is.EqualTo(1));
        }
        [Test]
        public void TestGarage_ThrowExceptionWhenFull()
        {
            garage.AddCar(car);
            garage.AddCar(new Car("Car2", 1));
            garage.AddCar(new Car("Car3", 1));
            garage.AddCar(new Car("Car4", 1));
            garage.AddCar(new Car("Car5", 1));
            Assert.Throws<InvalidOperationException>(() => garage.AddCar(new Car("Car6", 1)));
        }
        [Test]
        public void TestGarage_CheckIssuesOfCar()
        {
            garage.AddCar(car);
            garage.FixCar("Car");
            Assert.That(car.NumberOfIssues, Is.EqualTo(0));
        }
        [Test]
        public void TestGarage_InvalidName()
        {
            Assert.Throws<InvalidOperationException>(() => garage.FixCar("BMW"));
        }
        [Test]
        public void TestGarage_RemoveFixedCars()
        {
            garage.AddCar(new Car("BMW", 0));
            garage.AddCar(new Car("Audi", 0));
            garage.AddCar(new Car("Mercedes", 2));
            Assert.That(garage.RemoveFixedCar, Is.EqualTo(2));
            Assert.That(garage.CarsInGarage, Is.EqualTo(1));
        }
        [Test]
        public void TestGarage_ReportWorkingRight()
        {
            garage.AddCar(new Car("BMW", 2));
            garage.AddCar(new Car("Audi", 3));
            Assert.That(garage.Report, Is.EqualTo("There are 2 which are not fixed: BMW, Audi."));
        }
    }
}
