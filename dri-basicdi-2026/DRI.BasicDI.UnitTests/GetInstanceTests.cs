using DRI.BasicDI.Exceptions;
using DRI.BasicDI.UnitTests.TestClasses;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace DRI.BasicDI.UnitTests
{
    public class GetInstanceTests
    {
        [Test]
        public void Should_instantiate_concrete_type_with_no_dependencies()
        {
            Assert.Fail("Test not implemented.");
        }

        [Test]
        public void Should_instantiate_concrete_type_with_concrete_dependency()
        {
            Assert.Fail("Test not implemented.");
        }

        [Test]
        public void Should_instantiate_concrete_type_with_multiple_concrete_dependencies()
        {
            Assert.Fail("Test not implemented.");
        }

        [Test]
        public void Should_throw_UnregisteredDependencyException_when_instantiating_unregistered_type()
        {
            Assert.Fail("Test not implemented.");
        }

        [Test]
        public void Should_throw_UnregisteredDependencyException_when_instantiating_type_with_unregistered_dependency()
        {
            Assert.Fail("Test not implemented.");
        }

        [Test]
        public void Should_throw_CircularDependencyException_when_instantiating_type_with_circular_dependency()
        {
            Assert.Fail("Test not implemented.");
        }
    }
}