using Order_Accounting.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

public class CustomerViewModel : BaseViewModel
{
    private readonly OrderAccountingContext _context;
    private ObservableCollection<Customer> _customers;
    private Customer _selectedCustomer;
    private Customer _newCustomer = new Customer();
    private string _searchId;

    public CustomerViewModel()
    {
        _context = new OrderAccountingContext();
        LoadCustomers();

        AddCustomerCommand = new RelayCommand(AddCustomer);
        DeleteCustomerCommand = new RelayCommand(DeleteCustomer, () => SelectedCustomer != null);
        SearchCustomerCommand = new RelayCommand(SearchCustomer);
        ClearSearchCommand = new RelayCommand(ClearSearch);
        FixedCustomerCommand = new RelayCommand(ChangeFolderCustomer, () => SelectedCustomer != null);
    }

    private void LoadCustomers()
    {
        Customers = new ObservableCollection<Customer>(_context.Customers.ToList());
    }

    public ObservableCollection<Customer> Customers
    {
        get => _customers;
        set => SetProperty(ref _customers, value);
    }

    public Customer SelectedCustomer
    {
        get => _selectedCustomer;
        set
        {
            SetProperty(ref _selectedCustomer, value);
            ((RelayCommand)DeleteCustomerCommand).RaiseCanExecuteChanged();
            ((RelayCommand)FixedCustomerCommand).RaiseCanExecuteChanged();
        }
    }

    public Customer NewCustomer
    {
        get => _newCustomer;
        set => SetProperty(ref _newCustomer, value);
    }

    public string SearchId
    {
        get => _searchId;
        set => SetProperty(ref _searchId, value);
    }


    public string this[string columnName]
    {
        get
        {
            switch (columnName)
            {
                case nameof(NewCustomer.Email):
                    if (string.IsNullOrWhiteSpace(NewCustomer.Email))
                        return "Email обязателен";
                    if (!NewCustomer.Email.Contains("@"))
                        return "Email должен содержать @";
                    if (!NewCustomer.Email.Contains("."))
                        return "Некорректный email";
                    break;

                case nameof(NewCustomer.Name):
                    if (string.IsNullOrWhiteSpace(NewCustomer.Name))
                        return "Имя обязательно";
                    if (NewCustomer.Name.Length < 2)
                        return "Имя слишком короткое";
                    break;
            }
            return null;
        }
    }

    public IRelayCommand AddCustomerCommand { get; }
    public IRelayCommand DeleteCustomerCommand { get; }
    public IRelayCommand SearchCustomerCommand { get; }
    public IRelayCommand ClearSearchCommand { get; }
    public IRelayCommand FixedCustomerCommand { get; }

    private void AddCustomer()
    {
        string pattern = @"^(?("")(""[^""]+?""@)|(([0-9a-z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)(?<=[0-9a-z])@))" +
            @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-z][-\w]*[0-9a-z]*\.)+[a-z0-9]{2,17}))$";

        if (string.IsNullOrWhiteSpace(NewCustomer.Name) || string.IsNullOrWhiteSpace(NewCustomer.Email))
        {
            MessageBox.Show("Заполните все поля", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        else if (!(Regex.IsMatch(NewCustomer.Email, pattern, RegexOptions.IgnoreCase)))
        {
            MessageBox.Show("Введите валидный Email", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        _context.Customers.Add(NewCustomer);
        _context.SaveChanges();

        Customers.Add(NewCustomer);
        NewCustomer = new Customer();
        MessageBox.Show("Клиент добавлен", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void DeleteCustomer()
    {
        if (SelectedCustomer == null) return;

        if (_context.Orders.Any(o => o.CustomerId == SelectedCustomer.Id))
        {
            MessageBox.Show("Нельзя удалить клиента с существующими заказами", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        _context.Customers.Remove(SelectedCustomer);
        _context.SaveChanges();

        Customers.Remove(SelectedCustomer);
        MessageBox.Show("Клиент удален", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void SearchCustomer()
    {
        if (int.TryParse(SearchId, out int id))
        {
            var customer = _context.Customers.FirstOrDefault(c => c.Id == id);
            if (customer != null)
            {
                SelectedCustomer = customer;
            }
            else
            {
                MessageBox.Show("Клиент не найден", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        else
        {
            MessageBox.Show("Введите корректный ID", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void ClearSearch()
    {
        SearchId = string.Empty;
        LoadCustomers();
    }

    private void ChangeFolderCustomer()
    {
        if (SelectedCustomer == null) return;
        try
        {
            _context.SaveChanges();
            MessageBox.Show("Данные успешно обновлены!", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch
        {
            MessageBox.Show("Не получилось обновить данные о клиенте", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}