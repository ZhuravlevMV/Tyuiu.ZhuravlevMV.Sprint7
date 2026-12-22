using System.IO;
using Tyuiu.ZhuravlevMV.Sprint7.Project.V10.Lib;

namespace Tyuiu.ZhuravlevMV.Sprint7.Project.V10.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidStatisticsCalculation()
        {
            DataService ds = new DataService();
            double[] costs = { 1000.0, 2500.5, 500.5 };
            Assert.AreEqual(3, ds.GetOrdersCount(costs));
            Assert.AreEqual(4001.0, ds.GetTotalSum(costs));
            Assert.AreEqual(1333.67, ds.GetAverageCost(costs));
            Assert.AreEqual(500.5, ds.GetMinCost(costs));
            Assert.AreEqual(2500.5, ds.GetMaxCost(costs));
            Assert.AreEqual(1500.0, ds.CalculateOrderCost(500.0, 3));
        }

        [TestMethod]
        public void ValidCsvReadWrite()
        {
            DataService ds = new DataService();
            string tempFile = Path.Combine(Path.GetTempPath(), "TestOrders_ZMV.csv");
            string[,] data = new string[,] { { "101", "Иванов И.И.", "408178101", "г. Тюмень, ул. Ленина 1", "+79001112233", "25.12.2026", "Ноутбук", "50000", "1", "50000" } };
            ds.SaveToCsv(tempFile, data);
            string[,] loaded = ds.LoadFromCsv(tempFile);
            Assert.AreEqual("101", loaded[0, 0]);
            Assert.AreEqual("Ноутбук", loaded[0, 6]);
            File.Delete(tempFile);
        }
    }
}
