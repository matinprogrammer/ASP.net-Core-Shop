using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class ProductGroupRepository: IProductGroupsRepository
    {
        Shop_DBEntities db;
        public ProductGroupRepository(Shop_DBEntities context)
        {
            db = context;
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
            return db.ProductGroups;
        }

    }
}
