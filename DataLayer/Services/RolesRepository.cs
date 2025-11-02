using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class RolesRepository: IRolesRepository
    {
        Shop_DBEntities db;
        public RolesRepository(Shop_DBEntities context)
        {
            db = context;
        }

    }
}
