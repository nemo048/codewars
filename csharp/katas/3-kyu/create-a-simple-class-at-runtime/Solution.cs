using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;

public static class Kata
{
    private static ModuleBuilder RuntimeModule { get; } = AssemblyBuilder
        .DefineDynamicAssembly(new AssemblyName("RuntimeAssembly"), AssemblyBuilderAccess.Run)
        .DefineDynamicModule("RuntimeModule");

    public static bool DefineClass(string className, Dictionary<string, Type> properties, ref Type actualType)
    {
        if (RuntimeModule.GetType(className) is not null)
        {
            return false;
        }

        var builder = RuntimeModule.DefineType(className, TypeAttributes.Public);
        foreach (var (name, type) in properties)
        {
            DefineProperty(builder, name, type);
        }

        actualType = builder.CreateType();

        return true;
    }

    private static void DefineProperty(TypeBuilder builder, string name, Type type)
    {
        const MethodAttributes attributes = MethodAttributes.Public | MethodAttributes.SpecialName | MethodAttributes.HideBySig;
        var field = builder.DefineField($"_{name}", type, FieldAttributes.Private);
        var property = builder.DefineProperty(name, PropertyAttributes.None, type, Type.EmptyTypes);

        var getter = builder.DefineMethod($"get_{name}", attributes, type, Type.EmptyTypes);
        EmitGetter(getter.GetILGenerator(), field);
        property.SetGetMethod(getter);

        var setter = builder.DefineMethod($"set_{name}", attributes, typeof(void), [type]);
        EmitSetter(setter.GetILGenerator(), field);
        property.SetSetMethod(setter);
    }

    private static void EmitGetter(ILGenerator il, FieldBuilder field)
    {
        il.Emit(OpCodes.Ldarg_0);
        il.Emit(OpCodes.Ldfld, field);
        il.Emit(OpCodes.Ret);
    }

    private static void EmitSetter(ILGenerator il, FieldBuilder field)
    {
        il.Emit(OpCodes.Ldarg_0);
        il.Emit(OpCodes.Ldarg_1);
        il.Emit(OpCodes.Stfld, field);
        il.Emit(OpCodes.Ret);
    }
}
