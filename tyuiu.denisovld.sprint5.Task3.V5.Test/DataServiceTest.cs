using Microsoft.VisualStudio.TestTools.UnitTesting;


using tyuiu.denisovld.sprint5.Task3.V5.Lib;

namespace tyuiu.denisovld.sprint5.Task3.V5.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            string lol = @"C:\Users\leonnies\AppData\Local\Temp\OutPutFileTask3.bin";
            FileInfo fileInfo = new FileInfo(lol);
            bool isFile = fileInfo.Exists;
            bool exp = true;
            Assert.AreEqual(true, isFile);
        }
    }
}
