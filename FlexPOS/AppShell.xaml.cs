using Microsoft.Maui.Controls;
using FlexPOS.Features.Activation.Views;
using FlexPOS.Features.Products.Views;

namespace FlexPOS
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // enregistre une route nommée
            Routing.RegisterRoute(nameof(ActivationPage), typeof(ActivationPage));
            Routing.RegisterRoute(nameof(ProductsPage), typeof(ProductsPage));
        }
    }
}