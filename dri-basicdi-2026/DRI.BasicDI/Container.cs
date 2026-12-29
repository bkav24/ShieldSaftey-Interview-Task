using System;
using System.Collections.Generic;
using System.Reflection;
using System.Linq;
using DRI.BasicDI.Exceptions;

namespace DRI.BasicDI
{
    
    public sealed class Container
    {
        private readonly HashSet<Type> registrations = [];
        public void Register<T>()
        {
            if(!registrations.Add(typeof(T)))
            {
                throw new AlreadyRegisteredException();
            }
        }

        public int Registrations()
        {
            return registrations.Count;
        }

        public T GetInstance<T>()
        {
            return (T)Resolve(typeof(T), new HashSet<Type>());
        }

        // Recursive method to resolve dependencies
        private object Resolve(Type type, HashSet<Type> resolvingTypes)
        {

            if (!registrations.Contains(type))
            {
                throw new UnregisteredDependencyException();
            }

            if (!resolvingTypes.Add(type))
            {
                throw new CircularDependencyException();
            }

            try
            {
                var constructor = type.GetConstructors(BindingFlags.Instance | 
                BindingFlags.Public | BindingFlags.NonPublic).Single();

                var arguments = constructor.GetParameters().
                    Select(p => Resolve(p.ParameterType, resolvingTypes)).ToArray();
                
                return Activator.CreateInstance(type, arguments);

            }
            finally
            {
                // Remove the type from the resolving set after resolution
                resolvingTypes.Remove(type);
            }

        }
    }
}