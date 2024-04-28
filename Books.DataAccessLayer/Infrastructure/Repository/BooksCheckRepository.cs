using Books.DataAccessLayer.Data;
using Books.DataAccessLayer.Infrastructure.IRepository;
using Books.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books.DataAccessLayer.Infrastructure.Repository
{
    public class BooksCheckRepository : Repository<BooksCheck>, IBooksCheckRepository
    {

        private readonly ApplicationDbContext _context;
        public BooksCheckRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public void Update(BooksCheck booksCheck)
        {
            
            var bkchk = _context.BooksChecks.Where(x => x.Id == booksCheck.Id).FirstOrDefault();
            if(bkchk != null)
            {

                bkchk.BookId = booksCheck.BookId;
                bkchk.ApplicationUserId = booksCheck.ApplicationUserId;
                bkchk.CheckedInDate = booksCheck.CheckedInDate;
                bkchk.ExpectedCheckoutDate = booksCheck.ExpectedCheckoutDate;
                bkchk.ActualCheckoutDate = booksCheck.ActualCheckoutDate;

                _context.BooksChecks.Update(bkchk);
                
            }

        }
    }
}
