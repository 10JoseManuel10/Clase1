    using AppForSEII.UIT.Shared;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    namespace AppForSEII.UIT.InscribirseClases {
        public class DetailInscripcion_PO : PageObject {
            public DetailInscripcion_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output) {
            }

            public bool CheckInscripcionDetail(string nombre, string apellidos, string dni, string correo,
                string telefono, string metodoPago, DateTime fechaInscripcion, string precioTotal) {
                //we wait for an element that only exists in the detail page
                try {
                    WaitForBeingVisible(By.Id("NombreApellidos"));
                }
                catch (WebDriverTimeoutException) {
                    //the detail page has not been shown, so we write where the browser is and the errors shown
                    _output.WriteLine($"Error: the detail page has not been shown. Actual page: {_driver.Url}");
                    foreach (var id in new List<string> { "ErrorsShown", "ValidationError", "ErrorMessage" }) {
                        var errors = _driver.FindElements(By.Id(id));
                        if (errors.Count > 0 && errors[0].Text != "")
                            _output.WriteLine($"{id}: {errors[0].Text}");
                    }
                    return false;
                }
                bool result = true;
                result = result && _driver.FindElement(By.Id("NombreApellidos")).Text.Contains(nombre);
                result = result && _driver.FindElement(By.Id("NombreApellidos")).Text.Contains(apellidos);
                result = result && _driver.FindElement(By.Id("Dni")).Text.Contains(dni);
                result = result && _driver.FindElement(By.Id("Correo")).Text.Contains(correo);
                result = result && _driver.FindElement(By.Id("Telefono")).Text.Contains(telefono);
                result = result && _driver.FindElement(By.Id("MetodoPago")).Text.Contains(metodoPago);
                result = result && _driver.FindElement(By.Id("TotalPrice")).Text.Contains(precioTotal);

                //the page shows the date of the inscripcion (dd/MM/yyyy HH:mm), we check the day
                result = result && _driver.FindElement(By.Id("FechaInscripcion"))
                    .Text.Contains(fechaInscripcion.ToString("dd/MM/yyyy"));

                return result;

            }

            public bool CheckListOfClases(List<string[]> expectedInscripcionItems) {
                return CheckBodyTable(expectedInscripcionItems, By.Id("ClasesInscritas"));
            }
        }
    }