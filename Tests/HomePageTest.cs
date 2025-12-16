using NUnit.Framework;
using SeleniumFramework.Base;
using SeleniumFramework.Pages;
using System;

namespace SeleniumFramework.Tests
{
    [TestFixture]
    public class HomePageTest : BaseTest
    {
        [Test]
        public void ValidateLogin()
        {
            var homePage = new HomePage(Driver);
            homePage.ClickOnRegisterButton();
            String signuptitle= homePage.SignUpScreenValidationText();
                TestContext.WriteLine("Signup title is: " + signuptitle);
            Assert.That(signuptitle, Is.EqualTo("Signing up is easy!"));
        }
        
    }
}

