using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UIT.AlquilarMaterial {
    public class CUAlquilarMaterial_UIT : UC_UIT {

        public CUAlquilarMaterial_UIT(ITestOutputHelper output) : base(output) {
            Initial_step_opening_the_web_page();
            listmateriales = new ListMaterialesParaAlquilar_PO(_driver, _output);
        }

        //materiales created by SeedData.cs of AppForSEII.API (ordered by nombre, as shown by the web)
        private const int materialId1 = 1;
        private const string materialNombre1 = "Balón de fútbol reglamentario";
        private const string materialTipoMaterial1 = "Balón";
        private const string materialTipoDeporte1 = "Fútbol";
        private const string materialStock1 = "10";
        private const string materialPrecio1 = "3,50 €";

        private const int materialId2 = 2;
        private const string materialNombre2 = "Balón de baloncesto";
        private const string materialTipoMaterial2 = "Balón";
        private const string materialTipoDeporte2 = "Baloncesto";
        private const string materialStock2 = "8";
        private const string materialPrecio2 = "2,50 €";
        private const string materialDescripcion2 = "Entrenamiento";

        private const int materialId3 = 3;
        private const string materialNombre3 = "Raqueta de tenis";
        private const string materialTipoMaterial3 = "Raqueta";
        private const string materialTipoDeporte3 = "Tenis";
        private const string materialStock3 = "5";
        private const string materialPrecio3 = "4,00 €";

        //user created by SeedData.cs of AppForSEII.API
        private const string userEmail = "peter@uclm.es";
        private const string userPassword = "OtherPass12$";
        private const string userNombre = "Peter";
        private const string userApellidos = "Jackson";
        private const string userDni = "87654321X";
        private const string userTelefono = "600987654";

        private ListMaterialesParaAlquilar_PO listmateriales;

        private void Precondition_perform_login() {
            Perform_login(userEmail, userPassword);
        }

        private void InitialStepsForAlquilarMaterial_UIT() {
            Precondition_perform_login();
            // spinner/loader gone
            //Wait for the page to finish changing,
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => d.FindElements(By.CssSelector(".loading, .spinner")).Count == 0);
            //we click the option of the menu and wait till the table is shown
            listmateriales.NavigateFromMenu(By.Id("AlquilarMaterial"), By.Id("TableOfMateriales"));
        }


        //with Efectivo and Metálico the page does not ask for the datos del pago
        [Theory]
        [InlineData("Bizum", "Bizum", "600987654")]
        [InlineData("Efectivo", "Efectivo", "")]
        [InlineData("Tarjeta de crédito/débito", "Tarjeta", "4111111111111111")]
        [InlineData("Transferencia", "Transferencia", "ES9121000418450200051332")]
        [InlineData("Metálico", "Metalico", "")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU3_1_2_3_4_5_BasicFlow(string metodoPagoSelected, string metodoPagoShown, string datosPago) {
            //Arrange

            var createalquiler = new CreateAlquiler_PO(_driver, _output);
            var detailalquiler = new DetailAlquiler_PO(_driver, _output);
            //the web proposes tomorrow as fecha del alquiler
            var fechaAlquiler = DateTime.Today.AddDays(1);

            //Act
            InitialStepsForAlquilarMaterial_UIT();

            listmateriales.SelectMateriales(new List<int> { materialId2 });
            listmateriales.RealizarAlquiler();

            createalquiler.FillInAlquilerInfo(userNombre, userApellidos, userDni, userTelefono, metodoPagoSelected, datosPago);
            createalquiler.FillInDescripcion(materialDescripcion2, materialId2);
            createalquiler.PressFinalizarAlquiler();
            createalquiler.PressOkModalDialog();


            //Assert
            Assert.True(detailalquiler.CheckAlquilerDetail(userNombre, userApellidos, userDni, userEmail,
                userTelefono, metodoPagoShown, fechaAlquiler, materialPrecio2),
                "Error: detail alquiler is not as expected");

            var expectedAlquilerItems = new List<string[]>
                    { new string[] { materialNombre2, materialTipoMaterial2, materialTipoDeporte2, "1",
                                     materialPrecio2, materialPrecio2, materialDescripcion2 }, };

            Assert.True(detailalquiler.CheckListOfMateriales(expectedAlquilerItems),
                "Error: alquiler items are not as expected");

        }


        [Theory]
        [InlineData(materialNombre2, materialTipoMaterial2, materialTipoDeporte2, materialStock2, materialPrecio2, "3", "")]
        [InlineData(materialNombre3, materialTipoMaterial3, materialTipoDeporte3, materialStock3, materialPrecio3, "", "2")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU3_6_7_AF0_filteringbyPrecioandTipoMaterial(string nombre, string tipoMaterial, string tipoDeporte,
            string stock, string precio, string filterPrecio, string filterTipoMaterial) {
            //Arrange
            var expectedMateriales = new List<string[]> { new string[] { nombre, tipoMaterial, tipoDeporte, stock, precio }, };

            //Act
            InitialStepsForAlquilarMaterial_UIT();

            listmateriales.FilterMateriales(filterPrecio, filterTipoMaterial);

            //Assert
            Assert.True(listmateriales.CheckListOfMateriales(expectedMateriales));

        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU3_8_AF0_MaterialesNotAvailableForFilter() {
            //Arrange
            var expectedMessage = "No hay materiales disponibles para alquilar con los criterios seleccionados.";

            //Act
            InitialStepsForAlquilarMaterial_UIT();

            listmateriales.FilterMateriales("3", "2");

            //Assert
            Assert.Equal(expectedMessage, listmateriales.GetMessageNoMateriales(), ignoreCase: true);

        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU3_9_AF1_MaterialNotAvailable() {
            //Arrange
            var expectedMessage = $"El material {materialNombre3} no está disponible.";

            //Act
            InitialStepsForAlquilarMaterial_UIT();

            //the raqueta has 5 units: the sixth one is not available
            listmateriales.SelectMateriales(new List<int> { materialId3, materialId3, materialId3, materialId3, materialId3, materialId3 });

            //Assert
            Assert.Equal(expectedMessage, listmateriales.GetMessageMaterialNoDisponible(), ignoreCase: true);

        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU3_10_AF2_FechaAlquilerBeforeToday() {
            //Arrange

            var createalquiler = new CreateAlquiler_PO(_driver, _output);
            var expectedTitle = "Fecha no válida";
            var expectedMessage = "La fecha del alquiler no puede ser anterior a la fecha actual.";

            //Act
            InitialStepsForAlquilarMaterial_UIT();

            listmateriales.SelectMateriales(new List<int> { materialId2 });
            listmateriales.RealizarAlquiler();
            createalquiler.FillInFechaAlquiler(DateTime.Today.AddDays(-1));

            //Assert
            Assert.True(createalquiler.CheckFechaNoValida(expectedTitle, expectedMessage),
                "Error: the modal dialog for an incorrect fecha is not shown");
        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU3_11_AF3_RealizarAlquilerButtonNotAvailable() {
            //Arrange

            //Act
            InitialStepsForAlquilarMaterial_UIT();

            listmateriales.SelectMateriales(new List<int> { materialId2 });
            listmateriales.ModifyCarrito(materialId2);


            //Assert
            Assert.True(listmateriales.CheckRealizarAlquilerDisabled(), "Realizar alquiler button should be disabled");
        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU3_12_AF4_ModifyCarritoMateriales() {
            //Arrange

            var createalquiler = new CreateAlquiler_PO(_driver, _output);

            //Act
            InitialStepsForAlquilarMaterial_UIT();

            listmateriales.SelectMateriales(new List<int> { materialId1, materialId3 });
            listmateriales.RealizarAlquiler();
            //we remove material3 from the carrito
            createalquiler.RemoveMaterial(materialId3);

            //Assert
            //the list of materiales and the precio total must change
            var expectedAlquilerItems = new List<string[]>
                    { new string[] { materialNombre1, materialTipoMaterial1, materialTipoDeporte1 }, };
            Assert.True(createalquiler.CheckListOfAlquilerItems(expectedAlquilerItems));
            //the create page shows the precio total without the € symbol
            Assert.True(createalquiler.CheckPrecioTotal("3,50"));
        }


        [Theory]
        [InlineData("", userApellidos, userTelefono, "600987654", "(*) El nombre es obligatorio.")]
        [InlineData(userNombre, "", userTelefono, "600987654", "(*) Los apellidos son obligatorios.")]
        [InlineData(userNombre, userApellidos, userTelefono, "", "(*) Teléfono del Bizum: este dato del pago es obligatorio.")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU3_13_14_15_AF5_testingErrorsMandatorydata(string nombre, string apellidos, string telefono,
            string datosPago, string expectedMessageError) {
            //Arrange

            var createalquiler = new CreateAlquiler_PO(_driver, _output);

            //Act
            InitialStepsForAlquilarMaterial_UIT();

            listmateriales.SelectMateriales(new List<int> { materialId2 });
            listmateriales.RealizarAlquiler();
            createalquiler.FillInAlquilerInfo(nombre, apellidos, userDni, telefono, "Bizum", datosPago);
            createalquiler.PressFinalizarAlquiler();

            //Assert
            //the expected error is shown in the view
            Assert.Equal(expectedMessageError, createalquiler.ReturnMessageError(), ignoreCase: true, ignoreLineEndingDifferences: true);
        }


        [Theory]
        [InlineData("", userTelefono, "The Dni field is required.")]
        [InlineData("1234", userTelefono, "The field Dni must be a string with a minimum length of 9 and a maximum length of 9.")]
        [InlineData(userDni, "", "The Telefono field is required.")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU3_16_17_18_AF5_testingErrorsValidationData(string dni, string telefono,
            string expectedMessageError) {
            //Arrange

            var createalquiler = new CreateAlquiler_PO(_driver, _output);

            //Act
            InitialStepsForAlquilarMaterial_UIT();

            listmateriales.SelectMateriales(new List<int> { materialId2 });
            listmateriales.RealizarAlquiler();
            createalquiler.FillInAlquilerInfo(userNombre, userApellidos, dni, telefono, "Bizum", "600987654");
            createalquiler.PressFinalizarAlquiler();

            //Assert
            //the expected error is shown in the view
            Assert.Equal(expectedMessageError, createalquiler.ReturnValidationError(), ignoreCase: true, ignoreLineEndingDifferences: true);
        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU3_19_AF6_ModifySelectedMateriales() {
            //Arrange

            var createalquiler = new CreateAlquiler_PO(_driver, _output);
            var datosPago = "600987654";

            //Act
            InitialStepsForAlquilarMaterial_UIT();

            listmateriales.SelectMateriales(new List<int> { materialId1, materialId3 });
            listmateriales.RealizarAlquiler();
            createalquiler.FillInAlquilerInfo(userNombre, userApellidos, userDni, userTelefono, "Bizum", datosPago);
            createalquiler.PressModifyMateriales();
            //we remove material3 from the carrito and we come back to the form
            listmateriales.ModifyCarrito(materialId3);
            listmateriales.RealizarAlquiler();

            //Assert
            //the list of materiales must change, but the data already introduced must not be lost
            var expectedAlquilerItems = new List<string[]>
                    { new string[] { materialNombre1, materialTipoMaterial1, materialTipoDeporte1 }, };
            Assert.True(createalquiler.CheckListOfAlquilerItems(expectedAlquilerItems));
            Assert.True(createalquiler.CheckDatosPago(datosPago), "Error: the datos del pago have been lost");
        }

    }
}