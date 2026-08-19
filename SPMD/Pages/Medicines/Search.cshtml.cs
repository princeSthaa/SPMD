using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SPMD.Models;
using SPMD.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SPMD.Pages.Medicines
{
    public class SearchModel : PageModel
    {
        private readonly MedicineService _medicineService;

        public SearchModel(MedicineService medicineService)
        {
            _medicineService = medicineService;
        }

        public string? SearchTerm { get; set; }
        public string? DosageForm { get; set; }
        public List<string>? SelectedBrands { get; set; }
        public List<string>? SelectedGenerics { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public bool? IsControlled { get; set; }
        
        public List<string> AllBrands { get; set; } = new();
        public List<string> AllGenerics { get; set; } = new();
        
        public IEnumerable<MedicineAvailabilityDto>? SearchResults { get; set; }

        public async Task OnGetAsync(string? searchTerm, string? dosageForm, List<string>? brands, List<string>? generics, decimal? minPrice, decimal? maxPrice, bool? isControlled)
        {
            SearchTerm = searchTerm;
            DosageForm = dosageForm;
            SelectedBrands = brands;
            SelectedGenerics = generics;
            MinPrice = minPrice;
            MaxPrice = maxPrice;
            IsControlled = isControlled;

            AllBrands = await _medicineService.GetAllBrandsAsync();
            AllGenerics = await _medicineService.GetAllGenericNamesAsync();

            SearchResults = await _medicineService.SearchMedicinesAsync(searchTerm ?? string.Empty, dosageForm, brands, generics, minPrice, maxPrice, isControlled);
        }

        public async Task<PartialViewResult> OnGetSearchPartialAsync(string? searchTerm, string? dosageForm, List<string>? brands, List<string>? generics, decimal? minPrice, decimal? maxPrice, bool? isControlled)
        {
            var results = await _medicineService.SearchMedicinesAsync(searchTerm ?? string.Empty, dosageForm, brands, generics, minPrice, maxPrice, isControlled);
            return Partial("_MedicineSearchResults", results);
        }
    }
}
