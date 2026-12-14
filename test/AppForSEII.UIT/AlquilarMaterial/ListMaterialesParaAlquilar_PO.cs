using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UIT.AlquilarMaterial {
    public class ListMaterialesParaAlquilar_PO : PageObject {

        private By _precioMaximoBy = By.Id("precioMaximo");
        private By _idTipoMaterialBy = By.Id("idTipoMaterial");
        private By _searchMaterialesBy = By.Id("SearchMateriales");

        private By _precioTotalBy = By.Id("PrecioTotal");
        private By _realizarAlquilerButtonBy = By.Id("ContinuarAlquiler");

        private By _tableOfMaterialesBy = By.Id("TableOfMateriales");
        private By _noMaterialesBy = By.Id("NoMaterialesAlert");
        private By _noDisponibleBy = By.Id("NoDisponibleAlert");

        private IWebElement _precioMaximo() => _driver.FindElement(_precioMaximoBy);
        //this code is a shortcut for:
        // private IWebElement _precioMaximo() {return _driver.FindElement(By.Id("precioMaximo"));}

        private IWebElement _idTipoMaterial() => _driver.FindElement(_idTipoMaterialBy);
        private IWebElement _searchMaterialesButton() => _driver.FindElement(_searchMaterialesBy);
        private IWebElement _precioTotal() => _driver.FindElement(_precioTotalBy);
        private IWebElement _realizarAlquilerButton() => _driver.FindElement(_realizarAlquilerButtonBy);


        public ListMaterialesParaAlquilar_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output) {

        }


        public void FilterMateriales(string precioMaximo, string idTipoMaterial) {
            //we wait till the table of materiales is shown
            WaitForBeingVisible(_tableOfMaterialesBy);

            _precioMaximo().SendKeys(precioMaximo);
            _idTipoMaterial().SendKeys(idTipoMaterial);

            WaitForBeingClickable(_searchMaterialesBy);
            _searchMaterialesButton().Click();
            //we wait for 2 seconds (2000 milliseconds) till the table is reloaded as we have to wait for the API service to be called
            System.Threading.Thread.Sleep(2000);

        }

        public void SelectMateriales(List<int> materialIds) {
            //we wait for till the materiales are available to be selected
            //(if a materialId is repeated, one more unit of that material is added to the carrito)
            foreach (var materialId in materialIds) {
                WaitForBeingClickable(By.Id($"materialToRent_{materialId}"));
                _driver.FindElement(By.Id($"materialToRent_{materialId}")).Click();
            }
        }

        public void RealizarAlquiler() {
            WaitForBeingClickable(_realizarAlquilerButtonBy);
            _realizarAlquilerButton().Click();
        }

        public void ModifyCarrito(int materialId) {
            WaitForBeingClickable(By.Id($"removeMaterial_{materialId}"));
            _driver.FindElement(By.Id($"removeMaterial_{materialId}")).Click();
            //wait until the material has been removed from the carrito
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => d.FindElements(By.Id($"removeMaterial_{materialId}")).Count == 0);
        }

        public bool CheckListOfMateriales(List<string[]> expectedMateriales) {

            return CheckBodyTable(expectedMateriales, _tableOfMaterialesBy);
        }

        public bool CheckRealizarAlquilerDisabled() {
            //we return true if the button is disabled
            WaitForBeingVisible(_realizarAlquilerButtonBy);
            return !(_realizarAlquilerButton().Enabled);
        }

        public bool CheckCarrito(string precioTotal) {
            WaitForBeingVisible(_precioTotalBy);
            return _precioTotal().Text.Contains(precioTotal);
        }

        public string GetMessageNoMateriales() {
            WaitForBeingVisible(_noMaterialesBy);
            string actualMessage = _driver.FindElement(_noMaterialesBy).Text;
            return actualMessage;
        }

        public string GetMessageMaterialNoDisponible() {
            WaitForBeingVisible(_noDisponibleBy);
            string actualMessage = _driver.FindElement(_noDisponibleBy).Text;
            return actualMessage;
        }

    }
}
