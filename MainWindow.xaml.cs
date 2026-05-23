using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using VendingMachineState.Models;
using System.Threading.Tasks;

namespace VendingMachineState
{
    public partial class MainWindow : Window
    {
        private MaquinaExpendedora maquina;

        public MainWindow()
        {
            InitializeComponent();

            maquina = new MaquinaExpendedora();

            ActualizarUI();
        }

        private void ActualizarUI()
        {
            txtEstado.Text =
                maquina.EstadoActual.GetType().Name;

            txtInventario.Text =
                maquina.Inventario.ToString();



            lstHistorial.ItemsSource = null;
            lstHistorial.ItemsSource = maquina.Historial;

            CambiarVisualEstado();
        }

        private void CambiarVisualEstado()
        {
            string estado =
                maquina.EstadoActual.GetType().Name;

            StopGlow();

            switch (estado)
            {
                case "SinMonedaState":

                    txtEstado.Foreground = Brushes.Gray;

                    MachineBorder.Background =
                        new SolidColorBrush(
                            Color.FromRgb(40, 40, 40));

                    imgMachine.Source =
                        LoadImage("Assets/idle.png");

                    break;

                case "ConMonedaState":

                    txtEstado.Foreground =
                        Brushes.LightGreen;

                    MachineBorder.Background =
                        new SolidColorBrush(
                            Color.FromRgb(20, 60, 20));

                    imgMachine.Source =
                        LoadImage("Assets/coin.png");

                    StartGlow();

                    break;

                case "EntregandoState":

                    txtEstado.Foreground =
                        Brushes.LightBlue;

                    MachineBorder.Background =
                        new SolidColorBrush(
                            Color.FromRgb(20, 40, 70));

                    imgMachine.Source =
                        LoadImage("Assets/idle.png");

                    AnimarProducto();

                    break;

                case "SinInventarioState":

                    txtEstado.Foreground =
                        Brushes.Red;

                    MachineBorder.Background =
                        new SolidColorBrush(
                            Color.FromRgb(70, 20, 20));

                    imgMachine.Source =
                        LoadImage("Assets/empty.png");

                    break;
            }
        }

        private BitmapImage LoadImage(string path)
        {
            return new BitmapImage(
                new Uri(path, UriKind.Relative));
        }

        // GLOW EFFECT
        private void StartGlow()
        {
            DoubleAnimation glow =
                new DoubleAnimation();

            glow.From = 1;
            glow.To = 1.08;

            glow.Duration =
                TimeSpan.FromMilliseconds(500);

            glow.AutoReverse = true;

            glow.RepeatBehavior =
                RepeatBehavior.Forever;

            MachineScale.BeginAnimation(
                ScaleTransform.ScaleXProperty,
                glow);

            MachineScale.BeginAnimation(
                ScaleTransform.ScaleYProperty,
                glow);
        }

        private void StopGlow()
        {
            MachineScale.BeginAnimation(
                ScaleTransform.ScaleXProperty,
                null);

            MachineScale.BeginAnimation(
                ScaleTransform.ScaleYProperty,
                null);
        }

        // PRODUCTO CAYENDO
        private async void AnimarProducto()
        {
            imgProduct.Visibility =
                Visibility.Visible;

            imgProduct.Source =
                LoadImage("Assets/product.png");

            // Reiniciar posición
            ProductTransform.Y = -100;

            DoubleAnimation fall =
                new DoubleAnimation();

            fall.From = -100;

            fall.To = 350;

            fall.Duration =
                TimeSpan.FromSeconds(2);

            ProductTransform.BeginAnimation(
                TranslateTransform.YProperty,
                fall);

            // Esperar animación
            await Task.Delay(2000);

            imgProduct.Visibility =
                Visibility.Collapsed;

            // FINALIZAR ENTREGA
            if (maquina.EstadoActual
                is States.EntregandoState entregando)
            {
                entregando.FinalizarEntrega();

                ActualizarUI();
            }
        }

        private void InsertarMoneda_Click(
            object sender,
            RoutedEventArgs e)
        {
            maquina.InsertarMoneda();

            ActualizarUI();
        }

        private void Comprar_Click(
            object sender,
            RoutedEventArgs e)
        {
            maquina.ComprarProducto();

            ActualizarUI();

            if (maquina.EstadoActual
                is States.EntregandoState)
            {
                AnimarProducto();
            }
        }

        private void Cancelar_Click(
            object sender,
            RoutedEventArgs e)
        {
            maquina.CancelarCompra();

            ActualizarUI();
        }
    }
}