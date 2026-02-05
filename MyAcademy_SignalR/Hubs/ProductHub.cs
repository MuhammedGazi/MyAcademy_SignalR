using Microsoft.AspNetCore.SignalR;
using MyAcademy_SignalR.Context;

namespace MyAcademy_SignalR.Hubs
{
    public class ProductHub(AppDbContext _context):Hub
    {
        public async Task GetProduct()
        {
            var products=_context.Products.ToList();
            await Clients.All.SendAsync("ReceiveProducts", products);
        }
    }
}
