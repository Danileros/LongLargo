using System.Text.Json;
using LongLargo.Interfaces;
using LongLargo.Models;
using LongLargo.Utils;

namespace LongLargo.Managers;

public class LocationsMappingManager : ILocationsMappingManager
{
    private Dictionary<string, FLocationType> Mappings { get; set;  }
    
    private readonly JsonSerializerOptions _locationsSerializerOptions =
        new JsonSerializerOptions(JsonSerializerDefaults.General)
        {
            IgnoreNullValues = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            WriteIndented = true,
            AllowTrailingCommas = true,
            Converters = { new SafeJsonEnumConverterFactory() }
        };

    public LocationsMappingManager()
    {
        if (!Directory.Exists(Main.FolderPath))
        {
            Directory.CreateDirectory(Main.FolderPath);
        }

        Mappings = new Dictionary<string, FLocationType>();

        var locationMappings = Directory.GetFiles(Main.FolderPath, "*.locations.json");
        foreach (var locationMapping in locationMappings)
        {
            this.ExtractMappings(locationMapping);
        }
    }

    public bool TryGetLocationType(string locationName, out FLocationType locationType)
    {
        if (string.IsNullOrEmpty(locationName))
        {
            locationType = FLocationType.Disabled;
            return false;
        }
        
        locationName = locationName.ToUpperInvariant();
        return Mappings.TryGetValue(locationName, out locationType);
    }

    private void ExtractMappings(string locationMapping)
    {
        LocationsMapping mapping;
        try
        {
            using FileStream openStream = File.OpenRead(locationMapping);
            mapping = JsonSerializer.Deserialize<LocationsMapping>(openStream, _locationsSerializerOptions);
        }
        catch (Exception e)
        {
            Main.Logger.Error($"Detected broken {Path.GetFileName(locationMapping)}, skipped");
            return;
        }

        if (mapping?.Mappings is null or { Length: 0 })
        {
            Main.Logger.Log($"Empty {Path.GetFileName(locationMapping)}, skipped");
            return;
        }

        foreach (var map in mapping.Mappings)
        {
            if (string.IsNullOrWhiteSpace(map.LocationName))
            {
                continue;
            }
            
            Mappings[map.LocationName.Trim(' ').ToUpperInvariant()] = map.LocationType;
            Main.Logger.Debug($"Mapped {map.LocationName} to type {map.LocationType}");
        }
    }
}