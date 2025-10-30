using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace WarehouseApp.Tests
{
    [TestClass]
    public class WarehouseTests
    {
        [TestMethod]
        public void AddCargo_ShouldIncreaseCurrentLoad()
        {
            Warehouse w = new Warehouse("Test", "Kyiv", 1000, 200, WarehouseType.Central);
            w.AddCargo(300);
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

    // ?? Додано блок тестів для збереження/читання JSON і CSV
    [TestClass]
    public class WarehouseStorageTests
    {
        private List<Warehouse> sampleData;

        [TestInitialize]
        public void Setup()
        {
            sampleData = new List<Warehouse>
            {
                new Warehouse("Test1", "Kyiv", 100, 50, WarehouseType.Central),
                new Warehouse("Test2", "Lviv", 200, 100, WarehouseType.Regional)
            };
        }

        [TestMethod]
        public void SaveAndLoadJson_ShouldWorkCorrectly()
        {
            string file = "test_warehouses.json";

            WarehouseStorage.SaveJson(file, sampleData);
            List<Warehouse> loaded = WarehouseStorage.LoadJson(file);

            Assert.AreEqual(sampleData.Count, loaded.Count);
            Assert.AreEqual(sampleData[0].Name, loaded[0].Name);
            Assert.AreEqual(sampleData[1].Location, loaded[1].Location);

            if (File.Exists(file))
                File.Delete(file);
        }

        [TestMethod]
        public void SaveAndLoadCsv_ShouldWorkCorrectly()
        {
            string file = "test_warehouses.csv";

            WarehouseStorage.SaveCsv(file, sampleData);
            List<Warehouse> loaded = WarehouseStorage.LoadCsv(file);

            Assert.AreEqual(sampleData.Count, loaded.Count);
            Assert.AreEqual(sampleData[0].Name, loaded[0].Name);
            Assert.AreEqual(sampleData[1].Location, loaded[1].Location);

            if (File.Exists(file))
                File.Delete(file);
        }

        [TestMethod]
        public void LoadJson_WhenFileDoesNotExist_ShouldReturnEmptyList()
        {
            string file = "nonexistent.json";
            List<Warehouse> result = WarehouseStorage.LoadJson(file);
            Assert.AreEqual(0, result.Count);
        }

        [TestMethod]
        public void SaveJson_ShouldCreateFile()
        {
            string file = "check_create.json";
            WarehouseStorage.SaveJson(file, sampleData);

            bool exists = File.Exists(file);
            Assert.IsTrue(exists);

            if (exists)
                File.Delete(file);
        }
    }
}
