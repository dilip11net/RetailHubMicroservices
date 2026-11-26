using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Shopping.Web.Models.Ordering;

namespace Shopping.Web.Pages
{
    public class OrderListModel(IOrderingService orderingService, ILogger<OrderListModel> logger) : PageModel
    {
        public IEnumerable<OrderModel> Orders { get; set; } = default;
        public async Task<IActionResult> OnGetAsync()
        {
            var CustomerId = new Guid("7f3c9a21-6d84-4b17-a5e2-91c6f0d83b44");
            var response = await orderingService.GetOrdersByCustomer(CustomerId);
            Orders = response.Orders;
            return Page();
        }
    }
}
