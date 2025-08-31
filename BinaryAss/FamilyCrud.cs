using System;
using System.Collections.Generic;
using System.Linq;

namespace BinarryAss.EntityFramwork.Repository
{
    public class FamilyCrud : IFamily
    {
        private readonly FamilyDbContext _context;

        public FamilyCrud(FamilyDbContext context)
        {
            _context = context;
        }

        // ------------------ Console Methods ------------------
        public Family AddFamily()
        {
            // Your existing console implementation
            throw new NotImplementedException();
        }

        public Family UpdateFamily()
        {
            throw new NotImplementedException();
        }

        public string DeleteFamilyById()
        {
            throw new NotImplementedException();
        }

        public Family GetFamilyById()
        {
            throw new NotImplementedException();
        }

        public List<Family> GetAllFamilies()
        {
            throw new NotImplementedException();
        }

        // ------------------ API Methods ------------------
        public Family AddFamilyFromApi(Family family)
        {
            _context.Families.Add(family);
            _context.SaveChanges();
            return family;
        }

        public Family? GetFamilyByIdFromId(int id)
        {
            return _context.Families.Find(id);
        }

        public List<Family> GetAllFamiliesFromApi()
        {
            return _context.Families.ToList();
        }

        public Family? UpdateFamilyFromApi(int id, Family updated)
        {
            var family = _context.Families.Find(id);
            if (family == null) return null;

            if (!string.IsNullOrWhiteSpace(updated.Name))
                family.Name = updated.Name;

            if (updated.age >= 0)
                family.age = updated.age;

            _context.SaveChanges();
            return family;
        }

        public string DeleteFamilyByIdFromApi(int id)
        {
            var family = _context.Families.Find(id);
            if (family == null)
                return $"Family with id:{id} does not exist.";

            _context.Families.Remove(family);
            _context.SaveChanges();
            return $"Family with id:{id} deleted successfully.";
        }
    }
}
