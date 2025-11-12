namespace Order_Accounting;

public class MainViewModel
{
    public CustomerViewModel CustomerVM { get; set; }
    public OrderViewModel OrderVM { get; set; }

    public MainViewModel()
    {
        CustomerVM = new CustomerViewModel();
        OrderVM = new OrderViewModel();
    }
}