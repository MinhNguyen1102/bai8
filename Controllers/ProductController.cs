using Bai8.Models;
using Microsoft.AspNetCore.Mvc;

namespace Bai8.Controllers
{
    public class ProductController : Controller
    {
        // Dữ liệu tạm (in-memory) – thay thế bằng database trong thực tế
        private static List<Product> _products = new List<Product>();
        private static int _nextId = 1;

        private readonly IWebHostEnvironment _env;

        // Các định dạng file được phép upload
        private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png" };

        public ProductController(IWebHostEnvironment env)
        {
            _env = env;
        }

        // GET: /Product
        public IActionResult Index()
        {
            return View(_products);
        }

        // GET: /Product/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductCreateViewModel model)
        {
            // Validate hình ảnh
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
            {
                return View(model);
            }

            var product = new Product
            {
                Id = _nextId++,
                Name = model.Name,
                Price = model.Price
            };

            // Lưu ảnh lên server
            var imageNames = new List<string>();
            if (model.ImageFiles != null && model.ImageFiles.Count > 0)
            {
                var uploadDir = Path.Combine(_env.WebRootPath, "uploads", "products");
                if (!Directory.Exists(uploadDir))
                {
                    Directory.CreateDirectory(uploadDir);
                }

                foreach (var file in model.ImageFiles)
                {
                    if (file.Length > 0)
                    {
                        // Tạo tên file duy nhất để tránh trùng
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

            product.Images = string.Join(";", imageNames);
            _products.Add(product);

            return RedirectToAction(nameof(Index));
        }

        // GET: /Product/Edit/5
        public IActionResult Edit(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();

            var model = new ProductEditViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                ExistingImages = product.Images
            };

            return View(model);
        }

        // POST: /Product/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProductEditViewModel model)
        {
            // Validate hình ảnh mới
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
            {
                return View(model);
            }

            var product = _products.FirstOrDefault(p => p.Id == model.Id);
            if (product == null)
                return NotFound();

            product.Name = model.Name;
            product.Price = model.Price;

            // Xử lý ảnh hiện tại
            var currentImages = product.GetImageList();
            var uploadDir = Path.Combine(_env.WebRootPath, "uploads", "products");

            // Xóa ảnh được chọn xóa
            if (model.ImagesToDelete != null && model.ImagesToDelete.Count > 0)
            {
                foreach (var imgName in model.ImagesToDelete)
                {
                    var filePath = Path.Combine(uploadDir, imgName);
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                    currentImages.Remove(imgName);
                }
            }

            // Upload ảnh mới
            if (model.ImageFiles != null && model.ImageFiles.Count > 0)
            {
                if (!Directory.Exists(uploadDir))
                {
                    Directory.CreateDirectory(uploadDir);
                }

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

            product.Images = string.Join(";", currentImages);

            return RedirectToAction(nameof(Index));
        }

        // GET: /Product/Delete/5
        public IActionResult Delete(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();

            // Xóa file ảnh trên server
            var uploadDir = Path.Combine(_env.WebRootPath, "uploads", "products");
            foreach (var img in product.GetImageList())
            {
                var filePath = Path.Combine(uploadDir, img);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }

            _products.Remove(product);
            return RedirectToAction(nameof(Index));
        }
    }
}
