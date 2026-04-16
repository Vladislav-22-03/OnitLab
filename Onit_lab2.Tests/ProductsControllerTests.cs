using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Onit_lab2.Controllers;
using Onit_lab2.Data;
using Onit_lab2.Models;
using Xunit;

namespace Onit_lab2.Tests;

public class ProductsControllerTests
{
    private AppDbContext GetDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    private Mock<ILogger<ProductsController>> GetLoggerMock()
    {
        return new Mock<ILogger<ProductsController>>();
    }

    [Fact]
    public async Task GetProducts_ReturnsAllProducts()
    {
        // Arrange
        var dbContext = GetDbContext();
        var loggerMock = GetLoggerMock();
        var controller = new ProductsController(dbContext, loggerMock.Object);

        dbContext.Products.Add(new Product { Name = "Test1", Price = 100, Stock = 5 });
        dbContext.Products.Add(new Product { Name = "Test2", Price = 200, Stock = 10 });
        await dbContext.SaveChangesAsync();

        // Act
        var result = await controller.GetProducts();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var products = Assert.IsType<List<Product>>(okResult.Value);
        Assert.Equal(2, products.Count);
    }

    [Fact]
    public async Task CreateProduct_AddsNewProduct()
    {
        // Arrange
        var dbContext = GetDbContext();
        var loggerMock = GetLoggerMock();
        var controller = new ProductsController(dbContext, loggerMock.Object);
        var newProduct = new Product { Name = "New Product", Price = 300, Stock = 15 };

        // Act
        var result = await controller.CreateProduct(newProduct);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var product = Assert.IsType<Product>(createdResult.Value);
        Assert.Equal("New Product", product.Name);
        Assert.Equal(1, await dbContext.Products.CountAsync());
    }

    [Fact]
    public async Task GetProduct_ReturnsProductById()
    {
        // Arrange
        var dbContext = GetDbContext();
        var loggerMock = GetLoggerMock();
        var controller = new ProductsController(dbContext, loggerMock.Object);

        var product = new Product { Name = "Test Product", Price = 100, Stock = 5 };
        dbContext.Products.Add(product);
        await dbContext.SaveChangesAsync();

        // Act
        var result = await controller.GetProduct(product.Id);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedProduct = Assert.IsType<Product>(okResult.Value);
        Assert.Equal(product.Name, returnedProduct.Name);
    }

    [Fact]
    public async Task GetProduct_ReturnsNotFound_WhenIdDoesNotExist()
    {
        // Arrange
        var dbContext = GetDbContext();
        var loggerMock = GetLoggerMock();
        var controller = new ProductsController(dbContext, loggerMock.Object);

        // Act
        var result = await controller.GetProduct(999);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result.Result);
    }
}