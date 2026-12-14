using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UIT.InscribirseCompeticion {
    public class DetailInscripcionCompeticion_PO : PageObject {
        public DetailInscripcionCompeticion_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output) {
        }

        public bool CheckInscripcionDetail(string nombre, string apellidos, string dni, string correo,
            string telefono, string metodoPago, DateTime fechaInscripcion, string precioTotal) {
            //we wait for an element that only exists in the detail page
            //(PrecioTotal also exists in the create page, so it cannot be used for waiting)
            WaitForBeingVisible(By.Id("NombreUsuario"));
            bool result = true;
            result = result && _driver.FindElement(By.Id("NombreUsuario")).Text.Contains(nombre);
            result = result && _driver.FindElement(By.Id("ApellidosUsuario")).Text.Contains(apellidos);
            result = result && _driver.FindElement(By.Id("Dni")).Text.Contains(dni);
            result = result && _driver.FindElement(By.Id("Correo")).Text.Contains(correo);
            result = result && _driver.FindElement(By.Id("Telefono")).Text.Contains(telefono);
            result = result && _driver.FindElement(By.Id("MetodoPago")).Text.Contains(metodoPago);
            result = result && _driver.FindElement(By.Id("PrecioTotal")).Text.Contains(precioTotal);

            //the page only shows the date of the inscripcion (dd/MM/yyyy)
            result = result && _driver.FindElement(By.Id("FechaInscripcion"))
                .Text.Contains(fechaInscripcion.ToString("dd/MM/yyyy"));

            return result;

        }

        public bool CheckListOfCompeticiones(List<string[]> expectedInscripcionItems) {
            return CheckBodyTable(expectedInscripcionItems, By.Id("TableOfCompeticionesInscritas"));
        }
    }
}