using BLL.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace Builder.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ContactSubmissionController : Controller
    {
        private readonly IContactSubmissionService _contactSubmissionService;

        public ContactSubmissionController(IContactSubmissionService contactSubmissionService)
        {
            _contactSubmissionService = contactSubmissionService;
        }

        public IActionResult Index()
        {
            var result = _contactSubmissionService.GetAll();
            return View(result.Data);
        }

        public IActionResult Unread()
        {
            var result = _contactSubmissionService.GetUnread();
            return View(result.Data);
        }

        public IActionResult Details(int id)
        {
            var result = _contactSubmissionService.Get(id);

            if (!result.Success)
            {
                TempData["Error"] = result.Message;
                return RedirectToAction("Index");
            }

            // Mark as read when viewing details
            if (!result.Data.IsRead)
            {
                _contactSubmissionService.MarkAsRead(id);
            }

            return View(result.Data);
        }

        [HttpPost]
        public IActionResult MarkAsRead(int id)
        {
            var result = _contactSubmissionService.MarkAsRead(id);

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

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var result = _contactSubmissionService.Delete(id);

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