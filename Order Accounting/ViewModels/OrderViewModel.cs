using Microsoft.EntityFrameworkCore;
using Order_Accounting.Models;
using System;
using System.Collections.ObjectModel;
using System.Windows;

public class OrderViewModel : BaseViewModel
{
    private readonly OrderAccountingContext _context;
    private ObservableCollection<Order> _orders;
    private Order _selectedOrder;
    private Order _newOrder = new Order { CreatedAt = DateTime.Now };
    private int? _filterCustomerId;
    private string _searchOrderId;

    public OrderViewModel()
    {
        _context = new OrderAccountingContext();
        LoadOrders();

        AddOrderCommand = new RelayCommand(AddOrder);
        DeleteOrderCommand = new RelayCommand(DeleteOrder, CanDeleteOrder);
        SearchOrderCommand = new RelayCommand(SearchOrder);
        ClearFilterCommand = new RelayCommand(ClearFilter);
        ApplyFilterCommand = new RelayCommand(ApplyFilter);
    }

    public ObservableCollection<Order> Orders
    {
        get => _orders;
        set => SetProperty(ref _orders, value);
    }

    public Order SelectedOrder
    {
        get => _selectedOrder;
        set => SetProperty(ref _selectedOrder, value);
    }

    public Order NewOrder
    {
        get => _newOrder;
        set => SetProperty(ref _newOrder, value);
    }

    public int? FilterCustomerId
    {
        get => _filterCustomerId;
        set => SetProperty(ref _filterCustomerId, value);
    }

    public string SearchOrderId
    {
        get => _searchOrderId;
        set => SetProperty(ref _searchOrderId, value);
    }

    public ObservableCollection<Customer> Customers => new ObservableCollection<Customer>(_context.Customers.ToList());

    public IRelayCommand AddOrderCommand { get; }
    public IRelayCommand DeleteOrderCommand { get; }
    public IRelayCommand SearchOrderCommand { get; }
    public IRelayCommand ClearFilterCommand { get; }
    public IRelayCommand ApplyFilterCommand { get; }

    private void LoadOrders()
    {
        IQueryable<Order> query = _context.Orders.Include(o => o.Customer);

        if (FilterCustomerId.HasValue)
        {
            query = query.Where(o => o.CustomerId == FilterCustomerId.Value);
        }

        Orders = new ObservableCollection<Order>(query.ToList());
    }

    private void AddOrder()
    {
        if (NewOrder.CustomerId == 0 || NewOrder.TotalAmount <= 0)
        {
            MessageBox.Show("Заполните все поля корректно!", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        _context.Orders.Add(NewOrder);
        _context.SaveChanges();

        Orders.Add(NewOrder);
        NewOrder = new Order { CreatedAt = DateTime.Now };
        MessageBox.Show("Заказ добавлен", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void DeleteOrder()
    {
        if (SelectedOrder == null) return;

        _context.Orders.Remove(SelectedOrder);
        _context.SaveChanges();

        Orders.Remove(SelectedOrder);
        MessageBox.Show("Заказ удален", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private bool CanDeleteOrder()
    {
        return SelectedOrder != null;
    }

    private void SearchOrder()
    {
        if (int.TryParse(SearchOrderId, out int id))
        {
            var order = _context.Orders.Include(o => o.Customer).FirstOrDefault(o => o.Id == id);
            if (order != null)
            {
                SelectedOrder = order;
            }
            else
            {
                MessageBox.Show("Заказ не найден", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        else
        {
            MessageBox.Show("Введите корректный ID заказа!", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void ApplyFilter()
    {
        LoadOrders();
    }

    private void ClearFilter()
    {
        FilterCustomerId = null;
        LoadOrders();
    }
}