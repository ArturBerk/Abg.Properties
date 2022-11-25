using System;

namespace Abg.Properties
{
    internal struct PropertyBuilder
    {
        public readonly PropertyPath Path;
        public readonly Type ContainerType;
        public readonly Type Type;
        public readonly bool CanSet;
        public readonly bool CanGet;

        public PropertyBuilder(PropertyPath path, Type containerType, Type type, bool canSet, bool canGet)
        {
            Path = path;
            ContainerType = containerType;
            Type = type;
            CanSet = canSet;
            CanGet = canGet;
        }
        
        // public void BuildField(SourceBuilder sb, IGenerationContext context)
        // {
        //     var propertyType = $"Abg.Bindings.IProperty<{Type.ToDisplayFullname()}>";//typeof(IProperty<>).MakeGenericType(Type).FullName;
        //     sb.NewLine("private static readonly ").T(propertyType).T(" ");
        //     PropertyName(sb);
        //     sb.T(";");
        // }
        
        public void BuildInitializer(SourceBuilder sb, IGenerationContext context)
        {
            var propertyPath = Path.ToString();
            sb.T("new ").GenericType(typeof(DelegateProperty<,>), ContainerType, Type).T("(\"").T(Path.ToString()).T("\",");
            using (sb.Intend())
            {
                if (CanGet)
                    sb.NewLine("(").TypeFullname(ContainerType).T(" container, out ").TypeFullname(Type)
                        .T(" value) => value = container.").T(propertyPath).T(",");
                else
                    sb.NewLine("null,");

                if (CanSet)
                {
                    sb.NewLine("(").TypeFullname(ContainerType).T(" container, in ").TypeFullname(Type)
                        .T(" value) => ");
                    if (Path.Length == 1)
                    {
                        sb.T("container.").T(Path[0].ToString()).T(" = value");
                    }
                    else
                    {
                        using (sb.NewLine().Block())
                        {
                            var previousContainer = "container";
                            for (int i = 0; i < Path.Length - 1; i++)
                            {
                                var newContainer = "v" + i;
                                sb.NewLine("var ").T(newContainer).T(" = ").T(previousContainer).T(".")
                                    .T(Path[i].ToString()).T(";");
                                previousContainer = newContainer;
                            }

                            sb.NewLine(previousContainer).T(".").T(Path[Path.Length - 1].ToString()).T(" = value;");

                            for (int i = Path.Length - 2; i > 0; i--)
                            {
                                var leftContainer = "v" + (i - 1);
                                var rightContainer = "v" + i;
                                sb.NewLine(leftContainer).T(".").T(Path[i].ToString()).T(" = ").T(rightContainer)
                                    .T(";");
                            }

                            sb.NewLine("container.").T(Path[0].ToString()).T(" = v0;");
                        }
                    }
                }
                else
                    sb.NewLine("null");

                sb.T(")");
            }
        }

        private void PropertyName(SourceBuilder sb)
        {
            for (int i = 0; i < Path.Length; i++)
            {
                if (i > 0) sb.T("_");
                sb.T(Path[i].ToString());
            }

            sb.T("_Property");
        }

        // public void BuildCase(SourceBuilder sb, IGenerationContext context)
        // {
        //     sb.NewLine("case ").T("\"").T(Path.ToString()).T("\": return ");
        //     PropertyName(sb);
        //     sb.T(";");
        // }
    }
}