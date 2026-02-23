using HappyCucucmber.Modelss;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HappyCucucmber
{
    class OrderService
    {
        private List<Product> _orderList = new List<Product>();

        private static OrderService _instance;

        private OrderService()
        {
            _orderList = new List<Product>();
        }

        public static OrderService Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new OrderService();
                }
                return _instance;
            }
        }


        public List<Product> GetOrderItems()
        {
            return _orderList;
        }

        public void AddProduct(Product product)
        {
            if (product != null && !_orderList.Contains(product))
            {
                _orderList.Add(product);
            }
        }

        public int Dimension
        {
            get { return _orderList.Count; }
        }

        public void RemoveProduct(Product product)
        {
            if (product != null && _orderList.Contains(product))
            {
                _orderList.Remove(product);
            }
        }

        public void ClearOrder()
        {
            _orderList.Clear();
        }

    }
}
