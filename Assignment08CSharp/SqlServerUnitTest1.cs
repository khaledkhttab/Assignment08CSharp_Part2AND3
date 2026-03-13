using Assignment08CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LibrarySystem.Tests
{
    [TestClass]
    public class BookFunctionsTests
    {
        [TestMethod]
        public void GetTitle_Test1()
        {
            Book b = new Book("1", "C#", new[] { "Ahmed" }, DateTime.Now, 100);

            var result = BookFunctions.GetTitle(b);

            Assert.AreEqual("C#", result);
        }

        [TestMethod]
        public void GetTitle_Test2()
        {
            Book b = new Book("2", "Java", new[] { "Ali" }, DateTime.Now, 200);

            var result = BookFunctions.GetTitle(b);

            Assert.AreEqual("Java", result);
        }

        [TestMethod]
        public void GetAuthors_Test1()
        {
            Book b = new Book("1", "C#", new[] { "Ahmed", "Ali" }, DateTime.Now, 100);

            var result = BookFunctions.GetAuthors(b);

            Assert.AreEqual("Ahmed, Ali", result);
        }

        [TestMethod]
        public void GetPrice_Test1()
        {
            Book b = new Book("1", "C#", new[] { "Ahmed" }, DateTime.Now, 300);

            var result = BookFunctions.GetPrice(b);

            Assert.AreEqual("300", result);
        }
    }
}