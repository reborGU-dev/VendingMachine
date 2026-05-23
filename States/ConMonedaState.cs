using VendingMachineState.Models;

namespace VendingMachineState.States
{
    public class ConMonedaState : IState
    {
        private MaquinaExpendedora maquina;

        public ConMonedaState(MaquinaExpendedora maquina)
        {
            this.maquina = maquina;
        }

        public void InsertarMoneda()
        {
            maquina.AgregarHistorial("Ya hay una moneda");
        }

        public void ComprarProducto()
        {
            maquina.AgregarHistorial("Producto seleccionado");

            maquina.EstadoActual =
                maquina.EntregandoState;
        }

        public void CancelarCompra()
        {
            maquina.AgregarHistorial("Compra cancelada");

            maquina.EstadoActual = maquina.SinMonedaState;
        }
    }
}