using AutoMapper;
using Entities.Models;
using Repositories.Abstarct;
using Services.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class OrderService : IOrderService
    {

        private readonly IRepositoryManager _repositoryManager;
        

        public OrderService(IRepositoryManager repositoryManager)
        {
            _repositoryManager = repositoryManager;
          
        }

        public IQueryable<Order> Orders => _repositoryManager.Order.Orders;

        public int NumberofInProcess => _repositoryManager.Order.NumberofInProcess;

        public void Complete(int id)
        {
            _repositoryManager.Order.Complete(id);
            _repositoryManager.Save();
        }

        public Order? GetOneOrder(int id)
        {
            return _repositoryManager.Order.GetOneOrder(id);
            
        }

        public void SaveOrder(Order order)
        {
           _repositoryManager.Order.SaveOrder(order);
        }
    }
}
