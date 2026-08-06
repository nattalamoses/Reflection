using System;
using System.Reflection;

namespace ReflectionDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Path of the Movie Mini Project DLL
                string assemblyPath = @"";

                // Load Assembly
                Assembly assembly = Assembly.LoadFrom(assemblyPath);

                // Assembly Information
                Console.WriteLine("******** Assembly Information ********");
                Console.WriteLine("Assembly Name : " + assembly.GetName().Name);
                Console.WriteLine("Version       : " + assembly.GetName().Version);

                Console.WriteLine();

                // Module Information
                Console.WriteLine("******** Module Information ********");
                foreach (Module module in assembly.GetModules())
                {
                    Console.WriteLine("Module Name : " + module.Name);
                }

                Console.WriteLine();

                // Classes Information
                Console.WriteLine("******** Classes Information ********");

                foreach (Type type in assembly.GetTypes())
                {
                    Console.WriteLine("----------------------------------------");
                    Console.WriteLine("Class Name : " + type.Name);

                    // Constructors
                    Console.WriteLine("\nConstructor Names with Parameters");

                    ConstructorInfo[] constructors = type.GetConstructors();

                    if (constructors.Length == 0)
                    {
                        Console.WriteLine("No Public Constructors");
                    }
                    else
                    {
                        foreach (ConstructorInfo constructor in constructors)
                        {
                            Console.Write("   " + constructor.Name + "(");

                            ParameterInfo[] parameters = constructor.GetParameters();

                            for (int i = 0; i < parameters.Length; i++)
                            {
                                Console.Write(parameters[i].ParameterType.Name + " " + parameters[i].Name);

                                if (i < parameters.Length - 1)
                                    Console.Write(", ");
                            }

                            Console.WriteLine(")");
                        }
                    }

                    // Properties
                    Console.WriteLine("\nProperties");

                    PropertyInfo[] properties = type.GetProperties();

                    if (properties.Length == 0)
                    {
                        Console.WriteLine("No Public Properties");
                    }
                    else
                    {
                        foreach (PropertyInfo property in properties)
                        {
                            Console.WriteLine("   " + property.PropertyType.Name + " " + property.Name);
                        }
                    }

                    // Methods
                    Console.WriteLine("\nMethods with Parameters");

                    MethodInfo[] methods = type.GetMethods(
                        BindingFlags.Public |
                        BindingFlags.Instance |
                        BindingFlags.DeclaredOnly);

                    if (methods.Length == 0)
                    {
                        Console.WriteLine("No Public Methods");
                    }
                    else
                    {
                        foreach (MethodInfo method in methods)
                        {
                            Console.Write("   " + method.ReturnType.Name + " " + method.Name + "(");

                            ParameterInfo[] parameters = method.GetParameters();

                            for (int i = 0; i < parameters.Length; i++)
                            {
                                Console.Write(parameters[i].ParameterType.Name + " " + parameters[i].Name);

                                if (i < parameters.Length - 1)
                                    Console.Write(", ");
                            }

                            Console.WriteLine(")");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error : " + ex.Message);
            }

            Console.ReadKey();
        }
    }
}