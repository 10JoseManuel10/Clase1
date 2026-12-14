using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    public class InscripcionCompeticionStateContainer
    {
        public InscripcionForCreateDTO Inscripcion { get; private set; } = new InscripcionForCreateDTO()
        {
            Competiciones = new List<CompeticionItemDTO>()
        };

        public event Action? OnChange;
        private void NotifyStateChanged() => OnChange?.Invoke();

        public void AddCompeticionToInscripcion(CompeticionesParaInscribirseDTO competicion)
        {
            if (!Inscripcion.Competiciones.Any(c => c.Id == competicion.Id))
            {
                Inscripcion.Competiciones.Add(new CompeticionItemDTO()
                {
                    Id = competicion.Id,
                    Nombre = competicion.Nombre,
                    TipoDeporte = competicion.TipoDeporte,
                    Fecha = competicion.Fecha,
                    Precio = competicion.Precio
                });
                ComputePrecioTotal();
            }
        }

        public void RemoveCompeticionFromInscripcion(CompeticionItemDTO item)
        {
            Inscripcion.Competiciones.Remove(item);
            ComputePrecioTotal();
        }

        public void ClearInscripcionCart()
        {
            Inscripcion.Competiciones.Clear();
            ComputePrecioTotal();
        }

        private void ComputePrecioTotal()
        {
            Inscripcion.PrecioTotal = Inscripcion.Competiciones.Sum(c => c.Precio);
            NotifyStateChanged();
        }

        public void InscripcionProcessed()
        {
            Inscripcion = new InscripcionForCreateDTO()
            {
                Competiciones = new List<CompeticionItemDTO>()
            };
        }
    }
}