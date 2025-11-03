using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class ProductGroupRepository : IProductGroupsRepository
    {
        Shop_DBEntities db;
        public ProductGroupRepository(Shop_DBEntities context)
        {
            db = context;
        }

        public void DeleteSubGroups(ProductGroups group)
        {
            foreach (var group_ in GetSubGroups(group))
            {
                DeleteGroup(group_);
            }
        }
        private void DeleteGroup(ProductGroups group)
        {
            group.IsDeleted = true;
            if (HasAnySubGroup(group))
            {
                DeleteSubGroups(group);
            }
        }
        public bool Delete(ProductGroups group)
        {
            try
            {
                using (var transaction = db.Database.BeginTransaction()) {
                    DeleteGroup(group);
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool Delete(int groupId)
        {
            var group = GetById(groupId);
            return Delete(group);
        }

        public IEnumerable<ProductGroups> GetAll()
        {
            return GetGroups().ToList();
        }

        public ProductGroups GetById(int groupId)
        {
            return GetGroups().SingleOrDefault(g => g.GroupId == groupId);
        }

        public IEnumerable<ProductGroups> GetMainGroups()
        {
            return GetGroups().Where(g => g.ParentId == null).ToList();
        }

        public IEnumerable<ProductGroups> GetSubGroups(ProductGroups mainGroup)
        {
            return GetGroups().Where(g => g.ParentId == mainGroup.GroupId).ToList();
        }

        public IEnumerable<ProductGroups> GetSubGroups(int mainGroupId)
        {
            return GetGroups().Where(g => g.ParentId == mainGroupId).ToList();
        }

        public bool HasAnySubGroup(ProductGroups mainGroup)
        {
            return GetGroups().Any(g => g.ParentId == mainGroup.GroupId);
        }

        public bool HasAnySubGroup(int groupId)
        {
            return GetGroups().Any(g => g.ParentId == groupId);
        }

        private IQueryable<ProductGroups> GetGroups()
        {
            return db.ProductGroups.Where(g => g.IsDeleted == false);
        }

    }
}
