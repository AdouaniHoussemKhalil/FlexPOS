using Microsoft.Maui.Controls;
using Microsoft.Extensions.DependencyInjection;
using FlexPOS.Features.Products.ViewModels;

namespace FlexPOS.Features.Products.Views
{
    public partial class ProductsPage : ContentPage
    {
        public ProductsPage(ProductsViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        // Ajoutez cette méthode si elle n'est pas générée automatiquement
        // Cela permet d'éviter l'erreur CS0103 si le fichier XAML n'est pas correctement lié
    }
}