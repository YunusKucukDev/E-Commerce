using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Repositories.Abstarct;
using Repositories.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class OrderRepository : RepositoryBase<Order>, IOrderRepository
    {
        public OrderRepository(RepositoryContex contex) : base(contex)
        {

        }

        public IQueryable<Order> Orders => _contex.Orders
            .Include(o => o.Lines)
            .ThenInclude(cl => cl.Product)
            .OrderBy(o => o.Shipped)
            .ThenByDescending(o => o.OrderId);

        public int NumberofInProcess => _contex.Orders.Count(o => o.Shipped.Equals(false));

        public void Complete(int id)
        {
            var order = FindByCondition(o => o.OrderId.Equals(id), true);
            if (order == null)
            {
                throw new Exception(" Order could not found");
                
            }
            order.Shipped = true;
            _contex.SaveChanges();
        }

        public Order? GetOneOrder(int id)
        {
            return FindByCondition(o => o.OrderId.Equals(id), false);
        }

        public void SaveOrder(Order order)
        {
            _contex.AttachRange(order.Lines.Select(l => l.Product));
            if (order.OrderId == 0)
            {
                _contex.Orders.Add(order);
                _contex.SaveChanges();
            }
        }
    }
}
