using LongLargo.Models;

namespace LongLargo.Interfaces;

public interface ILocationsMappingManager
{
    /// <summary>
    /// Gets location type by name (case-insensitive).
    /// </summary>
    /// <param name="locationName">Name</param>
    /// <param name="locationType">Type</param>
    /// <returns>true if overriden.</returns>
    public bool TryGetLocationType(string locationName, out FLocationType locationType);
}