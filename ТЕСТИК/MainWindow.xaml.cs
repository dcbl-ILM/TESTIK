using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace УП1
{
    /// <summary>
    /// Логика взаимодействия для Princess.xaml
    /// </summary>
    public partial class Princess : Window
    {
        public Princess()
        {
            InitializeComponent();
        }
        Princess1 princess = new Princess1();

        // Текущее состояние
        private void btn1(object sended,RoutedEventArgs e)
        {
            lb1.Items.Clear();
            lb1.Items.Add("Текущее состояние:");
            lb1.Items.Add(princess.Info());
        }

        // Выполнение поручений
        private void btn2(object sended, RoutedEventArgs e)
        {
            if (int.TryParse(tb1.Text, out int poruch))
            {

                princess.Vipol(poruch);
                lb1.Items.Clear();
                lb1.Items.Add("Выполнение поручений:");
                lb1.Items.Add($"Имя - {princess.Name}\nКоролевство - {princess.Country}\nПоручения: {princess.Porucheniya}\nНастроение: {princess.Mood}\nКрасота: {princess.Beauty}");
            }
            else
            {
                MessageBox.Show("Введите корректное количество проявлений");
            }
        }

        // Участие в балу
        private void btn3(object sended, RoutedEventArgs e)
        {
            princess.Bal();
            lb1.Items.Clear();
            lb1.Items.Add("Участие в балу:");
            lb1.Items.Add($"Имя - {princess.Name}\nКоролевство - {princess.Country}\nПоручения: {princess.Porucheniya}\nНастроение: {princess.Mood}\nКрасота: {princess.Beauty}");
            MessageBox.Show("Привет");
        }

        // Перезагрузка
        private void btn4(object sended, RoutedEventArgs e)
        {
            princess.Retake();
            lb1.Items.Clear();
            lb1.Items.Add("Перезагрузка");
            lb1.Items.Add(princess.Info());
        }

        // Путешествие
        private void btn5(object sended, RoutedEventArgs e)
        {
            princess.Traveling();
            lb1.Items.Clear();
            lb1.Items.Add("Путешествие:");
            lb1.Items.Add($"Имя - {princess.Name}\nКоролевство - {princess.Country}\nПоручения: {princess.Porucheniya}\nНастроение: {princess.Mood}\nКрасота: {princess.Beauty}");
        }

        // Магия красоты
        private void btn6(object sended, RoutedEventArgs e)
        {
            princess.Magic();
            lb1.Items.Clear();
            lb1.Items.Add("Магия красоты:");
            lb1.Items.Add($"Имя - {princess.Name}\nКоролевство - {princess.Country}\nПоручения: {princess.Porucheniya}\nНастроение: {princess.Mood}\nКрасота: {princess.Beauty}");
        }
    }
}