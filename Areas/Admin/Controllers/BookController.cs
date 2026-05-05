using BooksSpring2026.Data;
using BooksSpring2026.Models;
using BooksSpring2026.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BooksSpring2026.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BookController : Controller
    {
        private readonly BooksDbContext _dbContext;

        private IWebHostEnvironment _environment;

        public BookController(BooksDbContext dbContext, IWebHostEnvironment environment)//dependency injection
        {
            _dbContext = dbContext;
            _environment = environment;
        }

        public IActionResult Index()
        {
            var listOfBooks = _dbContext.Books.ToList();

            return View(listOfBooks);
        }

        [HttpGet]
        public IActionResult Create()
        {
            IEnumerable<SelectListItem> listOfCategories = _dbContext.Categories.ToList().Select(
                o => new SelectListItem 
                {Text=o.Name, 
                Value=o.CategoryID.ToString()
                });

            //Projection: taking a object of a certain data type and projecting it (transforming it) to something else

            //ViewBag.ListOfCategories = listOfCategories;//pluggged in the set of SelectListItems into the Viewbag's ListOfCategories variable

            //ViewData["ListOfCategoriesVD"] = listOfCategories;

            //ViewModel: A ViewModel is used to support a complex view when the view is supposed to display data from multiple models.

            BookWithCategoriesVM bookWithCategoriesVMobj = new BookWithCategoriesVM();

            bookWithCategoriesVMobj.Book = new Book();  

            bookWithCategoriesVMobj.ListOfCategories = listOfCategories;

            return View(bookWithCategoriesVMobj);
        }

        [HttpPost]
        public IActionResult Create(BookWithCategoriesVM bookWithCategoriesVMobj, IFormFile imgFile)
        {
            if (ModelState.IsValid)
            {
                string wwwrootPath = _environment.WebRootPath;

                if(imgFile != null)
                {
                    using (var fileStream = new FileStream(Path.Combine(wwwrootPath, @"Images\" + imgFile.FileName), FileMode.Create))
                    {
                        imgFile.CopyTo(fileStream);//saves the file in the specified location
                    } 

                    //save the url in the Book model
                    bookWithCategoriesVMobj.Book.ImgUrl = @"\Images\" + imgFile.FileName;
                }

                _dbContext.Books.Add(bookWithCategoriesVMobj.Book);
                _dbContext.SaveChanges();
                return RedirectToAction("Index"); //can write it as ("Index, "Book") but not required
            }

            return View(bookWithCategoriesVMobj);//if the model is invalid, the form will be displayed with the appropriate error message
        }

        public IActionResult Edit(int id)
        {

            Book book = _dbContext.Books.Find(id);

            IEnumerable<SelectListItem> listOfCategories = _dbContext.Categories.ToList().Select(
                o => new SelectListItem
                {
                    Text = o.Name,
                    Value = o.CategoryID.ToString()
                });


            BookWithCategoriesVM bookWithCategoriesVM = new BookWithCategoriesVM();

            bookWithCategoriesVM.Book = book;

            bookWithCategoriesVM.ListOfCategories = listOfCategories;

            return View(bookWithCategoriesVM);
            



        }

        [HttpPost]

        public IActionResult Edit(BookWithCategoriesVM bookWithCategoriesVMobj, IFormFile? imgFile)
        {
            string wwwrootPath = _environment.WebRootPath;
            if (ModelState.IsValid)
            {
                if (imgFile != null)
                {
                    if(!string.IsNullOrEmpty(bookWithCategoriesVMobj.Book.ImgUrl))
                    {
                        var oldImgPath = oldImgPath.Combine(wwwrootPath, bookWithCategoriesVMobj.Book.ImgUrl.TrimStart('\\'));


                        if (System.IO.File.Exists(oldImgPath))
                        {
                            System.IO.File.Delete(oldImgPath);



                        }



                    }

                    using (var fileStream = new FileStream(Path.Combine(wwwrootPath, @"\Images\" + imgFile.FileName), FileMode.Create))
                    {

                        imgFile.CopyTo(fileStream);

                    }

                    bookWithCategoriesVMobj.Book.ImgUrl = @"\Images" + imgFile.FileName; 

                }

                _dbContext.Books.Update(bookWithCategoriesVMobj.Book);
                _dbContext.SaveChanges();

                return RedirectToAction("Index");

            }

            return ErrorViewModel(bookWithCategoriesVMobj);

        }
    }
}
