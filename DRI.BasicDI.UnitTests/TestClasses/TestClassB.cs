using System;
using System.Collections.Generic;
using System.Text;

namespace DRI.BasicDI.UnitTests.TestClasses
{
    internal class TestClassB
    {
        // Property to hold the dependency
        public TestClassC TestClassC { get; }
        public TestClassB(TestClassC testClassC)
        {
            // Assign the dependency to the property
            TestClassC = testClassC;
        }
    }
}