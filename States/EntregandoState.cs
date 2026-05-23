using VendingMachineState.Models;

namespace VendingMachineState.States
{
    public class EntregandoState : IState
    {
        private MaquinaExpendedora maquina;

        public EntregandoState(MaquinaExpendedora maquina)
        {
            this.maquina = maquina;
        }

        public void InsertarMoneda()
        {
            maquina.AgregarHistorial("Espere...");
        }

        public void ComprarProducto()
        {

            maquina.AgregarHistorial("Entregando producto...");
        }

        // NUEVO MÉTODO
        public void FinalizarEntrega()
        {
            maquina.Inventario--;
            maquina.AgregarHistorial("Producto entregado");

            if (maquina.Inventario <= 0)
            {
                maquina.EstadoActual =
                    maquina.SinInventarioState;
            }
            else
            {
                maquina.EstadoActual =
                    maquina.SinMonedaState;
            }
        }

        public void CancelarCompra()
        {
            maquina.AgregarHistorial("No se puede cancelar");
        }
    }
}