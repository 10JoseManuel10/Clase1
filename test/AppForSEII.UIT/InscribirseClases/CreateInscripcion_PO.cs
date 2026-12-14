using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UIT.InscribirseClases {
    public class CreateInscripcion_PO : PageObject {

        private By _nombreBy = By.Id("Nombre");
        private IWebElement FindNombre() => _driver.FindElement(_nombreBy);
        private IWebElement FindApellidos() => _driver.FindElement(By.Id("Apellidos"));
        private IWebElement FindDni() => _driver.FindElement(By.Id("Dni"));
        private IWebElement FindMetodoPago() => _driver.FindElement(By.Id("MetodoPago"));
        private IWebElement FindDatosPago() => _driver.FindElement(By.Id("DatosPago"));

        private By _errorsShown = By.Id("ErrorsShown");
        private By _validationError = By.Id("ValidationError");

        public CreateInscripcion_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output) {
        }

        public void FillInInscripcionInfo(string nombre, string apellidos, string dni,
            string metodoPago, string datosPago) {
            WaitForBeingVisible(_nombreBy);
            //the page is first shown as static html (without the selected classes) and then it becomes
            //interactive; then nombre and apellidos are retrieved from the profile of the user (calling the API).
            //So we wait till the selected classes are shown and the nombre is loaded;
            //otherwise they would overwrite the values written by the test
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => {
                try {
                    return d.FindElements(By.CssSelector("#TableOfInscripcionItems tbody tr")).Count > 0
                        && !string.IsNullOrEmpty(FindNombre().GetAttribute("value"));
                }
                catch (StaleElementReferenceException) {
                    return false; // DOM changed while checking, retry
                }
            });
            //then they are deleted before writing the new values
            //the page may overwrite the values written by the test when it is rendered again
            //(it becomes interactive and loads the profile of the user), so we write them
            //again till they are kept
            var waitValuesKept = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            waitValuesKept.Until(d => {
                try {
                    ReplaceText(FindNombre(), nombre);
                    ReplaceText(FindApellidos(), apellidos);
                    ReplaceText(FindDni(), dni);
                    System.Threading.Thread.Sleep(500); //time for the page to overwrite them
                    return FindNombre().GetAttribute("value") == nombre &&
                    FindApellidos().GetAttribute("value") == apellidos &&
                    FindDni().GetAttribute("value") == dni;
                }
                catch (StaleElementReferenceException) {
                    return false; // DOM changed while writing, retry
                }
                catch (UnknownErrorException) {
                    return false; // DOM changed while writing, retry
                }
            });

            //create select element object
            SelectElement selectElement = new SelectElement(FindMetodoPago());

            //select the metodo de pago from the dropdown menu
            selectElement.SelectByText(metodoPago);

            ReplaceText(FindDatosPago(), datosPago);
        }

        public void FillInPlazas(int plazas, int claseId) {
            //the input has the value 1 by default, so it is deleted before writing the new value
            ReplaceText(_driver.FindElement(By.Id("plazas_" + claseId)), plazas.ToString());
        }

        public void FillInObservaciones(string observaciones, int claseId) {
            _driver.FindElement(By.Id("observaciones_" + claseId)).SendKeys(observaciones);
        }


        public void PressGuardar() {
            WaitForBeingClickable(By.Id("Submit"));
            _driver.FindElement(By.Id("Submit")).Click();
        }



        public void PressModifyClases() {

            WaitForBeingClickable(By.Id("ModifyClases"));
            _driver.FindElement(By.Id("ModifyClases")).Click();
        }

        public void RemoveClase(int claseId) {
            WaitForBeingClickable(By.Id($"removeClase_{claseId}"));
            _driver.FindElement(By.Id($"removeClase_{claseId}")).Click();
        }

        public bool CheckPrecioTotal(string precioTotal) {
            WaitForBeingVisible(By.Id("PrecioTotal"));
            return _driver.FindElement(By.Id("PrecioTotal")).Text.Contains(precioTotal);
        }

        public bool CheckDatosPago(string datosPago) {
            //it returns true if the value written in DatosPago has not been lost
            WaitForBeingVisible(By.Id("DatosPago"));
            return FindDatosPago().GetAttribute("value") == datosPago;
        }

        public bool CheckListOfInscripcionItems(List<string[]> expectedInscripcionItems) {
            return CheckBodyTable(expectedInscripcionItems, By.Id("TableOfInscripcionItems"));
        }

        public string ReturnErrorsShown() {
            WaitForBeingVisible(_errorsShown);
            var error = _driver.FindElement(_errorsShown);
            return error.Text;

        }

        public string ReturnValidationError() {
            WaitForBeingVisible(_validationError);
            var error = _driver.FindElement(_validationError);
            return error.Text;

        }

        //it selects the whole text of the input, deletes it and writes the new value
        private void ReplaceText(IWebElement input, string text) {
            input.SendKeys(Keys.Control + "a");
            input.SendKeys(Keys.Delete);
            input.SendKeys(text);
        }

    }
}