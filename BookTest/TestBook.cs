using BookUnitTest;

namespace BookTest
{
    [TestClass]
    public class TestBook
    {
        Book? book;

        [TestInitialize]
        public void BeforeTest()
        {
            book = new Book("C#", 2026);
        }

        [TestMethod]
        public void TestName()
        {
            // Book book = new Book("C#", 2026); - alternativ til at benytte TestInitialize

            // Test at navn med præcis 2 karakterer er valid (minimum længde)
            Assert.AreEqual("C#", book.Name);

            string expected = "C# er sjovt";
            book.Name = expected;
            string actuel = book.Name;
            Assert.AreEqual(expected, actuel);

            // Test at null string kaster en ArgumentException og at fejlbeskeden (message) er korrekt
            ArgumentException ex = Assert.ThrowsExactly<ArgumentException>(() => book.Name = null);
            Assert.AreEqual("Name må ikke være Null eller empty", ex.Message);

            // Test at empty-string kaster en ArgumentException og at fejlbeskeden (message) er korrekt
            ex = Assert.ThrowsExactly<ArgumentException>(() => book.Name = "");
            Assert.AreEqual("Name må ikke være Null eller empty", ex.Message);

            // Test at whitespace-only string kaster en ArgumentException og at fejlbeskeden (message) er korrekt
            ex = Assert.ThrowsExactly<ArgumentException>(() => book.Name = "   ");
            Assert.AreEqual("Name må ikke være Null eller empty", ex.Message);

            // Test at en string length mindre end 2 kaster en ArgumentOutOfRangeException og at fejlbeskeden (message) er korrekt
            ArgumentOutOfRangeException ex1 = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => book.Name = "C");
            Assert.IsTrue(ex1.Message.Contains("Name skal være minst 2 karakter lang"));
        } 

       
        [TestMethod]
        public void TestYear()
        {
            // Book book = new Book("C#", 2026);

            Assert.AreEqual(2026, book.Year);

            // Boundary Tests (Grænsværdi-tests)
            // Test at år 2027 er valid (maximum værdi)
            book.Year = 2027;
            Assert.AreEqual(2027, book.Year);
           
            // Test at år 1100 er valid (minimum værdi)
            book.Year = 1100;
            Assert.AreEqual(1100, book.Year);

            // Test af nedre grænse, der skal kastes en ArgumentOutOfRangeException
            ArgumentOutOfRangeException ex = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => book.Year = 1099);
            Assert.IsTrue(ex.Message.Contains("Year skal være mellem 1100 og 2027"));

            // Test af øvre grænse, der skal kastes en ArgumentOutOfRangeException
            ex = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => book.Year = 2028);
            Assert.IsTrue(ex.Message.Contains("Year skal være mellem 1100 og 2027"));
        }
       

        [TestMethod]
        public void TestConstructor()
        {
            // Test at constructor validerer Name parameter (for kort)
            ArgumentOutOfRangeException ex = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Book("X", 2025));
            Assert.IsTrue(ex.Message.Contains("Name skal være minst 2 karakter lang"));

            // Test at constructor validerer Year parameter
            ex = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Book("Valid", 2050));
            Assert.IsTrue(ex.Message.Contains("Year skal være mellem 1100 og 2027"));
        }        
    }
}
