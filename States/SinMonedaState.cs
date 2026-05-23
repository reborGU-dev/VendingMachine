using VendingMachineState.Models;

namespace VendingMachineState.States
{
    public class SinMonedaState : IState
    {
        private MaquinaExpendedora maquina;

        public SinMonedaState(MaquinaExpendedora maquina)
        {
            this.maquina = maquina;
        }

        public void InsertarMoneda()
        {
            maquina.AgregarHistorial("Moneda insertada");

            maquina.EstadoActual = maquina.ConMonedaState;
        }

        public void ComprarProducto()
        {
            maquina.AgregarHistorial("Inserta una moneda primero");
        }

        public void CancelarCompra()
        {
            maquina.AgregarHistorial("No hay compra activa");
        }
    }
}