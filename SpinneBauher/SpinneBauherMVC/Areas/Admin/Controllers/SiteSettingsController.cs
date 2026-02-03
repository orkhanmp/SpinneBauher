using BLL.Abstract;
using Entities.DTOs.ContentDTO.SiteSettingsDTOs;
using Microsoft.AspNetCore.Mvc;

namespace Builder.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SiteSettingsController : Controller
    {
        private readonly ISiteSettingsService _siteSettingsService;

        public SiteSettingsController(ISiteSettingsService siteSettingsService)
        {
            _siteSettingsService = siteSettingsService;
        }

        public IActionResult Index()
        {
            var result = _siteSettingsService.GetCurrentSettings();
            return View(result.Data);
        }

        public IActionResult Edit()
        {
            var result = _siteSettingsService.GetCurrentSettings();

            if (!result.Success || result.Data == null)
            {
                TempData["Error"] = result.Message ?? "Site ayarları bulunamadı.";
                return RedirectToAction("Index");
            }

            var updateDto = new UpdateSiteSettingsDto
            {
                Id = result.Data.Id,
                CompanyName = result.Data.CompanyName,
                LogoUrl = result.Data.LogoUrl,
                FaviconUrl = result.Data.FaviconUrl,
                OpeningHours = result.Data.OpeningHours,
                Phone = result.Data.Phone,
                Email = result.Data.Email,
                Address = result.Data.Address,
                FacebookUrl = result.Data.FacebookUrl,
                TwitterUrl = result.Data.TwitterUrl,
                LinkedInUrl = result.Data.LinkedInUrl,
                InstagramUrl = result.Data.InstagramUrl,
                YouTubeUrl = result.Data.YouTubeUrl,
                GoogleMapEmbedUrl = result.Data.GoogleMapEmbedUrl,
                Latitude = result.Data.Latitude,
                Longitude = result.Data.Longitude,
                MetaTitle = result.Data.MetaTitle,
                MetaDescription = result.Data.MetaDescription,
                MetaKeywords = result.Data.MetaKeywords
            };

            return View(updateDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(UpdateSiteSettingsDto model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = _siteSettingsService.Update(model);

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