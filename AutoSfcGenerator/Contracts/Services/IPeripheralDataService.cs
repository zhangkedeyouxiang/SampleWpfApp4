using AutoSfcGenerator.Models;

namespace AutoSfcGenerator.Contracts.Services
{
    public interface IPeripheralDataService
    {
        List<PeripheralNode> GetAllPeripherals();
        // new add：Get a list of all flattened Type names (replacing the original DeviceTypes.All)
        List<string> GetAllDeviceTypes();
    }
}
