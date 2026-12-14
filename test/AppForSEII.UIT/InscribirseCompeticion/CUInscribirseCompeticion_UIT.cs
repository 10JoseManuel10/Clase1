using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UIT.InscribirseCompeticion {
    public class CUInscribirseCompeticion_UIT : UC_UIT {

        public CUInscribirseCompeticion_UIT(ITestOutputHelper output) : base(output) {
            Initial_step_opening_the_web_page();
            listcompeticiones = new ListCompeticionesParaInscribirse_PO(_driver, _output);
        }

        //competiciones created by SeedData.cs of AppForSEII.API (ordered by date, as shown by the web)
        private const int competicionId1 = 1;
        private const string competicionNombre1 = "Liga Local de Futbol Sala";
        private const string competicionTipoDeporte1 = "Fútbol";
        private const string competicionFecha1 = "15/11/2026";
        private const string competicionLugar1 = "Pabellon Municipal";
        private const string competicionPrecio1 = "15,00 €";
        private const string competicionProblemasFisicos1 = "Lesión de rodilla en recuperación";

        private const int competicionId2 = 2;
        private const string competicionNombre2 = "Torneo 3x3 de Baloncesto";
        private const string competicionTipoDeporte2 = "Baloncesto";
        private const string competicionFecha2 = "22/11/2026";
        private const string competicionLugar2 = "Pista Exterior Norte";
        private const string competicionPrecio2 = "10,10 €";

        private const int competicionId3 = 3;
        private const string competicionNombre3 = "Open de Tenis de Otono";
        private const string competicionTipoDeporte3 = "Tenis";
        private const string competicionFecha3 = "05/12/2026";
        private const string competicionLugar3 = "Pistas de Tenis";
        private const string competicionPrecio3 = "20,50 €";

        //user created by SeedData.cs of AppForSEII.API
        private const string userEmail = "elena@uclm.es";
        private const string userPassword = "Password1234%";
        private const string userNombre = "Elena";
        private const string userApellidos = "Navarro Martínez";
        private const string userDni = "12345678Z";
        private const string userTelefono = "600123456";

        private ListCompeticionesParaInscribirse_PO listcompeticiones;

        private void Precondition_perform_login() {
            Perform_login(userEmail, userPassword);
        }

        private void InitialStepsForInscribirseCompeticion_UIT() {
            Precondition_perform_login();
            // spinner/loader gone
            //Wait for the page to finish changing,
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => d.FindElements(By.CssSelector(".loading, .spinner")).Count == 0);
            //we click the option of the menu and wait till the table is shown
            listcompeticiones.NavigateFromMenu(By.Id("CreateInscripcionCompeticion"), By.Id("TableOfCompeticiones"));
        }


        [Theory]
        [InlineData("Bizum", "Bizum", "600123456")]
        [InlineData("Tarjeta de crédito/débito", "Tarjeta", "4111111111111111")]
        [InlineData("Transferencia", "Transferencia", "ES9121000418450200051332")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU1_1_2_3_BasicFlow(string metodoPagoSelected, string metodoPagoShown, string datosPago) {
            //Arrange

            var createinscripcion = new CreateInscripcionCompeticion_PO(_driver, _output);
            var detailinscripcion = new DetailInscripcionCompeticion_PO(_driver, _output);

            //Act
            InitialStepsForInscribirseCompeticion_UIT();

            listcompeticiones.SelectCompeticiones(new List<int> { competicionId1 });
            listcompeticiones.Inscribirse();

            createinscripcion.FillInInscripcionInfo(userNombre, userApellidos, userDni, metodoPagoSelected, datosPago);
            createinscripcion.FillInProblemasFisicos(competicionProblemasFisicos1, competicionId1);
            createinscripcion.PressGuardar();
            createinscripcion.PressOkModalDialog();


            //Assert
            Assert.True(detailinscripcion.CheckInscripcionDetail(userNombre, userApellidos, userDni, userEmail,
                userTelefono, metodoPagoShown, DateTime.Now, competicionPrecio1),
                "Error: detail inscripcion is not as expected");

            var expectedInscripcionItems = new List<string[]>
                    { new string[] { competicionNombre1, competicionTipoDeporte1, competicionFecha1,
                                     competicionPrecio1, competicionProblemasFisicos1 }, };

            Assert.True(detailinscripcion.CheckListOfCompeticiones(expectedInscripcionItems),
                "Error: inscripcion items are not as expected");

        }


        [Theory]
        [InlineData(competicionNombre1, competicionTipoDeporte1, competicionFecha1, competicionLugar1, competicionPrecio1, competicionLugar1, "")]
        [InlineData(competicionNombre2, competicionTipoDeporte2, competicionFecha2, competicionLugar2, competicionPrecio2, "", competicionTipoDeporte2)]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU1_4_5_AF1_filteringbyLugarandTipoDeporte(string nombre, string tipoDeporte, string fecha,
            string lugar, string precio, string filterLugar, string filterTipoDeporte) {
            //Arrange
            var expectedCompeticiones = new List<string[]> { new string[] { nombre, tipoDeporte, fecha, lugar, precio }, };

            //Act
            InitialStepsForInscribirseCompeticion_UIT();

            listcompeticiones.FilterCompeticiones(filterLugar, filterTipoDeporte);

            //Assert
            Assert.True(listcompeticiones.CheckListOfCompeticiones(expectedCompeticiones));

        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU1_6_AF2_ModifyCarritoCompeticiones() {
            //Arrange

            var createinscripcion = new CreateInscripcionCompeticion_PO(_driver, _output);

            //Act
            InitialStepsForInscribirseCompeticion_UIT();

            listcompeticiones.SelectCompeticiones(new List<int> { competicionId1, competicionId2 });
            listcompeticiones.Inscribirse();
            //we remove competicion2 from the carrito
            createinscripcion.RemoveCompeticion(competicionId2);

            //Assert
            //the list of competiciones and the precio total must change
            var expectedInscripcionItems = new List<string[]>
                    { new string[] { competicionNombre1, competicionTipoDeporte1, competicionFecha1, competicionPrecio1 }, };
            Assert.True(createinscripcion.CheckListOfInscripcionItems(expectedInscripcionItems));
            Assert.True(createinscripcion.CheckPrecioTotal(competicionPrecio1));
        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU1_7_AF3_InscribirseButtonNotAvailable() {
            //Arrange

            //Act
            InitialStepsForInscribirseCompeticion_UIT();

            listcompeticiones.SelectCompeticiones(new List<int> { competicionId1 });
            listcompeticiones.ModifyCarrito(competicionId1);


            //Assert
            Assert.True(listcompeticiones.CheckInscribirseDisabled(), "Inscribirse button should be disabled");
        }


        [Theory]
        [InlineData("", userApellidos, "600123456", "Errores: (*) El nombre es obligatorio.")]
        [InlineData(userNombre, userApellidos, "", "Errores: (*) Los datos del pago son obligatorios.")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU1_8_9_AF4_testingErrorsMandatorydata(string nombre, string apellidos, string datosPago,
            string expectedMessageError) {
            //Arrange

            var createinscripcion = new CreateInscripcionCompeticion_PO(_driver, _output);

            //Act
            InitialStepsForInscribirseCompeticion_UIT();

            listcompeticiones.SelectCompeticiones(new List<int> { competicionId1 });
            listcompeticiones.Inscribirse();
            createinscripcion.FillInInscripcionInfo(nombre, apellidos, userDni, "Bizum", datosPago);
            createinscripcion.PressGuardar();

            //Assert
            //the expected error is shown in the view
            Assert.Equal(expectedMessageError, createinscripcion.ReturnErrorsShown(), ignoreCase: true, ignoreLineEndingDifferences: true);
        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU1_10_AF5_ModifySelectedCompeticiones() {
            //Arrange

            var createinscripcion = new CreateInscripcionCompeticion_PO(_driver, _output);
            var datosPago = "600123456";

            //Act
            InitialStepsForInscribirseCompeticion_UIT();

            listcompeticiones.SelectCompeticiones(new List<int> { competicionId1, competicionId2 });
            listcompeticiones.Inscribirse();
            createinscripcion.FillInInscripcionInfo(userNombre, userApellidos, userDni, "Bizum", datosPago);
            createinscripcion.PressModifyCompeticiones();
            //we remove competicion2 from the carrito and we come back to the form
            listcompeticiones.ModifyCarrito(competicionId2);
            listcompeticiones.Inscribirse();

            //Assert
            //the list of competiciones must change, but the data already introduced must not be lost
            var expectedInscripcionItems = new List<string[]>
                    { new string[] { competicionNombre1, competicionTipoDeporte1, competicionFecha1, competicionPrecio1 }, };
            Assert.True(createinscripcion.CheckListOfInscripcionItems(expectedInscripcionItems));
            Assert.True(createinscripcion.CheckDatosPago(datosPago), "Error: the datos del pago have been lost");
        }


        [Fact(Skip = "First change the plazas of the competiciones to 0 using script dbo.Competiciones.Plazas0")]
        //[Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU1_11_AF0_CompeticionesNotAvailable() {
            //Arrange
            var expectedMessage = "No hay competiciones con plazas disponibles en este momento.";

            //Act
            InitialStepsForInscribirseCompeticion_UIT();

            //Assert
            Assert.Equal(expectedMessage, listcompeticiones.GetMessageNoCompeticiones(), ignoreCase: true);

        }

    }
}