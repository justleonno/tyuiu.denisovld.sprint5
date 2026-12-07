using Microsoft.VisualStudio.TestTools.UnitTesting;


using tyuiu.denisovld.sprint5.Task4.V19.Lib;

namespace tyuiu.denisovld.sprint5.Task4.V19.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            string lol = @"C:\DataSprint5\InPutDataFileTask4V19.txt";
            FileInfo fileInfo = new FileInfo(lol);
            bool isFile = fileInfo.Exists;
            bool exp = true;
            Assert.AreEqual(true, isFile);
        }
    }
}
