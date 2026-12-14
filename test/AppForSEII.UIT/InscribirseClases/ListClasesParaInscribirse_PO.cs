using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UIT.InscribirseClases {
    public class ListClasesParaInscribirse_PO : PageObject {

        private By _tipoDeporteBy = By.Id("selectTipoDeporte");
        private By _monitorBy = By.Id("inputMonitor");
        private By _fechaBy = By.Id("inputFecha");
        private By _searchClasesBy = By.Id("searchClases");

        private By _precioTotalBy = By.Id("precioTotal");
        private By _inscribirseButtonBy = By.Id("inscribirseButton");

        private By _tableOfClasesBy = By.Id("TableOfClases");
        private By _noClasesBy = By.Id("NoClases");

        private IWebElement _tipoDeporte() => _driver.FindElement(_tipoDeporteBy);
        //this code is a shortcut for:
        // private IWebElement _tipoDeporte() {return _driver.FindElement(By.Id("selectTipoDeporte"));}

        private IWebElement _monitor() => _driver.FindElement(_monitorBy);
        private IWebElement _fecha() => _driver.FindElement(_fechaBy);
        private IWebElement _searchClasesButton() => _driver.FindElement(_searchClasesBy);
        private IWebElement _precioTotal() => _driver.FindElement(_precioTotalBy);
        private IWebElement _inscribirseButton() => _driver.FindElement(_inscribirseButtonBy);


        public ListClasesParaInscribirse_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output) {

        }


        public void FilterClases(string tipoDeporteSelected, string monitorFilter, DateTime? fecha) {
            //the classes are loaded calling the API when the page is opened,
            //so we wait till the table of classes is shown
            WaitForBeingVisible(_tableOfClasesBy);

            //if no tipo de deporte is selected then all of them are applicable
            if (tipoDeporteSelected == "") tipoDeporteSelected = "Todos";

            //create select element object
            SelectElement selectTipoDeporte = new SelectElement(_tipoDeporte());
            //select the tipo de deporte from the dropdown menu
            selectTipoDeporte.SelectByText(tipoDeporteSelected);

            _monitor().SendKeys(monitorFilter);

            //the fecha is optional
            if (fecha != null)
                _fecha().SendKeys(fecha.Value.ToString("dd/MM/yyyy"));

            WaitForBeingClickable(_searchClasesBy);
            _searchClasesButton().Click();
            //we wait for 2 seconds (2000 milliseconds) till the table is reloaded as we have to wait for the API service to be called
            System.Threading.Thread.Sleep(2000);

        }

        public void SelectClases(List<int> claseIds) {
            //we wait for till the classes are available to be selected
            foreach (var claseId in claseIds) {
                WaitForBeingClickable(By.Id($"claseToAdd_{claseId}"));
                _driver.FindElement(By.Id($"claseToAdd_{claseId}")).Click();
            }
        }

        public void Inscribirse() {
            WaitForBeingClickable(_inscribirseButtonBy);
            _inscribirseButton().Click();
        }

        public void ModifyCarrito(int claseId) {
            WaitForBeingClickable(By.Id($"claseSelected_{claseId}"));
            _driver.FindElement(By.Id($"claseSelected_{claseId}")).Click();
        }

        public bool CheckListOfClases(List<string[]> expectedClases) {

            return CheckBodyTable(expectedClases, _tableOfClasesBy);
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

        public string GetMessageNoClases() {
            WaitForBeingVisible(_noClasesBy);
            string actualMessage = _driver.FindElement(_noClasesBy).Text;
            return actualMessage;
        }

    }
}