using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using UnityEditor;
using UnityEditor.Compilation;
using UnityEngine;
using Assembly = System.Reflection.Assembly;
using FileMode = System.IO.FileMode;

namespace Abg.Properties
{
    public class BagsGenerator
    {
        private enum State : int
        {
            Compiled = 0,
            Generated = 1,
            Deleted = 2,
            DeletedRegenerated = 3,
            Error = 4,
            RepeatedError = 5
        }

        private static State CurrentState
        {
            get => (State)EditorPrefs.GetInt("Abg.Binding.CompilationState", 0);
            set => EditorPrefs.SetInt("Abg.Binding.CompilationState", (int)value);
        }

        private static bool IsCompilationHasErrors
        {
            get => EditorPrefs.GetBool("Abg.Binding.IsCompilationHasErrors");
            set => EditorPrefs.SetBool("Abg.Binding.IsCompilationHasErrors", value);
        }

#if !UNITY_2021_2_OR_NEWER
        [InitializeOnLoadMethod]
        private static void Initialize()
        {
            CompilationPipeline.compilationFinished += OnCompilationFinished;
            CompilationPipeline.assemblyCompilationFinished += OnAssemblyCompilationFinished;
            AssemblyReloadEvents.afterAssemblyReload += OnAfterAssemblyReload;
        }

        [MenuItem("Tools/Abg.Properties/Generate Properties")]
        private static void GenerateFiles()
        {
            GenerateBags();
        }
#endif

        private static List<string> filesToRemove = new List<string>();

        private static void OnAssemblyCompilationFinished(string assembly, CompilerMessage[] messages)
        {
            var hasNewFiles = false;
            var hasErrors = IsCompilationHasErrors;
            foreach (CompilerMessage message in messages)
            {
                if (message.type != CompilerMessageType.Error) continue;
                hasErrors = true;
                if (!message.file.Contains("Generated_Abg_Bindings")) continue;
                //if (filesWithErrors.filenames.Contains(message.file)) continue;
                //Debug.Log("Remove file with error " + message.file);
                filesToRemove.Add(message.file);
            }

            IsCompilationHasErrors = hasErrors;
        }

        private static void OnCompilationFinished(object _)
        {
            var currentState = CurrentState;
            switch (currentState)
            {
                case State.Compiled:
                case State.Generated:
                    if (IsCompilationHasErrors)
                    {
                        //Debug.Log("Error in scripts");
                        CurrentState = State.Error;
                        foreach (var file in filesToRemove)
                        {
                            File.Delete(file);
                        }

                        filesToRemove.Clear();
                        AssetDatabase.Refresh();
                        CurrentState = State.Deleted;
                    }
                    else
                    {
                        CurrentState = State.Compiled;
                    }

                    break;
                case State.Deleted:
                    if (IsCompilationHasErrors)
                    {
                        //Debug.Log("Repeated error in scripts");
                        CurrentState = State.RepeatedError;
                    }
                    else
                    {
                        GenerateBags();
                        AssetDatabase.Refresh();
                        CurrentState = State.DeletedRegenerated;
                    }

                    break;
                case State.DeletedRegenerated: 
                    if (IsCompilationHasErrors)
                    {
                        //BindingDiagnostic.Error("Binding code files can't be generated!");
                        CurrentState = State.RepeatedError;
                    }
                    else
                    {
                        CurrentState = State.Generated;
                    }

                    break;
                case State.Error:
                    if (IsCompilationHasErrors)
                    {
                        //Debug.Log("Repeated error in scripts");
                        CurrentState = State.RepeatedError;
                    }
                    else
                    {
                        CurrentState = State.Compiled;
                    }

                    break;
                case State.RepeatedError:
                    if (!IsCompilationHasErrors)
                    {
                        CurrentState = State.Compiled;
                    }

                    break;
            }

            IsCompilationHasErrors = false;
        }

        private async void RecompileDelayed()
        {
            await Task.Delay(100);
        }

        private static void OnAfterAssemblyReload()
        {
            return;
            if (CurrentState != State.Compiled) return;
            var needRegenerateOnReload = true; 

            if (!needRegenerateOnReload) return;

            GenerateBags();
            CurrentState = State.Generated;
        }

        private static void GenerateBags()
        {
            var propertyBuilders = new List<PropertyBuilder>();
            var sourceBuilder = new SourceBuilder();
            var generatedPath = Path.Combine(Application.dataPath, "Scripts/Generated");
            Directory.CreateDirectory(generatedPath);

            var generatePropertyBagTypes = new HashSet<Type>();
            var unwrapTypes = new HashSet<Type>();
            var standardExposedTypes = new HashSet<Type>();
            
            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                foreach (PropertiesExposedForTypeAttribute attribute in assembly.GetCustomAttributes(
                             typeof(PropertiesExposedForTypeAttribute), false).OfType<PropertiesExposedForTypeAttribute>())
                {
                    if (attribute.ContainerType == null 
                        || attribute.ContainerType.IsInterface 
                        || attribute.ContainerType.IsValueType) continue;

                    standardExposedTypes.Add(attribute.ContainerType);
                }
            }


            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                foreach (ExposePropertiesFromTypeAttribute attribute in assembly.GetCustomAttributes(
                             typeof(ExposePropertiesFromTypeAttribute), false).OfType<ExposePropertiesFromTypeAttribute>())
                {
                    if (attribute.Type == null || attribute.Type.IsInterface) continue;
                    if (attribute.Type.IsValueType)
                        unwrapTypes.Add(attribute.Type);
                    else
                    {
                        var type = attribute.Type;
                        while (type != null && type != typeof(object))
                        {
                            if (!standardExposedTypes.Contains(type))
                                generatePropertyBagTypes.Add(type);
                            type = type.BaseType;
                        }
                    }
                }
            }

            foreach (Type type1 in TypeCache.GetTypesWithAttribute<ExposePropertiesAttribute>())
            {
                if (type1.IsValueType)
                    unwrapTypes.Add(type1);
                else
                {
                    var type = type1;
                    while (type != null && type != typeof(object))
                    {
                        if (!standardExposedTypes.Contains(type))
                            generatePropertyBagTypes.Add(type);
                        type = type.BaseType;
                    }
                }
            }

            var usedTypes = new HashSet<Type>();
            foreach (Type bindingTargetType in generatePropertyBagTypes)
            {
                foreach (PropertyDefinition property in GetProperties(bindingTargetType))
                {
                    GetPropertyBuilders(bindingTargetType, bindingTargetType, new PropertyPath(),
                        property, propertyBuilders, unwrapTypes, usedTypes);
                    usedTypes.Clear();
                }

                //if (propertyBuilders.Count == 0) continue;
                var bagBuilder = new BagBuilder(bindingTargetType, propertyBuilders);
                try
                {
                    var generationContext = new Context(true);
                    bagBuilder.Build(sourceBuilder, generationContext);
                    var filename = Path.Combine(generatedPath,
                        string.Format(generationContext.FilenameFormat, bagBuilder.BagName));
                    
                    using (var fileStream = new FileStream(filename, FileMode.Create, FileAccess.Write))
                    using (var writer = new StreamWriter(fileStream))
                    {
                        writer.Write(sourceBuilder.ToString());
                    }
                }
                finally
                {
                    sourceBuilder.Clear();
                    propertyBuilders.Clear();
                }
            }

            AssetDatabase.Refresh();
        }

        private static void GetPropertyBuilders(Type rootTargetType, Type bindingTargetType, PropertyPath? path,
            PropertyDefinition property,
            List<PropertyBuilder> propertyBuilders, HashSet<Type> unwrapTypes, HashSet<Type> usedTypes)
        {
            var thisPropertyPath = new PropertyPath(property.Name);
            if (path.HasValue)
            {
                thisPropertyPath = path.Value.Combine(thisPropertyPath);
            }

            var propertyBuilder = new PropertyBuilder(thisPropertyPath, rootTargetType,
                property.Type, property.CanSet, property.CanGet);
            propertyBuilders.Add(propertyBuilder);
            usedTypes.Add(bindingTargetType);

            if (property.Type.IsValueType && unwrapTypes.Contains(property.Type) && !usedTypes.Contains(property.Type))
            {
                foreach (PropertyDefinition p1 in GetProperties(property.Type))
                {
                    var p = p1;
                    p.CanGet = p.CanGet && property.CanGet;
                    p.CanSet = p.CanSet && property.CanSet;
                    GetPropertyBuilders(rootTargetType, property.Type, thisPropertyPath, p, propertyBuilders,
                        unwrapTypes, usedTypes);
                }
            }
        }

        private static HashSet<string> excludeComponentProperties = new HashSet<string>()
        {
            "rigidbody",
            "rigidbody2D",
            "camera",
            "light",
            "animator",
            "animation",
            "constantForce",
            "renderer",
            "audio",
            "networkView",
            "collider",
            "collider2D",
            "hingeJoint",
            "particleSystem"
        };

        private static IEnumerable<PropertyDefinition> GetProperties(Type type)
        {
            var isComponentType = typeof(Component) == type;
            foreach (PropertyInfo propertyInfo in type
                         .GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly))
            {
                if (isComponentType && excludeComponentProperties.Contains(propertyInfo.Name)) continue;
                if (propertyInfo.PropertyType.IsByRef || propertyInfo.GetIndexParameters().Any()) continue;
                yield return new PropertyDefinition(propertyInfo.Name, propertyInfo.PropertyType, 
                    propertyInfo.CanWrite && propertyInfo.SetMethod.IsPublic,
                    propertyInfo.CanRead && propertyInfo.GetMethod.IsPublic);
            }

            foreach (FieldInfo fieldInfo in type
                         .GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly))
            {
                yield return new PropertyDefinition(fieldInfo.Name, fieldInfo.FieldType, !fieldInfo.IsInitOnly,
                    true);
            }
        }

        private struct PropertyDefinition
        {
            public string Name;
            public Type Type;
            public bool CanSet;
            public bool CanGet;

            public PropertyDefinition(string name, Type type, bool canSet, bool canGet)
            {
                Name = name;
                Type = type;
                CanSet = canSet;
                CanGet = canGet;
            }
        }

        private class Context : IGenerationContext
        {
            public string GenerationNamespace { get; }
            public bool IsBagsPublic => false;
            public bool MarkAsGenerated { get; }
            public bool MarkWithPreserveAttribute => true;
            public bool SetBagInstance { get; }
            public string FilenameFormat { get; }

            public Context(bool isGenerated)
            {
                MarkAsGenerated = isGenerated;
                GenerationNamespace = isGenerated ? "Abg.Bindings.Generated" : "Abg.Bindings";
                SetBagInstance = isGenerated;
                FilenameFormat = isGenerated ? "Generated_{0}.cs" : "{0}.cs";
            }
        }
    }
}