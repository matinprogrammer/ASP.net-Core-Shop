using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public interface IProductGroupsRepository
    {
        IEnumerable<ProductGroups> GetAll();
        IEnumerable<ProductGroups> GetMainGroups();
        IEnumerable<ProductGroups> GetSubGroups(ProductGroups mainGroup);
        IEnumerable<ProductGroups> GetSubGroups(int mainGroupId);
        ProductGroups GetById(int groupId);
        bool HasAnySubGroup(ProductGroups mainGroup);
        bool HasAnySubGroup(int groupId);
        bool Delete(ProductGroups group);
        bool Delete(int groupId);
    }
}
