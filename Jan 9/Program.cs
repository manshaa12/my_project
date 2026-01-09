using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace ConsoleApp4
{
    class Program
    {
        static void Main()
        {
            Type type = typeof(ConsoleApp4.Student);
            object obj = Activator.CreateInstance(type);

            FieldInfo idField = type.GetField("Id");
            FieldInfo nameField = type.GetField("Name");
            idField.SetValue(obj, 1);
            nameField.SetValue(obj, "Rahul");

            MethodInfo displayMethod = type.GetMethod("Display");
            displayMethod.Invoke(obj, null);
        }
    }
}