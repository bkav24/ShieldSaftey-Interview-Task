using System;
using System.Collections.Generic;
using System.Text;

namespace DRI.BasicDI.UnitTests.TestClasses
{
    internal class TestClassA
    {
        // Properties to hold the dependencies
        public TestClassB TestClassB { get; }
        public TestClassC TestClassC { get; }
        public TestClassA(TestClassB testClassB, TestClassC testClassC)
        {
            // Assign the dependencies to the properties
            TestClassB = testClassB;
            TestClassC = testClassC;    
        }
    }
}