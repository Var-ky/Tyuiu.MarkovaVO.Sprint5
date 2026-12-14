using Tyuiu.MarkovaVO.Sprint5.Task1.V12.Lib;

namespace Tyuiu.MarkovaVO.Sprint5.Task1.V12.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            string path = @"C:\Users\user\source\repos\Tyuiu.MarkovaVO.Sprint5\Tyuiu.MarkovaVO.Sprint5.Task1.V12\bin\Debug\OutPutFileTask1.txt";
            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);
        }
    }
}
