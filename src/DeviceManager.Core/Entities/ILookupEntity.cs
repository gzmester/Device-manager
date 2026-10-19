namespace DeviceManager.Core.Entities;

/// <summary>
/// Interface for lookup-entiteter (Category, DeviceOs, Department, ItDepartment, Status).
/// Muliggør generisk CRUD-håndtering i LookupEndpoints + LookupRepository.
/// </summary>
public interface ILookupEntity
{
    int Id { get; }
    string Name { get; set; }
}