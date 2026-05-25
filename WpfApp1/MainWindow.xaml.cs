using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private int priceMargarita = 450;
        private int pricePeperon = 570;
        private int priceHawaii = 550;
        private int priceCola = 1000;
        private int priceJuice= 100;
        private int priceWater = 50;
        public MainWindow()
        {
            InitializeComponent();
        }

        //получаем цену выбранной пиццы
        private int GetPizzaPrice()
        {
            if (MargaritaRbtn.IsChecked == true)
                return priceMargarita;
            if (PeperoniRbtn.IsChecked == true)
                return pricePeperon;
            else
                return priceHawaii;
        }

        //получаем название выбранной пиццы
        private string GetPizzaName()
        {

            if (MargaritaRbtn.IsChecked == true)
                return "Маргарита";
            if (PeperoniRbtn.IsChecked == true)
                return "пепперони";
            else
                return "гавайская";
        }
        //получаю количество
        private int GetQuantity()
        {
            if (int.TryParse(QuantityTb.Text, out int quatity))
                return quatity;
            return 1;

        }

        //получаю цену напитка
        private int GetDrinkPrice()
        {
            if (DrinkChbx.IsChecked != true)
                return 0;
            if (ColaRbtn.IsChecked == true)
                return priceCola;

            if (JuiceRbtn.IsChecked == true)
                return priceJuice;
            else return priceWater;
        }

        //получаю название напиток 
        private string GetDrinkName()
        {

            if (DrinkChbx.IsChecked != true)
                return " не выбран";
            if (ColaRbtn.IsChecked == true)
                return "Кола";

            if (JuiceRbtn.IsChecked == true)
                return "Сок";
            else return "Вода";
        }

        private void UpdateTotal()
        {
            int pizzaPrice = GetPizzaPrice();
            int quantity = GetQuantity();
            int drinkprice = GetDrinkPrice();
            int total = (pizzaPrice * quantity) + drinkprice;

            TotalTl.Text = $"ИТОГО: {total} руб.";
        }

        private void AnyParameter_Changed (object sender, RoutedEventArgs e)
        {
            UpdateTotal();
        }
        private void MinusBtn_Click(object sender, RoutedEventArgs e)
        {
             int quantity = GetQuantity ();
            if (quantity >1)
            {
                QuantityTb.Text = (quantity - 1).ToString();
                UpdateTotal();
            }
        }

        private void PlusBtn_Click(object sender, RoutedEventArgs e)
        {
            int quantity = GetQuantity();
            if (quantity < 10)
            {
                QuantityTb.Text = (quantity + 1).ToString();
                UpdateTotal();
            }
        }

        private void DrinkChbx_Click(object sender, RoutedEventArgs e)
        {
            bool isEnabled = DrinkChbx.IsChecked == true;
            DrinkPanel.IsEnabled = isEnabled;
            UpdateTotal();
        }

        private void Orderbth_Click(object sender, RoutedEventArgs e)
        {
            string pizzaName = GetPizzaName();
            int quantity = GetQuantity();
            string drinkName = GetDrinkName();
            int total = (GetPizzaPrice() * quantity) + GetDrinkPrice();

            string message = "ВАШЕ ЗАКАЗ :\n" +
                $"ПИцца {pizzaName}, {quantity} шт" +
                $"напиток {drinkName}" +
                $"сумма {total}" +
                "СПАСИБО ЗА ЗАКАЗ";
            MessageBox.Show(message, "Заказ оформлен", MessageBoxButton.OK, MessageBoxImage.Information);
              ResetAll();
        }

        private void Reserbtn_Click(object sender, RoutedEventArgs e)
        {
            ResetAll();

        }
        private void ResetAll()
        {
            MargaritaRbtn.IsChecked = true;
            QuantityTb.Text = "1";
            DrinkChbx.IsChecked = false;
            WaterRbtn.IsChecked = true;
            DrinkPanel.IsEnabled=false;
            UpdateTotal();
        }
    }
}