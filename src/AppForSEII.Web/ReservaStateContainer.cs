using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    public class ReservaStateContainer
    {
        public ReservaForCreateDTO Reserva { get; private set; } = new ReservaForCreateDTO()
        {
            Pistas = new List<ReservaItemDTO>(),
            FechaReserva = DateTime.Today
        };

        public event Action? OnChange;

        public void AddPistaToReserva(PistaParaAlquilarDTO pista)
        {
            if (!Reserva.Pistas.Any(p => p.IdPista == pista.IdPista))
            {
                Reserva.Pistas.Add(new ReservaItemDTO()
                {
                    IdPista = pista.IdPista,
                    NombrePista = pista.NombrePista,
                    TipoDeporte = pista.NombreTipoDeporte,
                    NPersonas = pista.NPersonas,
                    Precio = pista.Precio
                });
                ComputeTotalPrice();
            }
        }

        public void RemovePistaFromReserva(ReservaItemDTO item)
        {
            Reserva.Pistas.Remove(item);
            ComputeTotalPrice();
        }

        public void SetFechaReserva(DateTime fecha)
        {
            Reserva.FechaReserva = fecha;
            NotifyStateChanged();
        }

        public void ClearReservaCart()
        {
            Reserva.Pistas.Clear();
            ComputeTotalPrice();
        }

        public void ReservaProcessed()
        {
            Reserva = new ReservaForCreateDTO()
            {
                Pistas = new List<ReservaItemDTO>(),
                FechaReserva = DateTime.Today
            };
            NotifyStateChanged();
        }

        private void ComputeTotalPrice()
        {
            Reserva.PrecioTotal = Reserva.Pistas.Sum(p => p.Precio);
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
