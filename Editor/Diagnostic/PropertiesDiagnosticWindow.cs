using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine.UIElements;

namespace Abg.Properties
{
    public class PropertiesDiagnosticWindow : EditorWindow
    {
        private string searchFilter = "";
        private TreeView treeView;
        private Label countLabel;

        [MenuItem("Window/Analysis/Exposed Properties")]
        public static void OpenWindow()
        {
            GetWindow<PropertiesDiagnosticWindow>("Properties Diagnostic").Show();
        }

        private void OnEnable()
        {
            CreateUI();
            RefreshTreeData();
        }

        private void CreateUI()
        {
            rootVisualElement.Clear();

            var toolbar = new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    paddingLeft = 4,
                    paddingRight = 4,
                    paddingTop = 4,
                    paddingBottom = 4,
                    borderBottomWidth = 1,
                    borderBottomColor = new UnityEngine.Color(0.2f, 0.2f, 0.2f, 1f)
                }
            };

            var refreshButton = new Button(() => { CreateUI(); RefreshTreeData(); }) { text = "Refresh" };
            toolbar.Add(refreshButton);

            var searchField = new TextField
            {
                value = searchFilter,
                style = { marginLeft = 10, minWidth = 150, flexGrow = 1 }
            };
            searchField.RegisterValueChangedCallback(evt =>
            {
                searchFilter = evt.newValue;
                RefreshTreeData();
            });
            searchField.Q<TextElement>().style.unityTextAlign = UnityEngine.TextAnchor.MiddleLeft;
            toolbar.Add(searchField);

            countLabel = new Label
            {
                style = { marginLeft = 10, unityTextAlign = UnityEngine.TextAnchor.MiddleLeft }
            };
            toolbar.Add(countLabel);
            rootVisualElement.Add(toolbar);

            treeView = new TreeView();
            treeView.makeItem = () =>
            {
                var container = new VisualElement { style = { flexDirection = FlexDirection.Row, alignItems = Align.Center } };
                var indicator = new VisualElement { name = "indicator", style = { width = 10, height = 10, marginRight = 6, borderTopLeftRadius = 2, borderTopRightRadius = 2, borderBottomLeftRadius = 2, borderBottomRightRadius = 2 } };
                var label = new Label { name = "label" };
                var fullNameLabel = new Label { name = "fullName", style = { color = new UnityEngine.Color(0.5f, 0.5f, 0.5f, 1f), marginLeft = 6 } };
                container.Add(indicator);
                container.Add(label);
                container.Add(fullNameLabel);
                return container;
            };
            treeView.bindItem = (element, index) =>
            {
                var item = treeView.GetItemDataForIndex<TreeItemData>(index);
                var indicator = element.Q<VisualElement>("indicator");
                var label = element.Q<Label>("label");
                var fullNameLabel = element.Q<Label>("fullName");
                
                label.text = item.DisplayText;
                label.style.unityFontStyleAndWeight = (item.IsType || item.IsInheritedNode)
                    ? UnityEngine.FontStyle.Bold 
                    : UnityEngine.FontStyle.Normal;

                fullNameLabel.text = item.FullTypeName ?? "";
                fullNameLabel.style.display = string.IsNullOrEmpty(item.FullTypeName) ? DisplayStyle.None : DisplayStyle.Flex;

                indicator.style.display = (item.IsType || item.IsInheritedNode) ? DisplayStyle.None : DisplayStyle.Flex;
                indicator.style.backgroundColor = item.Access switch
                {
                    AccessType.ReadWrite => new UnityEngine.Color(0.3f, 0.8f, 0.3f, 1f),  // Green
                    AccessType.ReadOnly => new UnityEngine.Color(0.9f, 0.75f, 0.2f, 1f),   // Yellow
                    AccessType.WriteOnly => new UnityEngine.Color(0.3f, 0.5f, 0.9f, 1f),   // Blue
                    _ => UnityEngine.Color.gray
                };
            };
            treeView.style.flexGrow = 1;

            rootVisualElement.Add(treeView);
        }

        private void RefreshTreeData()
        {
            var types = PropertyBags.RegisteredTypes;
            countLabel.text = $"Types: {types.Count}";
            
            var treeItems = BuildTreeItems(types);
            treeView.SetRootItems(treeItems);
            treeView.Rebuild();
        }

        private IList<TreeViewItemData<TreeItemData>> BuildTreeItems(ISet<Type> types)
        {
            var items = new List<TreeViewItemData<TreeItemData>>();
            int id = 0;
            var filter = searchFilter?.Trim() ?? "";
            var hasFilter = !string.IsNullOrEmpty(filter);

            foreach (var type in types.OrderBy(t => t.FullName))
            {
                var typeId = id++;
                var propertyBag = PropertyBags.InstanceForContainer(type);
                var ownChildren = new List<TreeViewItemData<TreeItemData>>();
                var inheritedChildren = new List<TreeViewItemData<TreeItemData>>();
                var typeMatchesFilter = !hasFilter || type.Name.Contains(filter, StringComparison.OrdinalIgnoreCase);

                if (propertyBag != null)
                {
                    // Collect own properties
                    var ownPropertyPaths = new HashSet<string>();
                    foreach (var property in propertyBag.OwnProperties)
                    {
                        ownPropertyPaths.Add(property.Path.ToString());
                        var treeItem = CreatePropertyTreeItem(property, ref id, hasFilter, typeMatchesFilter, filter);
                        if (treeItem.HasValue)
                            ownChildren.Add(treeItem.Value);
                    }

                    // Collect inherited properties (those in AllProperties but not in OwnProperties)
                    foreach (var property in propertyBag.AllProperties)
                    {
                        if (ownPropertyPaths.Contains(property.Path.ToString()))
                            continue;
                        
                        var treeItem = CreatePropertyTreeItem(property, ref id, hasFilter, typeMatchesFilter, filter);
                        if (treeItem.HasValue)
                            inheritedChildren.Add(treeItem.Value);
                    }
                }

                var children = new List<TreeViewItemData<TreeItemData>>(ownChildren);
                
                // Add inherited properties under "Inherited" node
                if (inheritedChildren.Count > 0)
                {
                    var inheritedNode = new TreeViewItemData<TreeItemData>(
                        id++,
                        new TreeItemData($"Inherited ({inheritedChildren.Count})", false, AccessType.None, null, true),
                        inheritedChildren
                    );
                    children.Add(inheritedNode);
                }

                var totalCount = ownChildren.Count + inheritedChildren.Count;

                // Only add type if it has matching children or matches the filter itself
                if (children.Count > 0 || typeMatchesFilter)
                {
                    var typeText = $"{type.Name} ({totalCount} properties)";
                    var fullTypeName = type.Namespace != null ? $"({type.Namespace})" : null;
                    items.Add(new TreeViewItemData<TreeItemData>(
                        typeId,
                        new TreeItemData(typeText, true, AccessType.None, fullTypeName, false),
                        children
                    ));
                }
            }

            return items;
        }

        private TreeViewItemData<TreeItemData>? CreatePropertyTreeItem(IProperty property, ref int id, bool hasFilter, bool typeMatchesFilter, string filter)
        {
            var propertyText = $"{property.Path} : {FormatTypeName(property.ValueType)}";
            
            // Skip if filter is active and neither type nor property matches
            if (hasFilter && !typeMatchesFilter && 
                !propertyText.Contains(filter, StringComparison.OrdinalIgnoreCase))
                return null;
            
            if (!property.CanGet || !property.CanSet)
            {
                var accessModifiers = new List<string>();
                if (property.CanGet) accessModifiers.Add("get");
                if (property.CanSet) accessModifiers.Add("set");
                propertyText += $" [{string.Join(", ", accessModifiers)}]";
            }

            var accessType = (property.CanGet, property.CanSet) switch
            {
                (true, true) => AccessType.ReadWrite,
                (true, false) => AccessType.ReadOnly,
                (false, true) => AccessType.WriteOnly,
                _ => AccessType.None
            };

            return new TreeViewItemData<TreeItemData>(
                id++,
                new TreeItemData(propertyText, false, accessType, null, false)
            );
        }

        private string FormatTypeName(Type type)
        {
            if (!type.IsGenericType) return type.Name;

            var genericTypeName = type.Name;
            var backtickIndex = genericTypeName.IndexOf('`');
            if (backtickIndex > 0)
                genericTypeName = genericTypeName.Substring(0, backtickIndex);

            var genericArgs = string.Join(", ", type.GetGenericArguments().Select(FormatTypeName));
            return $"{genericTypeName}<{genericArgs}>";
        }

        private enum AccessType { None, ReadOnly, WriteOnly, ReadWrite }

        private class TreeItemData
        {
            public string DisplayText { get; }
            public bool IsType { get; }
            public AccessType Access { get; }
            public string FullTypeName { get; }
            public bool IsInheritedNode { get; }

            public TreeItemData(string displayText, bool isType, AccessType access, string fullTypeName, bool isInheritedNode)
            {
                DisplayText = displayText;
                IsType = isType;
                Access = access;
                FullTypeName = fullTypeName;
                IsInheritedNode = isInheritedNode;
            }
        }
    }
}