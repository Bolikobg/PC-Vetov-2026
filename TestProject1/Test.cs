namespace Presents.Tests
{
    using NUnit.Framework;
    using System;
    using Presents;

    public class PresentsTests
    {
        private Bag bag;
        private Present present;
        [SetUp]
        public void Setup()
        {
            bag = new Bag();
            present = new Present("Book", 10);
        }
        [Test]
        public void TestBag_NullException()
        {
            Assert.Throws<ArgumentNullException>(() => bag.Create(null));
        }
        [Test]
        public void TestBag_InvalidOperationException()
        {
            bag.Create(present);
            Assert.Throws<InvalidOperationException>(() => bag.Create(present));
        }
        [Test]
        public void TestBag_SuccessAddedPresent()
        {
            string pres = bag.Create(present);
            Assert.That($"Successfully added present {present.Name}.", Is.EqualTo(pres));
            Assert.That(1, Is.EqualTo(bag.GetPresents().Count));
        }
        [Test]
        public void TestBag_SuccessRemove()
        {
            bag.Create(present);
            bag.Remove(present);
            Assert.That(0, Is.EqualTo(bag.GetPresents().Count));
        }
        [Test]
        public void TestBag_NonexistentPresent()
        {
            Assert.That(false, Is.EqualTo(bag.Remove(present)));
        }
    }
}