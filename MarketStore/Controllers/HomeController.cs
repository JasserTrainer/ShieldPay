using Aspose.Email;
using Aspose.Email.Clients;
using Aspose.Email.Clients.Smtp;
using MarketStore.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace MarketStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ShieldPayContext _context;
        private readonly IWebHostEnvironment _env;
        public HomeController(ILogger<HomeController> logger, ShieldPayContext contea, IWebHostEnvironment webHostEnvironment)
        {
            _logger = logger;
            _context = contea;
            _env = webHostEnvironment;
        }

        public IActionResult Index()
        {
            ViewBag.Customers = _context.User.Count();
            ViewBag.Coupon = _context.Products.Count();
            ViewBag.Categorty = _context.Category.Count();
            ViewBag.Employee = _context.Testimonials.Count();
            return View(_context.Category.ToList());
        }
        public IActionResult AboutUs()
        {
            var usersFeed = _context.Testimonials.Where(X=>X.IsAccepted==true).ToList();
            var usersInfo = _context.User.ToList();
            var innerJoin = from customer in usersInfo
                            join testimanal in usersFeed
                            on customer.UserId equals testimanal.UserId

                            select new UserTestimonials
                            {
                                customers = customer,
                                review = testimanal,

                            };
            return View(innerJoin);
        }
        public IActionResult ContactUs()
        {
            return View();
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult UserLogin(string usermail, string password)
        {
            using (MD5 md5Hash = MD5.Create())
            {
                string hash = GetMd5Hash(md5Hash, GetMd5Hash(md5Hash, password));
                password = hash;
                
            }
            var auth = _context.Login
                 .Where(x => x.Email.Equals(usermail) && x.Password.Substring(0,32) == password).FirstOrDefault();
            if (auth != null)
            {

                Random random = new Random();
                int voce = random.Next(11111, 99999);
                Verification verification = new Verification();
                verification.Email = usermail;
                verification.ExpireDate = DateTime.UtcNow.AddMinutes(4);
                verification.Code = voce.ToString();
                _context.Add(verification);
                _context.SaveChanges();
                SendOtpViaEmail(usermail, voce.ToString()); 
                HttpContext.Session.SetInt32("Id", (int)auth.UserId);
                HttpContext.Session.SetString("Email", usermail);
                HttpContext.Session.SetString("Dir", "Login");
                HttpContext.Session.SetString("Role", auth.RoleId+"");
                return RedirectToAction("ConfirmOTP");
            }

            return View("Login");
        }
        public IActionResult ResetPassword()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ResetPassword(string email, string newPassword, string confirmPassword, string phone)
        {
            var auth = _context.Login
                 .Where(x => x.Email == email ).FirstOrDefault();
            if (auth != null)
            {
                var user = _context.User.Where(p => p.Phone == phone && p.UserId== auth.UserId).SingleOrDefault();
                if (user != null)
                {
                    Random random = new Random();
                    int voce = random.Next(11111, 99999);
                    Verification verification = new Verification();
                    verification.Email = email;
                    verification.ExpireDate = DateTime.UtcNow.AddMinutes(4);
                    verification.Code = voce.ToString();
                    _context.Add(verification);
                    _context.SaveChanges();
                    SendOtpViaEmail(email, voce.ToString());
                    HttpContext.Session.SetInt32("authId", auth.LoginId);
                    HttpContext.Session.SetString("Email", email);
                    HttpContext.Session.SetString("Dir", "Reset");
                    HttpContext.Session.SetString("Password", newPassword);
                    return RedirectToAction("ConfirmOTP");
                    
                }
                else
                {
                    return RedirectToAction("ResetPassword");
                }
             
            }
            return View();
        }
        public IActionResult Registration()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Registration(string Name,IFormFile Image,string code, string PhoneNumber, int Age,string Email, string Password)
        {
            if (ModelState.IsValid)
            {
                if (Image != null)
                {
                    string wRootPath = _env.WebRootPath;
                    string fileName = Guid.NewGuid().ToString() + "_" + Image.FileName;
                    var path = Path.Combine(wRootPath + "/Uploads", fileName);
                    using (var filestream = new FileStream(path, FileMode.Create))
                    {
                        await Image.CopyToAsync(filestream);
                    }
                    User u =new User();
                    u.Image = fileName;
                    u.Phone = code+ PhoneNumber;    
                    u.Age = Age;
                    u.Name = Name;  
                    _context.Add(u);
                    await _context.SaveChangesAsync();
                    Login userCredintails = new Login();
                    userCredintails.Email =Email;

                    using (MD5 md5Hash = MD5.Create())
                    {
                        string hash = GetMd5Hash(md5Hash,GetMd5Hash(md5Hash,Password))+ Guid.NewGuid().ToString();
                        userCredintails.Password= hash;
                       
                    }
                    userCredintails.RoleId = 1;
                    userCredintails.UserId = _context.User.OrderByDescending(x => x.UserId)
                        .FirstOrDefault().UserId;
                    _context.Login.Add(userCredintails);
                    await _context.SaveChangesAsync();
                    Random random = new Random();
                    int voce = random.Next(11111, 99999);
                    Verification verification = new Verification();
                    verification.Email = Email;
                    verification.ExpireDate = DateTime.UtcNow.AddMinutes(4);
                    verification.Code = voce.ToString();
                    _context.Add(verification);
                    _context.SaveChanges();
                    SendOtpViaEmail(Email,voce.ToString());
                    HttpContext.Session.SetString("Email",Email);
                    HttpContext.Session.SetString("Dir", "Register");
                    return RedirectToAction("ConfirmOTP");
                    //return RedirectToAction("Login", "Home");
                }

            }
            return RedirectToAction("Index", "Home");
        }
        public IActionResult ConfirmOTP()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ConfirmOTP(string otp)
        {
          string dir = HttpContext.Session.GetString("Dir");
          var verific = _context.Verification.Where(x => x.Code == otp && x.Email==HttpContext.Session.GetString("Email")
          && x.ExpireDate > DateTime.UtcNow).FirstOrDefault();
          if (verific != null)
          {
                if(dir == "Login")
                {
                    if(HttpContext.Session.GetString("Role") == "1")
                    {
                        return RedirectToAction("Index", "User");
                    }
                    else if(dir == "Reset")
                    {
                        var auth = _context.Login.Where(x => x.LoginId == (int)HttpContext.Session.GetInt32("authId")).SingleOrDefault();
                        if(auth!= null)
                        {
                            using (MD5 md5Hash = MD5.Create())
                            {
                                string hash = GetMd5Hash(md5Hash, GetMd5Hash(md5Hash, HttpContext.Session.GetString("Password"))) + Guid.NewGuid().ToString();
                                auth.Password = hash;

                            }

                            _context.Update(auth);
                            _context.SaveChanges();
                        }
                        return RedirectToAction("Login", "Home");
                    }
                    else
                    {
                        return RedirectToAction("Index", "Admin");
                    }
                    
                }
                else
                {
                    return RedirectToAction("Login");

                }
          }

            return RedirectToAction("Login");
        }
        static string GetMd5Hash(MD5 md5Hash, string input)
        {
            // Convert the input string to a byte array and compute the hash.
            byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(input));
            StringBuilder sBuilder = new StringBuilder();
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }
            return sBuilder.ToString();
        }
        public IActionResult SearchByName(string searchText = null)
        {
            List<Products> getCoupons;
            if (searchText != null && searchText != null)
            {
                getCoupons = _context.Products.Where(item => item.Title.Contains(searchText)).ToList();
                var couponCategory = _context.Category.ToList();
                ViewBag.Funds = couponCategory;
                var innerJoin = from type in couponCategory
                                join tick in getCoupons
                                on type.CategoryId equals tick.CategoryId

                                select new ProCategory
                                {
                                    category = type,
                                    product = tick,
                                };
                return View("Products", innerJoin);
            }
            else
            {
                return RedirectToAction("Products", "User");
            }
        }
        public IActionResult Products()
        {
            
                var couponDats = _context.Products.ToList();
                var couponCategory = _context.Category.ToList();
              
                ViewBag.Funds = couponCategory;
                if (couponDats != null)
                {
                    var innerJoin = from type in couponCategory
                                    join coupon in couponDats
                                    on type.CategoryId equals coupon.CategoryId

                                    select new ProCategory
                                    {
                                        category = type,
                                        product = coupon,
                                    };
                    return View(innerJoin);
                }
            return RedirectToAction("Index");
        }
        public IActionResult FillterCategory(int id)
        {

            List<Products> getProducts;
            getProducts = _context.Products.Where(item => item.CategoryId == id).ToList();
            var Category = _context.Category.ToList();
            ViewBag.Funds = Category;
            var innerJoin = from type in Category
                            join product in getProducts
                            on type.CategoryId equals product.CategoryId

                            select new ProCategory
                            {
                                category = type,
                                product = product,
                            };
            return View("Products", innerJoin);





        }

        [HttpPost]
        public IActionResult Fillter(string name,int? categoryId = null, double? price = null)
        {
            if (categoryId == null && price == null && name == null)
            {
                List<Products> getProducts;
                getProducts = _context.Products.ToList();
                var Category = _context.Category.ToList();
                ViewBag.Funds = Category;
                var innerJoin = from type in Category
                                join product in getProducts
                                on type.CategoryId equals product.CategoryId

                                select new ProCategory
                                {
                                    category = type,
                                    product = product,
                                };
                return View("Products", innerJoin);
            }
            else if (categoryId == null && price == null && name != null)
            {
                List<Products> getProducts;
                getProducts = _context.Products.Where(x=>x.Title.Contains(name)).ToList();
                var Category = _context.Category.ToList();
                ViewBag.Funds = Category;
                var innerJoin = from type in Category
                                join product in getProducts
                                on type.CategoryId equals product.CategoryId

                                select new ProCategory
                                {
                                    category = type,
                                    product = product,
                                };
                return View("Products", innerJoin);
            }
            else if (categoryId == null && price != null && name == null)
            {
                List<Products> getProducts;
                getProducts = _context.Products.Where(x => x.Price<= price ).ToList();
                var Category = _context.Category.ToList();
                ViewBag.Funds = Category;
                var innerJoin = from type in Category
                                join product in getProducts
                                on type.CategoryId equals product.CategoryId

                                select new ProCategory
                                {
                                    category = type,
                                    product = product,
                                };
                return View("Products", innerJoin);
            }
            else if (categoryId == null && price != null && name != null)
            {
                List<Products> getProducts;
                getProducts = _context.Products.Where(x => x.Price <= price && x.Title.Contains(name) ).ToList();
                var Category = _context.Category.ToList();
                ViewBag.Funds = Category;
                var innerJoin = from type in Category
                                join product in getProducts
                                on type.CategoryId equals product.CategoryId

                                select new ProCategory
                                {
                                    category = type,
                                    product = product,
                                };
                return View("Products", innerJoin);
            }
            else if (categoryId != null && price == null && name == null)
            {
                List<Products> getProducts;
                getProducts = _context.Products.Where(item => item.CategoryId == categoryId ).ToList();
                var Category = _context.Category.ToList();
                ViewBag.Funds = Category;
                var innerJoin = from type in Category
                                join product in getProducts
                                on type.CategoryId equals product.CategoryId

                                select new ProCategory
                                {
                                    category = type,
                                    product = product,
                                };
                return View("Products", innerJoin);
            }
            else if (categoryId != null && price == null && name != null)
            {
                List<Products> getProducts;
                getProducts = _context.Products.Where(item => item.CategoryId == categoryId &&  item.Title.Contains(name) ).ToList();
                var Category = _context.Category.ToList();
                ViewBag.Funds = Category;
                var innerJoin = from type in Category
                                join product in getProducts
                                on type.CategoryId equals product.CategoryId

                                select new ProCategory
                                {
                                    category = type,
                                    product = product,
                                };
                return View("Products", innerJoin);
            }
            else if (categoryId != null && price != null && name == null)
            {
                List<Products> getProducts;
                getProducts = _context.Products.Where(item => item.CategoryId == categoryId && item.Price<= price ).ToList();
                var Category = _context.Category.ToList();
                ViewBag.Funds = Category;
                var innerJoin = from type in Category
                                join product in getProducts
                                on type.CategoryId equals product.CategoryId

                                select new ProCategory
                                {
                                    category = type,
                                    product = product,
                                };
                return View("Products", innerJoin);
            }
            else
            {
                List<Products> getProducts;
                getProducts = _context.Products.Where(x => x.Price <= price && x.Title.Contains(name) && 
                x.CategoryId == categoryId ).ToList();
               
                var Category = _context.Category.ToList();
                ViewBag.Funds = Category;
                var innerJoin = from type in Category
                                join product in getProducts
                                on type.CategoryId equals product.CategoryId

                                select new ProCategory
                                {
                                    category = type,
                                    product = product,
                                };
                return View("Products", innerJoin);
            }
            //return View();
        }

        [NonAction]
        static void SendOtpViaEmail(string email, string code)
        {
            // Create a new instance of MailMessage class
            MailMessage message = new MailMessage();

            // Set subject of the message, body and sender information
            message.Subject = "Verficiation Code";
            message.Body = "Use this Following Code  \n " + code + "\nto Confirm Your Opertaion Kindly Remindrer it's valid for 4 minutes since now";
            message.From = new MailAddress("Bisho232323@outlook.com", "Tickiet Store", false);
            // Add To recipients and CC recipients
            message.To.Add(new MailAddress(email, "Recipient 1", false));

            // Create an instance of SmtpClient class
            SmtpClient client = new SmtpClient();

            // Specify your mailing Host, Username, Password, Port # and Security option
            client.Host = "smtp.office365.com";
            client.Username = "Bisho232323@outlook.com";
            client.Password = "Z3160@Bisho";
            client.Port = 587;
            client.SecurityOptions = SecurityOptions.SSLExplicit;
            try
            {
                // Send this email
                client.Send(message);
            }
            catch (Exception ex)
            {
                Trace.WriteLine(ex.ToString());
            }


        }
    }
}
