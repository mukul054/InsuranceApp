using Application.Common.Services.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApplicationMVC.Models;

namespace WebApplicationMVC.Controllers
{
    public class InsuredController : Controller
    {
        private readonly IInsuredApiService _apiService;

        public InsuredController(IInsuredApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index()
        {
            var response = await _apiService.GetAllAsync();

            var model = new InsuredViewModel
            {
                InsuredList = response.Data ?? new List<InsuredDetail>()
            };

            return View(model);
        }


        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new InsuredDetailDTO();

            var response = await _apiService.GetStateAsync();

            model.States = response.Data?.Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.StateName
            }).ToList() ?? new List<SelectListItem>();

            model.Cities = new List<SelectListItem>();

            return View(model);
        }

        [HttpPost]

        public async Task<IActionResult> Create(InsuredDetailDTO model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var response = await _apiService.CreateAsync(model);

            if (response.Success)
            {
                TempData["Success"] = response.Message;
                return RedirectToAction(nameof(Index));
            }
            else
            {
                var result = await _apiService.GetStateAsync();

                model.States = result.Data?.Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = s.StateName
                }).ToList() ?? new List<SelectListItem>();

                model.Cities = new List<SelectListItem>();
            }

            ModelState.AddModelError(string.Empty, response.Message);

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var insuredResponse = await _apiService.GetByIdAsync(id);

            if (!insuredResponse.Success || insuredResponse.Data == null)
            {
                TempData["Error"] = "Record not found!";
                return RedirectToAction(nameof(Index));
            }

            var entity = insuredResponse.Data;

            var model = new InsuredDetailDTO
            {
                Id = entity.Id,
                PolicyNo = entity.PolicyNo,
                InsuredName = entity.InsuredName,
                MobileNo = entity.MobileNo,
                EmailId = entity.EmailId,
                Address = entity.Address,
                DateOfLoss = entity.DateOfLoss,
                State = entity.State?.ToString(),
                City = entity.City?.ToString()
            };

            var statesResponse = await _apiService.GetStateAsync();
            model.States = statesResponse?.Data?.Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.StateName
            }).ToList() ?? new List<SelectListItem>();

            if (!string.IsNullOrEmpty(model.State))
            {
                if (int.TryParse(model.State, out int stateId))
                {
                    var citiesResponse = await _apiService.GetCityAsync(stateId);

                    model.Cities = citiesResponse.Data.Select(c => new SelectListItem
                    {
                        Value = c.Id.ToString(),
                        Text = c.CityName,
                        Selected = c.Id.ToString() == model.City
                    }).ToList() ?? new List<SelectListItem>();

                }
            }
            else
            {
                model.Cities = new List<SelectListItem>();
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Update(InsuredDetailDTO model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var response = await _apiService.UpdateAsync(model);

            if (response.Success)
            {
                TempData["Success"] = response.Message;
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, response.Message);

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _apiService.DeleteAsync(id);

            if (response.Success)
            {
                TempData["Success"] = response.Message;
            }
            else
            {
                TempData["Error"] = response.Message;
            }

            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<JsonResult> GetCitiesByState(int stateId)
        {
            if (stateId <= 0)
            {
                return Json(new List<object>());
            }

            var response = await _apiService.GetCityAsync(stateId);

            if (response?.Data == null || !response.Data.Any())
            {
                return Json(new List<object>());
            }

            var cities = response.Data.Select(c => new
            {
                id = c.Id,
                cityName = c.CityName
            }).ToList();

            return Json(cities);
        }
    }
}