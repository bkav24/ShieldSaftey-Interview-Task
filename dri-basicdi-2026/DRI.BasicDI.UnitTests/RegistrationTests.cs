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
           var container = new Container();
           container.Register<TestClassC>();
           // Assert that the registration count is correct
           Assert.That(container.Registrations(), Is.EqualTo(1));
        }

        [Test]
        public void Should_throw_AlreadyRegisteredException_when_registering_dependency_more_than_once()
        {
            var container = new Container();
            container.Register<TestClassC>();
            // Attempt to register the same dependency again
            Assert.Throws<AlreadyRegisteredException>(() => container.Register<TestClassC>());
        }
    }
}