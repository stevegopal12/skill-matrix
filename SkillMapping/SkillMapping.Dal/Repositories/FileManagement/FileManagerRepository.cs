using SkillMapping.Dal.Entities;
using SkillMapping.Repository.Generic;

namespace SkillMapping.Dal.Repositories.FileManagement
{
    public class FileManagerRepository: Repository<The_File_Management>, IFileManagerRepository
    {
        public FileManagerRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
