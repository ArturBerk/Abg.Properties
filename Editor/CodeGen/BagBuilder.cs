using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace Abg.Properties
{
    internal class BagBuilder
    {
        private readonly Type type;
        private readonly IReadOnlyList<PropertyBuilder> properties;
        private readonly string bagName;

        public string BagName => bagName;

        public BagBuilder(Type type, IReadOnlyList<PropertyBuilder> properties)
        {
            this.type = type;
            this.properties = properties;
            SourceBuilder sb = new SourceBuilder();
            bagName = sb.TypeFullname(type).ToString()
                          .Replace('.', '_')
                          .Replace('<', '_')
                          .Replace('>', '_')
                          .Replace(',', '_')
                          .Replace(' ', '_')
                      + "Properties";
        }

        public void Build(SourceBuilder sb, IGenerationContext context)
        {
            sb.NewLine($"namespace {context.GenerationNamespace}");
            using (sb.Block())
            {
                if (context.MarkWithPreserveAttribute)
                {
                    sb.NewLine().T("[").TypeFullname(typeof(PreserveAttribute)).T("]");
                }

                sb.NewLine().T(context.IsBagsPublic ? "public" : "internal").T(" static class ").T(bagName);
                using (sb.Block())
                {
                    if (context.SetBagInstance)
                    {
                        sb.NewLine("#if UNITY_EDITOR");
                        sb.NewLine("[UnityEditor.InitializeOnLoadMethod]");
                        sb.NewLine("#else");
                        sb.NewLine(
                            "[UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.AfterAssembliesLoaded)]");
                        sb.NewLine("#endif");
                        using (sb.NewLine("private static void Initialize()").Block())
                        {
                            sb.NewLine("AddPropertiesToBag();");
                        }
                    }

                    //if (context.CreateBagGuardField) sb.NewLine().T("private ").T(propertyBagsType).T(" __guardInstance__;");

                    sb.NewLine();

                    using (sb.NewLine("public static void AddPropertiesToBag()").Block())
                    {
                        sb.NewLine("var propertyBag = ").GenericType(typeof(PropertyBags<>), type)
                            .T(".Instance;");
                        sb.NewLine("propertyBag.AddProperties(");
                        using (sb.Intend())
                        {
                            if (!type.IsAbstract)
                            {
                                sb.NewLine("new ").GenericType(typeof(SelfProperty<>), type).T("()");
                                if (properties.Count > 0) sb.T(",");
                            }

                            for (var index = 0; index < properties.Count; index++)
                            {
                                PropertyBuilder propertyBuilder = properties[index];
                                if (index > 0) sb.T(",");
                                sb.NewLine();
                                propertyBuilder.BuildInitializer(sb, context);
                            }
                        }

                        sb.NewLine(");");
                    }
                }
            }
        }
    }
}