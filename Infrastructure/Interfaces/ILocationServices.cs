using Domain.DTOs.Location;
using Infrastructure.Responce;
namespace Infrastructure.Interfaces;

public interface ILocationServices
{
    Responce<string> CreateLocation(CreateLocationDto location);
    Responce<string> UpdateLocation(UpdateLocationDto location);
    Responce<string> DeleteLocation(int id);
    Responce<List<GetLocationDto>> GetLocations();
    Responce<GetLocationDto> GetLocationsById(int id);
}