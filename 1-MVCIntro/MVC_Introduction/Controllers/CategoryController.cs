using Microsoft.AspNetCore.Mvc;
using MVC_Introduction.Data;
using MVC_Introduction.Models.Context;
using MVC_Introduction.Repositories.Abstracts;
using MVC_Introduction.Repositories.Concretes;
using MVC_Introduction.Utils;

namespace MVC_Introduction.Controllers
{
    public class CategoryController : Controller
    {


        //Dependency Injection
        private readonly ICategoryRepository _categoryRepository;

        public CategoryController(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }



        public IActionResult Index()
        {
            ////Fake categories
            //var fakeCategories = CategoryData.FakeCategories.ToList();
            ////Original categories
            //var originalCategories = DatabaseSingleton.Context.Categories.ToList();

            //FakeCategoryRepository fakeCategoryRepository = new FakeCategoryRepository();
            //CategoryRepository categoryRepository=new CategoryRepository();

            //var fakeCategories = fakeCategoryRepository.GetCategories();
            //var originalCategories=categoryRepository.GetCategories();

            var categories = _categoryRepository.GetCategories();

            return View();
        }
    }
}
