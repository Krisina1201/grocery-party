using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using HappyCucucmber.Modelss;
using System.Diagnostics;
using System.Linq;

namespace HappyCucucmber;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    public FankyPopContext context = new FankyPopContext();


    private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        string login = LoginBox.Text;
        string password = PasswordBox.Text;

        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(login))
        {
            ShowErrorDialog("Ошибка!", "Все поля должны быть заполнены");
        } else
        {
            User authUser = context.Users.FirstOrDefault(e => e.UserLogin == login);

            if (authUser.UserPassword != password)
            {
                ShowErrorDialog("Ошибка!", "Введен не верный пароль");  return;
            }

            ProductWindow productWindow = new ProductWindow(authUser);
            productWindow.Show();
            this.Close();
        }
    }

    private void Button_Click_1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        ProductWindow productWindow = new ProductWindow();
        productWindow.Show();
        this.Close();
    }

    private void ShowErrorDialog(string title, string message)
    {
        var dialog = new Window
        {
            Title = title,
            Width = 300,
            Height = 150,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = new TextBlock
            {
                Text = message,
                Margin = new Thickness(20),
                TextWrapping = TextWrapping.Wrap
            }
        };
        dialog.ShowDialog(this);
    }
}