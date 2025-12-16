using OpenQA.Selenium;
using SeleniumExtras.PageObjects;

namespace SeleniumFramework.Pages
{
        public class HomePage
        {
            private IWebDriver driver;

            public HomePage(IWebDriver driver)
            {
                this.driver = driver;
                PageFactory.InitElements(driver, this);
            }

            [FindsBy (How= How.XPath, Using= "//a[normalize-space()='Register']")]
            public IWebElement RegisterButton { get; set; } = null!;

            [FindsBy (How= How.XPath, Using= "//h1[normalize-space()='Signing up is easy!']")]
            public IWebElement SignUpText { get; set; } = null!;

            public void ClickOnRegisterButton(){

                RegisterButton.Click();
            }

            public string SignUpScreenValidationText(){

                return SignUpText.Text;
            }          
        
        }

}
