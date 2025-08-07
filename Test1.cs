using Microsoft.VisualStudio.TestTools.UnitTesting;
using DemoEmailValidation;

namespace EmailValidation.MSTestProject
{
    [TestClass]
    public class Test1
    {
        [TestMethod]
        public void TestValidEmail()
        {
            var result = EmailValidator.IsValid("test@example.com");
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void TestInvalidEmail()
        {
            var result = EmailValidator.IsValid("testexample.com");
            Assert.IsFalse(result);
        }
    }
}