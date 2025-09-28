using Clean_Architecture.Application.Orders.DTO;
using Clean_Architecture.Contracts.SMSSender;
using Clean_Architecture.Contracts.SMSSender.DTO;
using Clean_Architecture.Domain.Orders;
using Clean_Architecture.Domain.Orders.Entities;
using Clean_Architecture.Domain.Orders.Repository;

namespace Clean_Architecture.Application.Orders;

public interface IOrderService
{
    void AddOrder(AddOrderDTO addOrderDto);
    void FinallyOrder(FinallyOrderDTO finallyOrderDto);
    List<OrderDTO> GetAllOrders();
    OrderDTO? GetOrderById(Guid id);

}
public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly ISMSService _smsService;
    public OrderService(IOrderRepository orderRepository , ISMSService smsService)
    {
        _orderRepository = orderRepository;
        _smsService = smsService;
    }
    public void AddOrder(AddOrderDTO addOrderDto)
    {
        var order = new Order();
        _orderRepository.Add(order);
        _orderRepository.SaveChanges();
    }


    public void FinallyOrder(FinallyOrderDTO finallyOrderDto)
    {
        var order = _orderRepository.GetById(finallyOrderDto.Id);
        if (order == null)
            throw new Exception("Order not found");
        order.FinalizeOrder();
        _orderRepository.Update(order);
        _orderRepository.SaveChanges();
        _smsService.SendSMS(new SMSRequest()
        {
            Message = "Your order has been finalized.",
            PhoneNumber = "09123456789"
        });
    }

    public List<OrderDTO> GetAllOrders()
    {
        var orders = _orderRepository.GetAll();
        return orders.Select(o => new OrderDTO
        {
            Id = o.Id
        }).ToList();
    }

    public OrderDTO? GetOrderById(Guid id)
    {
        var order = _orderRepository.GetById(id);
        if (order == null)
            return null;
        return new OrderDTO
        {
            Id = order.Id
        };
    }
}