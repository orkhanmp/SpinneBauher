using BLL.Abstract;
using Entities.DTOs.ContentDTO.PageBannerDTOs;
using Microsoft.AspNetCore.Mvc;

namespace Builder.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PageBannerController : Controller
    {
        private readonly IPageBannerService _pageBannerService;

        public PageBannerController(IPageBannerService pageBannerService)
        {
            _pageBannerService = pageBannerService;
        }

        public IActionResult Index()
        {
            var result = _pageBannerService.GetAll();
            return View(result.Data);
        }

        public IActionResult Create()
        {
            LoadPageNames();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreatePageBannerDto model)
        {
            if (!ModelState.IsValid)
            {
                LoadPageNames();
                return View(model);
            }

            var result = _pageBannerService.Add(model);

            if (result.Success)
            {
                TempData["Success"] = result.Message;
                return RedirectToAction("Index");
            }

            TempData["Error"] = result.Message;
            LoadPageNames();
            return View(model);
        }

        public IActionResult Edit(int id)
        {
            var result = _pageBannerService.Get(id);

            if (!result.Success)
            {
                TempData["Error"] = result.Message;
                return RedirectToAction("Index");
            }

            var updateDto = new UpdatePageBannerDto
            {
                Id = result.Data.Id,
                PageName = result.Data.PageName,
                Title = result.Data.Title,
                Breadcrumb = result.Data.Breadcrumb,
                BackgroundImageUrl = result.Data.BackgroundImageUrl,
                BackgroundColor = result.Data.BackgroundColor,
                IsActive = result.Data.IsActive
            };

            LoadPageNames();
            return View(updateDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(UpdatePageBannerDto model)
        {
            if (!ModelState.IsValid)
            {
                LoadPageNames();
                return View(model);
            }

            var result = _pageBannerService.Update(model);

            if (result.Success)
            {
                TempData["Success"] = result.Message;
                return RedirectToAction("Index");
            }

            TempData["Error"] = result.Message;
            LoadPageNames();
            return View(model);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var result = _pageBannerService.Delete(id);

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

        private void LoadPageNames()
        {
            ViewBag.PageNames = new[]
            {
                "Home",
                "About",
                "Services",
                "Projects",
                "Blog",
                "Contact",
                "Team"
            };
        }
    }
}