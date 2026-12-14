using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UIT.InscribirseClases {
    public class CUInscribirseClases_UIT : UC_UIT {

        public CUInscribirseClases_UIT(ITestOutputHelper output) : base(output) {
            Initial_step_opening_the_web_page();
            listclases = new ListClasesParaInscribirse_PO(_driver, _output);
        }

        //clases created by SeedData.cs of AppForSEII.API (ordered by date, as shown by the web)
        //their dates depend on the day the database is created, so the dates are not checked in the tables
        private const int claseId1 = 1;
        private const string claseDescripcion1 = "Entrenamiento de técnica y posesión";
        private const string claseTipoDeporte1 = "Fútbol";
        private const string claseMonitor1 = "Elena Navarro Martínez";
        private const string clasePrecio1 = "7,50 €";
        private const string claseObservaciones1 = "Voy con una amiga";

        private const int claseId2 = 2;
        private const string claseDescripcion2 = "Iniciación al baloncesto";
        private const string claseTipoDeporte2 = "Baloncesto";
        private const string claseMonitor2 = "Peter Jackson";
        private const string clasePrecio2 = "6,00 €";

        private const string claseDescripcion3 = "Perfeccionamiento de saque y volea";
        private const string claseTipoDeporte3 = "Tenis";
        private const string claseMonitor3 = "Elena Navarro Martínez";

        //user created by SeedData.cs of AppForSEII.API
        private const string userEmail = "elena@uclm.es";
        private const string userPassword = "Password1234%";
        private const string userNombre = "Elena";
        private const string userApellidos = "Navarro Martínez";
        private const string userDni = "12345678Z";
        private const string userTelefono = "600123456";

        private ListClasesParaInscribirse_PO listclases;

        private void Precondition_perform_login() {
            Perform_login(userEmail, userPassword);
        }

        private void InitialStepsForInscribirseClases_UIT() {
            Precondition_perform_login();
            // spinner/loader gone
            //Wait for the page to finish changing,
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => d.FindElements(By.CssSelector(".loading, .spinner")).Count == 0);
            //we click the option of the menu and wait till the table is shown
            listclases.NavigateFromMenu(By.Id("CreateInscripcion"), By.Id("TableOfClases"));
        }


        [Theory]
        [InlineData("Bizum", "Bizum", "600123456")]
        [InlineData("Tarjeta de crédito/débito", "Tarjeta", "4111111111111111")]
        [InlineData("Transferencia", "Transferencia", "ES9121000418450200051332")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU2_1_2_3_BasicFlow(string metodoPagoSelected, string metodoPagoShown, string datosPago) {
            //Arrange

            var createinscripcion = new CreateInscripcion_PO(_driver, _output);
            var detailinscripcion = new DetailInscripcion_PO(_driver, _output);
            //2 plazas of 7,50 €
            var expectedPrecioTotal = "15,00 €";

            //Act
            InitialStepsForInscribirseClases_UIT();

            listclases.SelectClases(new List<int> { claseId1 });
            listclases.Inscribirse();

            createinscripcion.FillInInscripcionInfo(userNombre, userApellidos, userDni, metodoPagoSelected, datosPago);
            createinscripcion.FillInPlazas(2, claseId1);
            createinscripcion.FillInObservaciones(claseObservaciones1, claseId1);
            createinscripcion.PressGuardar();
            createinscripcion.PressOkModalDialog();


            //Assert
            Assert.True(detailinscripcion.CheckInscripcionDetail(userNombre, userApellidos, userDni, userEmail,
                userTelefono, metodoPagoShown, DateTime.Now, expectedPrecioTotal),
                "Error: detail inscripcion is not as expected");

            var expectedInscripcionItems = new List<string[]>
                    { new string[] { claseDescripcion1, claseTipoDeporte1, claseMonitor1 }, };

            Assert.True(detailinscripcion.CheckListOfClases(expectedInscripcionItems),
                "Error: inscripcion items are not as expected");

        }


        public static IEnumerable<object[]> TestCasesFor_CU2_4_5_6_AF1_filtering() {
            var allTests = new List<object[]> {
                //filtering by tipo de deporte
                new object[] { new string[] { claseDescripcion3, claseTipoDeporte3, claseMonitor3 },
                               claseTipoDeporte3, "", (DateTime?)null },
                //filtering by monitor
                new object[] { new string[] { claseDescripcion2, claseTipoDeporte2, claseMonitor2 },
                               "", "Peter", (DateTime?)null },
                //filtering by fecha (the first class of SeedData is on 15/02/2027)
                new object[] { new string[] { claseDescripcion1, claseTipoDeporte1, claseMonitor1 },
                               "", "", new DateTime(2027, 2, 15) },
            };

            return allTests;
        }

        [Theory]
        [MemberData(nameof(TestCasesFor_CU2_4_5_6_AF1_filtering))]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU2_4_5_6_AF1_filteringbyTipoDeporteMonitorandFecha(string[] expectedClase,
            string filterTipoDeporte, string filterMonitor, DateTime? filterFecha) {
            //Arrange
            var expectedClases = new List<string[]> { expectedClase, };

            //Act
            InitialStepsForInscribirseClases_UIT();

            listclases.FilterClases(filterTipoDeporte, filterMonitor, filterFecha);

            //Assert
            Assert.True(listclases.CheckListOfClases(expectedClases));

        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU2_7_AF2_ModifyCarritoClases() {
            //Arrange

            var createinscripcion = new CreateInscripcion_PO(_driver, _output);

            //Act
            InitialStepsForInscribirseClases_UIT();

            listclases.SelectClases(new List<int> { claseId1, claseId2 });
            listclases.Inscribirse();
            //we remove clase2 from the carrito
            createinscripcion.RemoveClase(claseId2);

            //Assert
            //the list of clases and the precio total must change
            var expectedInscripcionItems = new List<string[]>
                    { new string[] { claseDescripcion1, claseTipoDeporte1, claseMonitor1 }, };
            Assert.True(createinscripcion.CheckListOfInscripcionItems(expectedInscripcionItems));
            Assert.True(createinscripcion.CheckPrecioTotal(clasePrecio1));
        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU2_8_AF3_InscribirseButtonNotAvailable() {
            //Arrange

            //Act
            InitialStepsForInscribirseClases_UIT();

            listclases.SelectClases(new List<int> { claseId1 });
            listclases.ModifyCarrito(claseId1);


            //Assert
            Assert.True(listclases.CheckInscribirseDisabled(), "Inscribirse button should be disabled");
        }


        [Theory]
        [InlineData("", userApellidos, userDni, "600123456", "Errores: (*) El nombre es obligatorio.")]
        [InlineData(userNombre, "", userDni, "600123456", "Errores: (*) Los apellidos son obligatorios.")]
        [InlineData(userNombre, userApellidos, userDni, "", "Errores: (*) Los datos del pago son obligatorios.")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU2_9_10_11_AF4_testingErrorsMandatorydata(string nombre, string apellidos, string dni,
            string datosPago, string expectedMessageError) {
            //Arrange

            var createinscripcion = new CreateInscripcion_PO(_driver, _output);

            //Act
            InitialStepsForInscribirseClases_UIT();

            listclases.SelectClases(new List<int> { claseId1 });
            listclases.Inscribirse();
            createinscripcion.FillInInscripcionInfo(nombre, apellidos, dni, "Bizum", datosPago);
            createinscripcion.PressGuardar();

            //Assert
            //the expected error is shown in the view
            Assert.Equal(expectedMessageError, createinscripcion.ReturnErrorsShown(), ignoreCase: true, ignoreLineEndingDifferences: true);
        }


        [Theory]
        [InlineData("", "The Dni field is required.")]
        [InlineData("1234", "The field Dni must be a string with a minimum length of 9 and a maximum length of 9.")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU2_12_13_AF4_testingErrorsDni(string dni, string expectedMessageError) {
            //Arrange

            var createinscripcion = new CreateInscripcion_PO(_driver, _output);

            //Act
            InitialStepsForInscribirseClases_UIT();

            listclases.SelectClases(new List<int> { claseId1 });
            listclases.Inscribirse();
            createinscripcion.FillInInscripcionInfo(userNombre, userApellidos, dni, "Bizum", "600123456");
            createinscripcion.PressGuardar();

            //Assert
            //the error of the DataAnnotations of the DTO is shown in the ValidationSummary
            Assert.Equal(expectedMessageError, createinscripcion.ReturnValidationError(), ignoreCase: true, ignoreLineEndingDifferences: true);
        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU2_14_AF5_ModifySelectedClases() {
            //Arrange

            var createinscripcion = new CreateInscripcion_PO(_driver, _output);
            var datosPago = "600123456";

            //Act
            InitialStepsForInscribirseClases_UIT();

            listclases.SelectClases(new List<int> { claseId1, claseId2 });
            listclases.Inscribirse();
            createinscripcion.FillInInscripcionInfo(userNombre, userApellidos, userDni, "Bizum", datosPago);
            createinscripcion.PressModifyClases();
            //we remove clase2 from the carrito and we come back to the form
            listclases.ModifyCarrito(claseId2);
            listclases.Inscribirse();

            //Assert
            //the list of clases must change, but the data already introduced must not be lost
            var expectedInscripcionItems = new List<string[]>
                    { new string[] { claseDescripcion1, claseTipoDeporte1, claseMonitor1 }, };
            Assert.True(createinscripcion.CheckListOfInscripcionItems(expectedInscripcionItems));
            Assert.True(createinscripcion.CheckDatosPago(datosPago), "Error: the datos del pago have been lost");
        }


        [Fact(Skip = "First change the plazas of the clases to 0 using script dbo.ClasesDeportivas.Plazas0")]
        //[Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU2_15_AF0_ClasesNotAvailable() {
            //Arrange
            var expectedMessage = "No hay clases con plazas disponibles.";

            //Act
            InitialStepsForInscribirseClases_UIT();

            //Assert
            Assert.Equal(expectedMessage, listclases.GetMessageNoClases(), ignoreCase: true);

        }

    }
}