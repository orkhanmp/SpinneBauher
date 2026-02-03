using BLL.Abstract;
using BuilderMVC.Helper;
using Entities.DTOs.ContentDTO.HomeSliderDTOs;
using Microsoft.AspNetCore.Mvc;

namespace Builder.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HomeSliderController : Controller
    {
        private readonly IHomeSliderService _homeSliderService;
        public HomeSliderController(IHomeSliderService homeSliderService)
        {
            _homeSliderService = homeSliderService;
        }

        public IActionResult Index()
        {
            var result = _homeSliderService.GetAll();
            return View(result.Data);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateHomeSliderDto model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (model.ImageFile != null)
            {
                try
                {
                    model.ImageUrl = await FileUploadHelper.UploadFileAsync(model.ImageFile, "sliders");
                }
                catch (Exception ex)
                {
                    TempData["Error"] = ex.Message;
                    return View(model);
                }
            }

            var result = _homeSliderService.Add(model);
            if (result.Success)
            {
                TempData["Success"] = result.Message;
                return RedirectToAction("Index");
            }
            TempData["Error"] = result.Message;
            return View(model);
        }

        public IActionResult Edit(int id)
        {
            var result = _homeSliderService.Get(id);
            if (!result.Success)
            {
                TempData["Error"] = result.Message;
                return RedirectToAction("Index");
            }
            var updateDto = new UpdateHomeSliderDto
            {
                Id = result.Data.Id,
                Title = result.Data.Title,
                Heading = result.Data.Heading,
                ButtonText = result.Data.ButtonText,
                ButtonUrl = result.Data.ButtonUrl,
                ImageUrl = result.Data.ImageUrl,
                Order = result.Data.Order,
                IsActive = result.Data.IsActive
            };
            return View(updateDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateHomeSliderDto model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (model.ImageFile != null)
            {
                try
                {
                    // Eski resmi sil
                    var existing = _homeSliderService.Get(model.Id);
                    if (existing.Success && !string.IsNullOrEmpty(existing.Data.ImageUrl))
                    {
                        FileUploadHelper.DeleteFile(existing.Data.ImageUrl);
                    }

                    // Yeni resmi yükle
                    model.ImageUrl = await FileUploadHelper.UploadFileAsync(model.ImageFile, "sliders");
                }
                catch (Exception ex)
                {
                    TempData["Error"] = ex.Message;
                    return View(model);
                }
            }

            var result = _homeSliderService.Update(model);
            if (result.Success)
            {
                TempData["Success"] = result.Message;
                return RedirectToAction("Index");
            }
            TempData["Error"] = result.Message;
            return View(model);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var result = _homeSliderService.Delete(id);
            if (result.Success)
            {
                TempData["Success"] = result.Message;
            }
            else
            {
                TempData["Error"] = result.Message;
            }
            return RedirectToAction("Index");
        }
    }
}