using Bai8.Models;
using Microsoft.AspNetCore.Mvc;

namespace Bai8.Controllers
{
    public class BookController : Controller
    {
        private static List<Book> _books = new List<Book>();
        private static int _nextId = 1;

        private readonly IWebHostEnvironment _env;
        private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png" };

        public BookController(IWebHostEnvironment env)
        {
            _env = env;
        }

        // GET: /Book
        public IActionResult Index()
        {
            return View(_books);
        }

        // GET: /Book/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Book/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookCreateViewModel model)
        {
            if (model.ImageFiles != null && model.ImageFiles.Count > 0)
            {
                foreach (var file in model.ImageFiles)
                {
                    var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
                    if (!_allowedExtensions.Contains(ext))
                    {
                        ModelState.AddModelError("ImageFiles",
                            $"File \"{file.FileName}\" không hợp lệ. Chỉ chấp nhận file JPG/PNG.");
                    }
                }
            }

            if (!ModelState.IsValid)
                return View(model);

            var book = new Book
            {
                Id = _nextId++,
                Name = model.Name,
                Price = model.Price
            };

            var imageNames = new List<string>();
            if (model.ImageFiles != null && model.ImageFiles.Count > 0)
            {
                var uploadDir = Path.Combine(_env.WebRootPath, "uploads", "books");
                if (!Directory.Exists(uploadDir))
                    Directory.CreateDirectory(uploadDir);

                foreach (var file in model.ImageFiles)
                {
                    if (file.Length > 0)
                    {
                        var uniqueName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName).ToLowerInvariant();
                        var filePath = Path.Combine(uploadDir, uniqueName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        imageNames.Add(uniqueName);
                    }
                }
            }

            book.Images = string.Join(";", imageNames);
            _books.Add(book);

            return RedirectToAction(nameof(Index));
        }

        // GET: /Book/Edit/5
        public IActionResult Edit(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book == null)
                return NotFound();

            var model = new BookEditViewModel
            {
                Id = book.Id,
                Name = book.Name,
                Price = book.Price,
                ExistingImages = book.Images
            };

            return View(model);
        }

        // POST: /Book/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(BookEditViewModel model)
        {
            if (model.ImageFiles != null && model.ImageFiles.Count > 0)
            {
                foreach (var file in model.ImageFiles)
                {
                    var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
                    if (!_allowedExtensions.Contains(ext))
                    {
                        ModelState.AddModelError("ImageFiles",
                            $"File \"{file.FileName}\" không hợp lệ. Chỉ chấp nhận file JPG/PNG.");
                    }
                }
            }

            if (!ModelState.IsValid)
                return View(model);

            var book = _books.FirstOrDefault(b => b.Id == model.Id);
            if (book == null)
                return NotFound();

            book.Name = model.Name;
            book.Price = model.Price;

            var currentImages = book.GetImageList();
            var uploadDir = Path.Combine(_env.WebRootPath, "uploads", "books");

            // Xóa ảnh được chọn xóa
            if (model.ImagesToDelete != null && model.ImagesToDelete.Count > 0)
            {
                foreach (var imgName in model.ImagesToDelete)
                {
                    var filePath = Path.Combine(uploadDir, imgName);
                    if (System.IO.File.Exists(filePath))
                        System.IO.File.Delete(filePath);
                    currentImages.Remove(imgName);
                }
            }

            // Upload ảnh mới
            if (model.ImageFiles != null && model.ImageFiles.Count > 0)
            {
                if (!Directory.Exists(uploadDir))
                    Directory.CreateDirectory(uploadDir);

                foreach (var file in model.ImageFiles)
                {
                    if (file.Length > 0)
                    {
                        var uniqueName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName).ToLowerInvariant();
                        var filePath = Path.Combine(uploadDir, uniqueName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        currentImages.Add(uniqueName);
                    }
                }
            }

            book.Images = string.Join(";", currentImages);

            return RedirectToAction(nameof(Index));
        }

        // GET: /Book/Delete/5
        public IActionResult Delete(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book == null)
                return NotFound();

            var uploadDir = Path.Combine(_env.WebRootPath, "uploads", "books");
            foreach (var img in book.GetImageList())
            {
                var filePath = Path.Combine(uploadDir, img);
                if (System.IO.File.Exists(filePath))
                    System.IO.File.Delete(filePath);
            }

            _books.Remove(book);
            return RedirectToAction(nameof(Index));
        }
    }
}
