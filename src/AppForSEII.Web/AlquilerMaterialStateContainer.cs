
using AppForSEII.Web.API;

namespace AppForSEII.Web
{

    public class AlquilerMaterialStateContainer
    {
        public AlquilerForCreateDTO Alquiler { get; private set; } = new AlquilerForCreateDTO()
        {
            Materiales = new List<AlquilerItemDTO>()
        };


        public string DatosPago { get; set; } = "";

        public event Action? OnChange;
        private void NotifyStateChanged() => OnChange?.Invoke();


        public void AddMaterialToAlquiler(MaterialParaAlquilarDTO material, int cantidad = 1)
        {
            if (cantidad <= 0) return;

            var existingItem = Alquiler.Materiales.FirstOrDefault(m => m.IdMaterial == material.IdMaterial);
            if (existingItem == null)
            {
                if (cantidad > material.Cantidad) return;   // no hay stock suficiente
                Alquiler.Materiales.Add(new AlquilerItemDTO()
                {
                    IdMaterial = material.IdMaterial,
                    NombreMaterial = material.Nombre,
                    TipoMaterial = material.TipoMaterial,
                    TipoDeporte = material.TipoDeporte,
                    Precio = material.Precio,
                    Cantidad = cantidad
                });
            }
            else if (existingItem.Cantidad + cantidad <= material.Cantidad)
            {
                existingItem.Cantidad += cantidad;
            }
            ComputePrecioTotal();
        }

        // Paso 5: el cliente indica la cantidad de cada material
        public void UpdateCantidad(AlquilerItemDTO item, int nuevaCantidad)
        {
            if (nuevaCantidad <= 0)
                Alquiler.Materiales.Remove(item);
            else
                item.Cantidad = nuevaCantidad;
            ComputePrecioTotal();
        }

        public void RemoveMaterialFromAlquiler(AlquilerItemDTO item)
        {
            Alquiler.Materiales.Remove(item);
            ComputePrecioTotal();
        }

        public void ClearAlquilerCart()
        {
            Alquiler.Materiales.Clear();
            ComputePrecioTotal();
        }


        private void ComputePrecioTotal()
        {
            Alquiler.PrecioTotal = Alquiler.Materiales.Sum(m => m.Precio * m.Cantidad);
            NotifyStateChanged();
        }


        public void AlquilerProcessed()
        {
            Alquiler = new AlquilerForCreateDTO()
            {
                Materiales = new List<AlquilerItemDTO>()
            };
            DatosPago = "";
            NotifyStateChanged();
        }
    }
}