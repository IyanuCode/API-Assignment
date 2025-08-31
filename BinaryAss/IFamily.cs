using System.Collections.Generic;

namespace BinarryAss.EntityFramwork.Repository
{
    public interface IFamily
    {
        // Console methods (optional)
        Family AddFamily();
        Family UpdateFamily();
        string DeleteFamilyById();
        Family GetFamilyById();
        List<Family> GetAllFamilies();

        // API methods
        Family AddFamilyFromApi(Family family);
        Family? GetFamilyByIdFromId(int id);
        List<Family> GetAllFamiliesFromApi();
        Family? UpdateFamilyFromApi(int id, Family updated);
        string DeleteFamilyByIdFromApi(int id);
    }
}
