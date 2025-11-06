using SkillMapping.Repository.Generic;

namespace SkillMapping.Dal.Repositories.UnitOfWork
{
    public class UoWInitialRepository<T> where T : class
    {
        private static Repository<T>? _repository;
        private static ApplicationDbContext _context;

        public UoWInitialRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public Repository<T> GetRepository
        {
            get
            {
                if (_repository == null)
                {
                    _repository = new Repository<T>(_context);
                }
                return _repository;
            }
        }
    }
}
