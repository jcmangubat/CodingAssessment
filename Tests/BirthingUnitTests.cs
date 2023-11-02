using ReFactor.Models;
using Xunit;

namespace Tests
{
    /// <summary>
    /// Class name renamed to match the component class to test.
    /// </summary>
    public class BirthingUnitTests
    {
        private readonly BirthingUnit _birthingUnit;

        public BirthingUnitTests()
        {
            _birthingUnit = new BirthingUnit();
        }


        [Fact]
        public void GetPeople_WhenCalled_ReturnsListOfPeople()
        {
            // Arrange
            int count = 5;

            // Act
            var result = _birthingUnit.GetPeople(count);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(count, result.Count);
        }

        [Fact]
        public void GetPeople_ReturnsCorrectNumberOfPeople()
        {
            // Arrange
            var count = 5;

            // Act
            var result = _birthingUnit.GetPeople(count);

            // Assert
            Assert.Equal(count, result.Count);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void GetBobs_WhenCalled_ReturnsListOfBobs(bool olderThan30)
        {
            // Arrange
            _birthingUnit.GetPeople(100); // Create some people for testing

            // Act
            var result = _birthingUnit.GetBobs(olderThan30);

            // Assert
            Assert.All(result, person =>
            {
                Assert.Equal("Bob", person.Name);
                if (olderThan30)
                    Assert.True(person.DateOfBirth <= DateTime.Now.AddYears(-30));
            });
        }

        [Theory]
        [InlineData("Doe")]
        [InlineData("TestLastName")]
        public void GetMarried_WhenCalled_ReturnsFullName(string lastName)
        {
            // Arrange
            var person = new Person("John", new DateTime(1990, 1, 1));

            // Act
            var result = _birthingUnit.GetMarried(person, lastName);

            // Assert
            if (lastName.Contains("test"))
            {
                Assert.Equal("John", result);
            }
            else
            {
                var expectedFullName = $"{person.Name} {lastName}".Trim();
                if (expectedFullName.Length > 255)
                    expectedFullName = expectedFullName.Substring(0, 255);

                Assert.Equal(expectedFullName, result);
            }
        }

        [Fact]
        public void GetMarried_ReturnsFullNameWithoutTrailingWhitespace()
        {
            // Arrange
            var person = new Person("John", new DateTime(1990, 1, 1));
            var lastName = "Doe";

            // Act
            var fullName = _birthingUnit.GetMarried(person, lastName);

            // Assert
            Assert.Equal("John Doe", fullName);
        }

        [Fact]
        public void GetMarried_ReturnsFirstName_WhenLastNameContainsTest()
        {
            // Arrange
            var person = new Person("John", new DateTime(1990, 1, 1));
            var lastName = "testLastName";

            // Act
            var result = _birthingUnit.GetMarried(person, lastName);

            // Assert
            Assert.Equal("John", result);
        }

        [Fact]
        public void GetMarried_ThrowsException_WhenPersonIsNull()
        {
            // Arrange
            Person person = null;
            var lastName = "Doe";

            // Act and Assert
            Assert.Throws<Exception>(() => _birthingUnit.GetMarried(person, lastName));
        }
    }
}
