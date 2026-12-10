using Bookstore.Domain.Books;
using Bookstore.Domain.Customers;
using Bookstore.Domain.Orders;

namespace Bookstore.Domain.Tests
{
    public class OrderServiceTests
    {
        private static (OrderService service, Order order) Arrange()
        {
            var order = new Order(1, 1) { Id = 42, Customer = new Customer("alice-sub") };
            var service = new OrderService(new FakeOrderRepository(order), null!, null!);
            return (service, order);
        }

        [Fact]
        public async Task GetOrderAsync_ReturnsOrder_When_CallerOwnsOrder()
        {
            var (service, order) = Arrange();

            var result = await service.GetOrderAsync(order.Id, "alice-sub");

            Assert.Same(order, result);
        }

        [Fact]
        public async Task GetOrderAsync_ReturnsNull_When_CallerDoesNotOwnOrder()
        {
            var (service, order) = Arrange();

            var result = await service.GetOrderAsync(order.Id, "bob-sub");

            Assert.Null(result);
        }

        private class FakeOrderRepository(Order order) : IOrderRepository
        {
            Task<Order?> IOrderRepository.GetWithDetailsAsync(int id, string sub) =>
                Task.FromResult<Order?>(order.Id == id && order.Customer.Sub == sub ? order : null);

            Task<Order?> IOrderRepository.GetAsync(int id) => throw new NotImplementedException();
            Task<Order?> IOrderRepository.GetAsync(int id, string sub) => throw new NotImplementedException();
            Task<IEnumerable<Book>> IOrderRepository.ListBestSellingBooksAsync(int count) => throw new NotImplementedException();
            Task<IPaginatedList<Order>> IOrderRepository.ListAsync(OrderFilters filters, int pageIndex, int pageSize) => throw new NotImplementedException();
            Task<IEnumerable<Order>> IOrderRepository.ListAsync(string sub) => throw new NotImplementedException();
            Task IOrderRepository.AddAsync(Order order) => throw new NotImplementedException();
            Task<OrderStatistics?> IOrderRepository.GetStatisticsAsync() => throw new NotImplementedException();
            Task IOrderRepository.SaveChangesAsync() => throw new NotImplementedException();
        }
    }
}
