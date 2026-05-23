using VendingMachineState.Models;

namespace VendingMachineState.States
{
    public class SinInventarioState : IState
    {
        private MaquinaExpendedora maquina;

        public SinInventarioState(MaquinaExpendedora maquina)
        {
            this.maquina = maquina;
        }

        public void InsertarMoneda()
        {
            maquina.AgregarHistorial("Sin inventario");
        }

        public void ComprarProducto()
        {
            maquina.AgregarHistorial("No hay productos");
        }

        public void CancelarCompra()
        {
            maquina.AgregarHistorial("Sin operación");
        }
    }
}