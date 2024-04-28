using Books.DataAccessLayer.Infrastructure.IRepository;
using Books.DataAccessLayer.Migrations;
using Books.Models;
using Books.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;

namespace Books.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public HomeController(ILogger<HomeController> logger,
            IUnitOfWork unitOfWork,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment webHostEnvironment,
            SignInManager<ApplicationUser> signInManager)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _webHostEnvironment = webHostEnvironment;
            _signInManager = signInManager;
        }


        public IActionResult GetAllBooks()
        {
            
            var books = _unitOfWork.Books.GetAll(includeProperties: "Category");
            return Json(books);

        }

        public IActionResult Index()
        {
            IEnumerable<Category> categories = _unitOfWork.Categories.GetAll();
            return View(categories);
        }

        [HttpGet]
        public IActionResult BookDetail(int id)
        {

            BooksCheckVM vm = new BooksCheckVM();

            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);

            var bkCheck = _unitOfWork.BooksChecks.GetAll().Where(x => x.BookId == id && x.ApplicationUserId == claims.Value && x.ActualCheckoutDate == null).OrderBy(x => x.Id).LastOrDefault();

            if (bkCheck != null)
            {
                vm.IsChecked = true;
            }
            else
            {
                vm.IsChecked = false;
            }

            vm.Book = _unitOfWork.Books.Get(x => x.BookId == id, includeProperties: "Category");
            vm.BookCheck.BookId = id;

            return View(vm);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult BookDetail(BooksCheckVM vm)
        {
            if (ModelState.IsValid)
            {

                var book = _unitOfWork.Books.Get(x => x.BookId == vm.BookCheck.BookId);

                if(book.BookQuantity > 0)
                {

                    var claimsIdentity = (ClaimsIdentity)User.Identity;
                    var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
                    vm.BookCheck.ApplicationUserId = claims.Value;

                    var currentDate = DateTime.Now;
                    var checkoutDate = currentDate.AddMonths(1);
                    vm.BookCheck.CheckedInDate = int.Parse(currentDate.ToString("yyyyMMdd"));
                    vm.BookCheck.ExpectedCheckoutDate = int.Parse(checkoutDate.ToString("yyyyMMdd"));

                    _unitOfWork.BooksChecks.Add(vm.BookCheck);
                    _unitOfWork.Books.DecreaseQuantity(book, 1);
                    _unitOfWork.Save();
                    return RedirectToAction("Index");

                }
                else
                {
                    TempData["error"] = "Book Out of Stock";
                    return RedirectToAction("Index");
                }

                
            }

            return View(vm);
        }


        public IActionResult BooksByCategory(int? id)
        {

            if(id == null)
            {
                var books = _unitOfWork.Books.GetAll();
                return Json(books);
            }
            else
            {
                var categories = _unitOfWork.Categories.GetAll().Where(x => x.CategoryId == id).Select(x => x.CategoryId);
                var books = _unitOfWork.Books.GetAll().Where(x => categories.Contains(x.CategoryId));
                return Json(books);
            }

        }


        [HttpGet]
        public async Task<IActionResult> Account()
        {
            //var claimsIdentity = (ClaimsIdentity)User.Identity;
            //var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);

            //var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            AccountVM vm = new AccountVM();

            vm.ApplicationUser = await _userManager.GetUserAsync(User);

            //var getResult = _userManager.FindByIdAsync(GetUserId());

            //if (getResult.IsCompletedSuccessfully)
            //{
            //    return View(getResult.Result);
            //}
            //else
            //{
            //    return NotFound();
            //}

            return View(vm);

            //var appUser = _unitOfWork.ApplicationUsers.Get(x => x.Id == user.Id);

            
        }


        [HttpPost]
        public async Task<IActionResult> InformationChange(ApplicationUser usr, IFormFile? file)
        {

            if (ModelState.IsValid)
            {

                //var claimsIdentity = (ClaimsIdentity)User.Identity;
                //var claims =fy claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);

                //var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                //ApplicationUser user = await _userManager.FindByIdAsync(GetUserId());

                var user = await _userManager.GetUserAsync(User);

                if (file != null)
                {


                    if(user.ProfilePic != null)
                    {
                        var oldImage = Path.Combine(_webHostEnvironment.WebRootPath, user.ProfilePic.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImage))
                        {
                            System.IO.File.Delete(oldImage);
                        }
                    }

                    var path = Path.Combine(_webHostEnvironment.WebRootPath, "ProfileImages");
                    var filename = Guid.NewGuid().ToString() + "-" + file.FileName;
                    var filepath = Path.Combine(path, filename);
                    using (var stream = new FileStream(filepath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }

                    user.ProfilePic = @"\ProfileImages\" + filename;

                }

                user.FirstName = usr.FirstName;
                user.LastName = usr.LastName;

                var result = await _userManager.UpdateAsync(user);

                if (!result.Succeeded)
                {
                    TempData["error"] = "Something went wrong";
                    return RedirectToAction("Account");
                }
                else
                {
                    return RedirectToAction("Account");
                }

            }

            return RedirectToAction("Account");

        }


        [HttpPost]
        public async Task<IActionResult> PasswordChange(AccountVM vm)
        {

            if (ModelState.IsValid)
            {

                var user = await _userManager.GetUserAsync(User);

                var result = await _userManager.ChangePasswordAsync(user, vm.Password.CurrentPassword, vm.Password.NewPassword);

                if (!result.Succeeded)
                {
                    TempData["error"] = "Something went wrong";
                    return View("Account");
                }
                else
                {
                    TempData["success"] = "Password Changed Successfully";
                    await _signInManager.RefreshSignInAsync(user);
                    return View("Account");
                }

            }

            return View("Account");

        }



        public async Task<IActionResult> GetUser()
        {
            var user = await _userManager.GetUserAsync(User);
            return Json(user);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}




//DateTime currentDate = DateTime.Now;
//int dateKey = int.Parse(currentDate.ToString("yyyyMMdd"));
//Console.WriteLine("Current Date: " + currentDate);
//Console.WriteLine("Date Key (integer): " + dateKey);


//string dateKeyString = dateKey.ToString();
//DateTime parsedDate;
//if (DateTime.TryParseExact(dateKeyString, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out parsedDate))
//{
//    Console.WriteLine("Parsed Date: " + parsedDate);
//}
//else
//{
//    Console.WriteLine("Failed to parse date key.");
//}