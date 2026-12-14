using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UIT.AlquilarMaterial {
    public class CreateAlquiler_PO : PageObject {

        private By _nombreBy = By.Id("Nombre");
        private IWebElement FindNombre() => _driver.FindElement(_nombreBy);
        private IWebElement FindApellidos() => _driver.FindElement(By.Id("Apellidos"));
        private IWebElement FindDni() => _driver.FindElement(By.Id("Dni"));
        private IWebElement FindTelefono() => _driver.FindElement(By.Id("Telefono"));
        private IWebElement FindFechaAlquiler() => _driver.FindElement(By.Id("FechaAlquiler"));
        private IWebElement FindMetodoPago() => _driver.FindElement(By.Id("MetodoPago"));
        private IWebElement FindDatosPago() => _driver.FindElement(By.Id("DatosPago"));

        private By _messageError = By.Id("MessageError");
        private By _validationError = By.Id("ValidationError");
        private By _modalBy = By.Id("DialogOKSaveDelete");

        public CreateAlquiler_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output) {
        }

        //the page is first shown as static html (without the selected materiales) and then it becomes
        //interactive; then nombre, apellidos and telefono are retrieved from the profile of the user (calling the API).
        //So we wait till the selected materiales are shown and the nombre is loaded;
        //otherwise they would overwrite the values written by the test
        private void WaitForFormLoaded() {
            WaitForBeingVisible(_nombreBy);
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => {
                try {
                    return d.FindElements(By.CssSelector("#TableOfAlquilerItems tbody tr")).Count > 0
                        && !string.IsNullOrEmpty(FindNombre().GetAttribute("value"));
                }
                catch (StaleElementReferenceException) {
                    return false; // DOM changed while checking, retry
                }
            });
        }

        public void FillInAlquilerInfo(string nombre, string apellidos, string dni, string telefono,
            string metodoPago, string datosPago) {
            WaitForFormLoaded();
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
                    ReplaceText(FindTelefono(), telefono);
                    System.Threading.Thread.Sleep(500); //time for the page to overwrite them
                    return FindNombre().GetAttribute("value") == nombre &&
                    FindApellidos().GetAttribute("value") == apellidos &&
                    FindDni().GetAttribute("value") == dni &&
                    FindTelefono().GetAttribute("value") == telefono;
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

            //the field DatosPago is not shown when paying with Efectivo or Metálico
            if (datosPago != "")
                ReplaceText(FindDatosPago(), datosPago);
        }

        public void FillInFechaAlquiler(DateTime fechaAlquiler) {
            WaitForFormLoaded();
            //Tab: we leave the field so that the change event is fired and the date is checked
            FindFechaAlquiler().SendKeys(fechaAlquiler.ToString("dd/MM/yyyy") + Keys.Tab);
        }

        public void FillInDescripcion(string descripcion, int materialId) {
            _driver.FindElement(By.Id("descripcion_" + materialId)).SendKeys(descripcion);
        }


        public void PressFinalizarAlquiler() {
            WaitForBeingClickable(By.Id("Submit"));
            _driver.FindElement(By.Id("Submit")).Click();
        }



        public void PressModifyMateriales() {

            WaitForBeingClickable(By.Id("ModifyMateriales"));
            _driver.FindElement(By.Id("ModifyMateriales")).Click();
        }

        public void RemoveMaterial(int materialId) {
            //we wait till the page is interactive before removing the material
            WaitForFormLoaded();
            WaitForBeingClickable(By.Id($"removeMaterial_{materialId}"));
            _driver.FindElement(By.Id($"removeMaterial_{materialId}")).Click();
            //we wait till the row of the material is removed from the table
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => d.FindElements(By.Id($"MaterialData_{materialId}")).Count == 0);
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

        public bool CheckFechaNoValida(string expectedTitle, string expectedMessage) {
            //it returns true if the modal dialog for an incorrect fecha is shown
            return CheckModalTitleText(expectedTitle, _modalBy) && CheckModalBodyText(expectedMessage, _modalBy);
        }

        public bool CheckListOfAlquilerItems(List<string[]> expectedAlquilerItems) {
            return CheckBodyTable(expectedAlquilerItems, By.Id("TableOfAlquilerItems"));
        }

        //errors checked by the page (nombre, apellidos, datos del pago)
        public string ReturnMessageError() {
            WaitForBeingVisible(_messageError);
            var error = _driver.FindElement(_messageError);
            return error.Text;

        }

        //errors of the DataAnnotations of the DTO (dni, telefono)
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