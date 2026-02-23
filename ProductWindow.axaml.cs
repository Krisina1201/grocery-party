using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using HappyCucucmber.Modelss;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace HappyCucucmber;

public partial class ProductWindow : Window
{
    public FankyPopContext context = new FankyPopContext();
    public ObservableCollection<Product> originalList;
    public ObservableCollection<Product> filteredList;
    private string _currentSearchText = "";
    private int _currentSaleFilterIndex = -1;
    private int _currentCostSortIndex = -1;

    //public List<Product> orderList = new List<Product>();

    public ProductWindow()
    {
        InitializeComponent();

        var list = context.Products.ToList();
        originalList = new ObservableCollection<Product>(list);
        filteredList = new ObservableCollection<Product>(list);

        ProductList.ItemsSource = filteredList;

        SortByCostCombobox.SelectionChanged += SortByCostCombobox_SelectionChanged;
        SortBySaleCombobox.SelectionChanged += SortBySaleCombobox_SelectionChanged;
        FilterBox.TextChanged += FilterBox_TextChanged;

        CountLine.Text = $"{filteredList.Count} из {originalList.Count}";

        PaketButton.IsVisible = false;
    }

    private void FilterBox_TextChanged(object? sender, TextChangedEventArgs e)
    {
        _currentSearchText = FilterBox.Text ?? "";
        ApplyFilters();
        CountLine.Text = $"{filteredList.Count} из {originalList.Count}";
    }

    private void SortBySaleCombobox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        _currentSaleFilterIndex = SortBySaleCombobox.SelectedIndex;
        ApplyFilters();
        CountLine.Text = $"{filteredList.Count} из {originalList.Count}";
    }

    private void SortByCostCombobox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        _currentCostSortIndex = SortByCostCombobox.SelectedIndex;
        ApplySorting();
        CountLine.Text = $"{filteredList.Count} из {originalList.Count}";
    }

    private void ApplyFilters()
    {
        var query = originalList.AsEnumerable();

        if (!string.IsNullOrEmpty(_currentSearchText))
        {
            query = query.Where(p => p.ProductName.Contains(_currentSearchText));
        }

        if (_currentSaleFilterIndex > 0) 
        {
            if (_currentSaleFilterIndex == 1)
            {
                query = query.Where(p => p.ProductSale >= 0 && p.ProductSale < 10);
            }
            else if (_currentSaleFilterIndex == 2)
            {
                query = query.Where(p => p.ProductSale > 10 && p.ProductSale < 15);
            }
            else if (_currentSaleFilterIndex == 3)
            {
                query = query.Where(p => p.ProductSale > 15);
            }
        }

        filteredList = new ObservableCollection<Product>(query.ToList());
        ProductList.ItemsSource = filteredList;

        ApplySorting();
    }

    private void ApplySorting()
    {
        if (filteredList == null || filteredList.Count == 0) return;

        IEnumerable<Product> sortedQuery = filteredList;

        if (_currentCostSortIndex == 0)
        {
            sortedQuery = filteredList.OrderBy(p => p.FinalCost);
        }
        else if (_currentCostSortIndex == 1)
        {
            sortedQuery = filteredList.OrderByDescending(p => p.FinalCost);
        }

        ProductList.ItemsSource = new ObservableCollection<Product>(sortedQuery.ToList());
    }

    public ProductWindow(User user) : this() 
    {
        FioTextBox.Text = $"{user.UserSurname} {user.UserName} {user.UserPatronymic}";
    }

    private void MenuItem_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (OrderService.Instance.Dimension == 0)
        {
            PaketButton.IsVisible = true;
        }
        var selectedProduct = ProductList.SelectedItem as Product;

        OrderService.Instance.AddProduct(selectedProduct); 

    }

    private void Button_Click_1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        OrderWindow orderWindow;

        var user = context.Users.FirstOrDefault(); 

        if (user != null)
        {
            orderWindow = new OrderWindow(user);
        }
        else
        {
            orderWindow = new OrderWindow();
        }

        orderWindow.Show();
        this.Close();
    }
}