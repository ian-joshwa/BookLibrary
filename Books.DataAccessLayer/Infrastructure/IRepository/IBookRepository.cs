using Books.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books.DataAccessLayer.Infrastructure.IRepository
{
    public interface IBookRepository : IRepository<Book>
    {

        void DecreaseQuantity(Book book, int quantity);
        void Update(Book book);

    }
}
