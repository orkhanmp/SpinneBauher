using BLL.Abstract;
using Entities.DTOs.ContentDTO.BlogPostDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Builder.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BlogPostController : Controller
    {
        private readonly IBlogPostService _blogPostService;
        private readonly IBlogCategoryService _blogCategoryService;

        public BlogPostController(IBlogPostService blogPostService, IBlogCategoryService blogCategoryService)
        {
            _blogPostService = blogPostService;
            _blogCategoryService = blogCategoryService;
        }

        public IActionResult Index()
        {
            var result = _blogPostService.GetAllWithCategory();
            return View(result.Data);
        }

        public IActionResult Create()
        {
            LoadCategories();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateBlogPostDto model)
        {
            if (!ModelState.IsValid)
            {
                LoadCategories();
                return View(model);
            }

            var result = _blogPostService.Add(model);

            if (result.Success)
            {
                TempData["Success"] = result.Message;
                return RedirectToAction("Index");
            }

            TempData["Error"] = result.Message;
            LoadCategories();
            return View(model);
        }

        public IActionResult Edit(int id)
        {
            var result = _blogPostService.Get(id);

            if (!result.Success)
            {
                TempData["Error"] = result.Message;
                return RedirectToAction("Index");
            }

            var updateDto = new UpdateBlogPostDto
            {
                Id = result.Data.Id,
                Title = result.Data.Title,
                Slug = result.Data.Slug,
                Summary = result.Data.Summary,
                Content = result.Data.Content,
                FeaturedImageUrl = result.Data.FeaturedImageUrl,
                AuthorName = result.Data.AuthorName,
                AuthorImageUrl = result.Data.AuthorImageUrl,
                BlogCategoryId = result.Data.BlogCategoryId,
                IsPublished = result.Data.IsPublished,
                PublishDate = result.Data.PublishDate,
                Tags = result.Data.Tags
            };

            LoadCategories();
            return View(updateDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(UpdateBlogPostDto model)
        {
            if (!ModelState.IsValid)
            {
                LoadCategories();
                return View(model);
            }

            var result = _blogPostService.Update(model);

            if (result.Success)
            {
                TempData["Success"] = result.Message;
                return RedirectToAction("Index");
            }

            TempData["Error"] = result.Message;
            LoadCategories();
            return View(model);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var result = _blogPostService.Delete(id);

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

        private void LoadCategories()
        {
            var categories = _blogCategoryService.GetAll();
            ViewBag.Categories = new SelectList(categories.Data, "Id", "Name");
        }
    }
}