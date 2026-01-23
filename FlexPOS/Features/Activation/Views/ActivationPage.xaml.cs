using FlexPOS.Features.Activation.ViewModels;

namespace FlexPOS.Features.Activation.Views
{
    public partial class ActivationPage : ContentPage
    {
        public ActivationPage(ActivationViewModel ViewModel)
        {
            InitializeComponent();

            // Résout le ViewModel depuis le conteneur DI
            BindingContext = ViewModel;
        }

        private void OnVerifyClicked(object? sender, EventArgs e)
        {
            System.Diagnostics.Debug.WriteLine("Clicked handler invoked");
            // Permet de vérifier si l'événement touche la page.
        }
    }
}