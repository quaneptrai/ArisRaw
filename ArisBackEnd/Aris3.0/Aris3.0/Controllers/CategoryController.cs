    using Aris3._0.Application.DTOs;
    using Aris3._0.Application.Interface.Repositories;
    using Aris3._0.Application.Interface.Service;
    using Aris3._0.Domain.Entities;
    using Aris3._0.Infrastructure.Data.Context;
    using AutoMapper;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using Newtonsoft.Json.Linq;
    using OpenQA.Selenium;
    using OpenQA.Selenium.Chrome;
    using OpenQA.Selenium.Support.UI;
    using SeleniumExtras.WaitHelpers;
    using System.Runtime.InteropServices;
using System.Threading.Tasks;

    namespace Aris3._0.Controllers
    {
        [Route("api/[controller]")]
        [ApiController]
        public class CategoryController : ControllerBase
        {
            private readonly HttpClient client;
            private readonly ArisDbContext dbContext;
            private readonly IMapper mapper;
            private readonly ICategoryService categoryRepository;

            public CategoryController(HttpClient client, ArisDbContext dbContext, IMapper mapper,ICategoryService categoryRepository)
            {
                this.client = client;
                this.dbContext = dbContext;
                this.mapper = mapper;
                this.categoryRepository = categoryRepository;
            }
            [HttpGet]
            public async Task<IActionResult> GetAllNewUpdateCategory()
            {
               var cate = await categoryRepository.FetchCategoriesFromApiAsync();
               return Ok(cate);
            }
        [HttpDelete("delete-all")]
        public async Task<IActionResult> DeleteAllCategories()
        {
            var categories = await dbContext.Categories.ToListAsync();
            if (categories.Count == 0)
            {
                return NotFound("No categories found to delete.");
            }
            dbContext.Categories.RemoveRange(categories);
            await dbContext.SaveChangesAsync();
            return Ok("All categories have been deleted.");
        }
        [HttpPut("update-categories")]
        public async Task<IActionResult> UpdateCategories()
        {
            var result = await categoryRepository.UpdateCategoriesToDbAsync();
            return Ok(result);
        }
    }
    }
