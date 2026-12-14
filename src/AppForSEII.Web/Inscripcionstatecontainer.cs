using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    // Guarda el "carrito" de clases elegidas mientras el usuario pasa de una página a otra
    public class InscripcionStateContainer
    {
        public InscripcionClaseForCreateDTO Inscripcion { get; private set; } = new InscripcionClaseForCreateDTO()
        {
            ClasesInscritas = new List<InscripcionItemDTO>()
        };

        // Añade una clase al carrito, sin repetirla
        public void AddClaseToInscripcion(ClaseDeportivaParaReservarDTO clase)
        {
            if (!Inscripcion.ClasesInscritas.Any(ci => ci.ClaseDeportivaId == clase.Id))
            {
                Inscripcion.ClasesInscritas.Add(new InscripcionItemDTO()
                {
                    ClaseDeportivaId = clase.Id,
                    Descripcion = clase.Descripcion,
                    TipoDeporte = clase.TipoDeporte,
                    Monitor = clase.Monitor,
                    FechaHora = clase.FechaHora,
                    PlazasReservadas = 1,
                    Precio = clase.PrecioUnitario
                });
                ComputeTotalPrice();
            }
        }

        // Quita una clase del carrito
        public void RemoveClaseFromInscripcion(InscripcionItemDTO item)
        {
            Inscripcion.ClasesInscritas.Remove(item);
            ComputeTotalPrice();
        }

        // Precio total = precio de cada clase × plazas reservadas
        public void ComputeTotalPrice()
        {
            Inscripcion.PrecioTotal = Inscripcion.ClasesInscritas.Sum(ci => ci.Precio * ci.PlazasReservadas);
        }

        // Vacía el carrito (por ejemplo, después de inscribirse)
        public void ClearInscripcion()
        {
            Inscripcion.ClasesInscritas.Clear();
            Inscripcion.PrecioTotal = 0;
        }

        // Cuando ya se ha hecho la inscripción, se empieza una nueva vacía
        public void InscripcionProcessed()
        {
            Inscripcion = new InscripcionClaseForCreateDTO()
            {
                ClasesInscritas = new List<InscripcionItemDTO>()
            };
        }
    }
}