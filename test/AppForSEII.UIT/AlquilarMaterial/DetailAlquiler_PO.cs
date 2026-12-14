using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UIT.AlquilarMaterial {
    public class DetailAlquiler_PO : PageObject {
        public DetailAlquiler_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output) {
        }

        public bool CheckAlquilerDetail(string nombre, string apellidos, string dni, string email,
            string telefono, string metodoPago, DateTime fechaAlquiler, string precioTotal) {
            //we wait for an element that only exists in the detail page
            //(PrecioTotal also exists in the create page, so it cannot be used for waiting)
            WaitForBeingVisible(By.Id("NombreUsuario"));
            bool result = true;
            result = result && _driver.FindElement(By.Id("NombreUsuario")).Text.Contains(nombre);
            result = result && _driver.FindElement(By.Id("ApellidosUsuario")).Text.Contains(apellidos);
            result = result && _driver.FindElement(By.Id("Dni")).Text.Contains(dni);
            result = result && _driver.FindElement(By.Id("Email")).Text.Contains(email);
            result = result && _driver.FindElement(By.Id("Telefono")).Text.Contains(telefono);
            result = result && _driver.FindElement(By.Id("MetodoPago")).Text.Contains(metodoPago);
            result = result && _driver.FindElement(By.Id("PrecioTotal")).Text.Contains(precioTotal);

            //the page only shows the date of the alquiler (dd/MM/yyyy)
            result = result && _driver.FindElement(By.Id("FechaAlquiler"))
                .Text.Contains(fechaAlquiler.ToString("dd/MM/yyyy"));

            return result;

        }

        public bool CheckListOfMateriales(List<string[]> expectedAlquilerItems) {
            return CheckBodyTable(expectedAlquilerItems, By.Id("TableOfMaterialesAlquilados"));
        }
    }
}
