using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UIT.ReservarPista {
    public class DetailsReserva_PO : PageObject {
        public DetailsReserva_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output) {
        }

        public bool CheckReservaDetail(string nombre, string apellidos, string dni, string correo,
            string telefono, string metodoPago, DateTime fechaReserva, string precioTotal) {
            //we wait for an element that only exists in the details page
            //(Dni and Telefono also exist in the create page, so they cannot be used for waiting)
            WaitForBeingVisible(By.Id("NombreApellidos"));
            bool result = true;
            result = result && _driver.FindElement(By.Id("NombreApellidos")).Text.Contains($"{nombre} {apellidos}");
            result = result && _driver.FindElement(By.Id("Dni")).Text.Contains(dni);
            result = result && _driver.FindElement(By.Id("Correo")).Text.Contains(correo);
            result = result && _driver.FindElement(By.Id("Telefono")).Text.Contains(telefono);
            result = result && _driver.FindElement(By.Id("MetodoPago")).Text.Contains(metodoPago);
            result = result && _driver.FindElement(By.Id("TotalPrice")).Text.Contains(precioTotal);

            //the page shows the date of the reserva (dd/MM/yyyy HH:mm)
            result = result && _driver.FindElement(By.Id("FechaReserva"))
                .Text.Contains(fechaReserva.ToString("dd/MM/yyyy"));

            return result;

        }

        public bool CheckListOfPistas(List<string[]> expectedReservaItems) {
            return CheckBodyTable(expectedReservaItems, By.Id("PistasReservadas"));
        }
    }
}
