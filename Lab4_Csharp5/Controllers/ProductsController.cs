using Lab4_Csharp5.Data;
using Lab4_Csharp5.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab4_Csharp5.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly UserManager<IdentityUser> _userManager;

        public ProductsController(ApplicationDbContext context, UserManager<IdentityUser> userManager) {
        db = context;
            _userManager = userManager;
        }
        [Authorize]
        public async Task<IActionResult> Index()
        {
            var products = await db.Products.ToListAsync();
            if (products is null) return View();
            try
            {
            var model = products.Select(p => new ProductModel
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                HinhAnh = p.HinhAnh,
                CreatedBy = _userManager.FindByIdAsync(p.CreateBy.ToString()).Result?.UserName
            }).ToList();

            return View(model);
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
            
        }
        [Authorize(Policy = "CreateProductPolicy")]
        
        public IActionResult CreateProduct()
        {
                       return View();
        }

        [Authorize(Policy = "CreateProductPolicy")]
        [HttpPost]

        public async Task<IActionResult> Create(ProductModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                var product = new Products
                {
                    Name = model.Name,
                    Price = model.Price,
                    HinhAnh = model.HinhAnh,
                    CreateBy = user.Id
                };
                db.Products.Add(product);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(nameof(CreateProduct));
        }
        [Authorize]
        public async Task<IActionResult> Details(int id)
        {
            var product = await db.Products.FindAsync(id);
            if (product == null) return NotFound();

            // Nếu user có claim Admin → xem tất cả
            if (User.HasClaim(c => c.Type == "Admin"))
            {
                return View(product);
            }

            // Nếu user có claim Sales → chỉ xem sản phẩm do chính họ tạo
            if (User.HasClaim(c => c.Type == "Sale"))
            {
                var currentUserId = _userManager.GetUserId(User);
                if (product.CreateBy == currentUserId)
                {
                    return View(product);
                }
            }

            // Không thỏa → AccessDenied
            return RedirectToAction("AccessDenied", "Home");
        }


        [Authorize]
        public async Task<IActionResult> TestClaimsRolesAsync()
        {
            var roles = await _userManager.GetRolesAsync(await _userManager.GetUserAsync(User));
            return Content("Roles from UserManager: " + string.Join(", ", roles));

        }
    }
}
