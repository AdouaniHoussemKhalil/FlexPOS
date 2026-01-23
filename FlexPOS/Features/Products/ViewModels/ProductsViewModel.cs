using FlexPOS.Core.Entites;
using FlexPOS.Core.Enums;
using FlexPOS.Services.Products;
using FlexPOS.Services.Products.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;

namespace FlexPOS.Features.Products.ViewModels
{
    public class ProductsViewModel : INotifyPropertyChanged
    {
        private readonly IProductService _productService;

        public event PropertyChangedEventHandler? PropertyChanged;

        public ObservableCollection<Product> Products { get; } = new ObservableCollection<Product>();

        private Product? _selectedProduct;
        public Product? SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                if (_selectedProduct == value) return;
                _selectedProduct = value;
                OnPropertyChanged(nameof(SelectedProduct));
                // remplir le formulaire avec la sélection
                if (_selectedProduct is not null)
                {
                    Name = _selectedProduct.Name;
                    Price = _selectedProduct.Price.ToString();
                    StockQuantity = _selectedProduct.StockQuantity?.ToString() ?? string.Empty;
                    ImageUrl = _selectedProduct.ImageUrl;
                    SelectedUnitType = _selectedProduct.UnitType;
                }
            }
        }

        // Champs du formulaire
        public string Name { get; set; } = string.Empty;
        public string Price { get; set; } = "0";
        public string StockQuantity { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public UnitType SelectedUnitType { get; set; } = UnitType.Piece;

        public IEnumerable<UnitType> UnitTypes { get; } = Enum.GetValues<UnitType>();

        private readonly RelayCommand _createCommand;
        private readonly RelayCommand _updateCommand;
        private readonly RelayCommand _deleteCommand;
        private readonly RelayCommand _refreshCommand;

        public ICommand CreateCommand => _createCommand;
        public ICommand UpdateCommand => _updateCommand;
        public ICommand DeleteCommand => _deleteCommand;
        public ICommand RefreshCommand => _refreshCommand;

        public ProductsViewModel(IProductService productService)
        {
            _productService = productService ?? throw new ArgumentNullException(nameof(productService));
            _createCommand = new RelayCommand(Create, CanCreate);
            _updateCommand = new RelayCommand(Update, CanUpdate);
            _deleteCommand = new RelayCommand(Delete, CanDelete);
            _refreshCommand = new RelayCommand(LoadProducts);

            LoadProducts();
        }

        private bool CanCreate() => !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Price);
        private bool CanUpdate() => SelectedProduct != null;
        private bool CanDelete() => SelectedProduct != null;

        public void LoadProducts()
        {
            Products.Clear();
            var items = _productService.Filter(x => true) ?? Enumerable.Empty<Product>();
            foreach (var p in items)
            {
                Products.Add(p);
            }
            _createCommand.RaiseCanExecuteChanged();
            _updateCommand.RaiseCanExecuteChanged();
            _deleteCommand.RaiseCanExecuteChanged();
        }

        private void Create()
        {
            var model = new CreateProduct
            {
                TenantId = Guid.NewGuid(), // adapter : définir tenant courant si nécessaire
                Name = Name,
                Price = decimal.TryParse(Price, out var pr) ? pr : 0m,
                StockQuantity = int.TryParse(StockQuantity, out var q) ? q : null,
                UnitType = SelectedUnitType,
                ImageUrl = ImageUrl
            };

            var created = _productService.Create(model);
            LoadProducts();
            SelectedProduct = created;
        }

        private void Update()
        {
            if (SelectedProduct is null) return;

            var model = new UpdateProduct
            {
                ProductId = SelectedProduct.Id,
                TenantId = SelectedProduct.TenantId,
                Name = string.IsNullOrWhiteSpace(Name) ? SelectedProduct.Name : Name,
                Price = decimal.TryParse(Price, out var pr) ? pr : SelectedProduct.Price,
                StockQuantity = int.TryParse(StockQuantity, out var q) ? q : SelectedProduct.StockQuantity,
                UnitType = SelectedUnitType,
                ImageUrl = ImageUrl ?? SelectedProduct.ImageUrl,
                CategoryId = SelectedProduct.CategoryId,
                TaxRuleId = SelectedProduct.TaxRuleId
            };

            _productService.Update(model);
            LoadProducts();
        }

        private void Delete()
        {
            if (SelectedProduct is null) return;
            _productService.Delete(SelectedProduct.Id);
            SelectedProduct = null;
            // nettoyer le formulaire
            Name = string.Empty;
            Price = "0";
            StockQuantity = string.Empty;
            ImageUrl = null;
            OnPropertyChanged(nameof(Name));
            OnPropertyChanged(nameof(Price));
            OnPropertyChanged(nameof(StockQuantity));
            OnPropertyChanged(nameof(ImageUrl));
            LoadProducts();
        }

        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        // ICommand minimal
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