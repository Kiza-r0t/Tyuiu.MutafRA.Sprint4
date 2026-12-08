using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MutafRA.Sprint4.Task0.V16.Lib;

namespace Tyuiu.MutafRA.Sprint4.Task0.V16.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalc()
        {
            DataService ds = new DataService();

            // Массив из задания
            int[] array = { 2, 6, 2, 3, 4, 5, 4, 9, 7, 8 };

            // Ожидаемый результат (2*6*2*4*4*8 = 3072)
            int wait = 3072;

            int res = ds.GetMultEvenArrEl(array);

            Assert.AreEqual(wait, res);
        }
    }
}