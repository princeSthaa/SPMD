using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SPMD.Data;
using SPMD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SPMD.Pages.Inventory
{
    [Authorize(Roles = "Pharmacist,Admin,SuperAdmin")]
    public class LocationsModel : PageModel
    {
        private readonly AppDbContext _context;

        public LocationsModel(AppDbContext context)
        {
            _context = context;
        }

        public List<Warehouse> Warehouses { get; set; } = new();

        public int TotalWarehouses => Warehouses.Count;
        public int TotalFloors => Warehouses.Sum(w => w.Floors.Count);
        public int TotalRooms => Warehouses.Sum(w => w.Floors.Sum(f => f.Rooms.Count));
        public int TotalRacks => Warehouses.Sum(w => w.Floors.Sum(f => f.Rooms.Sum(r => r.Racks.Count)));
        public int TotalShelves => Warehouses.Sum(w => w.Floors.Sum(f => f.Rooms.Sum(r => r.Racks.Sum(rk => rk.Shelves.Count))));

        public async Task OnGetAsync()
        {
            Warehouses = await _context.Warehouses
                .Include(w => w.Floors)
                    .ThenInclude(f => f.Rooms)
                        .ThenInclude(r => r.Racks)
                            .ThenInclude(rk => rk.Shelves)
                                .ThenInclude(s => s.Allocations)
                .OrderBy(w => w.Name)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostAddWarehouseAsync(string name, string code, string? address)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["ErrorMessage"] = "Warehouse name is required.";
                return RedirectToPage();
            }

            var wh = new Warehouse
            {
                Name = name.Trim(),
                Code = !string.IsNullOrWhiteSpace(code) ? code.Trim().ToUpper() : name.Substring(0, Math.Min(3, name.Length)).ToUpper(),
                Address = address?.Trim(),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Warehouses.Add(wh);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Warehouse '{wh.Name}' created.";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostAddFloorAsync(int warehouseId, string name, string code, int floorNumber)
        {
            if (warehouseId <= 0 || string.IsNullOrWhiteSpace(name))
            {
                TempData["ErrorMessage"] = "Warehouse and Floor name are required.";
                return RedirectToPage();
            }

            var floor = new Floor
            {
                WarehouseId = warehouseId,
                Name = name.Trim(),
                Code = !string.IsNullOrWhiteSpace(code) ? code.Trim().ToUpper() : $"F{floorNumber}",
                FloorNumber = floorNumber,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Floors.Add(floor);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Floor '{floor.Name}' added.";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostAddRoomAsync(int floorId, string name, string code, string temperatureClass)
        {
            if (floorId <= 0 || string.IsNullOrWhiteSpace(name))
            {
                TempData["ErrorMessage"] = "Floor and Room name are required.";
                return RedirectToPage();
            }

            var room = new Room
            {
                FloorId = floorId,
                Name = name.Trim(),
                Code = !string.IsNullOrWhiteSpace(code) ? code.Trim().ToUpper() : "R01",
                TemperatureClass = !string.IsNullOrWhiteSpace(temperatureClass) ? temperatureClass : "Ambient (15-25°C)",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Room '{room.Name}' added.";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostAddRackAsync(int roomId, string name, string code)
        {
            if (roomId <= 0 || string.IsNullOrWhiteSpace(name))
            {
                TempData["ErrorMessage"] = "Room and Rack name are required.";
                return RedirectToPage();
            }

            var rack = new Rack
            {
                RoomId = roomId,
                Name = name.Trim(),
                Code = !string.IsNullOrWhiteSpace(code) ? code.Trim().ToUpper() : "RK1",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Racks.Add(rack);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Rack '{rack.Name}' added.";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostAddShelfAsync(int rackId, string name, string code, int maxCapacityUnits)
        {
            if (rackId <= 0 || string.IsNullOrWhiteSpace(name))
            {
                TempData["ErrorMessage"] = "Rack and Shelf name are required.";
                return RedirectToPage();
            }

            var shelf = new Shelf
            {
                RackId = rackId,
                Name = name.Trim(),
                Code = !string.IsNullOrWhiteSpace(code) ? code.Trim().ToUpper() : "S01",
                MaxCapacityUnits = maxCapacityUnits > 0 ? maxCapacityUnits : 500,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Shelves.Add(shelf);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Shelf '{shelf.Name}' added.";
            return RedirectToPage();
        }
    }
}
