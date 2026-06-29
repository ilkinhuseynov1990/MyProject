using FluentAssertions;
using MyProject.Helpers;
using MyProject.Models;



namespace MyProject.Test.ProductTest
{
    public class WorkingWithProductsTests
    {
        private WorkingWithProducts _productsTest;

        public WorkingWithProductsTests()
        {
            _productsTest = new WorkingWithProducts();
        }

        [Fact]
        public void WorkingWithProducts_GetProduct_ReturnsProductList()
        {
            //Arrange

            //Act 
            var actyally = _productsTest.GetProducs();

            //Assert
            actyally.Should().AllBeOfType<Product>();
            actyally.Should().NotBeNull();
            Assert.All(actyally, item =>
            {
                Assert.IsType<Product>(item);
            });
            Assert.NotNull(actyally);

        }

        [Theory]
        [InlineData(1)]
        public void WorkingWithProducts_GetProduct_ReturnsCurrentObject(int Id)
        {
            //Arrange
            //Act
            var actyally = _productsTest.GetProduct(Id);
            //Assert
            actyally?.Should().BeOfType<Product>();
            //Assert.Null(actyally);

        }


        [Theory]
        [InlineData(5)]
        public void WorkingWithProducts_GetProduct_ReturnsNull(int Id)
        {
            //Arrange
            //Act
            var actyally = _productsTest.GetProduct(Id);
            //Assert
            actyally?.Should().BeOfType<Product>();
            actyally.Should().BeNull();

        }
    }
}
