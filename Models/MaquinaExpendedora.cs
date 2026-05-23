using System.Collections.Generic;
using VendingMachineState.States;

namespace VendingMachineState.Models
{
    public class MaquinaExpendedora
    {
        public IState EstadoActual { get; set; }

        public IState SinMonedaState { get; set; }
        public IState ConMonedaState { get; set; }
        public IState EntregandoState { get; set; }
        public IState SinInventarioState { get; set; }

        public int Inventario { get; set; }

        public List<string> Historial { get; set; }

        public MaquinaExpendedora()
        {
            Inventario = 3;

            Historial = new List<string>();

            SinMonedaState = new SinMonedaState(this);
            ConMonedaState = new ConMonedaState(this);
            EntregandoState = new EntregandoState(this);
            SinInventarioState = new SinInventarioState(this);

            EstadoActual = SinMonedaState;
        }

        public void InsertarMoneda()
        {
            EstadoActual.InsertarMoneda();
        }

        public void ComprarProducto()
        {
            EstadoActual.ComprarProducto();
        }

        public void CancelarCompra()
        {
            EstadoActual.CancelarCompra();
        }

        public void AgregarHistorial(string mensaje)
        {
            Historial.Add(mensaje);
        }
    }
}