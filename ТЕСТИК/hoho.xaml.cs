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

namespace ТЕСТИК
{
    /// <summary>
    /// Логика взаимодействия для hoho.xaml
    /// </summary>
    public partial class hoho : Window
    {
        public hoho()
        {
            InitializeComponent();
        }
        private void btn1(object sended, RoutedEventArgs e)
        {
            //Всем привет
            double a, b, c, d;
            a = double.Parse(tb1.Text);
            b = double.Parse(tb2.Text);
            c = double.Parse(tb3.Text);
            d = double.Parse(tb4.Text);
            double max1 = Math.Max(a, b);
            double max2 = Math.Max(c, d);
            double sum = max1 + max2;
            tbb1.Text = $"Сумма максимального числа {max1} и второго по величине числа {max2} = {sum}";
    }
    }
}
