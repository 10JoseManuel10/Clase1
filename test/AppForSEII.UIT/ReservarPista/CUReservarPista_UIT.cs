using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UIT.ReservarPista {
    public class CUReservarPista_UIT : UC_UIT {

        public CUReservarPista_UIT(ITestOutputHelper output) : base(output) {
            Initial_step_opening_the_web_page();
            listpistas = new ListarPistasParaReservar_PO(_driver, _output);
        }

        //pistas created by SeedData.cs of AppForSEII.API (ordered by name, as shown by the web)
        private const int pistaId1 = 1;
        private const string pistaNombre1 = "Pista de tenis 1";
        private const string pistaNPersonas1 = "4";
        private const string pistaTipoDeporte1 = "Tenis";
        private const string pistaPrecio1 = "10,00 €";
        private const string pistaObservaciones1 = "Reserva de prueba funcional";

        private const int pistaId2 = 2;
        private const string pistaNombre2 = "Pista de tenis 2";
        private const string pistaNPersonas2 = "4";
        private const string pistaTipoDeporte2 = "Tenis";
        private const string pistaPrecio2 = "12,00 €";

        private const string pistaNombre3 = "Pista de baloncesto";
        private const string pistaNPersonas3 = "10";
        private const string pistaTipoDeporte3 = "Baloncesto";
        private const string pistaPrecio3 = "25,00 €";

        private const string pistaNombre4 = "Campo de fútbol 7";
        private const string pistaNPersonas4 = "14";
        private const string pistaTipoDeporte4 = "Fútbol";
        private const string pistaPrecio4 = "40,00 €";

        //user (Customer) created by SeedData.cs of AppForSEII.API
        private const string userEmail = "peter@uclm.es";
        private const string userPassword = "OtherPass12$";
        private const string userNombre = "Peter";
        private const string userApellidos = "Jackson";
        private const string userDni = "87654321X";
        private const string userTelefono = "600987654";

        private ListarPistasParaReservar_PO listpistas;

        private void Precondition_perform_login() {
            Perform_login(userEmail, userPassword);
        }

        private void InitialStepsForReservarPista_UIT() {
            Precondition_perform_login();
            // spinner/loader gone
            //Wait for the page to finish changing,
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => d.FindElements(By.CssSelector(".loading, .spinner")).Count == 0);
            //we click the option of the menu and wait till the table is shown
            listpistas.NavigateFromMenu(By.Id("CreateReserva"), By.Id("TableOfPistas"));
        }


        //every pista can be reserved once per day, so each case reserves it for a different day.
        //To run them again use script dbo.PistasReservadas.BorrarPruebas
        [Theory]
        [InlineData("Bizum", "Bizum", "600987654", 1)]
        [InlineData("Tarjeta de crédito/débito", "Tarjeta", "4111111111111111", 2)]
        [InlineData("Transferencia", "Transferencia", "ES9121000418450200051332", 3)]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU4_1_2_3_BasicFlow(string metodoPagoSelected, string metodoPagoShown, string datosPago,
            int diasHastaReserva) {
            //Arrange

            var createreserva = new CreateReserva_PO(_driver, _output);
            var detailsreserva = new DetailsReserva_PO(_driver, _output);
            var fecha = DateTime.Today.AddDays(diasHastaReserva);

            //Act
            InitialStepsForReservarPista_UIT();

            listpistas.FilterPistas("", fecha);
            listpistas.SelectPistas(new List<string> { pistaNombre1 });
            listpistas.HacerReserva();

            createreserva.FillInReservaInfo(userNombre, userApellidos, userDni, metodoPagoSelected, datosPago);
            createreserva.FillInObservaciones(pistaObservaciones1, pistaId1);
            createreserva.PressFinalizarReserva();
            createreserva.PressOkModalDialog();


            //Assert
            Assert.True(detailsreserva.CheckReservaDetail(userNombre, userApellidos, userDni, userEmail,
                userTelefono, metodoPagoShown, fecha, pistaPrecio1),
                "Error: details of the reserva are not as expected");

            var expectedReservaItems = new List<string[]>
                    { new string[] { pistaNombre1, pistaTipoDeporte1, pistaNPersonas1,
                                     pistaPrecio1, pistaObservaciones1 }, };

            Assert.True(detailsreserva.CheckListOfPistas(expectedReservaItems),
                "Error: pistas of the reserva are not as expected");

        }


        [Theory]
        [InlineData(pistaTipoDeporte1, pistaNombre1, pistaNPersonas1, pistaPrecio1, pistaNombre2, pistaNPersonas2, pistaPrecio2)]
        [InlineData(pistaTipoDeporte3, pistaNombre3, pistaNPersonas3, pistaPrecio3, null, null, null)]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU4_4_5_AF1_filteringbyTipoDeporte(string filterTipoDeporte, string nombre1, string npersonas1,
            string precio1, string? nombre2, string? npersonas2, string? precio2) {
            //Arrange
            var fecha = DateTime.Today.AddDays(5);
            var expectedPistas = new List<string[]> { new string[] { nombre1, npersonas1, filterTipoDeporte, precio1 }, };
            if (nombre2 != null)
                expectedPistas.Add(new string[] { nombre2, npersonas2!, filterTipoDeporte, precio2! });

            //Act
            InitialStepsForReservarPista_UIT();

            listpistas.FilterPistas(filterTipoDeporte, fecha);

            //Assert
            Assert.True(listpistas.CheckListOfPistas(expectedPistas));

        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU4_6_AF1_filteringbyFecha() {
            //Arrange
            var fecha = DateTime.Today.AddDays(5);
            var expectedPistas = new List<string[]> {
                new string[] { pistaNombre4, pistaNPersonas4, pistaTipoDeporte4, pistaPrecio4 },
                new string[] { pistaNombre3, pistaNPersonas3, pistaTipoDeporte3, pistaPrecio3 },
                new string[] { pistaNombre1, pistaNPersonas1, pistaTipoDeporte1, pistaPrecio1 },
                new string[] { pistaNombre2, pistaNPersonas2, pistaTipoDeporte2, pistaPrecio2 }, };

            //Act
            InitialStepsForReservarPista_UIT();

            listpistas.FilterPistas("", fecha);

            //Assert
            Assert.True(listpistas.CheckListOfPistas(expectedPistas));

        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU4_7_AF1_errorinFecha() {
            //Arrange
            var fecha = DateTime.Today.AddDays(-1);
            var expectedMessage = "La fecha de consulta no puede ser anterior a hoy.";

            //Act
            InitialStepsForReservarPista_UIT();

            listpistas.FilterPistas("", fecha);

            //Assert
            Assert.Equal(expectedMessage, listpistas.GetMessageError(), ignoreCase: true);

        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU4_8_AF3_ModifyCarritoPistas() {
            //Arrange

            var createreserva = new CreateReserva_PO(_driver, _output);
            var fecha = DateTime.Today.AddDays(5);

            //Act
            InitialStepsForReservarPista_UIT();

            listpistas.FilterPistas("", fecha);
            listpistas.SelectPistas(new List<string> { pistaNombre1, pistaNombre2 });
            listpistas.HacerReserva();
            //we remove pista2 from the carrito
            createreserva.RemovePista(pistaId2);

            //Assert
            //the list of pistas and the precio total must change
            var expectedReservaItems = new List<string[]>
                    { new string[] { pistaNombre1, pistaTipoDeporte1, pistaNPersonas1, pistaPrecio1 }, };
            Assert.True(createreserva.CheckListOfReservaItems(expectedReservaItems));
            Assert.True(createreserva.CheckPrecioTotal(pistaPrecio1));
        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU4_9_AF4_HacerReservaButtonNotAvailable() {
            //Arrange
            var fecha = DateTime.Today.AddDays(5);

            //Act
            InitialStepsForReservarPista_UIT();

            listpistas.FilterPistas("", fecha);
            listpistas.SelectPistas(new List<string> { pistaNombre1 });
            listpistas.ModifyCarrito(pistaNombre1);


            //Assert
            Assert.True(listpistas.CheckHacerReservaDisabled(), "Hacer reserva button should be disabled");
        }


        [Theory]
        [InlineData("", userApellidos, "Errores: (*) El nombre es obligatorio.")]
        [InlineData(userNombre, "", "Errores: (*) Los apellidos son obligatorios.")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU4_10_11_AF5_testingErrorsMandatorydata(string nombre, string apellidos,
            string expectedMessageError) {
            //Arrange

            var createreserva = new CreateReserva_PO(_driver, _output);
            var fecha = DateTime.Today.AddDays(5);

            //Act
            InitialStepsForReservarPista_UIT();

            listpistas.FilterPistas("", fecha);
            listpistas.SelectPistas(new List<string> { pistaNombre1 });
            listpistas.HacerReserva();
            createreserva.FillInReservaInfo(nombre, apellidos, userDni, "Bizum", "600987654");
            createreserva.PressFinalizarReserva();

            //Assert
            //the expected error is shown in the view
            Assert.Equal(expectedMessageError, createreserva.ReturnErrorsShown(), ignoreCase: true, ignoreLineEndingDifferences: true);
        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU4_12_AF6_ModifySelectedPistas() {
            //Arrange

            var createreserva = new CreateReserva_PO(_driver, _output);
            var fecha = DateTime.Today.AddDays(5);
            var datosPago = "600987654";

            //Act
            InitialStepsForReservarPista_UIT();

            listpistas.FilterPistas("", fecha);
            listpistas.SelectPistas(new List<string> { pistaNombre1, pistaNombre2 });
            listpistas.HacerReserva();
            createreserva.FillInReservaInfo(userNombre, userApellidos, userDni, "Bizum", datosPago);
            createreserva.PressModifyPistas();
            //we remove pista2 from the carrito and we come back to the form
            listpistas.ModifyCarrito(pistaNombre2);
            listpistas.HacerReserva();

            //Assert
            //the list of pistas must change, but the data already introduced must not be lost
            var expectedReservaItems = new List<string[]>
                    { new string[] { pistaNombre1, pistaTipoDeporte1, pistaNPersonas1, pistaPrecio1 }, };
            Assert.True(createreserva.CheckListOfReservaItems(expectedReservaItems));
            Assert.True(createreserva.CheckDatosPago(datosPago), "Error: the datos del pago have been lost");
        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU4_13_AF0_PistasNotAvailableForTipoDeporte() {
            //Arrange
            var fecha = DateTime.Today.AddDays(5);
            var expectedMessage = "No hay pistas disponibles.";

            //Act
            InitialStepsForReservarPista_UIT();

            listpistas.FilterPistas("Pádel", fecha);

            //Assert
            Assert.Equal(expectedMessage, listpistas.GetMessageNoPistas(), ignoreCase: true);

        }


        [Fact(Skip = "First change the stock of the pistas to 0 using script dbo.Pistas.Stock0")]
        //[Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU4_14_AF0_PistasNotAvailable() {
            //Arrange
            var fecha = DateTime.Today.AddDays(5);
            var expectedPistas = new List<string[]> {
                new string[] { pistaNombre4, pistaNPersonas4, pistaTipoDeporte4, pistaPrecio4, "0", "No disponible" },
                new string[] { pistaNombre3, pistaNPersonas3, pistaTipoDeporte3, pistaPrecio3, "0", "No disponible" },
                new string[] { pistaNombre1, pistaNPersonas1, pistaTipoDeporte1, pistaPrecio1, "0", "No disponible" },
                new string[] { pistaNombre2, pistaNPersonas2, pistaTipoDeporte2, pistaPrecio2, "0", "No disponible" }, };

            //Act
            InitialStepsForReservarPista_UIT();

            listpistas.FilterPistas("", fecha);

            //Assert
            //all the pistas are shown as not available
            Assert.True(listpistas.CheckListOfPistas(expectedPistas));

        }

    }
}
