using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UIT.InscribirseCompeticion {
    public class ListCompeticionesParaInscribirse_PO : PageObject {

        private By _lugarBy = By.Id("selectLugar");
        private By _tipoDeporteBy = By.Id("selectTipoDeporte");
        private By _searchCompeticionesBy = By.Id("searchCompeticiones");

        private By _precioTotalBy = By.Id("precioTotal");
        private By _inscribirseButtonBy = By.Id("inscribirseButton");

        private By _tableOfCompeticionesBy = By.Id("TableOfCompeticiones");
        private By _noCompeticionesBy = By.Id("NoCompeticiones");

        private IWebElement _lugar() => _driver.FindElement(_lugarBy);
        //this code is a shortcut for:
        // private IWebElement _lugar() {return _driver.FindElement(By.Id("selectLugar"));}

        private IWebElement _tipoDeporte() => _driver.FindElement(_tipoDeporteBy);
        private IWebElement _searchCompeticionesButton() => _driver.FindElement(_searchCompeticionesBy);
        private IWebElement _precioTotal() => _driver.FindElement(_precioTotalBy);
        private IWebElement _inscribirseButton() => _driver.FindElement(_inscribirseButtonBy);


        public ListCompeticionesParaInscribirse_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output) {

        }


        public void FilterCompeticiones(string lugarSelected, string tipoDeporteSelected) {
            //the options of the dropdowns are loaded with the competiciones returned by the API,
            //so we wait till the table of competiciones is shown
            WaitForBeingVisible(_tableOfCompeticionesBy);

            //if no lugar/tipo de deporte is selected then all of them are applicable
            if (lugarSelected == "") lugarSelected = "Todos";
            if (tipoDeporteSelected == "") tipoDeporteSelected = "Todos";

            //create select element object 
            SelectElement selectLugar = new SelectElement(_lugar());
            //select the lugar from the dropdown menu
            selectLugar.SelectByText(lugarSelected);

            SelectElement selectTipoDeporte = new SelectElement(_tipoDeporte());
            selectTipoDeporte.SelectByText(tipoDeporteSelected);

            WaitForBeingClickable(_searchCompeticionesBy);
            _searchCompeticionesButton().Click();
            //we wait for 2 seconds (2000 milliseconds) till the table is reloaded as we have to wait for the API service to be called
            System.Threading.Thread.Sleep(2000);

        }

        public void SelectCompeticiones(List<int> competicionIds) {
            //we wait for till the competiciones are available to be selected 
            foreach (var competicionId in competicionIds) {
                WaitForBeingClickable(By.Id($"competicionAdd_{competicionId}"));
                _driver.FindElement(By.Id($"competicionAdd_{competicionId}")).Click();
            }
        }

        public void Inscribirse() {
            WaitForBeingClickable(_inscribirseButtonBy);
            _inscribirseButton().Click();
        }

        public void ModifyCarrito(int competicionId) {
            WaitForBeingClickable(By.Id($"competicionRemove_{competicionId}"));
            _driver.FindElement(By.Id($"competicionRemove_{competicionId}")).Click();
        }

        public bool CheckListOfCompeticiones(List<string[]> expectedCompeticiones) {

            return CheckBodyTable(expectedCompeticiones, _tableOfCompeticionesBy);
        }

        public bool CheckInscribirseDisabled() {
            //we return true if the button is disabled
            WaitForBeingVisible(_inscribirseButtonBy);
            return !(_inscribirseButton().Enabled);
        }

        public bool CheckCarrito(string precioTotal) {
            WaitForBeingVisible(_precioTotalBy);
            return _precioTotal().Text.Contains(precioTotal);
        }

        public string GetMessageNoCompeticiones() {
            WaitForBeingVisible(_noCompeticionesBy);
            string actualMessage = _driver.FindElement(_noCompeticionesBy).Text;
            return actualMessage;
        }

    }
}