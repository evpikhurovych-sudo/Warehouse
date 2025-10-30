using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using WarehouseApp;

namespace WarehouseApp.Tests
{
    [TestClass]
    public class WarehouseTests
    {
        [TestMethod]
        public void AddCargo_ShouldIncreaseCurrentLoad()
        {
            // Arrange
            Warehouse w = new Warehouse("Test", "Kyiv", 1000, 200, WarehouseType.Central);

            // Act
            w.AddCargo(300);

            // Assert
            Assert.AreEqual(500, w.CurrentLoad);
        }

        [TestMethod]
        public void RemoveCargo_ShouldDecreaseCurrentLoad()
        {
            Warehouse w = new Warehouse("Test", "Kyiv", 1000, 500, WarehouseType.Central);
            w.RemoveCargo(200);
            Assert.AreEqual(300, w.CurrentLoad);
        }

        [TestMethod]
        public void Parse_ShouldCreateObjectFromString()
        {
            string input = "NewWarehouse;Lviv;800;200;Regional";
            Warehouse w = Warehouse.Parse(input);
            Assert.AreEqual("NewWarehouse", w.Name);
            Assert.AreEqual("Lviv", w.Location);
        }

        [TestMethod]
        public void TryParse_ShouldReturnFalseForInvalidString()
        {
            bool result = Warehouse.TryParse("WrongString", out Warehouse w);
            Assert.IsFalse(result);
            Assert.IsNull(w);
        }

        [TestMethod]
        public void GetObjectCount_ShouldReturnCorrectNumber()
        {
            int before = Warehouse.GetObjectCount();
            Warehouse w = new Warehouse();
            int after = Warehouse.GetObjectCount();
            Assert.AreEqual(before + 1, after);
        }
    }
}
