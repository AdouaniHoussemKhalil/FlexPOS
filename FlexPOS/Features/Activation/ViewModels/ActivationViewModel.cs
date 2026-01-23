using System.ComponentModel;
using System.Windows.Input;
using FlexPOS.Core.Enums;
using FlexPOS.Features.Activation.Models;
using FlexPOS.Services.Tenants;
using FlexPOS.Services.Tenants.Models;
using ActivationState = FlexPOS.Features.Activation.Models.ActivationState;

namespace FlexPOS.Features.Activation.ViewModels
{
    public class ActivationViewModel : INotifyPropertyChanged
    {
        private readonly ITenantsService _tenantsService;

        public event PropertyChangedEventHandler? PropertyChanged;

        public ActivationState State { get; } = new ActivationState();

        public IEnumerable<BusinessType> BusinessTypes { get; } = Enum.GetValues<BusinessType>();
        public IEnumerable<Language> Languages { get; } = Enum.GetValues<Language>();

        private BusinessType _selectedBusinessType = BusinessType.Restaurant;
        public BusinessType SelectedBusinessType
        {
            get => _selectedBusinessType;
            set { _selectedBusinessType = value; OnPropertyChanged(nameof(SelectedBusinessType)); }
        }

        private Language _selectedLanguage = Language.FR;
        public Language SelectedLanguage
        {
            get => _selectedLanguage;
            set { _selectedLanguage = value; OnPropertyChanged(nameof(SelectedLanguage)); }
        }

        public string Email { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string Currency { get; set; } = "DT";
        public string? LogoUrl { get; set; }

        private string _verificationCode = string.Empty;
        public string VerificationCode
        {
            get => _verificationCode;
            set
            {
                if (_verificationCode == value) return;
                _verificationCode = value;
                OnPropertyChanged(nameof(VerificationCode));
                _verifyCommand?.RaiseCanExecuteChanged();
            }
        }

        // Etat exposés pour le XAML (évite les convertisseurs)
        public bool IsAwaitingCode => State.Stage == ActivationStage.AwaitingCode;
        public bool IsCompleted => State.Stage == ActivationStage.Completed;
        public bool IsFailed => State.Stage == ActivationStage.Failed;

        // Garder des références aux RelayCommand pour lever CanExecuteChanged
        private readonly RelayCommand _activateCommand;
        private readonly RelayCommand _verifyCommand;

        public ICommand ActivateCommand => _activateCommand;
        public ICommand VerifyCodeCommand => _verifyCommand;

        public ActivationViewModel(ITenantsService tenantsService)
        {
            _tenantsService = tenantsService ?? throw new ArgumentNullException(nameof(tenantsService));
            _activateCommand = new RelayCommand(Activate, CanActivate);
            _verifyCommand = new RelayCommand(VerifyCode, CanVerifyCode);
        }

        private bool CanActivate() => !string.IsNullOrWhiteSpace(Email);

        private void Activate()
        {
            try
            {
                var model = new ActivateTenant
                {
                    BusinessType = SelectedBusinessType,
                    Email = Email,
                    Address = Address,
                    Phone = Phone,
                    Currency = Currency,
                    Language = SelectedLanguage,
                    LogoUrl = LogoUrl
                };

                var tenant = _tenantsService.Activate(model);

                State.TenantId = tenant.Id;
                State.GeneratedCode = tenant.Code;
                State.Stage = ActivationStage.AwaitingCode;
                State.Message = $"Tenant créé. Code: {tenant.Code} (saisis le code pour activer)";

                // notifier les propriétés dépendantes
                OnPropertyChanged(nameof(State));
                OnPropertyChanged(nameof(IsAwaitingCode));
                OnPropertyChanged(nameof(IsCompleted));
                OnPropertyChanged(nameof(IsFailed));

                _verifyCommand.RaiseCanExecuteChanged();
            }
            catch (Exception ex)
            {
                State.Stage = ActivationStage.Failed;
                State.Message = "Erreur lors de la création: " + ex.Message;
                OnPropertyChanged(nameof(State));
                OnPropertyChanged(nameof(IsAwaitingCode));
                OnPropertyChanged(nameof(IsCompleted));
                OnPropertyChanged(nameof(IsFailed));
                _verifyCommand.RaiseCanExecuteChanged();
            }
        }

        private bool CanVerifyCode() => !string.IsNullOrWhiteSpace(VerificationCode) && State.Stage == ActivationStage.AwaitingCode;

        private void VerifyCode()
        {
            try
            {
                var success = _tenantsService.VerifyCode(VerificationCode.Trim());
                if (success)
                {
                    State.Stage = ActivationStage.Completed;
                    State.Message = "Activation réussie.";
                }
                else
                {
                    State.Stage = ActivationStage.Failed;
                    State.Message = "Code invalide.";
                }

                OnPropertyChanged(nameof(State));
                OnPropertyChanged(nameof(IsAwaitingCode));
                OnPropertyChanged(nameof(IsCompleted));
                OnPropertyChanged(nameof(IsFailed));
                _verifyCommand.RaiseCanExecuteChanged();
            }
            catch (Exception ex)
            {
                State.Stage = ActivationStage.Failed;
                State.Message = "Erreur lors de la vérification: " + ex.Message;
                OnPropertyChanged(nameof(State));
                OnPropertyChanged(nameof(IsAwaitingCode));
                OnPropertyChanged(nameof(IsCompleted));
                OnPropertyChanged(nameof(IsFailed));
                _verifyCommand.RaiseCanExecuteChanged();
            }
        }

        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        // Minimal ICommand helper (could être extrait dans un util)
        private class RelayCommand : ICommand
        {
            private readonly Action _execute;
            private readonly Func<bool>? _canExecute;
            public event EventHandler? CanExecuteChanged;
            public RelayCommand(Action execute, Func<bool>? canExecute = null)
            {
                _execute = execute;
                _canExecute = canExecute;
            }
            public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;
            public void Execute(object? parameter) => _execute();
            public void RaiseCanExecuteChanged() => MainThread.BeginInvokeOnMainThread(() => CanExecuteChanged?.Invoke(this, EventArgs.Empty));
        }
    }
}