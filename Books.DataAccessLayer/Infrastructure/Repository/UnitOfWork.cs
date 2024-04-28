using Books.DataAccessLayer.Data;
using Books.DataAccessLayer.Infrastructure.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books.DataAccessLayer.Infrastructure.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        public IBookRepository Books { get; private set; }
        public ICategoryRepository Categories { get; private set; }
        public IApplicationUserRepository ApplicationUsers { get; private set; }
        public IBooksCheckRepository BooksChecks { get; private set; }

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Books = new BookRepository(context);
            Categories = new CategoryRepository(context);
            ApplicationUsers = new ApplicationUserRepository(context);
            BooksChecks = new BooksCheckRepository(context);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
