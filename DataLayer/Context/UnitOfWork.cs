using System;

namespace DataLayer
{
    public class RepositoryFactory : IDisposable
    {
        private Shop_DBEntities _dbEntity = new Shop_DBEntities();

        private UsersRepository _usersRepository;
        private RolesRepository _rolesRepository;
        private ProductGroupRepository _productGroupRepository;

        public Shop_DBEntities db { 
            get{
                return _dbEntity;
            }
        }

        public UsersRepository UsersRepository
        {
            get
            {
                if( _usersRepository == null )
                    _usersRepository = new UsersRepository(_dbEntity);
                return _usersRepository;
            }
        }
        public RolesRepository RolesRepository
        {
            get
            {
                if (_rolesRepository == null)
                    _rolesRepository = new RolesRepository(_dbEntity);
                return _rolesRepository;
            }
        }

        public ProductGroupRepository ProductGroupRepository
        {
            get
            {
                if (_productGroupRepository == null)
                    _productGroupRepository = new ProductGroupRepository(_dbEntity);
                return _productGroupRepository;
            }
        }

        public void Dispose()
        {
            _dbEntity.Dispose();
        }

        public void Save()
        {
            _dbEntity.SaveChanges();
        }
    }
}
