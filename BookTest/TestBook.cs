using BookUnitTest;

namespace BookTest
{
    [TestClass]
    public class TestBook
    {
        Book book;

        [TestInitialize]
        public void BeforeTest()
        {
            book = new Book("C#", 2025);
        }

        [TestMethod]
        public void TestName()
        {
           // Book book = new Book("C#", 2025);

            Assert.AreEqual("C#", book.Name);

            string expected = "C# er sjovt";

            book.Name = expected;
            string actuel = book.Name;

            Assert.AreEqual(expected, actuel);

        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestNameArgumentException1()
        {
           // Book book = new Book("C#", 2025);
            book.Name = null;
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestNameArgumentException2()
        {
            //Book book = new Book("C#", 2025);
            book.Name = "";
        }


        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void TestNameArgumentOutOfRangeException()
        {
            //Book book = new Book("C#", 2025);
            book.Name = "C";
        }

        [TestMethod]
        public void TestYear()
        {
           // Book book = new Book("C#", 2025);
            Assert.AreEqual(2025, book.Year);

            book.Year = 1100;
            Assert.AreEqual(1100, book.Year);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void TestYearArgumentOutOfRange1()
        {
            //Book book = new Book("C#", 2025);
            book.Year = 1099;
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void TestYearArgumentOutOfRange2()
        {
            //Book book = new Book("C#", 2025);
            book.Year = 2026;
        }
    }
}
