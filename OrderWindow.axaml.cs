using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using HappyCucucmber.Modelss;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace HappyCucucmber;

public partial class OrderWindow : Window
{
    public FankyPopContext context = new FankyPopContext();
    private User _currentUser;
    
    public OrderWindow()
    {
        InitializeComponent();
        RefreshOrderList();
        UpdSaleAndCost();
    }
    
    public OrderWindow(User user) : this()
    {
        _currentUser = user;
    }

    public void UpdSaleAndCost()
    {
        decimal sum = 0;
        decimal cost = 0;

        foreach (var item in OrderService.Instance.GetOrderItems())
        {
            sum += item.FinalCost;
            cost += item.ProductCost - item.FinalCost;
        }

        SaleBlock.Text = $"Общая скидка: {cost:C}";
        CostBlock.Text = $"Общая цена, с учетом скидки: {sum:C}";
    }

    private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var button = sender as Button;
        var product = button?.DataContext as Product;

        if (product != null)
        {
            OrderService.Instance.RemoveProduct(product);
            RefreshOrderList();
            UpdSaleAndCost();
        }
    }

    private void RefreshOrderList()
    {
        OrderList.ItemsSource = OrderService.Instance.GetOrderItems().ToList();
    }

    private async void Button_Click_1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        try
        {
            if (!OrderService.Instance.GetOrderItems().Any())
            {
                return;
            }

            var order = new Order
            {
                OrderStatus = "Новый",
                OrderDeliveryDate = DateTime.Now,
                OrderPickupPoint = "24"
            };

            context.Orders.Add(order);
            context.SaveChanges();
            
            foreach (var product in OrderService.Instance.GetOrderItems())
            {
                context.OrderProducts.Add(new OrderProduct
                {
                    OrderId = order.OrderId,
                    ProductArticleNumber = product.ProductArticleNumber
                });
            }

            context.SaveChanges();

            var products = OrderService.Instance.GetOrderItems();
            var receiptGenerator = new OrderReceiptGenerator(order, products, _currentUser);
            
            await SaveReceiptToPdf(receiptGenerator, order.OrderId);
            
            await ShowReceiptDialog(receiptGenerator);

            OrderService.Instance.ClearOrder();

            ProductWindow productWindow = _currentUser != null 
                ? new ProductWindow(_currentUser) 
                : new ProductWindow();
                
            productWindow.Show();
            this.Close();
        }
        catch (Exception ex)
        {
            await ShowErrorDialog("Ошибка", $"Попробуйте позже: {ex.Message}");
        }
    }

    private async Task SaveReceiptToPdf(OrderReceiptGenerator receiptGenerator, int orderId)
    {
        try
        {
            var saveDialog = new SaveFileDialog
            {
                Title = "Сохранить талон заказа",
                InitialFileName = $"Талон_заказа_{orderId}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf",
                DefaultExtension = "pdf",
                Filters = new() { new FileDialogFilter { Name = "PDF Files", Extensions = { "pdf" } } }
            };

            var result = await saveDialog.ShowAsync(this);
            
            if (!string.IsNullOrEmpty(result))
            {
                var pdfBytes = receiptGenerator.GeneratePdf();
                await File.WriteAllBytesAsync(result, pdfBytes);
            }
        }
        catch (Exception ex)
        {
            await ShowErrorDialog("Ошибка сохранения", $"Не удалось сохранить PDF: {ex.Message}");
        }
    }

    private async Task ShowReceiptDialog(OrderReceiptGenerator receiptGenerator)
    {
        var dialog = new Window
        {
            Title = "Талон заказа",
            Width = 400,
            Height = 500,
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };

        var stackPanel = new StackPanel { Margin = new Thickness(20) };
        
        var textBox = new TextBox
        {
            Text = receiptGenerator.GenerateReceiptText(),
            IsReadOnly = true,
            AcceptsReturn = true,
            TextWrapping = TextWrapping.Wrap,
            Height = 350,
        };
        
        var saveButton = new Button
        {
            Content = "Сохранить PDF",
            Margin = new Thickness(0, 10, 0, 0),
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
        };
        
        saveButton.Click += async (s, e) =>
        {
            var pdfBytes = receiptGenerator.GeneratePdf();
            var saveDialog = new SaveFileDialog
            {
                Title = "Сохранить талон заказа",
                InitialFileName = $"Талон_заказа_{DateTime.Now:yyyyMMdd_HHmmss}.pdf",
                DefaultExtension = "pdf",
                Filters = new() { new FileDialogFilter { Name = "PDF Files", Extensions = { "pdf" } } }
            };
            
            var result = await saveDialog.ShowAsync(dialog);
            if (!string.IsNullOrEmpty(result))
            {
                await File.WriteAllBytesAsync(result, pdfBytes);
            }
        };
        
        var closeButton = new Button
        {
            Content = "Закрыть",
            Margin = new Thickness(0, 10, 0, 0),
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
        };
        
        closeButton.Click += (s, e) => dialog.Close();
        
        stackPanel.Children.Add(textBox);
        stackPanel.Children.Add(saveButton);
        stackPanel.Children.Add(closeButton);
        
        dialog.Content = stackPanel;
        await dialog.ShowDialog(this);
    }

    private async Task ShowErrorDialog(string title, string message)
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
        await dialog.ShowDialog(this);
    }
}