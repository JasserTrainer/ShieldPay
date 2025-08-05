using MarketStore.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MarketStore.Controllers
{
    public class UserController : Controller
    {
        private readonly ShieldPayContext _context;
        private readonly IWebHostEnvironment _env;


        public UserController(ShieldPayContext contea, IWebHostEnvironment env)
        {
            _context = contea;
            _env = env;
        }


        public IActionResult Index()
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "1" && HttpContext.Session.GetString("Role") == "1")
            {
                ViewBag.Customers = _context.User.Count();
                ViewBag.Coupon = _context.Products.Count();
                ViewBag.Categorty = _context.Category.Count();
                ViewBag.Employee = _context.Testimonials.Count();
                return View(_context.Category.ToList());

            }
            else
            {
                return RedirectToAction("Login", "Home");
            }

        }

        public IActionResult SearchByName(String searchText = null)
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "1")
            {
                List<Products> getCoupons;
                if (searchText != null)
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
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }



        public IActionResult Products()
        {

            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "1")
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
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }
        public IActionResult FillterCategory(int id)
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "1")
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
            else
            {
                return RedirectToAction("Login", "Home");
            }

        }

        [HttpPost]
        public IActionResult Fillter(string name, int? categoryId = null, double? price = null)
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "1")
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
                    getProducts = _context.Products.Where(x => x.Title.Contains(name)).ToList();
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
                    getProducts = _context.Products.Where(x => x.Price <= price).ToList();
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
                    getProducts = _context.Products.Where(x => x.Price <= price && x.Title.Contains(name)).ToList();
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
                    getProducts = _context.Products.Where(item => item.CategoryId == categoryId).ToList();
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
                    getProducts = _context.Products.Where(item => item.CategoryId == categoryId && item.Title.Contains(name)).ToList();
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
                    getProducts = _context.Products.Where(item => item.CategoryId == categoryId && item.Price <= price).ToList();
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
                    x.CategoryId == categoryId).ToList();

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
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
            //return View();
        }

        public IActionResult Profile()
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "1")
            {
                var user = _context.User.Where(x => x.UserId == HttpContext.Session.GetInt32("Id")).ToList();
                var login = _context.Login.Where(x => x.UserId == HttpContext.Session.GetInt32("Id")).ToList();

                var profile = from u in user
                              join l in login
                            on u.UserId equals l.UserId
                              select new PersonProfile
                              {
                                  User = u,
                                  Login = l
                              };
                return View(profile.ElementAt(0));
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProfile(string email, string name, string phone, IFormFile image)
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "1")
            {
                var user = _context.User.Where(x => x.UserId == HttpContext.Session.GetInt32("Id")).Single();
                var login = _context.Login.Where(x => x.UserId == HttpContext.Session.GetInt32("Id")).Single();

                if (image != null)
                {
                    String wRootPath = _env.WebRootPath;

                    String fileName = Guid.NewGuid().ToString() + "_" + image.FileName;
                    var path1 = Path.Combine(wRootPath + "/Uploads", fileName);

                    using (var filestream = new FileStream(path1, FileMode.Create))
                    {
                        await image.CopyToAsync(filestream);
                    }
                    user.Image = fileName;

                }
                user.Name = name;
                user.Phone = phone;
                login.Email = email;
                //login.Password = password;
                _context.Update(login);
                _context.Update(user);
                await _context.SaveChangesAsync();
                return RedirectToAction("Profile");
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }


        public IActionResult AddToMyCart(int productId)
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "1")
            {
                var checkIfAlreadyPickThisItem = _context.CartItem.Where(item =>
                  item.CartId == HttpContext.Session.GetInt32("CartId") && item.ItemId == productId).FirstOrDefault();
                if (checkIfAlreadyPickThisItem == null)
                {
                    var prod = _context.Products.Where(z => z.ProductsId == productId).SingleOrDefault();
                    if (prod.Quantity > 0)
                    {
                        CartItem cartItemNew = new CartItem();
                        cartItemNew.CartId = HttpContext.Session.GetInt32("CartId");
                        cartItemNew.ItemId = productId;
                        cartItemNew.Quantity = 1;
                        _context.Add(cartItemNew);
                        _context.SaveChanges();
                    }

                }
                else
                {
                    var prod = _context.Products.Where(z => z.ProductsId == productId).SingleOrDefault();
                    if (checkIfAlreadyPickThisItem.Quantity <= prod.Quantity)
                    {
                        checkIfAlreadyPickThisItem.Quantity = ++checkIfAlreadyPickThisItem.Quantity;
                        _context.Update(checkIfAlreadyPickThisItem);
                        _context.SaveChanges();
                    }


                }
                return RedirectToAction("Cart", "User");
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }

        public IActionResult RemoveFromMyCart(int productId)
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "1")
            {
                var bouns = _context.CartItem.Where(x => x.ItemId == productId && x.CartId == HttpContext.Session.GetInt32("CartId")).SingleOrDefault();
                if (bouns != null)
                {
                    if (bouns.Quantity == 1)
                    {
                        _context.Remove(bouns);
                        _context.SaveChanges();
                    }
                    else
                    {
                        bouns.Quantity = --bouns.Quantity;
                        _context.Update(bouns);
                        _context.SaveChanges();
                    }

                }

                _context.SaveChanges();
                return RedirectToAction("Cart", "User");
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }
        public IActionResult DeleteCartItem(int cartItemId)
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "1")
            {
                var bouns = _context.CartItem.Where(x => x.ItemId == cartItemId && x.CartId == HttpContext.Session.GetInt32("CartId")).SingleOrDefault();
                if (bouns != null)
                {
                    //bouns.Quantity = --bouns.Quantity;
                    _context.Remove(bouns);
                    _context.SaveChanges();
                }

                _context.SaveChanges();
                return RedirectToAction("Cart", "User");
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }


        public IActionResult MyOrderDetails(int cartId)
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "1")
            {
                var customer = _context.User.Where(user => user.UserId == HttpContext.Session.GetInt32("Id")).ToList();
                var ProCus = _context.Cart.Where(cart => cart.CartId == cartId && cart.IsActive == false).ToList();
                var product = _context.CartItem.Where(item => item.CartId == cartId).ToList();
                var category = _context.Products.ToList();

                var innerJoin = from c in customer
                                join pc in ProCus
                                on c.UserId equals pc.UserId
                                join p in product
                                on pc.CartId equals p.CartId
                                join ct in category
                                on p.ItemId equals ct.ProductsId

                                select new MultiClassCartCoupn
                                {
                                    users = c,
                                    cart = pc,
                                    items = p,
                                    Products = ct
                                };
                return View(innerJoin);
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }

        public IActionResult Cart()
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "1")
            {
                var customer = _context.User.Where(user => user.UserId == HttpContext.Session.GetInt32("Id")).ToList();
                var ProCus = _context.Cart.Where(cart => cart.UserId == HttpContext.Session.GetInt32("Id") && cart.IsActive == true).ToList();
                var product = _context.CartItem.Where(item => item.CartId == HttpContext.Session.GetInt32("CartId")).ToList();
                var category = _context.Products.ToList();

                var innerJoin = from c in customer
                                join pc in ProCus
                                on c.UserId equals pc.UserId
                                join p in product
                                on pc.CartId equals p.CartId
                                join ct in category
                                on p.ItemId equals ct.ProductsId

                                select new MultiClassCartCoupn
                                {
                                    users = c,
                                    cart = pc,
                                    items = p,
                                    Products = ct
                                };
                return View(innerJoin);
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }



        }
        public IActionResult CheckOut()
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "1")
            {
                int? myCartId = HttpContext.Session.GetInt32("CartId");

                if (myCartId != null)
                {
                    var customer = _context.User.Where(user => user.UserId == HttpContext.Session.GetInt32("Id")).ToList();
                    var ProCus = _context.Cart.Where(cart => cart.UserId == HttpContext.Session.GetInt32("Id") && cart.IsActive == true).ToList();
                    var product = _context.CartItem.Where(item => item.CartId == HttpContext.Session.GetInt32("CartId")).ToList();
                    var category = _context.Products.ToList();

                    var innerJoin = from c in customer
                                    join pc in ProCus
                                    on c.UserId equals pc.UserId
                                    join p in product
                                    on pc.CartId equals p.CartId
                                    join ct in category
                                    on p.ItemId equals ct.ProductsId

                                    select new MultiClassCartCoupn
                                    {
                                        users = c,
                                        cart = pc,
                                        items = p,
                                        Products = ct
                                    };
                    return View(innerJoin);
                }
                else
                {
                    return NotFound();
                }
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }

        }
        public IActionResult Dashbord()
        {

            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "1")
            {
                return RedirectToAction("Profile", "User");
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }
        public IActionResult Reports()
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "1")
            {
                var customer = _context.User.Where(user => user.UserId == HttpContext.Session.GetInt32("Id")).ToList();
                var carts = _context.Cart.Where(cart => cart.UserId == HttpContext.Session.GetInt32("Id") && cart.IsActive == false).ToList();
                var sailing = _context.Sailing.ToList();

                var myRecentOrder = from c in customer
                                    join
                                    cat in carts on c.UserId equals cat.UserId
                                    join s in sailing on cat.CartId equals s.CartId
                                    select new OrderDetails
                                    {
                                        User = c,
                                        Cart = cat,
                                        Order = s
                                    };



                return View(myRecentOrder);
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }

        }

        [HttpPost]
        public IActionResult PayForOrder(double totalPrice)
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "1")
            {
                HttpContext.Session.SetString("total", totalPrice.ToString());
                return RedirectToAction("EnterPayment", "User");
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }

        }

        public IActionResult EnterPayment()
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "1")
            {
                double finalPrice = Double.Parse(HttpContext.Session.GetString("total"));
                ViewBag.Final = finalPrice;
                return View();
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }
        [HttpPost]
        public IActionResult PayByVisa(String visaNumber, int cvvCode)
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "1")
            {
                double finalPrice = Double.Parse(HttpContext.Session.GetString("total"));
                var findMyCard = _context.PaymentMethod.Where(card => card.VisaNumber == visaNumber
                  && card.Code == cvvCode && card.Balance >= finalPrice
                ).SingleOrDefault();
                if (findMyCard != null)
                {

                    var getMyItems = _context.Cart.Where(item =>
                    item.CartId == HttpContext.Session.GetInt32("CartId"))
                    .SingleOrDefault();

                    Sailing sailing = new Sailing();
                    sailing.CartId = HttpContext.Session.GetInt32("CartId");
                    sailing.PaymentId = findMyCard.PaymentMethodId;
                    sailing.TotalPrice = finalPrice;
                    sailing.SaleDate = DateTime.Now;
                    sailing.Revenue = finalPrice;
                    Random r = new Random();
                    int randNum = r.Next(1000000);
                    sailing.OrderCode = "#2022" + DateTime.Now.DayOfYear.ToString() + randNum + "";
                    _context.Add(sailing);

                    var customer = _context.User.Where(user => user.UserId == HttpContext.Session.GetInt32("Id")).ToList();
                    var ProCus = _context.Cart.Where(cart => cart.UserId == HttpContext.Session.GetInt32("Id") && cart.IsActive == true).ToList();
                    var product = _context.CartItem.Where(item => item.CartId == HttpContext.Session.GetInt32("CartId")).ToList();
                    var category = _context.Products.ToList();

                    var innerJoin = from c in customer
                                    join pc in ProCus
                                    on c.UserId equals pc.UserId
                                    join p in product
                                    on pc.CartId equals p.CartId
                                    join ct in category
                                    on p.ItemId equals ct.ProductsId

                                    select new MultiClassCartCoupn
                                    {
                                        users = c,
                                        cart = pc,
                                        items = p,
                                        Products = ct
                                    };

                    foreach (var iterator in innerJoin)
                    {
                        var productQuantity = _context.Products.Where(c => c.ProductsId == iterator.items.ItemId).SingleOrDefault();
                        if (productQuantity != null)
                        {
                            productQuantity.Quantity -= iterator.items.Quantity;
                            _context.Update(productQuantity);
                            _context.SaveChanges();
                        }
                    }



                    getMyItems.IsActive = false;

                    _context.Update(getMyItems);

                    findMyCard.Balance -= finalPrice;
                    _context.Update(findMyCard);

                    _context.SaveChanges();


                    var paymentGetWay = _context.PaymentMethod.Where(visa => visa.VisaNumber == "996212359809"
                    && visa.Code == 114).SingleOrDefault();
                    if (paymentGetWay != null)
                    {
                        paymentGetWay.Balance += finalPrice;
                        _context.Update(paymentGetWay);
                        _context.SaveChanges();
                    }


                    return RedirectToAction("Reports");

                }
                else
                {
                    return RedirectToAction("EnterPayment");
                }
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }

        }


        [HttpPost]
        public IActionResult PayByPayPal(String email, string passwod)
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "1")
            {
                double finalPrice = Double.Parse(HttpContext.Session.GetString("total"));
                var findMyCard = _context.PaymentMethod.Where(card => card.Email == email
                  && card.Password == passwod && card.Balance >= finalPrice
                ).SingleOrDefault();
                if (findMyCard != null)
                {

                    var getMyItems = _context.Cart.Where(item =>
                    item.CartId == HttpContext.Session.GetInt32("CartId"))
                    .SingleOrDefault();

                    Sailing sailing = new Sailing();
                    sailing.CartId = HttpContext.Session.GetInt32("CartId");
                    sailing.PaymentId = findMyCard.PaymentMethodId;
                    sailing.TotalPrice = finalPrice;
                    sailing.SaleDate = DateTime.Now;
                    sailing.Revenue = finalPrice;
                    Random r = new Random();
                    int randNum = r.Next(1000000);
                    sailing.OrderCode = "#2022" + DateTime.Now.DayOfYear.ToString() + randNum + "";

                    _context.Add(sailing);


                    var customer = _context.User.Where(user => user.UserId == HttpContext.Session.GetInt32("Id")).ToList();
                    var ProCus = _context.Cart.Where(cart => cart.UserId == HttpContext.Session.GetInt32("Id") && cart.IsActive == true).ToList();
                    var product = _context.CartItem.Where(item => item.CartId == HttpContext.Session.GetInt32("CartId")).ToList();
                    var category = _context.Products.ToList();

                    var innerJoin = from c in customer
                                    join pc in ProCus
                                    on c.UserId equals pc.UserId
                                    join p in product
                                    on pc.CartId equals p.CartId
                                    join ct in category
                                    on p.ItemId equals ct.ProductsId

                                    select new MultiClassCartCoupn
                                    {
                                        users = c,
                                        cart = pc,
                                        items = p,
                                        Products = ct
                                    };

                    foreach (var iterator in innerJoin)
                    {
                        var productQuantity = _context.Products.Where(c => c.ProductsId == iterator.items.ItemId).SingleOrDefault();
                        if (productQuantity != null)
                        {
                            productQuantity.Quantity -= iterator.items.Quantity;
                            _context.Update(productQuantity);
                            _context.SaveChanges();
                        }
                    }

                    getMyItems.IsActive = false;

                    _context.Update(getMyItems);

                    findMyCard.Balance -= finalPrice;
                    _context.Update(findMyCard);

                    _context.SaveChanges();

                    var paymentGetWay = _context.PaymentMethod.Where(visa => visa.VisaNumber == "996212359809"
                          && visa.Code == 114).SingleOrDefault();
                    if (paymentGetWay != null)
                    {
                        paymentGetWay.Balance += finalPrice;
                        _context.Update(paymentGetWay);
                        _context.SaveChanges();
                    }


                    return RedirectToAction("Reports");

                }
                else
                {
                    return BadRequest();
                }
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }


        }
        public IActionResult AddTestimonals()
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "1")
            {
                return View();
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }
        [HttpPost]
        public IActionResult AddTestimonals(String userText)
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "1")
            {
                Testimonials testimonials = new Testimonials();
                testimonials.Comment = userText;
                testimonials.Title = "My Opinion";
                testimonials.UserId = (int)HttpContext.Session.GetInt32("Id");
                _context.Add(testimonials);
                _context.SaveChanges();
                return RedirectToAction("Index", "User");
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }


        public IActionResult WishList()
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "1")
            {
                var wishList = _context.WishList.Where(x => x.OwnerId == HttpContext.Session.GetInt32("Id")).SingleOrDefault();
                if (wishList != null)
                {
                    var wishItems = _context.WishListItem.Where(y => y.WishListId == wishList.WishListId).ToList();
                    var products = _context.Products.ToList();

                    var innerjoinWish = from p in products
                                        join w in wishItems
                                      on p.ProductsId equals w.ItemId
                                        select new WishItems
                                        {
                                            Products = p,
                                            WishListItem = w
                                        };
                    return View(innerjoinWish);
                }
                else
                {
                    WishList wow = new WishList();
                    wow.OwnerId = HttpContext.Session.GetInt32("Id");

                    _context.Add(wow);
                    _context.SaveChanges();
                    return RedirectToAction("WishList");
                }
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
            // return View();
        }
        public IActionResult InsertToWishList(int id)
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "1")
            {
                var wishList = _context.WishList.Where(x => x.OwnerId == HttpContext.Session.GetInt32("Id")).SingleOrDefault();
                if (wishList != null)
                {
                    var checkItem = _context.WishListItem.Where(z => z.WishListId == wishList.WishListId
                    && z.ItemId == id).SingleOrDefault();
                    if (checkItem == null)
                    {
                        WishListItem listItem = new WishListItem();
                        listItem.WishListId = wishList.WishListId;
                        listItem.ItemId = id;
                        _context.Add(listItem);
                        _context.SaveChanges();
                    }

                }
                return RedirectToAction("WishList");
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }

        }

       

        public IActionResult RemoveFromWishList(int id)
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null && HttpContext.Session.GetString("Role") == "1")
            {
                var wishList = _context.WishList.Where(x => x.OwnerId == HttpContext.Session.GetInt32("Id")).SingleOrDefault();
                if (wishList != null)
                {
                    var checkItem = _context.WishListItem.Where(z => z.WishListId == wishList.WishListId
                    && z.ItemId == id).SingleOrDefault();
                    if (checkItem != null)
                    {

                        _context.Remove(checkItem);
                        _context.SaveChanges();
                    }

                }

                return RedirectToAction("WishList");
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Index", "Home");
        }

    }
}

