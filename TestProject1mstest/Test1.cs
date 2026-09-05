using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourWithJoy.Models;

namespace TestProject1mstest
{
    [TestClass]
    public class UserTests
    {
        [TestMethod]
        public void User_Object_Creation_Test()
        {
            // Arrange
            User user = new User();
            user.FullName = "Arif";
            user.Email = "arif@gmail.com";
            user.Password = "123456";
            user.Role = "User";

            // Assert
            Assert.AreEqual("Arif", user.FullName);
            Assert.AreEqual("arif@gmail.com", user.Email);
            Assert.AreEqual("User", user.Role);
        }
    }
}