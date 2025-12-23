using Tyuiu.NeupokoevSV.Sprint6.Review.V10.Lib;
namespace Tyuiu.NeupokoevSV.Sprint6.Review.V10.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMatrix()
        {
            DataService ds = new DataService();
            int[,] mas = new int[5, 5] { { 3, 1, 4, 8, 1 },
                                          { 3, 2, 4, 9, 6 },
                                          { 1, 6, 4, 4, 3 },
                                          { 3, 5, 1, 6, 9 },
                                          { 3, 2, 4, 2, 5 } };
            int res = ds.GetMatrix(mas, 4, 1, 5);
            int wait = 2;
            Assert.AreEqual(res, wait);

        }

    }
}
