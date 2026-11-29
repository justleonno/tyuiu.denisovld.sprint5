
using Microsoft.VisualStudio.TestTools.UnitTesting;
using tyuiu.denisovld.sprint5.Task0.V26.Lib;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;
namespace tyuiu.denisovld.sprint5.Task0.V26.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            string lol = @"C:\Users\leonnies\AppData\Local\Temp\OutPutFileTask0.txt";
            FileInfo fileInfo = new FileInfo(lol);
            bool isFile = fileInfo.Exists;
            bool exp = true;
            Assert.AreEqual(true, isFile);


        }
    }
}
