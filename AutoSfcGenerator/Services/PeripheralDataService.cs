using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using AutoSfcGenerator.Contracts.Services;
using AutoSfcGenerator.Models;

namespace AutoSfcGenerator.Services
{
    public class MasterDataService : IPeripheralDataService
    {
        private readonly string _jsonFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Configs", "PeripheralsData.json");
        
        private List<PeripheralNode> _cachedPeripherals;
        private List<string> _cachedDeviceTypes;

        public List<PeripheralNode> GetAllPeripherals()
        {
            if (_cachedPeripherals != null) 
                return _cachedPeripherals;

            if (!File.Exists(_jsonFilePath))
                return new List<PeripheralNode>(); // 或者抛出一个提示让用户检查文件

            try
            {
                string jsonString = File.ReadAllText(_jsonFilePath);
                _cachedPeripherals = JsonSerializer.Deserialize<List<PeripheralNode>>(jsonString) 
                                     ?? new List<PeripheralNode>();
            }
            catch
            {
                // 可以加一点日志记录解析失败的原因
                _cachedPeripherals = new List<PeripheralNode>();
            }

            return _cachedPeripherals;
        }

        public List<string> GetAllDeviceTypes()
        {
            if (_cachedDeviceTypes != null) 
                return _cachedDeviceTypes;

            var masterData = GetAllPeripherals();

            _cachedDeviceTypes = masterData
                .Where(p => p.Vendors != null)
                .SelectMany(peripheral => peripheral.Vendors)
                .Where(v => v.Types != null)
                .SelectMany(vendor => vendor.Types)
                .Where(type => type != null && !string.IsNullOrWhiteSpace(type.Name))
                .Select(type => type.Name)
                .Distinct()
                .ToList();

            return _cachedDeviceTypes;
        }
    }
}