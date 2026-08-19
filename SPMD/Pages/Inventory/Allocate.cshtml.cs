using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SPMD.Data;
using SPMD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace SPMD.Pages.Inventory
{
    [Authorize(Roles = "Pharmacist,Admin,SuperAdmin")]
    public class AllocateModel : PageModel
    {
        private readonly AppDbContext _context;

        public AllocateModel(AppDbContext context)
        {
            _context = context;
        }

        public List<MedicineBatch> ReceivedBatches { get; set; } = new();
        public List<Warehouse> Warehouses { get; set; } = new();
        public MedicineBatch? SelectedBatch { get; set; }

        public string HierarchyJson { get; set; } = "[]";

        public class HierarchyDto
        {
            public int WarehouseId { get; set; }
            public string WarehouseName { get; set; } = string.Empty;
            public string WarehouseCode { get; set; } = string.Empty;
            public List<FloorDto> Floors { get; set; } = new();
        }

        public class FloorDto
        {
            public int FloorId { get; set; }
            public string FloorName { get; set; } = string.Empty;
            public string FloorCode { get; set; } = string.Empty;
            public List<RoomDto> Rooms { get; set; } = new();
        }

        public class RoomDto
        {
            public int RoomId { get; set; }
            public string RoomName { get; set; } = string.Empty;
            public string RoomCode { get; set; } = string.Empty;
            public string TemperatureClass { get; set; } = string.Empty;
            public List<RackDto> Racks { get; set; } = new();
        }

        public class RackDto
        {
            public int RackId { get; set; }
            public string RackName { get; set; } = string.Empty;
            public string RackCode { get; set; } = string.Empty;
            public List<ShelfDto> Shelves { get; set; } = new();
        }

        public class ShelfDto
        {
            public int ShelfId { get; set; }
            public string ShelfName { get; set; } = string.Empty;
            public string ShelfCode { get; set; } = string.Empty;
            public string LocationCode { get; set; } = string.Empty;
            public int MaxCapacity { get; set; }
            public int CurrentOccupancy { get; set; }
            public int AvailableCapacity => Math.Max(0, MaxCapacity - CurrentOccupancy);
            public string FullPath { get; set; } = string.Empty;
        }

        public class ShelfAllocationPostInput
        {
            public int ShelfId { get; set; }
            public int Quantity { get; set; }
        }

        public async Task OnGetAsync(int? batchId)
        {
            ReceivedBatches = await _context.MedicineBatches
                .Include(b => b.Medicine)
                    .ThenInclude(m => m.Brand)
                .Include(b => b.Supplier)
                .Include(b => b.GoodsReceipt)
                .Where(b => b.Status == BatchStatus.Received && b.QuantityAvailable > 0)
                .OrderByDescending(b => b.ReceivedAt)
                .ToListAsync();

            Warehouses = await _context.Warehouses
                .Include(w => w.Floors)
                    .ThenInclude(f => f.Rooms)
                        .ThenInclude(r => r.Racks)
                            .ThenInclude(rk => rk.Shelves)
                                .ThenInclude(s => s.Allocations)
                .Where(w => w.IsActive)
                .OrderBy(w => w.Name)
                .ToListAsync();

            var hierarchyList = Warehouses.Select(w => new HierarchyDto
            {
                WarehouseId = w.WarehouseId,
                WarehouseName = w.Name,
                WarehouseCode = w.Code,
                Floors = w.Floors.OrderBy(f => f.FloorNumber).Select(f => new FloorDto
                {
                    FloorId = f.FloorId,
                    FloorName = f.Name,
                    FloorCode = f.Code,
                    Rooms = f.Rooms.Select(r => new RoomDto
                    {
                        RoomId = r.RoomId,
                        RoomName = r.Name,
                        RoomCode = r.Code,
                        TemperatureClass = r.TemperatureClass,
                        Racks = r.Racks.Select(rk => new RackDto
                        {
                            RackId = rk.RackId,
                            RackName = rk.Name,
                            RackCode = rk.Code,
                            Shelves = rk.Shelves.Select(s => new ShelfDto
                            {
                                ShelfId = s.ShelfId,
                                ShelfName = s.Name,
                                ShelfCode = s.Code,
                                LocationCode = s.LocationCode,
                                MaxCapacity = s.MaxCapacityUnits,
                                CurrentOccupancy = s.Allocations.Sum(a => a.Quantity),
                                FullPath = s.FullHierarchyPath
                            }).ToList()
                        }).ToList()
                    }).ToList()
                }).ToList()
            }).ToList();

            HierarchyJson = JsonSerializer.Serialize(hierarchyList);

            if (batchId.HasValue)
            {
                SelectedBatch = ReceivedBatches.FirstOrDefault(b => b.MedicineBatchId == batchId.Value);
            }
            if (SelectedBatch == null && ReceivedBatches.Any())
            {
                SelectedBatch = ReceivedBatches.First();
            }
        }

        public async Task<IActionResult> OnPostAllocateAsync(int batchId, List<ShelfAllocationPostInput> allocations)
        {
            var batch = await _context.MedicineBatches
                .Include(b => b.Medicine)
                .FirstOrDefaultAsync(b => b.MedicineBatchId == batchId);

            if (batch == null)
            {
                TempData["ErrorMessage"] = "Medicine batch not found.";
                return RedirectToPage();
            }

            var validAllocations = allocations.Where(a => a.ShelfId > 0 && a.Quantity > 0).ToList();
            int totalAllocated = validAllocations.Sum(a => a.Quantity);

            if (totalAllocated != batch.QuantityAvailable)
            {
                TempData["ErrorMessage"] = $"Total allocated units ({totalAllocated}) must match the batch available units ({batch.QuantityAvailable}).";
                return RedirectToPage(new { batchId });
            }

            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            User? currentUser = null;
            if (int.TryParse(userIdClaim, out int uid) && uid > 0)
            {
                currentUser = await _context.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.UserId == uid);
            }
            if (currentUser == null && !string.IsNullOrEmpty(User.Identity?.Name))
            {
                currentUser = await _context.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Email == User.Identity.Name);
            }
            if (currentUser == null)
            {
                currentUser = await _context.Users.IgnoreQueryFilters().FirstOrDefaultAsync();
            }

            var shelfIds = validAllocations.Select(a => a.ShelfId).ToList();
            var shelves = await _context.Shelves
                .Include(s => s.Rack)
                    .ThenInclude(r => r.Room)
                        .ThenInclude(rm => rm.Floor)
                            .ThenInclude(f => f.Warehouse)
                .Where(s => shelfIds.Contains(s.ShelfId))
                .ToListAsync();

            var pathSummaries = new List<string>();

            foreach (var alloc in validAllocations)
            {
                var shelf = shelves.FirstOrDefault(s => s.ShelfId == alloc.ShelfId);
                _context.BatchStorageAllocations.Add(new BatchStorageAllocation
                {
                    MedicineBatchId = batch.MedicineBatchId,
                    ShelfId = alloc.ShelfId,
                    Quantity = alloc.Quantity,
                    AllocatedAt = DateTime.UtcNow,
                    AllocatedByUserId = currentUser?.UserId,
                    Notes = $"Put-Away Allocation: {alloc.Quantity} units on {shelf?.Name ?? "Shelf"}"
                });

                if (shelf != null)
                {
                    pathSummaries.Add($"{shelf.Rack?.Name ?? "Rack"} ➔ {shelf.Name} ({alloc.Quantity} units)");
                }
            }

            batch.Status = BatchStatus.Allocated;
            batch.Location = string.Join(", ", pathSummaries);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Batch #{batch.SystemBatchNumber} ({batch.Medicine?.MedicineName}) successfully allocated across {validAllocations.Count} shelf/shelves and is now active for clinical dispensing.";
            return RedirectToPage("/Inventory/Locations");
        }
    }
}
