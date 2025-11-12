using Order_Accounting.Models;
using System.Configuration;
using System.Data;
using System.Windows;

namespace Order_Accounting
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {

            using (var context = new OrderAccountingContext())
            {
                    
                context.Database.EnsureDeleted(); 
                context.Database.EnsureCreated();
            }

            base.OnStartup(e);
        }
    }

}
