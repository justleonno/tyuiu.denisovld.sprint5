using Microsoft.VisualStudio.TestTools.UnitTesting;

using tyuiu.denisovld.sprint5.Task2.V2.Lib;

namespace tyuiu.denisovld.sprint5.Task2.V2.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            string lol = @"C:\Users\leonnies\AppData\Local\Temp\OutPutFileTask2.csv";
            FileInfo fileInfo = new FileInfo(lol);
            bool isFile = fileInfo.Exists;
            bool exp = true;
            Assert.AreEqual(true, isFile);
        }
    }
}
