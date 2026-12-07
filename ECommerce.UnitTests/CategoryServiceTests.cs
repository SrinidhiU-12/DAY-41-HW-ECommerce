
using ECommerce.Application.DTOs.Categories;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Application.Services;
using ECommerce.Domain.Entities;
using Moq;
using Xunit;

namespace ECommerce.UnitTests
{
    public class CategoryServiceTests
    {
        private readonly Mock<ICategoryRepository> _repositoryMock;
        private readonly CategoryService _categoryService;

        public CategoryServiceTests()
        {
            _repositoryMock = new Mock<ICategoryRepository>();
            _categoryService = new CategoryService(_repositoryMock.Object);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAllCategories()
        {
            var categories = new List<Category>
            {
                new Category
                {
                    CategoryId = 1,
                    CategoryName = "Electronics",
                    Description = "Electronic products",
                    IsActive = true
                }
            };

            _repositoryMock
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(categories);

            var result = await _categoryService.GetAllAsync();

            Assert.Single(result);
            Assert.Equal("Electronics", result[0].CategoryName);
        }

        [Fact]
        public async Task GetByIdAsync_WhenCategoryExists_ReturnsCategory()
        {
            var category = new Category
            {
                CategoryId = 1,
                CategoryName = "Electronics",
                IsActive = true
            };

            _repositoryMock
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(category);

            var result = await _categoryService.GetByIdAsync(1);

            Assert.NotNull(result);
            Assert.Equal("Electronics", result.CategoryName);
        }

        [Fact]
        public async Task GetByIdAsync_WhenCategoryDoesNotExist_ReturnsNull()
        {
            _repositoryMock
                .Setup(r => r.GetByIdAsync(99))
                .ReturnsAsync((Category?)null);

            var result = await _categoryService.GetByIdAsync(99);

            Assert.Null(result);
        }

        [Fact]
        public async Task CreateAsync_WithValidData_CreatesCategory()
        {
            var dto = new CreateCategoryDto
            {
                CategoryName = "  Books  ",
                Description = "Books and guides"
            };

            _repositoryMock
                .Setup(r => r.GetByNameAsync("  Books  "))
                .ReturnsAsync((Category?)null);

            _repositoryMock
                .Setup(r => r.AddAsync(It.IsAny<Category>()))
                .Returns(Task.CompletedTask);

            _repositoryMock
                .Setup(r => r.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            var result = await _categoryService.CreateAsync(dto);

            Assert.Equal("Books", result.CategoryName);
            Assert.True(result.IsActive);

            _repositoryMock.Verify(
                r => r.AddAsync(It.Is<Category>(
                    c => c.CategoryName == "Books")),
                Times.Once);

            _repositoryMock.Verify(
                r => r.SaveChangesAsync(),
                Times.Once);
        }

        [Fact]
        public async Task CreateAsync_WhenCategoryAlreadyExists_ThrowsException()
        {
            var dto = new CreateCategoryDto
            {
                CategoryName = "Books"
            };

            _repositoryMock
                .Setup(r => r.GetByNameAsync("Books"))
                .ReturnsAsync(new Category
                {
                    CategoryId = 1,
                    CategoryName = "Books"
                });

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _categoryService.CreateAsync(dto));
        }

        [Fact]
        public async Task UpdateAsync_WhenCategoryExists_UpdatesCategory()
        {
            var category = new Category
            {
                CategoryId = 1,
                CategoryName = "Old Name",
                IsActive = true
            };

            var dto = new UpdateCategoryDto
            {
                CategoryName = "New Name",
                Description = "Updated description",
                IsActive = false
            };

            _repositoryMock
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(category);

            _repositoryMock
                .Setup(r => r.GetByNameAsync("New Name"))
                .ReturnsAsync((Category?)null);

            _repositoryMock
                .Setup(r => r.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            var result = await _categoryService.UpdateAsync(1, dto);

            Assert.NotNull(result);
            Assert.Equal("New Name", result.CategoryName);
            Assert.False(result.IsActive);

            _repositoryMock.Verify(
                r => r.Update(category),
                Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_WhenCategoryDoesNotExist_ReturnsNull()
        {
            _repositoryMock
                .Setup(r => r.GetByIdAsync(99))
                .ReturnsAsync((Category?)null);

            var dto = new UpdateCategoryDto
            {
                CategoryName = "Books",
                IsActive = true
            };

            var result = await _categoryService.UpdateAsync(99, dto);

            Assert.Null(result);
        }

        [Fact]
        public async Task DeleteAsync_WhenCategoryExists_ReturnsTrue()
        {
            var category = new Category
            {
                CategoryId = 1,
                CategoryName = "Books"
            };

            _repositoryMock
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(category);

            _repositoryMock
                .Setup(r => r.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            var result = await _categoryService.DeleteAsync(1);

            Assert.True(result);

            _repositoryMock.Verify(
                r => r.Delete(category),
                Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_WhenCategoryDoesNotExist_ReturnsFalse()
        {
            _repositoryMock
                .Setup(r => r.GetByIdAsync(99))
                .ReturnsAsync((Category?)null);

            var result = await _categoryService.DeleteAsync(99);

            Assert.False(result);
        }
    }
}
