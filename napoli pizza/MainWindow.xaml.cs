using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Resources;
using System.Threading;
using System.Windows;
using System.Windows.Controls;

namespace NapoliPizzaPOS;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window, INotifyPropertyChanged
{
    private ObservableCollection<CartItem> _cartItems = new();
    private decimal _total = 0;
    private bool _isEnglish = true;
    public static ResourceManager _resourceManager = new ResourceManager("NapoliPizzaPOS.Resources", typeof(MainWindow).Assembly);

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<CartItem> CartItems
    {
        get => _cartItems;
        set
        {
            _cartItems = value;
            OnPropertyChanged(nameof(CartItems));
        }
    }

    public decimal Total
    {
        get => _total;
        set
        {
            _total = value;
            OnPropertyChanged(nameof(Total));
            TotalTextBlock.Text = _total.ToString("C");
        }
    }

    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;
        CartListView.ItemsSource = CartItems;
        LoadPizzaItems();
        UpdateUITexts();
    }

    private void LoadPizzaItems()
    {
        ItemsPanel.Children.Clear();

        var pizzaItems = new[]
        {
            new MenuItem { NameKey = "Margherita", Price = 12.99m, Category = "Pizza" },
            new MenuItem { NameKey = "Pepperoni", Price = 14.99m, Category = "Pizza" },
            new MenuItem { NameKey = "Supreme", Price = 16.99m, Category = "Pizza" },
            new MenuItem { NameKey = "Vegetarian", Price = 13.99m, Category = "Pizza" },
            new MenuItem { NameKey = "Hawaiian", Price = 15.99m, Category = "Pizza" },
            new MenuItem { NameKey = "MeatLovers", Price = 17.99m, Category = "Pizza" }
        };

        foreach (var item in pizzaItems)
        {
            var button = new Button
            {
                Content = $"{item.Name}\n${item.Price}",
                Style = (Style)FindResource("ItemButtonStyle"),
                Tag = item
            };
            button.Click += ItemButton_Click;
            ItemsPanel.Children.Add(button);
        }
    }

    private void LoadSidesItems()
    {
        ItemsPanel.Children.Clear();

        var sidesItems = new[]
        {
            new MenuItem { NameKey = "GarlicBread", Price = 4.99m, Category = "Sides" },
            new MenuItem { NameKey = "ChickenWings", Price = 8.99m, Category = "Sides" },
            new MenuItem { NameKey = "MozzarellaSticks", Price = 6.99m, Category = "Sides" },
            new MenuItem { NameKey = "CaesarSalad", Price = 7.99m, Category = "Sides" },
            new MenuItem { NameKey = "FrenchFries", Price = 3.99m, Category = "Sides" },
            new MenuItem { NameKey = "OnionRings", Price = 5.99m, Category = "Sides" }
        };

        foreach (var item in sidesItems)
        {
            var button = new Button
            {
                Content = $"{item.Name}\n${item.Price}",
                Style = (Style)FindResource("ItemButtonStyle"),
                Tag = item
            };
            button.Click += ItemButton_Click;
            ItemsPanel.Children.Add(button);
        }
    }

    private void LoadDrinksItems()
    {
        ItemsPanel.Children.Clear();

        var drinksItems = new[]
        {
            new MenuItem { NameKey = "CocaCola", Price = 2.49m, Category = "Drinks" },
            new MenuItem { NameKey = "Sprite", Price = 2.49m, Category = "Drinks" },
            new MenuItem { NameKey = "Fanta", Price = 2.49m, Category = "Drinks" },
            new MenuItem { NameKey = "IcedTea", Price = 2.99m, Category = "Drinks" },
            new MenuItem { NameKey = "Coffee", Price = 1.99m, Category = "Drinks" },
            new MenuItem { NameKey = "MineralWater", Price = 1.49m, Category = "Drinks" }
        };

        foreach (var item in drinksItems)
        {
            var button = new Button
            {
                Content = $"{item.Name}\n${item.Price}",
                Style = (Style)FindResource("ItemButtonStyle"),
                Tag = item
            };
            button.Click += ItemButton_Click;
            ItemsPanel.Children.Add(button);
        }
    }

    private void CategoryButton_Click(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        switch (button.Name)
        {
            case "PizzaButton":
                LoadPizzaItems();
                break;
            case "SidesButton":
                LoadSidesItems();
                break;
            case "DrinksButton":
                LoadDrinksItems();
                break;
        }
    }

    private void ItemButton_Click(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        var menuItem = (MenuItem)button.Tag;

        var existingItem = CartItems.FirstOrDefault(item => item.Name == menuItem.Name);
        if (existingItem != null)
        {
            existingItem.Quantity++;
        }
        else
        {
            CartItems.Add(new CartItem { Name = menuItem.Name, Price = menuItem.Price, Quantity = 1 });
        }

        Total = CartItems.Sum(item => item.TotalPrice);
    }

    private void LanguageButton_Click(object sender, RoutedEventArgs e)
    {
        _isEnglish = !_isEnglish;

        if (_isEnglish)
        {
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("en-US");
            LanguageButton.Content = "العربية";
            Title = "Napoli Pizza POS";
            PizzaButton.Content = "Pizza";
            SidesButton.Content = "Sides";
            DrinksButton.Content = "Drinks";
        }
        else
        {
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("ar-SA");
            LanguageButton.Content = "English";
            Title = "نقطة بيع نابلي بيتزا";
            PizzaButton.Content = "بيتزا";
            SidesButton.Content = "مقبلات";
            DrinksButton.Content = "مشروبات";
        }

        // Reload items to update language
        if (PizzaButton.IsFocused || (ItemsPanel.Children.Count > 0 && ((Button)ItemsPanel.Children[0]).Tag is MenuItem item && item.Category == "Pizza"))
            LoadPizzaItems();
        else if (SidesButton.IsFocused || (ItemsPanel.Children.Count > 0 && ((Button)ItemsPanel.Children[0]).Tag is MenuItem sidesItem && sidesItem.Category == "Sides"))
            LoadSidesItems();
        else
            LoadDrinksItems();
    }

    private void CheckoutButton_Click(object sender, RoutedEventArgs e)
    {
        if (CartItems.Count == 0)
        {
            MessageBox.Show(_isEnglish ? "Cart is empty!" : "السلة فارغة!", "Napoli Pizza POS", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        // Prompt for customer name
        var customerName = Microsoft.VisualBasic.Interaction.InputBox(_isEnglish ? "Enter customer name:" : "أدخل اسم العميل:", "Customer Name", "", -1, -1);
        if (string.IsNullOrWhiteSpace(customerName))
        {
            return;
        }

        var message = _isEnglish ? $"Total: {Total:C}\nProceed to payment?" : $"المجموع: {Total:C}\nالمتابعة للدفع؟";
        var result = MessageBox.Show(message, "Napoli Pizza POS", MessageBoxButton.YesNo, MessageBoxImage.Question);

        if (result == MessageBoxResult.Yes)
        {
            // Generate invoice
            GenerateInvoice(customerName);

            // Simulate payment processing
            MessageBox.Show(_isEnglish ? "Payment successful! Order completed." : "تم الدفع بنجاح! تم إكمال الطلب.", "Napoli Pizza POS", MessageBoxButton.OK, MessageBoxImage.Information);
            CartItems.Clear();
            Total = 0;
        }
    }

    private void GenerateInvoice(string customerName)
    {
        var invoice = new System.Text.StringBuilder();
        invoice.AppendLine(_isEnglish ? "Invoice" : "الفاتورة");
        invoice.AppendLine($"{(_isEnglish ? "Customer Name:" : "اسم العميل:")} {customerName}");
        invoice.AppendLine($"{(_isEnglish ? "Date:" : "التاريخ:")} {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        invoice.AppendLine();
        invoice.AppendLine(_isEnglish ? "Items:" : "الأصناف:");
        foreach (var item in CartItems)
        {
            invoice.AppendLine($"{item.Name} x{item.Quantity} - {item.TotalPrice:C}");
        }
        invoice.AppendLine();
        invoice.AppendLine($"{(_isEnglish ? "Total Amount:" : "المبلغ الإجمالي:")} {Total:C}");

        // Display invoice
        MessageBox.Show(invoice.ToString(), _isEnglish ? "Invoice" : "الفاتورة", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void UpdateUITexts()
    {
        if (_isEnglish)
        {
            Title = "Napoli Pizza POS";
            PizzaButton.Content = "Pizza";
            SidesButton.Content = "Sides";
            DrinksButton.Content = "Drinks";
            LanguageButton.Content = "العربية";
        }
        else
        {
            Title = "نقطة بيع نابلي بيتزا";
            PizzaButton.Content = "بيتزا";
            SidesButton.Content = "مقبلات";
            DrinksButton.Content = "مشروبات";
            LanguageButton.Content = "English";
        }
    }

    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

public class MenuItem
{
    public string NameKey { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Name => _resourceManager.GetString(NameKey) ?? NameKey;
}

public class CartItem : INotifyPropertyChanged
{
    private int _quantity;

    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }

    public int Quantity
    {
        get => _quantity;
        set
        {
            _quantity = value;
            OnPropertyChanged(nameof(Quantity));
            OnPropertyChanged(nameof(TotalPrice));
        }
    }

    public decimal TotalPrice => Price * Quantity;

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
