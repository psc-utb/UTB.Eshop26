using Microsoft.AspNetCore.Mvc;
using Moq;
using UTB.Eshop.Application.Abstraction;
using UTB.Eshop.Application.ViewModels;
using UTB.Eshop26.Areas.Security.Controllers;
using UTB.Eshop26.Web.Controllers;
using UTB.Eshop26.Web.Tests.Helpers;

namespace UTB.Eshop26.Web.Tests.Security.Controllers
{
    public class AccountControllerTests
    {

        public class  LoginTests
        {
            [Fact]
            public async Task Login_Positive_UsernameAndPasswordAreValid()
            {
                // Arrange
                var mockISecurityApplicationService = new Mock<IAccountService>();
                mockISecurityApplicationService.Setup(security => security.Login(It.IsAny<LoginViewModel>()))
                                                                          //prvni verze, kdy napevno rekneme, ze login projde
                                                                          .Returns(() => Task<bool>.Run(() => true));


                LoginViewModel loginViewModel = new LoginViewModel()
                {
                    Username = "a",
                    Password = "a"
                };


                AccountController controller = new AccountController(mockISecurityApplicationService.Object);

                //Act
                IActionResult iActionResult = await controller.Login(loginViewModel);


                // Assert
                RedirectToActionResult redirect = Assert.IsType<RedirectToActionResult>(iActionResult);
                Assert.Matches(nameof(HomeController.Index), redirect.ActionName);
                Assert.Matches(nameof(HomeController).Replace(nameof(Controller), String.Empty), redirect.ControllerName);
                Assert.Matches(String.Empty, redirect.RouteValues.Single((pair) => pair.Key == "area").Value.ToString());

            }


            [Fact]
            public async Task Login_Negative_PasswordIsEmpty()
            {
                // Arrange
                var mockISecurityApplicationService = new Mock<IAccountService>();
                mockISecurityApplicationService.Setup(security => security.Login(It.IsAny<LoginViewModel>()))
                                                                          //druha verze, kdy si muzeme testovat, co je v LoginViewModel (toto delame spis jen tehdy, kdy mame setup v samostatne metode -> tzn., ze se pouziva ve vice testech, kde potrebujeme nekdy vratit true a nekdy false)
                                                                          //je zde mozne pouzit i prvni verzi vyse
                                                                          .Returns<LoginViewModel>((loginVM) =>
                                                                          {
                                                                              return Task<bool>.Run(() =>
                                                                              {
                                                                                  if (loginVM.Username != null && loginVM.Username == "a" && loginVM.Password != null && loginVM.Password == "a")
                                                                                  { return true; }
                                                                                  else
                                                                                  { return false; }
                                                                              });
                                                                          });


                LoginViewModel loginViewModel = new LoginViewModel()
                {
                    Username = "a",
                    Password = String.Empty
                };


                AccountController controller = new AccountController(mockISecurityApplicationService.Object);


                //u testovani nevalidniho vstupu (pro unit testy) se pro oddeleni logiky validace a controlleru pridava primo chyba validace do ModelState
                controller.ModelState.AddModelError(nameof(LoginViewModel.Password), $"{nameof(LoginViewModel.Password)} was not set!");


                //Act
                IActionResult iActionResult = await controller.Login(loginViewModel);


                // Assert
                ViewResult viewResult = Assert.IsType<ViewResult>(iActionResult);

                Assert.NotNull(viewResult.Model);
                LoginViewModel? logingVM = viewResult.Model as LoginViewModel;
                Assert.NotNull(logingVM);
                Assert.Matches(loginViewModel.Username, logingVM.Username);
                Assert.Matches(loginViewModel.Password, logingVM.Password);

            }


            [Fact]
            public async Task Login_Negative_PasswordIsEmptyWithValidation()
            {
                // Arrange
                var mockISecurityApplicationService = new Mock<IAccountService>();
                mockISecurityApplicationService.Setup(security => security.Login(It.IsAny<LoginViewModel>()))
                                                                          .Returns(() => Task<bool>.Run(() => true));


                LoginViewModel loginViewModel = new LoginViewModel()
                {
                    Username = "a",
                    Password = String.Empty
                };


                AccountController controller = new AccountController(mockISecurityApplicationService.Object);

                //pokud pouzivate TryValidateModel(model) a chcete jej provest, tak musite nastavit ObjectValidator. Tato varianta ale testuje nejen samotnou metodu, ale i implementaci validace => jedna se o integracni test.
                //(na vstup ObjectValidator muzete nastavit true, aby se validace neprovedla).
                controller.ObjectValidator = new ObjectValidator(false);


                //Act
                controller.TryValidateModel(loginViewModel);
                IActionResult iActionResult = await controller.Login(loginViewModel);


                // Assert
                ViewResult viewResult = Assert.IsType<ViewResult>(iActionResult);

                Assert.NotNull(viewResult.Model);
                LoginViewModel? logingVM = viewResult.Model as LoginViewModel;
                Assert.NotNull(logingVM);
                Assert.Matches(loginViewModel.Username, logingVM.Username);
                Assert.Matches(loginViewModel.Password, logingVM.Password);
                Assert.NotEmpty(controller.ModelState);
                Assert.True(controller.ModelState.ContainsKey(nameof(LoginViewModel.Password)));

            }
        }
        
    }
}
