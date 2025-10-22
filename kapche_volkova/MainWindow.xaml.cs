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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace kapche_volkova
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Random _random = new Random();
        private string _currentCaptcha;

        public MainWindow()
        {
            InitializeComponent();
            UpdateCaptcha();
        }

        private void UpdateCaptcha()
        {
            SPanelSymbols.Children.Clear();
            CanvasNoise.Children.Clear();

            _currentCaptcha = GenerateSymbols(4);
            GenerateNoise(30);
        }

        private string GenerateSymbols(int count)
        {
            string alphabet = "AGSXCWERMK1234578";
            string captchaText = "";
            for (int i = 0; i < count; i++) { 
                string symbol = alphabet.ElementAt(_random.Next(alphabet.Length)).ToString();
                captchaText += symbol;
                TextBlock lbl = new TextBlock();
                lbl.Text = symbol;
                lbl.FontSize = _random.Next(40, 80);
                lbl.RenderTransform = new RotateTransform(_random.Next(-45, 45));
                lbl.Margin = new Thickness(20, 0, 20, 0);
                SPanelSymbols.Children.Add(lbl);
            }
            return captchaText;
        }

        private void GenerateNoise(int volumeNoise) {
            for (int i = 0; i < volumeNoise; i++) {
                Border border = new Border();
                border.Background = new SolidColorBrush(Color.FromArgb((byte)_random.Next(100, 200),
                    (byte)_random.Next(0, 256),
                    (byte)_random.Next(0, 256),
                    (byte)_random.Next(0, 256)));
                border.Height = _random.Next(2, 10);
                border.Width = _random.Next(10, 400);
                border.RenderTransform = new RotateTransform(_random.Next(0, 360));
                CanvasNoise.Children.Add(border);
                Canvas.SetLeft(border, _random.Next(0, 300));
                Canvas.SetTop(border, _random.Next(0, 150));

                Ellipse ellipse = new Ellipse();
                ellipse.Fill = new SolidColorBrush(Color.FromArgb((byte)_random.Next(100, 200),
                    (byte)_random.Next(0, 256),
                    (byte)_random.Next(0, 256),
                    (byte)_random.Next(0, 256)));
                ellipse.Height = ellipse.Width = _random.Next(20, 50);
                Canvas.SetLeft(ellipse, _random.Next(0, 300));
                Canvas.SetTop(ellipse, _random.Next(0, 150));
            }
        }

        private void BtnUpdateCaptcha_Click(object sender, EventArgs e)
        {
            UpdateCaptcha();
        }

        private void Btn_Click(object sender, RoutedEventArgs e)
        {
            string username = UserTB.Text;
            string password = PasswordBox.Password;
            string captcha = CaptchaInput.Text;

            if (username != "user1" || password != "user1" || captcha != _currentCaptcha)
            {
                MessageBox.Show("Неверная капча. Попробуйте снова.");
                UpdateCaptcha();
                CaptchaInput.Clear();
            }
            else
            {
                MessageBox.Show("Авторизация успешна!");
            }
        }
    }
}
