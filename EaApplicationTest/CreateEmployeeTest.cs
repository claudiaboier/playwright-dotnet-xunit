using AutoFixture.Xunit2;
using EaApplicationTest.Models;
using EaApplicationTest.Pages;
using EaFramework.Config;
using EaFramework.Driver;
using Microsoft.Playwright;
using Xunit.DependencyInjection;

namespace EaApplicationTest;

public class CreateEmployeeTest
{
    private readonly ITestFixtureBase _testFixtureBase;
    private readonly IProductListPage _productListPage;
    private readonly IProductPage _productPage;

    public CreateEmployeeTest( ITestFixtureBase testFixtureBase, IProductListPage productListPage, IProductPage productPage)
    {
        _testFixtureBase = testFixtureBase;
        _productListPage = productListPage;
        _productPage = productPage;
       
    }

    
    [Theory, AutoData]
    public async Task TestWithAutoFixtureData(Employee employee)
    {
        // Arrange
        await _testFixtureBase.NavigateToUrl();
        await _productListPage.Login();
        await _productListPage.CreateProductAsync();
        await _productPage.CreateProduct(employee);
        await _productPage.ClickCreate();
        
        // Act
        await _productListPage.ClickProductFromList(employee.Name, "Benefits");
        
        // Assert
        var element = _productListPage.IsProductCreated(employee.Name);
        await Assertions.Expect(element).ToBeVisibleAsync();
    }
}
