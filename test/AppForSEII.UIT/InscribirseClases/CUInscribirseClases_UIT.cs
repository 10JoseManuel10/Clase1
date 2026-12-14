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

        private const int claseId3 = 3;

        private const string claseDescripcion3 = "Perfeccionamiento de saque y volea";
        private const string claseTipoDeporte3 = "Tenis";
        private const string claseMonitor3 = "Elena Navarro Martínez";
        private const string clasePrecio3 = "10,00 €";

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


        //=====================================================================
        //EJERCICIOS DE PREPARACIÓN DEL EXAMEN (pruebas funcionales del CU-2)
        //Los que necesitan cambiar antes la base de datos llevan Skip:
        //quita el Skip, haz el cambio que indica y, al acabar, déjala como estaba
        //=====================================================================

        //Ejercicio del examen: BF+AF1+AF1+AF2
        //1) filtra por tipo; 2) añade; 3) filtra por monitor; 4) añade otra; 5) quita la primera; 6) termina
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU2_16_BF_AF1_AF1_AF2_TipoYMonitor() {
            //Arrange
            var createinscripcion = new CreateInscripcion_PO(_driver, _output);
            var detailinscripcion = new DetailInscripcion_PO(_driver, _output);

            //Act
            InitialStepsForInscribirseClases_UIT();

            //1) Filtra por tipo de deporte (Fútbol -> clase 1)
            listclases.FilterClases(claseTipoDeporte1, "", null);
            //2) añade al carrito una clase de las que devuelva
            listclases.SelectClases(new List<int> { claseId1 });
            //3) filtra por monitor (Peter -> clase 2)
            listclases.FilterClases("", "Peter", null);
            //4) añade al carrito una nueva clase distinta a la anterior
            listclases.SelectClases(new List<int> { claseId2 });
            //5) Modifica el carrito y elimina la primera clase añadida
            listclases.ModifyCarrito(claseId1);
            //6) Continúa con el proceso hasta el final del Flujo Básico
            listclases.Inscribirse();
            createinscripcion.FillInInscripcionInfo(userNombre, userApellidos, userDni, "Bizum", "600123456");
            createinscripcion.PressGuardar();
            createinscripcion.PressOkModalDialog();

            //Assert
            //Una Inscripción debe ser creada: solo con la clase 2, 1 plaza -> 6,00 €
            Assert.True(detailinscripcion.CheckInscripcionDetail(userNombre, userApellidos, userDni, userEmail,
                userTelefono, "Bizum", DateTime.Now, clasePrecio2),
                "Error: detail inscripcion is not as expected");

            var expectedInscripcionItems = new List<string[]>
                    { new string[] { claseDescripcion2, claseTipoDeporte2, claseMonitor2 }, };
            Assert.True(detailinscripcion.CheckListOfClases(expectedInscripcionItems),
                "Error: inscripcion items are not as expected");
        }

        //BF+AF1+AF1+AF2: monitor y fecha, pagando por Transferencia
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU2_17_BF_AF1_AF1_AF2_MonitorYFecha() {
            //Arrange
            var createinscripcion = new CreateInscripcion_PO(_driver, _output);
            var detailinscripcion = new DetailInscripcion_PO(_driver, _output);

            //Act
            InitialStepsForInscribirseClases_UIT();

            //1) Filtra por monitor (Elena -> clases 1 y 3)
            listclases.FilterClases("", "Elena", null);
            //2) añade al carrito una clase de las que devuelva
            listclases.SelectClases(new List<int> { claseId1 });
            //3) filtra por fecha (17/02/2027 -> clase 3)
            listclases.FilterClases("", "", new DateTime(2027, 2, 17));
            //4) añade al carrito una nueva clase distinta a la anterior
            listclases.SelectClases(new List<int> { claseId3 });
            //5) Modifica el carrito y elimina la primera clase añadida
            listclases.ModifyCarrito(claseId1);
            //6) Continúa hasta el final del Flujo Básico pagando por Transferencia
            listclases.Inscribirse();
            createinscripcion.FillInInscripcionInfo(userNombre, userApellidos, userDni,
                "Transferencia", "ES9121000418450200051332");
            createinscripcion.PressGuardar();
            createinscripcion.PressOkModalDialog();

            //Assert
            //solo con la clase 3, 1 plaza -> 10,00 €
            Assert.True(detailinscripcion.CheckInscripcionDetail(userNombre, userApellidos, userDni, userEmail,
                userTelefono, "Transferencia", DateTime.Now, clasePrecio3),
                "Error: detail inscripcion is not as expected");

            var expectedInscripcionItems = new List<string[]>
                    { new string[] { claseDescripcion3, claseTipoDeporte3, claseMonitor3 }, };
            Assert.True(detailinscripcion.CheckListOfClases(expectedInscripcionItems),
                "Error: inscripcion items are not as expected");
        }

        //BF+AF1+AF1+AF2: la primera clase se quita en el formulario (RemoveClase)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU2_18_BF_AF1_AF1_AF2_QuitarEnFormulario() {
            //Arrange
            var createinscripcion = new CreateInscripcion_PO(_driver, _output);
            var detailinscripcion = new DetailInscripcion_PO(_driver, _output);

            //Act
            InitialStepsForInscribirseClases_UIT();

            //1) Filtra por tipo de deporte (Tenis -> clase 3)
            listclases.FilterClases(claseTipoDeporte3, "", null);
            //2) añade al carrito una clase de las que devuelva
            listclases.SelectClases(new List<int> { claseId3 });
            //3) filtra por fecha (15/02/2027 -> clase 1)
            listclases.FilterClases("", "", new DateTime(2027, 2, 15));
            //4) añade al carrito una nueva clase distinta a la anterior
            listclases.SelectClases(new List<int> { claseId1 });
            //5) pulsa Inscribirse y, en el formulario, elimina la primera clase añadida
            listclases.Inscribirse();
            createinscripcion.RemoveClase(claseId3);
            //6) Continúa hasta el final del Flujo Básico
            createinscripcion.FillInInscripcionInfo(userNombre, userApellidos, userDni, "Bizum", "600123456");
            createinscripcion.PressGuardar();
            createinscripcion.PressOkModalDialog();

            //Assert
            Assert.True(detailinscripcion.CheckInscripcionDetail(userNombre, userApellidos, userDni, userEmail,
                userTelefono, "Bizum", DateTime.Now, clasePrecio1),
                "Error: detail inscripcion is not as expected");

            var expectedInscripcionItems = new List<string[]>
                    { new string[] { claseDescripcion1, claseTipoDeporte1, claseMonitor1 }, };
            Assert.True(detailinscripcion.CheckListOfClases(expectedInscripcionItems),
                "Error: inscripcion items are not as expected");
        }

        //BF+AF1+AF1+AF2 reservando 2 plazas
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU2_19_BF_AF1_AF1_AF2_DosPlazas() {
            //Arrange
            var createinscripcion = new CreateInscripcion_PO(_driver, _output);
            var detailinscripcion = new DetailInscripcion_PO(_driver, _output);
            //clase 2 con 2 plazas: 6,00 € x 2 = 12,00 €
            var expectedPrecioTotal = "12,00 €";

            //Act
            InitialStepsForInscribirseClases_UIT();

            //1) Filtra por tipo de deporte (Tenis -> clase 3)
            listclases.FilterClases(claseTipoDeporte3, "", null);
            //2) añade al carrito una clase de las que devuelva
            listclases.SelectClases(new List<int> { claseId3 });
            //3) filtra por monitor (Peter -> clase 2)
            listclases.FilterClases("", "Peter", null);
            //4) añade al carrito una nueva clase distinta a la anterior
            listclases.SelectClases(new List<int> { claseId2 });
            //5) Modifica el carrito y elimina la primera clase añadida
            listclases.ModifyCarrito(claseId3);
            //6) Continúa hasta el final del Flujo Básico, reservando 2 plazas
            listclases.Inscribirse();
            createinscripcion.FillInInscripcionInfo(userNombre, userApellidos, userDni,
                "Transferencia", "ES9121000418450200051332");
            createinscripcion.FillInPlazas(2, claseId2);
            createinscripcion.PressGuardar();
            createinscripcion.PressOkModalDialog();

            //Assert
            Assert.True(detailinscripcion.CheckInscripcionDetail(userNombre, userApellidos, userDni, userEmail,
                userTelefono, "Transferencia", DateTime.Now, expectedPrecioTotal),
                "Error: detail inscripcion is not as expected");

            var expectedInscripcionItems = new List<string[]>
                    { new string[] { claseDescripcion2, claseTipoDeporte2, claseMonitor2 }, };
            Assert.True(detailinscripcion.CheckListOfClases(expectedInscripcionItems),
                "Error: inscripcion items are not as expected");
        }

        //BF+AF1+AF5+AF1+AF2: Modificar clases desde el formulario sin perder los datos
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU2_20_BF_AF1_AF5_AF1_AF2_ModificarClases() {
            //Arrange
            var createinscripcion = new CreateInscripcion_PO(_driver, _output);
            var detailinscripcion = new DetailInscripcion_PO(_driver, _output);
            var datosPago = "600123456";

            //Act
            InitialStepsForInscribirseClases_UIT();

            //1) Filtra por tipo de deporte (Fútbol -> clase 1)
            listclases.FilterClases(claseTipoDeporte1, "", null);
            //2) añade al carrito una clase de las que devuelva
            listclases.SelectClases(new List<int> { claseId1 });
            //3) pulsa Inscribirse y rellena los datos del formulario
            listclases.Inscribirse();
            createinscripcion.FillInInscripcionInfo(userNombre, userApellidos, userDni, "Bizum", datosPago);
            //4) pulsa Modificar clases para volver a la lista
            createinscripcion.PressModifyClases();
            //5) filtra por monitor (Peter -> clase 2) y añade una nueva clase distinta a la anterior
            listclases.FilterClases("", "Peter", null);
            listclases.SelectClases(new List<int> { claseId2 });
            //6) elimina del carrito la primera clase añadida
            listclases.ModifyCarrito(claseId1);
            //7) vuelve al formulario, comprueba que los datos del pago no se han perdido y termina
            listclases.Inscribirse();
            Assert.True(createinscripcion.CheckDatosPago(datosPago), "Error: the datos del pago have been lost");
            createinscripcion.PressGuardar();
            createinscripcion.PressOkModalDialog();

            //Assert
            Assert.True(detailinscripcion.CheckInscripcionDetail(userNombre, userApellidos, userDni, userEmail,
                userTelefono, "Bizum", DateTime.Now, clasePrecio2),
                "Error: detail inscripcion is not as expected");

            var expectedInscripcionItems = new List<string[]>
                    { new string[] { claseDescripcion2, claseTipoDeporte2, claseMonitor2 }, };
            Assert.True(detailinscripcion.CheckListOfClases(expectedInscripcionItems),
                "Error: inscripcion items are not as expected");
        }

        //BF+AF1+AF1+AF2+AF4: se termina con los apellidos vacíos y se muestra el error
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU2_21_BF_AF1_AF1_AF2_AF4_ApellidosVacios() {
            //Arrange
            var createinscripcion = new CreateInscripcion_PO(_driver, _output);
            var expectedMessageError = "Errores: (*) Los apellidos son obligatorios.";

            //Act
            InitialStepsForInscribirseClases_UIT();

            //1) Filtra por fecha (15/02/2027 -> clase 1)
            listclases.FilterClases("", "", new DateTime(2027, 2, 15));
            //2) añade al carrito una clase de las que devuelva
            listclases.SelectClases(new List<int> { claseId1 });
            //3) filtra por tipo de deporte (Tenis -> clase 3; FilterClases borra la fecha anterior)
            listclases.FilterClases(claseTipoDeporte3, "", null);
            //4) añade al carrito una nueva clase distinta a la anterior
            listclases.SelectClases(new List<int> { claseId3 });
            //5) modifica el carrito y elimina la primera clase añadida
            listclases.ModifyCarrito(claseId1);
            //6) pulsa Inscribirse, rellena dejando los apellidos vacíos y pulsa Guardar
            listclases.Inscribirse();
            createinscripcion.FillInInscripcionInfo(userNombre, "", userDni, "Bizum", "600123456");
            createinscripcion.PressGuardar();

            //Assert
            //se muestra el error, sin ventana de confirmación
            Assert.Equal(expectedMessageError, createinscripcion.ReturnErrorsShown(),
                ignoreCase: true, ignoreLineEndingDifferences: true);
        }

        //BF+AF1+AF1+AF2 con el precio de la clase 3 cambiado en la base de datos
        [Fact(Skip = "Antes: UPDATE [dbo].[ClasesDeportivas] SET [PrecioUnitario] = 12.00 WHERE [Id] = 3 (después, volver a 10.00)")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU2_22_BF_AF1_AF1_AF2_PrecioCambiadoEnBD() {
            //Arrange
            var createinscripcion = new CreateInscripcion_PO(_driver, _output);
            var detailinscripcion = new DetailInscripcion_PO(_driver, _output);
            var precioNuevo = "12,00 €";

            //Act
            InitialStepsForInscribirseClases_UIT();

            //1) Filtra por tipo de deporte (Fútbol -> clase 1)
            listclases.FilterClases(claseTipoDeporte1, "", null);
            //2) añade al carrito una clase de las que devuelva
            listclases.SelectClases(new List<int> { claseId1 });
            //3) filtra por monitor (Elena -> clases 1 y 3)
            listclases.FilterClases("", "Elena", null);
            //4) añade al carrito una nueva clase distinta a la anterior
            listclases.SelectClases(new List<int> { claseId3 });
            //5) modifica el carrito y elimina la primera clase añadida
            listclases.ModifyCarrito(claseId1);
            //6) continúa hasta el final del Flujo Básico
            listclases.Inscribirse();
            createinscripcion.FillInInscripcionInfo(userNombre, userApellidos, userDni, "Bizum", "600123456");
            createinscripcion.PressGuardar();
            createinscripcion.PressOkModalDialog();

            //Assert
            //Una Inscripción debe ser creada con el precio nuevo de la clase 3
            Assert.True(detailinscripcion.CheckInscripcionDetail(userNombre, userApellidos, userDni, userEmail,
                userTelefono, "Bizum", DateTime.Now, precioNuevo),
                "Error: detail inscripcion is not as expected");

            var expectedInscripcionItems = new List<string[]>
                    { new string[] { claseDescripcion3, claseTipoDeporte3, claseMonitor3 }, };
            Assert.True(detailinscripcion.CheckListOfClases(expectedInscripcionItems),
                "Error: inscripcion items are not as expected");
        }

        //AF1+AF5+AF2+AF3: se vacía el carrito volviendo desde el formulario
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU2_23_AF1_AF5_AF2_AF3_VaciarCarrito() {
            //Arrange
            var createinscripcion = new CreateInscripcion_PO(_driver, _output);

            //Act
            InitialStepsForInscribirseClases_UIT();

            //1) Filtra por tipo Baloncesto (-> clase 2) y añade la clase
            listclases.FilterClases(claseTipoDeporte2, "", null);
            listclases.SelectClases(new List<int> { claseId2 });
            //2) pulsa Inscribirse
            listclases.Inscribirse();
            //3) pulsa Modificar clases (vuelve a la lista)
            createinscripcion.PressModifyClases();
            //4) en la lista, quita la clase del carrito
            listclases.ModifyCarrito(claseId2);

            //Assert
            //el carrito está vacío, así que el botón Inscribirse no se puede pulsar
            Assert.True(listclases.CheckInscribirseDisabled(), "Inscribirse button should be disabled");
        }

        //AF1: observación y pago con Tarjeta, comprobando todas las columnas del detalle
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU2_24_AF1_Observaciones() {
            //Arrange
            var createinscripcion = new CreateInscripcion_PO(_driver, _output);
            var detailinscripcion = new DetailInscripcion_PO(_driver, _output);
            var observaciones = "Traigo mi balón";

            //Act
            InitialStepsForInscribirseClases_UIT();

            //1) Filtra por monitor Peter (-> clase 2) y añade la clase
            listclases.FilterClases("", "Peter", null);
            listclases.SelectClases(new List<int> { claseId2 });
            //2) pulsa Inscribirse
            listclases.Inscribirse();
            //3) rellena pagando con Tarjeta y escribe la observación en esa clase
            createinscripcion.FillInInscripcionInfo(userNombre, userApellidos, userDni,
                "Tarjeta de crédito/débito", "4111111111111111");
            createinscripcion.FillInObservaciones(observaciones, claseId2);
            //4) termina el flujo básico
            createinscripcion.PressGuardar();
            createinscripcion.PressOkModalDialog();

            //Assert
            //en el detalle la tarjeta se muestra como "Tarjeta"
            Assert.True(detailinscripcion.CheckInscripcionDetail(userNombre, userApellidos, userDni, userEmail,
                userTelefono, "Tarjeta", DateTime.Now, clasePrecio2),
                "Error: detail inscripcion is not as expected");

            //descripción, deporte, monitor, fecha y hora, plazas, precio, observaciones
            var expectedInscripcionItems = new List<string[]> {
                new string[] { claseDescripcion2, claseTipoDeporte2, claseMonitor2,
                               "16/02/2027 19:00", "1", clasePrecio2, observaciones }, };
            Assert.True(detailinscripcion.CheckListOfClases(expectedInscripcionItems),
                "Error: inscripcion items are not as expected");
        }

        //AF1: se piden más plazas de las que quedan y la API lo rechaza
        [Fact(Skip = "Antes: UPDATE [dbo].[ClasesDeportivas] SET [PlazasDisponibles] = 1 WHERE [Id] = 2 (después, script dbo.ClasesDeportivas.PlazasIniciales)")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU2_25_AF1_PlazasInsuficientes() {
            //Arrange
            var createinscripcion = new CreateInscripcion_PO(_driver, _output);
            //columnas de la lista: descripción, tipo, monitor, fecha y hora, lugar, nivel, plazas
            var expectedClases = new List<string[]> {
                new string[] { claseDescripcion2, claseTipoDeporte2, claseMonitor2,
                               "16/02/2027 19:00", "Pista 2", "Iniciación", "1" }, };
            var expectedError = "La clase con id '2' no está disponible o no tiene plazas suficientes";

            //Act
            InitialStepsForInscribirseClases_UIT();

            //1) Filtra por tipo Baloncesto
            listclases.FilterClases(claseTipoDeporte2, "", null);
            //2) comprueba en la lista que la clase muestra 1 plaza
            Assert.True(listclases.CheckListOfClases(expectedClases), "Error: la clase no muestra 1 plaza");
            //3) añádela y pulsa Inscribirse
            listclases.SelectClases(new List<int> { claseId2 });
            listclases.Inscribirse();
            //4) pide 2 plazas, rellena y termina
            createinscripcion.FillInInscripcionInfo(userNombre, userApellidos, userDni, "Bizum", "600123456");
            createinscripcion.FillInPlazas(2, claseId2);
            createinscripcion.PressGuardar();
            createinscripcion.PressOkModalDialog();

            //Assert
            //el error lo da la API; la web le pone delante "Errores: (*) Error!"
            Assert.Contains(expectedError, createinscripcion.ReturnErrorsShown());
        }

        //se añaden las tres clases, se quita una y en otra se reservan 2 plazas
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU2_26_TresClasesSeQuedanDos() {
            //Arrange
            var createinscripcion = new CreateInscripcion_PO(_driver, _output);
            var detailinscripcion = new DetailInscripcion_PO(_driver, _output);
            //fútbol 7,50 € x 1 + tenis 10,00 € x 2 = 27,50 €
            var expectedPrecioTotal = "27,50 €";

            //Act
            InitialStepsForInscribirseClases_UIT();

            //1) Sin filtrar, añade las tres clases al carrito
            listclases.SelectClases(new List<int> { claseId1, claseId2, claseId3 });
            //2) quita del carrito la de baloncesto
            listclases.ModifyCarrito(claseId2);
            //3) pulsa Inscribirse
            listclases.Inscribirse();
            //4) rellena pagando con Bizum y pon 2 plazas en la clase de tenis
            createinscripcion.FillInInscripcionInfo(userNombre, userApellidos, userDni, "Bizum", "600123456");
            createinscripcion.FillInPlazas(2, claseId3);
            //5) termina el flujo básico
            createinscripcion.PressGuardar();
            createinscripcion.PressOkModalDialog();

            //Assert
            Assert.True(detailinscripcion.CheckInscripcionDetail(userNombre, userApellidos, userDni, userEmail,
                userTelefono, "Bizum", DateTime.Now, expectedPrecioTotal),
                "Error: detail inscripcion is not as expected");

            //2 filas, ordenadas por fecha: fútbol (día 15) y tenis (día 17)
            var expectedInscripcionItems = new List<string[]> {
                new string[] { claseDescripcion1, claseTipoDeporte1, claseMonitor1 },
                new string[] { claseDescripcion3, claseTipoDeporte3, claseMonitor3 }, };
            Assert.True(detailinscripcion.CheckListOfClases(expectedInscripcionItems),
                "Error: inscripcion items are not as expected");
        }

        //Versión "solo select" del examen: BF+AF1+AF1, las dos clases quedan en el carrito
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU2_27_BF_AF1_AF1_DosClasesEnElCarrito() {
            //Arrange
            var expectedClasesEnCarrito = new List<int> { claseId3, claseId1 };

            //Act
            InitialStepsForInscribirseClases_UIT();

            //1) filtra por tipo (Tenis -> clase 3) y 2) añade la clase
            listclases.FilterClases(claseTipoDeporte3, "", null);
            listclases.SelectClases(new List<int> { claseId3 });
            //3) filtra por fecha (15/02/2027 -> clase 1) y 4) añade la clase
            listclases.FilterClases("", "", new DateTime(2027, 2, 15));
            listclases.SelectClases(new List<int> { claseId1 });

            //Assert
            Assert.True(listclases.CheckClasesEnCarrito(expectedClasesEnCarrito),
                "Error: las clases del carrito no son las esperadas");
        }

        //una clase nueva añadida en la base de datos se queda sin plazas
        [Fact(Skip = "Antes: INSERT de la clase 'Tiro a canasta' (ver la guía) y poner aquí su Id; después, borrarla")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU2_28_ClaseNuevaSeQuedaSinPlazas() {
            //Arrange
            var createinscripcion = new CreateInscripcion_PO(_driver, _output);
            var detailinscripcion = new DetailInscripcion_PO(_driver, _output);
            var claseIdNueva = 4; //el Id que tiene la clase nueva en la base de datos
            //columnas de la lista: descripción, tipo, monitor, fecha y hora, lugar, nivel, plazas, precio
            var expectedClases = new List<string[]> {
                new string[] { "Tiro a canasta", "Baloncesto", "Ana López", "20/02/2027 10:00",
                               "Pista 3", "Iniciación", "2", "5,00 €" }, };

            //Act
            InitialStepsForInscribirseClases_UIT();
            listclases.FilterClases("", "Ana", null);
            Assert.True(listclases.CheckListOfClases(expectedClases), "Error: la clase nueva no se muestra bien");

            listclases.SelectClases(new List<int> { claseIdNueva });
            listclases.Inscribirse();
            createinscripcion.FillInInscripcionInfo(userNombre, userApellidos, userDni, "Bizum", "600123456");
            createinscripcion.FillInPlazas(2, claseIdNueva);
            createinscripcion.PressGuardar();
            createinscripcion.PressOkModalDialog();

            Assert.True(detailinscripcion.CheckInscripcionDetail(userNombre, userApellidos, userDni, userEmail,
                userTelefono, "Bizum", DateTime.Now, "10,00 €"),
                "Error: detail inscripcion is not as expected");

            //volvemos a la lista: la clase ya tiene 0 plazas y no debe salir
            listclases.NavigateFromMenu(By.Id("CreateInscripcion"), By.Id("TableOfClases"));
            listclases.FilterClases("", "Ana", null);

            //Assert
            Assert.True(listclases.CheckNoHayClases("No hay clases con plazas disponibles."),
                "Error: la clase sin plazas se sigue mostrando");
        }

        //una clase que ya ha pasado se muestra, pero la API no deja inscribirse
        [Fact(Skip = "Antes: UPDATE [dbo].[ClasesDeportivas] SET [FechaHora] = '2025-01-10T19:00:00' WHERE [Id] = 2 (después, script dbo.ClasesDeportivas.PlazasIniciales)")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU2_29_ClasePasada() {
            //Arrange
            var createinscripcion = new CreateInscripcion_PO(_driver, _output);
            var expectedClases = new List<string[]> {
                new string[] { claseDescripcion2, claseTipoDeporte2, claseMonitor2, "10/01/2025 19:00" }, };
            var expectedError = "La clase con id '2' no está disponible o no tiene plazas suficientes";

            //Act
            InitialStepsForInscribirseClases_UIT();
            listclases.FilterClases("", "Peter", null);
            Assert.True(listclases.CheckListOfClases(expectedClases), "Error: la fecha no es la cambiada");

            listclases.SelectClases(new List<int> { claseId2 });
            listclases.Inscribirse();
            createinscripcion.FillInInscripcionInfo(userNombre, userApellidos, userDni, "Bizum", "600123456");
            createinscripcion.PressGuardar();
            createinscripcion.PressOkModalDialog();

            //Assert
            Assert.Contains(expectedError, createinscripcion.ReturnErrorsShown());
        }

        //AF0: ninguna clase con plazas (versión que funciona del CU2_15)
        [Fact(Skip = "Antes: script dbo.ClasesDeportivas.Plazas0 (después, script dbo.ClasesDeportivas.PlazasIniciales)")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU2_30_AF0_NingunaClaseConPlazas() {
            //Arrange
            var expectedMessage = "No hay clases con plazas disponibles.";

            //Act
            Precondition_perform_login();
            //no hay tabla de clases, así que esperamos al desplegable de los filtros
            listclases.NavigateFromMenu(By.Id("CreateInscripcion"), By.Id("selectTipoDeporte"));

            //Assert
            Assert.True(listclases.CheckNoHayClases(expectedMessage), "Error: no sale el mensaje de que no hay clases");
        }

    }
}
