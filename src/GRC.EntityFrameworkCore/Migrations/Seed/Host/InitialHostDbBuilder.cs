using GRC.EntityFrameworkCore;

namespace GRC.Migrations.Seed.Host
{
    public class InitialHostDbBuilder
    {
        private readonly GRCDbContext _context;

        public InitialHostDbBuilder(GRCDbContext context)
        {
            _context = context;
        }

        public void Create()
        {
            new DefaultEditionCreator(_context).Create();
            new DefaultLanguagesCreator(_context).Create();
            new HostRoleAndUserCreator(_context).Create();
            new DefaultSettingsCreator(_context).Create();

            _context.SaveChanges();
        }
    }
}
