using System.Net.Http;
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

namespace _05._12._25DZ
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }


        private async void BtnCalculate_Click(object sender, RoutedEventArgs e)
        {
      
            txtResult.Text = "Вычисление...";
            progressBar.Value = 0;
            btnCalculate.IsEnabled = false;
            btnDownload.IsEnabled = false;
            btnBlock.IsEnabled = false;

            int total = 100;
            int sum = 0;


            await Task.Run(() =>
            {
                for (int i = 0; i <= total; i++)
                {
                   
                    Thread.Sleep(20);
                    sum += i;

                  
                    Dispatcher.Invoke(() =>
                    {
                        progressBar.Value = i;
                    });
                }
            });

            txtResult.Text = $"Сумма чисел от 0 до 100: {sum}";
            btnCalculate.IsEnabled = true;
            btnDownload.IsEnabled = true;
            btnBlock.IsEnabled = true;
        }

        private async void BtnDownload_Click(object sender, RoutedEventArgs e)
        {
            txtResult.Text = "Загрузка данных...";
            btnCalculate.IsEnabled = false;
            btnDownload.IsEnabled = false;
            btnBlock.IsEnabled = false;

            try
            {
                using (HttpClient client = new HttpClient())
                {
             
                    var response = await client.GetStringAsync("https://jsonplaceholder.typicode.com/posts/1"); // Операции, которые ждут ввода/вывода (HTTP запросы, чтение файла, работа с БД)
                    txtResult.Text = response;
                }
            }
            catch (Exception ex)
            {
                txtResult.Text = $"Ошибка загрузки: {ex.Message}";
            }
            finally
            {
                btnCalculate.IsEnabled = true;
                btnDownload.IsEnabled = true;
                btnBlock.IsEnabled = true;
            }
        }

        private void BtnBlock_Click(object sender, RoutedEventArgs e)
        {
            
            txtResult.Text = "Блокировка на 5 секунд...";
            btnCalculate.IsEnabled = false;
            btnDownload.IsEnabled = false;
            btnBlock.IsEnabled = false;

       
            Thread.Sleep(5000);

            txtResult.Text = "Операция завершена";
            btnCalculate.IsEnabled = true;
            btnDownload.IsEnabled = true;
            btnBlock.IsEnabled = true;
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            txtResult.Text = "";
            progressBar.Value = 0;
            btnCalculate.IsEnabled = true;
            btnDownload.IsEnabled = true;
            btnBlock.IsEnabled = true;

        }
    }
}