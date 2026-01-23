namespace FlexPOS
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnOpenActivationClicked(object? sender, EventArgs e)
        {
            // si tu as enregistré la route : 
            await Shell.Current.GoToAsync(nameof(FlexPOS.Features.Activation.Views.ActivationPage));

            // ou si tu as utilisé la route "ActivationPage" string :
            // await Shell.Current.GoToAsync("ActivationPage");

            // tu peux aussi envoyer des paramètres : 
            // await Shell.Current.GoToAsync($"ActivationPage?tenantId={tenantId}");
        }
    }
}
