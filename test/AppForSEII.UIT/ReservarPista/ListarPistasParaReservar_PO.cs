using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UIT.ReservarPista {
    public class ListarPistasParaReservar_PO : PageObject {

        private By _tipoDeporteBy = By.Id("inputTipoDeporte");
        private By _fechaBy = By.Id("inputFecha");
        private By _searchPistasBy = By.Id("searchPistas");

        private By _precioTotalBy = By.Id("PrecioTotal");
        private By _hacerReservaButtonBy = By.Id("hacerReservaButton");

        private By _tableOfPistasBy = By.Id("TableOfPistas");
        private By _noPistasBy = By.Id("NoPistas");
        private By _messageErrorBy = By.Id("ErrorShown");

        private IWebElement _tipoDeporte() => _driver.FindElement(_tipoDeporteBy);
        //this code is a shortcut for:
        // private IWebElement _tipoDeporte() {return _driver.FindElement(By.Id("inputTipoDeporte"));}

        private IWebElement _fecha() => _driver.FindElement(_fechaBy);
        private IWebElement _searchPistasButton() => _driver.FindElement(_searchPistasBy);
        private IWebElement _precioTotal() => _driver.FindElement(_precioTotalBy);
        private IWebElement _hacerReservaButton() => _driver.FindElement(_hacerReservaButtonBy);


        public ListarPistasParaReservar_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output) {

        }


        public void FilterPistas(string tipoDeporteFilter, DateTime fecha) {
            //the pistas of today are loaded calling the API when the page is shown,
            //so we wait till the table of pistas is shown
            WaitForBeingVisible(_tableOfPistasBy);

            //if no tipo de deporte is written then all of them are applicable
            ReplaceText(_tipoDeporte(), tipoDeporteFilter);

            //the date of the reserva is written in the datepicker
            _fecha().SendKeys(fecha.ToString("dd/MM/yyyy"));

            WaitForBeingClickable(_searchPistasBy);
            _searchPistasButton().Click();
            //we wait for 2 seconds (2000 milliseconds) till the table is reloaded as we have to wait for the API service to be called
            System.Threading.Thread.Sleep(2000);

        }

        public void SelectPistas(List<string> nombresPistas) {
            //we wait for till the pistas are available to be selected 
            foreach (var nombrePista in nombresPistas) {
                WaitForBeingClickable(By.Id($"pistaToReserve_{nombrePista}"));
                _driver.FindElement(By.Id($"pistaToReserve_{nombrePista}")).Click();
            }
        }

        public void HacerReserva() {
            WaitForBeingClickable(_hacerReservaButtonBy);
            _hacerReservaButton().Click();
        }

        public void ModifyCarrito(string nombrePista) {
            WaitForBeingClickable(By.Id($"PistaSelected_{nombrePista}"));
            _driver.FindElement(By.Id($"PistaSelected_{nombrePista}")).Click();
        }

        public bool CheckListOfPistas(List<string[]> expectedPistas) {

            return CheckBodyTable(expectedPistas, _tableOfPistasBy);
        }

        public bool CheckHacerReservaDisabled() {
            //we return true if the button is disabled
            WaitForBeingVisible(_hacerReservaButtonBy);
            return !(_hacerReservaButton().Enabled);
        }

        public bool CheckCarrito(string precioTotal) {
            WaitForBeingVisible(_precioTotalBy);
            return _precioTotal().Text.Contains(precioTotal);
        }

        public string GetMessageNoPistas() {
            WaitForBeingVisible(_noPistasBy);
            string actualMessage = _driver.FindElement(_noPistasBy).Text;
            return actualMessage;
        }

        public string GetMessageError() {
            WaitForBeingVisible(_messageErrorBy);
            string actualMessage = _driver.FindElement(_messageErrorBy).Text;
            return actualMessage;
        }

        //it selects the whole text of the input, deletes it and writes the new value
        private void ReplaceText(IWebElement input, string text) {
            input.SendKeys(Keys.Control + "a");
            input.SendKeys(Keys.Delete);
            input.SendKeys(text);
        }

    }
}
