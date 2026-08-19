using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SPMD.Data;
using SPMD.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SPMD.Pages.Admin
{
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class AnalyticsModel : PageModel
    {
        private readonly AppDbContext _context;

        public AnalyticsModel(AppDbContext context)
        {
            _context = context;
        }

        // Metrics
        public int TotalActivePrescriptions { get; set; }
        public int TotalLowStockItems { get; set; }
        public int TotalPendingPOs { get; set; }
        public decimal MonthlyExpenditure { get; set; }

        // Chart Data
        public List<string> TopPrescribedCategoriesLabels { get; set; } = new();
        public List<int> TopPrescribedCategoriesData { get; set; } = new();

        public List<string> PoStatusLabels { get; set; } = new();
        public List<int> PoStatusData { get; set; } = new();

        public List<string> InventoryTurnoverLabels { get; set; } = new();
        public List<int> InventoryTurnoverData { get; set; } = new();

        public async Task OnGetAsync()
        {
            TotalActivePrescriptions = await _context.Prescriptions
                .CountAsync(p => p.Status == PrescriptionStatus.Issued || p.Status == PrescriptionStatus.PartiallyDispensed);

            TotalLowStockItems = await _context.Medicines
                .Include(m => m.Batches)
                .CountAsync(m => m.Batches.Where(b => b.Status == BatchStatus.Available).Sum(b => b.QuantityAvailable) < 50);

            TotalPendingPOs = await _context.PurchaseOrders
                .CountAsync(po => po.Status == PurchaseOrderStatus.Draft || po.Status == PurchaseOrderStatus.Sent);

            MonthlyExpenditure = await _context.GoodsReceipts
                .Where(gr => gr.ReceivedDate.Month == System.DateTime.UtcNow.Month && gr.ReceivedDate.Year == System.DateTime.UtcNow.Year)
                .SumAsync(gr => gr.TotalInvoiceAmount);

            // 1. Top Prescribed Categories (Doughnut Chart)
            var categoryStats = await _context.PrescriptionItems
                .Include(pi => pi.Medicine)
                .ThenInclude(m => m.Category)
                .Where(pi => pi.Medicine != null && pi.Medicine.Category != null)
                .GroupBy(pi => pi.Medicine!.Category!.Name)
                .Select(g => new { CategoryName = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(5)
                .ToListAsync();

            TopPrescribedCategoriesLabels = categoryStats.Select(c => c.CategoryName).ToList();
            TopPrescribedCategoriesData = categoryStats.Select(c => c.Count).ToList();

            // 2. PO Statuses (Pie/Doughnut Chart)
            var poStats = await _context.PurchaseOrders
                .GroupBy(po => po.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync();

            PoStatusLabels = poStats.Select(p => p.Status.ToString()).ToList();
            PoStatusData = poStats.Select(p => p.Count).ToList();

            // 3. Inventory Stock Distribution (Bar Chart)
            var inventoryStats = await _context.Medicines
                .Include(m => m.Batches)
                .Select(m => new 
                { 
                    Name = m.MedicineName, 
                    TotalStock = m.Batches.Where(b => b.Status == BatchStatus.Available).Sum(b => b.QuantityAvailable) 
                })
                .OrderByDescending(m => m.TotalStock)
                .Take(10)
                .ToListAsync();

            InventoryTurnoverLabels = inventoryStats.Select(i => i.Name).ToList();
            InventoryTurnoverData = inventoryStats.Select(i => i.TotalStock).ToList();
        }
    }
}
