using AutoMapper;
using LibraryManagementSystem.Application.DTOs;
using LibraryManagementSystem.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class MappingTestController : ControllerBase
    {
        private readonly IMapper _mapper;

        public MappingTestController(IMapper mapper)
        {
            _mapper = mapper;
        }

        [HttpGet("test-book-mapping")]
        public IActionResult TestBookMapping()
        {

            var book = new Book
            {
                Id = Guid.NewGuid(),
                Title = "Clean Architecture",
                Author = "Robert C. Martin",
                ISBN = "978-0134494166",
                PublishedYear = 2017,
                StockQuantity = 12,
                CategoryId = Guid.NewGuid(),
                Category = new Category
                {
                    Id = Guid.NewGuid(),
                    Name = "Software Engineering"
                }
            };


            var dto = _mapper.Map<BookDto>(book);


            return Ok(dto);


        }



        [HttpGet("test-reverse-book-mapping")]
        public IActionResult TestReverseBookMapping()
        {
            var dto = new BookDto
            {
                Id = Guid.NewGuid(),
                Title = "The Pragmatic Programmer",
                Author = "Andrew Hunt & David Thomas",
                ISBN = "978-0201616224",
                PublishedYear = 1999,
                StockQuantity = 8,
                CategoryId = Guid.NewGuid(),
                CategoryName = "Software Design"
            };


            var entity = _mapper.Map<Book>(dto);

            return Ok(entity);
        }

    }

}
