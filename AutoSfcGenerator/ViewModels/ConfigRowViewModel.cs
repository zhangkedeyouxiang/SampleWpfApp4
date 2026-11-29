using CommunityToolkit.Mvvm.ComponentModel;
using AutoSfcGenerator.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text.RegularExpressions;
using AutoSfcGenerator.Core.Models;

namespace AutoSfcGenerator.ViewModels
{
    // Inherit from ObservableObject to get SetProperty capability
    public class ConfigRowViewModel : ObservableObject, IDataErrorInfo
    {
        // Data source (passed from parent to avoid duplicate service requests)
        public List<PeripheralNode> AllPeripherals { get; }

        public ObservableCollection<VendorNode> AvailableVendors { get; } = new ObservableCollection<VendorNode>();
        public ObservableCollection<TypeNode> AvailableTypes { get; } = new ObservableCollection<TypeNode>();

        public ConfigRowViewModel(List<PeripheralNode> allPeripherals)
        {
            AllPeripherals = allPeripherals;
        }

        // --- Property Definitions ---

        private PeripheralNode _selectedPeripheral;
        public PeripheralNode SelectedPeripheral
        {
            get => _selectedPeripheral;
            set
            {
                if (SetProperty(ref _selectedPeripheral, value))
                {
                    UpdateVendorOptions();
                }
            }
        }

        private VendorNode _selectedVendor;
        public VendorNode SelectedVendor
        {
            get => _selectedVendor;
            set
            {
                if (SetProperty(ref _selectedVendor, value))
                {
                    UpdateTypeOptions();
                }
            }
        }

        private TypeNode _selectedType;
        public TypeNode SelectedType
        {
            get => _selectedType;
            set => SetProperty(ref _selectedType, value);
        }

        private string _bmkInput = string.Empty;
        public string BmkInput
        {
            get => _bmkInput;
            set
            {
                if (SetProperty(ref _bmkInput, value))
                {
                    // Notify BmkError to update
                    OnPropertyChanged(nameof(BmkError));
                }
            }
        }

        public string BmkError => this[nameof(BmkInput)];

        // --- Cascading Logic ---

        private void UpdateVendorOptions()
        {
            SelectedVendor = null;
            AvailableVendors.Clear();
            SelectedType = null;
            AvailableTypes.Clear();

            if (SelectedPeripheral != null)
            {
                foreach (var vendor in SelectedPeripheral.Vendors)
                {
                    AvailableVendors.Add(vendor);
                }
            }
        }

        private void UpdateTypeOptions()
        {
            SelectedType = null;
            AvailableTypes.Clear();

            if (SelectedVendor != null)
            {
                foreach (var type in SelectedVendor.Types)
                {
                    AvailableTypes.Add(type);
                }
            }
        }

        // --- Validation Logic ---

        public string Error => string.Empty;

        public string this[string columnName]
        {
            get
            {
                if (columnName == nameof(BmkInput))
                {
                    if (string.IsNullOrWhiteSpace(BmkInput))
                        return "Bmk cannot be empty.";

                    // Use your regex
                    var regex = new Regex(@"^[A-Za-z]{2,3}\d{3}[A-Za-z]\d{3}([A-Za-z]\d?)?$");
                    if (!regex.IsMatch(BmkInput))
                    {
                        return "Format error. Example: Wp102M711/LocB830A";
                    }
                }
                return string.Empty;
            }
        }
    }
}