using System;
using FluentAssertions;
using Xunit;

namespace Tests
{
    // Code review comment:
    //  This test file containing no significant test members/methods implies that
    //  the project is not complying TDD practice.

    public class UnitTest1
    {
        [Fact]
        public void Test1()
        {
            true.Should().BeTrue();
        }
    }
}
