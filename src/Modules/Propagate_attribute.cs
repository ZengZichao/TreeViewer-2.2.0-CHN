/*
    TreeViewer - Cross-platform software to draw phylogenetic trees
    Copyright (C) 2023  Giorgio Bianchini, University of Bristol
 
    This program is free software: you can redistribute it and/or modify
    it under the terms of the GNU Affero General Public License as published by
    the Free Software Foundation, version 3.

    This program is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU Affero General Public License for more details.

    You should have received a copy of the GNU Affero General Public License
    along with this program.  If not, see <https://www.gnu.org/licenses/>.
*/

using System;
using System.Collections.Generic;
using PhyloTree;
using TreeViewer;
using System.Linq;
using VectSharp;
using System.Runtime.InteropServices;

namespace a85eee26d29b644708184f42ebe9a2567
{
    /// <summary>
    /// 此模块将属性的值从叶节点向根节点传播，或反向传播。
    /// </summary>

    public static class MyModule
    {
        public const string Name = "传播属性";
        public const string HelpText = "在树上传播属性。";
        public const string Author = "Giorgio Bianchini";
        public static Version Version = new Version("1.0.2");
        public const ModuleTypes ModuleType = ModuleTypes.FurtherTransformation;

        public const string Id = "85eee26d-29b6-4470-8184-f42ebe9a2567";

        public static bool Repeatable { get; } = true;
        
        private static string Icon16Base64 = "iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAYAAAAf8/9hAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAC+SURBVDhPrZIxDsIwDEVTxMFgZeEu2VEbsecuLKzlZuDvulFo/S0GnhQlduLfHzdDIuSc37ZUaq3u2YPNO6zgvEQcKiAOTjLNMkIRV6AvFicvTRJ294qKrS9F8tOS8R1EX8Z1RhFqAsPl9kAwyijP+7VtMDqH6uQoCxQDzJPZ/AU9D4FiAWb6v1d6B4i9JsKB24OtfeS8JqJRsx3e8lVMQTGcrCJY64aD+5DMfuSkQZ9yL6IJAhUw22HxH0jpA2NzVcfIdIxdAAAAAElFTkSuQmCC";
        private static string Icon24Base64 = "iVBORw0KGgoAAAANSUhEUgAAABgAAAAYCAYAAADgdz34AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAEMSURBVEhLpZVNDoJADIXBeDDdiol3YW+UuOcuJuIWb6YtdAg//Xngl0BnIumjrx3JM4CyLL+ynNPUdX2WtcpOYkQjcU4h0QSqIEGVHCi0/a6HKnBzoBWoyREgASX5UWJIKKAlJ1s+sg5xBYLkVuMnmA1a8+b0bBrjxTNeBVtsaeXFBpAmI8nHTZ+IdBadrs87hRuvier9uPB+FZalSWDyV0AC+cjXzZBADp2Df9hLrOgaLOIbq3c7EM0ivnljao7eHMt/XiAWLUZPwRxpT8AcPYdFta7PXun024tCQXs3h2uRJLMqCT82TNiDQCQEOgeaiMQQSIBRRCAgAW4oXXwu4DdPoBVYDQ0+Oln2AzNLewzBRFlMAAAAAElFTkSuQmCC";
        private static string Icon32Base64 = "iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAFXSURBVFhHxZZBcsIwDEVDOQvnoGyBma57jew70Ok+5+i2M6VbGK7BYahE5Ezq2JG+o0nfRnaI8z+y5PGiAqnr+i7DHKemafYyVnmSiHCSmGMn0QScgRjKyDOFcztroQyYv1uSgY6UOEqxgYT4RiJEkYGUOKX9ImMI2ICnOAMZ8BZnzAaM4lqLDjC1S+k/p3WPQ4vezeqoGfBIezCSQs1AtHiq+GA9UoSwOBOl/ywZ7eh+3L59HSkc2ln1/vPxwnMXxrbxYSASD8xiIhhIFgkZWER76ApvD3wSevPvW7Dk0e36eVmtX9lMqNB5i3CMXg0UteGYOIPUwKCHNTRxxmKgf9FATYyKM6oBWTTFBJPdPrUGApZ00jvfFHb03Pxdcw0YMwFdyRnoIHLajj9ABhhvE7ABxtNEkQEmZUIiRLEBJmECxtwugdBq7SwNGfNvwx5aqwFX86r6BfujvcMefl/jAAAAAElFTkSuQmCC";

        public static Page GetIcon(double scaling)
        {
            byte[] bytes;

            if (scaling <= 1)
            {

                bytes = Convert.FromBase64String(Icon16Base64);
            }
            else if (scaling <= 1.5)
            {
                bytes = Convert.FromBase64String(Icon24Base64);
            }
            else
            {
                bytes = Convert.FromBase64String(Icon32Base64);
            }

            IntPtr imagePtr = Marshal.AllocHGlobal(bytes.Length);
            Marshal.Copy(bytes, 0, imagePtr, bytes.Length);

            RasterImage icon;

            try
            {
                icon = new VectSharp.MuPDFUtils.RasterImageStream(imagePtr, bytes.Length, MuPDFCore.InputFileTypes.PNG);
            }
            catch (Exception ex)
            {
                throw ex.InnerException;
            }
            finally
            {
                Marshal.FreeHGlobal(imagePtr);
            }

            Page pag = new Page(16, 16);
            pag.Graphics.DrawRasterImage(0, 0, 16, 16, icon);

            return pag;
        }

        public static List<(string, string)> GetParameters(TreeNode tree)
        {
            string defaultAttribute = "Support";

            foreach (TreeNode node in tree.GetChildrenRecursiveLazy())
            {
                foreach (KeyValuePair<string, object> attribute in node.Attributes)
                {
                    if (attribute.Key != "Length" && attribute.Key != "Support" && attribute.Key != "Name" && attribute.Value is double doubleValue && !double.IsNaN(doubleValue))
                    {
                        defaultAttribute = attribute.Key;
                        break;
                    }
                }
            }

            return new List<(string, string)>()
            {
                ("Attribute", "Group:2"),
                
                /// <param name="Attribute:">
                /// 此参数决定要传播的属性。
                /// </param>
                ("Attribute:", "AttributeSelector:" + defaultAttribute),
                
                /// <param name="Attribute type:">
                /// 此参数决定要传播的属性类型。
                /// </param>
                ("Attribute type:", "AttributeType:Number"),

                ("Propagation", "Group:6"),
                
                /// <param name="Direction:">
                /// 此参数决定属性值是从叶节点向根节点传播，还是反向传播。
                /// </param>
                ("Direction:", "ComboBox:0[\"From tips to root\",\"From root to tips\"]"),
                
                /// <param name="Propagation mode:" display="传播模式（从叶节点到根）">
                /// 如果属性为 `Number`（数字）且传播方向为“从叶节点到根” (`From tips to root`)，此参数决定如何合并一个节点的各子节点的属性值，以生成父节点的属性值。若选择“平均值” (`Average`)，则使用子节点属性值的平均值；若选择“最小值” (`Minimum`)，则选取最小值；若选择“最大值” (`Maximum`)，则选取最大值。在所有情况下，均排除非数（NaN）值。
                /// </param>
                ("Propagation mode:", "ComboBox:0[\"Average\",\"Minimum\",\"Maximum\"]"),
                
                /// <param name="Propagation mode: " display="传播模式（从根到叶节点）">
                /// 如果属性为 `Number`（数字）且传播方向为“从根到叶节点” (`From root to tips`)，此参数决定如何根据父节点的属性值计算各子节点的属性值。若选择“保留” (`Preserve`)，则子节点继承与父节点相同的值。若选择“等分” (`Divide equally`)，则将父节点的属性值平均分配给所有子节点（请注意，这样会使属性值呈指数递减）。若选择“相减” (`Subtract`)，则从父节点的值中减去一个固定量（由[相减值](#subtract-value)参数决定），得到子节点的属性值。
                /// </param>
                ("Propagation mode: ", "ComboBox:0[\"Preserve\",\"Divide equally\",\"Subtract\"]"),
                
                /// <param name="Default value:">
                /// 此参数决定在节点不具有该属性时使用的默认属性值。
                /// </param>
                ("Default value:", "TextBox:NaN"),
                
                /// <param name="Subtract value:">
                /// 当[传播模式](#propagation-mode-from-root-to-tips)为 `Subtract`（相减）时，此参数决定从父节点的属性值中减去多少，以计算子节点的属性值。
                /// </param>
                ("Subtract value:", "NumericUpDown:0[\"-Infinity\",\"Infinity\"]"),
                
                /// <param name="Overwrite existing values">
                /// 此复选框决定是否覆盖已为该属性指定了属性值的节点上的属性值。
                /// </param>
                ("Overwrite existing values", "CheckBox:false"),

                /// <param name="Apply">
                /// 此按钮应用对其他参数的更改，并触发树的重绘。
                /// </param>
                ("Apply", "Button:")
            };
        }

        public static bool OnParameterChange(object tree, Dictionary<string, object> previousParameterValues, Dictionary<string, object> currentParameterValues, out Dictionary<string, ControlStatus> controlStatus, out Dictionary<string, object> parametersToChange)
        {
            controlStatus = new Dictionary<string, ControlStatus>();
            parametersToChange = new Dictionary<string, object>() { { "Apply", false } };



            if ((string)currentParameterValues["Attribute type:"] == "Number")
            {
                if ((int)currentParameterValues["Direction:"] == 0)
                {
                    controlStatus.Add("Propagation mode:", ControlStatus.Enabled);
                    controlStatus.Add("Propagation mode: ", ControlStatus.Hidden);
                    controlStatus.Add("Subtract value:", ControlStatus.Hidden);
                }
                else
                {
                    controlStatus.Add("Propagation mode:", ControlStatus.Hidden);
                    controlStatus.Add("Propagation mode: ", ControlStatus.Enabled);
                    if ((int)currentParameterValues["Propagation mode: "] == 2)
                    {
                        controlStatus.Add("Subtract value:", ControlStatus.Enabled);
                    }
                    else
                    {
                        controlStatus.Add("Subtract value:", ControlStatus.Hidden);
                    }
                }
            }
            else
            {
                controlStatus.Add("Propagation mode:", ControlStatus.Hidden);
                controlStatus.Add("Propagation mode: ", ControlStatus.Hidden);
                controlStatus.Add("Subtract value:", ControlStatus.Hidden);
            }

            if ((string)previousParameterValues["Attribute:"] != (string)currentParameterValues["Attribute:"])
            {
                string attributeName = (string)currentParameterValues["Attribute:"];

                string attrType = ((TreeNode)tree).GetAttributeType(attributeName);

                if ((string)previousParameterValues["Attribute type:"] == (string)currentParameterValues["Attribute type:"])
                {
                    if (!string.IsNullOrEmpty(attrType))
                    {
                        parametersToChange.Add("Attribute type:", attrType);

                        if (attrType == "Number")
                        {
                            if ((int)currentParameterValues["Direction:"] == 0)
                            {
                                controlStatus["Propagation mode:"] = ControlStatus.Enabled;
                                controlStatus["Propagation mode: "] = ControlStatus.Hidden;
                                controlStatus["Subtract value:"] = ControlStatus.Hidden;
                            }
                            else
                            {
                                controlStatus["Propagation mode:"] = ControlStatus.Hidden;
                                controlStatus["Propagation mode: "] = ControlStatus.Enabled;
                                if ((int)currentParameterValues["Propagation mode: "] == 2)
                                {
                                    controlStatus["Subtract value:"] = ControlStatus.Enabled;
                                }
                                else
                                {
                                    controlStatus["Subtract value:"] = ControlStatus.Hidden;
                                }
                            }
                        }
                        else if (attrType == "String")
                        {
                            controlStatus["Propagation mode:"] = ControlStatus.Hidden;
                            controlStatus["Propagation mode: "] = ControlStatus.Hidden;
                            controlStatus["Subtract value:"] = ControlStatus.Hidden;
                        }
                    }
                }
            }

            return (bool)currentParameterValues["Apply"];
        }

        public static void Transform(ref TreeNode tree, Dictionary<string, object> parameterValues, Action<double> progressAction)
        {
            string attribute = (string)parameterValues["Attribute:"];
            string attributeType = (string)parameterValues["Attribute type:"];

            int direction = (int)parameterValues["Direction:"];

            int propagationMode = (int)parameterValues["Propagation mode:"];
            int propagationMode2 = (int)parameterValues["Propagation mode: "];

            string defaultValue = (string)parameterValues["Default value:"];

            double defaultDouble = double.NaN;

            if (attributeType == "Number")
            {
                if (!double.TryParse(defaultValue, out defaultDouble))
                {
                    defaultDouble = double.NaN;
                }
            }

            double subtractValue = (double)parameterValues["Subtract value:"];

            bool overwrite = (bool)parameterValues["Overwrite existing values"];

            List<TreeNode> nodes = tree.GetChildrenRecursive();

            if (direction == 0)
            {
                for (int i = nodes.Count - 1; i >= 0; i--)
                {
                    if (nodes[i].Children.Count == 0)
                    {
                        if (nodes[i].Attributes.TryGetValue(attribute, out object attributeValue))
                        {
                            if (overwrite)
                            {
                                if (attributeType == "String" && !(attributeValue is string))
                                {
                                    nodes[i].Attributes[attribute] = defaultValue;
                                }
                                else if (attributeType == "Number" && !(attributeValue is double))
                                {
                                    nodes[i].Attributes[attribute] = defaultDouble;
                                }
                            }
                        }
                        else
                        {
                            if (attributeType == "String")
                            {
                                nodes[i].Attributes[attribute] = defaultValue;
                            }
                            else if (attributeType == "Number")
                            {
                                nodes[i].Attributes[attribute] = defaultDouble;
                            }
                        }
                    }
                    else
                    {
                        if (overwrite || !nodes[i].Attributes.ContainsKey(attribute))
                        {
                            if (attributeType == "String")
                            {
                                bool found = false;
                                bool allEqual = true;
                                string currVal = null;

                                for (int j = 0; j < nodes[i].Children.Count; j++)
                                {
                                    if (nodes[i].Children[j].Attributes.TryGetValue(attribute, out object attributeValue) && attributeValue is string attributeStringValue && !string.IsNullOrEmpty(attributeStringValue))
                                    {
                                        found = true;

                                        if (string.IsNullOrEmpty(currVal))
                                        {
                                            currVal = attributeStringValue;
                                        }
                                        else
                                        {
                                            allEqual = allEqual && (attributeStringValue == currVal);
                                        }
                                    }
                                }

                                if (!found || !allEqual)
                                {
                                    nodes[i].Attributes[attribute] = defaultValue;
                                }
                                else
                                {
                                    nodes[i].Attributes[attribute] = currVal;
                                }
                            }
                            else if (attributeType == "Number")
                            {
                                List<double> values = new List<double>();

                                for (int j = 0; j < nodes[i].Children.Count; j++)
                                {
                                    if (nodes[i].Children[j].Attributes.TryGetValue(attribute, out object attributeValue) && attributeValue is double attributeDoubleValue)
                                    {
                                        if (!double.IsNaN(attributeDoubleValue))
                                        {
                                            values.Add(attributeDoubleValue);
                                        }
                                    }
                                    else
                                    {
                                        if (!double.IsNaN(defaultDouble))
                                        {
                                            values.Add(defaultDouble);
                                        }
                                    }
                                }

                                if (values.Count > 0)
                                {
                                    switch (propagationMode)
                                    {
                                        case 0:
                                            nodes[i].Attributes[attribute] = values.Average();
                                            break;

                                        case 1:
                                            nodes[i].Attributes[attribute] = values.Min();
                                            break;

                                        case 2:
                                            nodes[i].Attributes[attribute] = values.Max();
                                            break;
                                    }
                                }
                                else
                                {
                                    nodes[i].Attributes[attribute] = defaultDouble;
                                }
                            }
                        }
                    }
                }
            }
            else if (direction == 1)
            {
                for (int i = 0; i < nodes.Count; i++)
                {
                    if (nodes[i].Children.Count > 0)
                    {
                        if (attributeType == "String")
                        {
                            if (nodes[i].Parent == null)
                            {
                                if (!nodes[i].Attributes.ContainsKey(attribute))
                                {
                                    nodes[i].Attributes[attribute] = defaultValue;
                                }
                            }

                            string currValue = defaultValue;

                            if (nodes[i].Attributes.TryGetValue(attribute, out object nodeAttributeValue) && nodeAttributeValue is string nodeAttributeString && !string.IsNullOrEmpty(nodeAttributeString))
                            {
                                currValue = nodeAttributeString;
                            }

                            for (int j = 0; j < nodes[i].Children.Count; j++)
                            {
                                if (overwrite || !nodes[i].Children[j].Attributes.ContainsKey(attribute))
                                {
                                    nodes[i].Children[j].Attributes[attribute] = currValue;
                                }
                            }
                        }
                        else if (attributeType == "Number")
                        {
                            if (nodes[i].Parent == null)
                            {
                                if (!nodes[i].Attributes.ContainsKey(attribute))
                                {
                                    nodes[i].Attributes[attribute] = defaultDouble;
                                }
                            }

                            double currValue = defaultDouble;

                            if (nodes[i].Attributes.TryGetValue(attribute, out object nodeAttributeValue) && nodeAttributeValue is double nodeAttributeDouble && !double.IsNaN(nodeAttributeDouble))
                            {
                                currValue = nodeAttributeDouble;
                            }

                            for (int j = 0; j < nodes[i].Children.Count; j++)
                            {
                                if (overwrite || !nodes[i].Children[j].Attributes.ContainsKey(attribute))
                                {
                                    if (propagationMode2 == 0)
                                    {
                                        nodes[i].Children[j].Attributes[attribute] = currValue;
                                    }
                                    else if (propagationMode2 == 1)
                                    {
                                        nodes[i].Children[j].Attributes[attribute] = currValue / nodes[i].Children.Count;
                                    }
                                    else if (propagationMode2 == 2)
                                    {
                                        nodes[i].Children[j].Attributes[attribute] = currValue - subtractValue;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}

