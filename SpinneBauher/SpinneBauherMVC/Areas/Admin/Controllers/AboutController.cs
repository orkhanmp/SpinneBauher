using BLL.Abstract;
using BuilderMVC.Helper;
using Entities.DTOs.ContentDTO.AboutDTOs;
using Microsoft.AspNetCore.Mvc;

namespace Builder.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AboutController : Controller
    {
        private readonly IAboutService _aboutService;

        public AboutController(IAboutService aboutService)
        {
            _aboutService = aboutService;
        }

        public IActionResult Index()
        {
            var result = _aboutService.GetCurrent();
            return View(result.Data);
        }

        public IActionResult Edit()
        {
            var result = _aboutService.GetCurrent();

            if (!result.Success || result.Data == null)
            {
                TempData["Error"] = result.Message ?? "About bilgisi bulunamadı.";
                return RedirectToAction("Index");
            }

            var updateDto = new UpdateAboutDto
            {
                Id = result.Data.Id,
                SubTitle = result.Data.SubTitle,
                MainHeading = result.Data.MainHeading,
                Description = result.Data.Description,
                SecondDescription = result.Data.SecondDescription,
                ImageUrl = result.Data.ImageUrl,
                ButtonText = result.Data.ButtonText,
                ButtonUrl = result.Data.ButtonUrl,
                ExpertWorkers = result.Data.ExpertWorkers,
                HappyClients = result.Data.HappyClients,
                CompletedProjects = result.Data.CompletedProjects,
                RunningProjects = result.Data.RunningProjects
            };

            return View(updateDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateAboutDto model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Yeni dosya yüklendiyse
            if (model.ImageFile != null)
            {
                try
                {
                    // Önce eski resmi sil
                    var existingAbout = _aboutService.GetCurrent();
                    if (existingAbout.Success && !string.IsNullOrEmpty(existingAbout.Data.ImageUrl))
                    {
                        FileUploadHelper.DeleteFile(existingAbout.Data.ImageUrl);
                    }

                    // Yeni resmi yükle
                    model.ImageUrl = await FileUploadHelper.UploadFileAsync(model.ImageFile, "about");
                }
                catch (Exception ex)
                {
                    TempData["Error"] = ex.Message;
                    return View(model);
                }
            }

            var result = _aboutService.Update(model);

            if (result.Success)
            {
                TempData["Success"] = result.Message;
                return RedirectToAction("Index");
            }

            TempData["Error"] = result.Message;
            return View(model);
        }
    }
}