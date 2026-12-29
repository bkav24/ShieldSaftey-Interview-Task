using System;
using DRI.BasicDI.UnitTests.TestClasses;
using DRI.BasicDI.Exceptions;
using NUnit.Framework;

namespace DRI.BasicDI.UnitTests
{
    public class RegistrationTests
    {
        [Test]
        public void Should_register_concrete_types()
        {
            Assert.Fail("Test not implemented.");
        }

        [Test]
        public void Should_throw_AlreadyRegisteredException_when_registering_dependency_more_than_once()
        {
            Assert.Fail("Test not implemented.");
        }
    }
}