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
            var container = new Container();

            container.Register<TestClassC>();

            var instance = container.GetInstance<TestClassC>();
            // Assert that the instance is of the correct type
            Assert.That(instance, Is.TypeOf<TestClassC>());
        }

        [Test]
        public void Should_instantiate_concrete_type_with_concrete_dependency()
        {
            var container = new Container();

            container.Register<TestClassC>();
            container.Register<TestClassB>();

            var instance = container.GetInstance<TestClassB>();

            // Assert that the instance is of the correct type
            Assert.That(instance, Is.TypeOf<TestClassB>());
            // Assert that the dependency is correctly instantiated
            Assert.That(instance.TestClassC, Is.Not.Null);
              
        }

        [Test]
        public void Should_instantiate_concrete_type_with_multiple_concrete_dependencies()
        {
           var container = new Container();

            container.Register<TestClassC>();
            container.Register<TestClassB>();
            container.Register<TestClassA>();

            var instance = container.GetInstance<TestClassA>();
            // Assert that the instance is of the correct type
            Assert.That(instance, Is.TypeOf<TestClassA>());
            // Assert that the dependencies are correctly instantiated
            Assert.That(instance.TestClassB, Is.Not.Null);
            Assert.That(instance.TestClassB.TestClassC, Is.Not.Null);
        }

        [Test]
        public void Should_throw_UnregisteredDependencyException_when_instantiating_unregistered_type()
        {
            var container = new Container();
            // Attempt to get an instance of an unregistered type
            Assert.Throws<UnregisteredDependencyException>(() => container.GetInstance<TestClassC>());
        }

        [Test]
        public void Should_throw_UnregisteredDependencyException_when_instantiating_type_with_unregistered_dependency()
        {
            var container = new Container();

            container.Register<TestClassB>();
            // Attempt to get an instance of a type with an unregistered dependency
            Assert.Throws<UnregisteredDependencyException>(() => container.GetInstance<TestClassB>());
        }

        [Test]
        public void Should_throw_CircularDependencyException_when_instantiating_type_with_circular_dependency()
        {
            var container = new Container();

            container.Register<CircularClassA>();
            container.Register<CircularClassB>();
            container.Register<CircularClassC>();

            // Attempt to get an instance of a type with a circular dependency
            Assert.Throws<CircularDependencyException>(() => container.GetInstance<CircularClassA>());
        }
    }
}