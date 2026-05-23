namespace VendingMachineState.States
{
    public interface IState
    {
        void InsertarMoneda();
        void ComprarProducto();
        void CancelarCompra();
    }
}
