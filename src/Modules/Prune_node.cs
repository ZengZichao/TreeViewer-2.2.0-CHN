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
using System.Linq;
using PhyloTree;
using TreeViewer;
using System.Text.RegularExpressions;
using VectSharp;
using System.Runtime.InteropServices;

namespace PruneNode
{
    /// <summary>
    /// 此模块用于从树中剪除一个子树。
    /// </summary>
    public static class MyModule
    {
        public const string Name = "剪除节点";
        public const string HelpText = "从树中剪除节点。";
        public const string Author = "Giorgio Bianchini";
        public static Version Version = new Version("1.3.1");
        public const string Id = "ffc97742-4cf5-44ef-81aa-d5b51708a003";
        public const ModuleTypes ModuleType = ModuleTypes.FurtherTransformation;

        public static bool Repeatable { get; } = true;

        private static string Icon16Base64 = "iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAYAAAAf8/9hAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAEtSURBVDhPrVGhUsRADM2WBQECc2j4jSro4DiB5jeKQgC3g0C134BDwwzYO1R/AVkU5gwCBDBT8tKks73juBngzWyzyUtesin9K/I839PrHBZxTq0ljPlkZVlOJKiY5Q5ObxohGB6fphEfRSJYFAU512pHxUCtlu4vDiXBQ214divBGBy3JBs9sHD9uLHbdQe8KekUPRy/Svfz1qMrncrFT2jnjDAzsqG3lx8FABYZsbHOgYvhf4tE7a+xorZD1D3wecA9TVNXVVXv1xrkCUeXd6OXt08ZefBe0+DjiXhs4Viwma5u03RtBy5trvtwfTLsnpRYMRMZDhKft/bRXYA7YsYjFzVKU2LFrDrBsSTlaRn/5yV6VgysOOaxMgRwR0xYxjJ+bokg4yUBi3miL6eLpTCC5hLNAAAAAElFTkSuQmCC";
        private static string Icon24Base64 = "iVBORw0KGgoAAAANSUhEUgAAABgAAAAYCAYAAADgdz34AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAGXSURBVEhLtZSxTsQwDIZbrsCKxAPAgHiHbtcVkHgFFnYoiA2Vig3dFR6BV0DiWI+tr8EM4gUQ6LDT31GaJrlWHJ+Uc+y6ju06F/03MeRKOLh+WmCrWYPU5Hl+g+1S+vh2DiAKevEZey/wKRqtzcvtcSyrc0BVVTGtI6hOkPlho4VJXH3zwRlR8DFtJfMZ/4RiuFrkxAh+2VgUE0gvg6YIfZfWlNTK1keWSjgZZSASyA5WsAxS9Jkd3EeoRWb5cywh2BquRJb3AMrwlYRkbpLhWS+WfgOrVdya4AjbjCCdUHDu82mjKfbTNI3ruv57BRhJs+8mvdvkPMAOTsGUH9nNC9XrkM5H5uAf6ztm5iUko/fsg0SC6ApopLjf+s9r++stGi2+zx/vLh5gUpxcTc9+4uT+c2MXFkVJl8t5L1QFRvAMtzDjAO+be1v83IRtCK59aRWI0UFaJMFVTyHVi6xbDPFV2Y/5xkFtwXZ+DnWQrxD6q1gdrtNZZztUzRBfRirg8ZvLi5A8quaICkN8/WNKeEevv28U/QJdKMMEMy5iTgAAAABJRU5ErkJggg==";
        private static string Icon32Base64 = "iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAH6SURBVFhH5ZY7TgMxEIadBzQpoyA6qKihIxVJC0jcJT0KES2KuAFnQCK0hIZcIRJN0tAgCqADKTC/M2t5d/3cTRr4JOPXjv/xeOwg/j0VrtfK8fntDzdzVLn+2yACtigYI9Dr9awh8xFrm3OAFrjT6xiK2K4sCVn0ZNkTg+FweMFtlYT3l2c5vborQ0PAohlxMMafkLVL3QKLeJd2Pw7dWKkjMIinQp/gPAKujbgEaA61PjcyifvwRsDkBNd9rgHET7mdwxUBbw7wwqNlTwLhYHEfwTlgiAQIEnclZMwtuOJaxzQWRUwEkGB66IEx62Ooce3EIg467Xa7MplM5MNTBK8DBnEk5DOVPdkr6YTTAYs4zv2JSotKaSesDpB4h6qbZU8ixenMxyQ0I8EX6s+p4DsAJx4xx/0gjA5A/LPWvP6ob203Fu8YUuLoAHYCTenE68aOWFTqB53D/WmME6lbQPc1l2zNr5lofc/lDwwPpYCzJP7wtrnLI4oBvXzeG6LeAU0cT22XywALTxtHSZhzYI7FU3ZU+rymExkBXTzr9TrmdJIIWD/kMbkjOZCmqJ2iSp4m4XVdITmnfau3o+yylPqPaBVUKVTJDqxeEnJO+1ZvR9llSSJgzVoek2ctB9IUtVOodyBjoO/OmmigqF2C9yEivIsUtRNCiF+43xNi/2MuCQAAAABJRU5ErkJggg==";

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
            List<string> leafNames = tree.GetLeafNames();

            return new List<(string, string)>()
            {
                /// <param name="Action:">
                /// 此参数决定剪除已选择的节点（通过直接指定节点或通过属性匹配选择），还是剪除其余所有节点。如果只希望保留树的一小部分，而剪除其余全部，此功能非常有用。
                /// </param>
                ( "Action:", "ComboBox:0[\"Prune selection\",\"Keep only selection\"]" ),
                
                /// <param name="Mode:">
                /// 此参数决定剪除单个节点，还是剪除所有符合搜索条件的节点。
                /// </param>
                ( "Mode:", "ComboBox:0[\"Single node\",\"Attribute match\"]" ),
                
                /// <param name="Node:">
                /// 此参数决定要从树中剪除的节点。如果只选择一个节点，则剪除该节点。如果选择多个节点，则剪除它们最近的共同祖先（LCA）。节点根据其 `Name` 选择。
                /// </param>
                ( "Node:", "Node:[\"" + leafNames[0] +"\",\"" + leafNames[^1] + "\"]" ),

                ( "Attribute match", "Group:7" ),
                
                /// <param name="Attribute:">
                /// 此参数决定需要符合搜索条件的属性。如果此处输入的属性名称在树中不存在，则模块不执行任何操作。
                /// </param>
                ( "Attribute:", "TextBox:" ),
                
                /// <param name="Attribute type:">
                /// 此参数应与需要符合搜索条件的属性的正确类型一致。如果属性类型不正确，则模块不执行任何操作。
                /// </param>
                ( "Attribute type:", "AttributeType:String"),
                
                /// <param name="Value:">
                /// 此文本框用于输入需要匹配的值。
                /// </param>
                ( "Value:", "TextBox:"),
                
                /// <param name="Comparison type: " display="比较类型（`Number`）">
                /// 如果正在匹配的[属性类型](#attribute-type)为 `Number`（数字），则模块可以匹配等于、小于或大于指定[值](#value)的属性。
                /// </param>
                ( "Comparison type: ", "ComboBox:0[\"Equal\", \"Smaller than\", \"Greater than\"]"),
                
                /// <param name="Comparison type:" display="比较类型（`String`）">
                /// 如果正在匹配的[属性类型](#attribute-type)为 `String`（字符串），则此参数决定字符串的比较方式。若选择“正常” (`Normal`)，则字符串必须完全匹配。若选择“不区分大小写” (`Case insensitive`)，则字符串的大小写不影响匹配（例如 `AaBbCc` 同时匹配 `aabbcc` 和 `AABBCC`）。若选择“遵循区域设置” (`Culture-aware`)，则比较会考虑操作系统当前显示语言的区域设置规则（例如，在匈牙利语中 `ddzs` 会匹配 `dzsdzs`）。
                /// </param>
                ( "Comparison type:", "ComboBox:0[\"Normal\", \"Case-insensitive\", \"Culture-aware\", \"Culture-aware, case-insensitive\"]"),
                
                /// <param name="Regex">
                /// 如果勾选此复选框，则使用正则表达式执行字符串匹配，从而可以搜索复杂的字符串。
                /// </param>
                ( "Regex", "CheckBox:false"),

                /// <param name="Match leaves only">
                /// 如果勾选此复选框，则只匹配叶端（树的末端），而不匹配内部节点。如果未勾选[保留单子节点父节点](#leave-one-child-parent)复选框，则内部节点仍会根据需要被剪除。
                /// </param>
                ( "Match leaves only", "CheckBox:false" ),
                
                /// <param name="Position:">
                /// 此参数决定在通向[节点](#node)的分支上的哪个相对位置执行剪除。如果值为 `0`，则将该节点连同通向它的分支完全从树中移除。如果值为 `1`，则移除该节点的子节点，但通向该节点的分支和节点本身仍保留在原位置。如果值介于 `0` 和 `1` 之间，则移除所选节点的子节点，并将通向该节点的分支长度乘以该值。
                /// </param>
                ( "Position:", "Slider:0.5[\"0\",\"1\",\"{0:P0}\"]" ),
                
                /// <param name="Leave one-child parent">
                /// 如果[位置](#position)为 `0`，且所选节点的父节点原有二个子节点（即被移除的所选节点和另一个节点），则剪除后保留只有一个子节点的父节点（即另一个节点）。如果未勾选此复选框，则父节点也会从树中移除，另一个子节点接到父节点的父节点上，其分支长度增加父节点的分支长度。
                /// </param>
                ( "Leave one-child parent", "CheckBox:false" ),
                
                /// <param name="Keep pruned node names">
                /// 如果勾选此复选框，则被剪除节点的名称会保留为树桩的名称（树桩尚无名称时），并存储在树的一个属性中。树桩是被剪除节点保留下来的祖先节点。
                /// </param>
                ( "Keep pruned node names", "CheckBox:false"),
                
                /// <param name="Attribute name:">
                /// 如果勾选[保留被剪除节点的名称](#keep-pruned-node-names)复选框，则被剪除节点的所有后代节点的名称将存储在树桩的此属性中。
                /// </param>
                ( "Attribute name:", "TextBox:UnderlyingNodes" ),
                
                /// <param name="Apply">
                /// 此按钮将更改应用到其他参数的值，并触发树的重绘。
                /// </param>
                ( "Apply", "Button:" )
            };
        }

        public static bool OnParameterChange(object tree, Dictionary<string, object> previousParameterValues, Dictionary<string, object> currentParameterValues, out Dictionary<string, ControlStatus> controlStatus, out Dictionary<string, object> parametersToChange)
        {
            controlStatus = new Dictionary<string, ControlStatus>();
            parametersToChange = new Dictionary<string, object>() { { "Apply", false } };

            controlStatus["Leave one-child parent"] = (double)currentParameterValues["Position:"] == 0 ? ControlStatus.Enabled : ControlStatus.Hidden;

            if ((string)currentParameterValues["Attribute type:"] == "String")
            {
                controlStatus.Add("Comparison type:", ControlStatus.Enabled);
                controlStatus.Add("Comparison type: ", ControlStatus.Hidden);
                controlStatus.Add("Regex", ControlStatus.Enabled);
            }
            else if ((string)currentParameterValues["Attribute type:"] == "Number")
            {
                controlStatus.Add("Comparison type:", ControlStatus.Hidden);
                controlStatus.Add("Comparison type: ", ControlStatus.Enabled);
                controlStatus.Add("Regex", ControlStatus.Hidden);
            }

            if ((bool)currentParameterValues["Keep pruned node names"])
            {
                controlStatus.Add("Attribute name:", ControlStatus.Enabled);
            }
            else
            {
                controlStatus.Add("Attribute name:", ControlStatus.Hidden);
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

                        if (attrType == "String")
                        {
                            controlStatus["Comparison type:"] = ControlStatus.Enabled;
                            controlStatus["Comparison type: "] = ControlStatus.Hidden;
                            controlStatus["Regex"] = ControlStatus.Enabled;
                        }
                        else if (attrType == "Number")
                        {
                            controlStatus["Comparison type:"] = ControlStatus.Hidden;
                            controlStatus["Comparison type: "] = ControlStatus.Enabled;
                            controlStatus["Regex"] = ControlStatus.Hidden;
                        }
                    }
                }
            }

            if ((int)currentParameterValues["Mode:"] == 0)
            {
                controlStatus["Attribute match"] = ControlStatus.Hidden;
                controlStatus["Attribute:"] = ControlStatus.Hidden;
                controlStatus["Attribute type:"] = ControlStatus.Hidden;
                controlStatus["Value:"] = ControlStatus.Hidden;
                controlStatus["Comparison type: "] = ControlStatus.Hidden;
                controlStatus["Comparison type:"] = ControlStatus.Hidden;
                controlStatus["Regex"] = ControlStatus.Hidden;
                controlStatus["Match leaves only"] = ControlStatus.Hidden;
                controlStatus["Node:"] = ControlStatus.Enabled;
            }
            else if ((int)currentParameterValues["Mode:"] == 1)
            {
                controlStatus["Attribute match"] = ControlStatus.Enabled;
                controlStatus["Attribute:"] = ControlStatus.Enabled;
                controlStatus["Attribute type:"] = ControlStatus.Enabled;
                controlStatus["Value:"] = ControlStatus.Enabled;
                controlStatus["Match leaves only"] = ControlStatus.Enabled;
                controlStatus["Node:"] = ControlStatus.Hidden;
            }

            return (bool)currentParameterValues["Apply"] || !((string[])previousParameterValues["Node:"]).SequenceEqual((string[])currentParameterValues["Node:"]) || (int)previousParameterValues["Action:"] != (int)currentParameterValues["Action:"];
        }

        public static void Transform(ref TreeNode tree, Dictionary<string, object> parameterValues, Action<double> progressAction)
        {
            double position = (double)parameterValues["Position:"];

            bool leaveParent = (bool)parameterValues["Leave one-child parent"];

            int mode = (int)parameterValues["Mode:"];

            bool keepNodeNames = (bool)parameterValues["Keep pruned node names"];

            string storeAttributeName = (string)parameterValues["Attribute name:"];

            int action = (int)parameterValues["Action:"];
            bool matchLeavesOnly = (bool)parameterValues["Match leaves only"];

            if (mode == 0)
            {
                string[] nodeElements = (string[])parameterValues["Node:"];

                TreeNode node = tree.GetLastCommonAncestor(nodeElements);

                if (action == 0)
                {
                    PruneNode(node, ref tree, position, leaveParent, keepNodeNames, storeAttributeName, matchLeavesOnly, mode);
                }
                else
                {
                    node.Parent = null;
                    node.Length = (1 - position) * node.Length;
                    tree = node;
                }
            }
            else if (mode == 1)
            {
                List<TreeNode> nodes = tree.GetChildrenRecursive();

                string attributeName = (string)parameterValues["Attribute:"];

                string attrType = (string)parameterValues["Attribute type:"];

                string attrValue = (string)parameterValues["Value:"];

                double numberNeedle = attrType == "Number" ? double.Parse(attrValue) : -1;

                int comparisonType = attrType == "String" ? (int)parameterValues["Comparison type:"] : (int)parameterValues["Comparison type: "];

                bool regex = (bool)parameterValues["Regex"];

                StringComparison comparison = StringComparison.InvariantCulture;
                RegexOptions options = RegexOptions.CultureInvariant;
                switch (comparisonType)
                {
                    case 0:
                        comparison = StringComparison.InvariantCulture;
                        options = RegexOptions.CultureInvariant;
                        break;
                    case 1:
                        comparison = StringComparison.InvariantCultureIgnoreCase;
                        options = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
                        break;
                    case 2:
                        comparison = StringComparison.CurrentCulture;
                        options = RegexOptions.None;
                        break;
                    case 3:
                        comparison = StringComparison.CurrentCultureIgnoreCase;
                        options = RegexOptions.IgnoreCase;
                        break;
                }


                Regex reg = regex ? new Regex(attrValue, options) : null;

                for (int i = nodes.Count - 1; i >= 0; i--)
                {
                    bool matched = false;

                    if (nodes[i].Children.Count == 0 || !matchLeavesOnly)
                    {
                        if (nodes[i].Attributes.TryGetValue(attributeName, out object attributeValue))
                        {
                            if (attrType == "String" && attributeValue is string actualValue)
                            {
                                if (regex)
                                {
                                    if (reg.IsMatch(actualValue))
                                    {
                                        matched = true;
                                    }
                                }
                                else
                                {
                                    if (actualValue.Contains(attrValue, comparison))
                                    {
                                        matched = true;
                                    }
                                }
                            }
                            else if (attrType == "Number" && attributeValue is double actualNumber)
                            {
                                switch (comparisonType)
                                {
                                    case 0:
                                        if (actualNumber == numberNeedle)
                                        {
                                            matched = true;
                                        }
                                        break;
                                    case 1:
                                        if (actualNumber < numberNeedle)
                                        {
                                            matched = true;
                                        }
                                        break;
                                    case 2:
                                        if (actualNumber > numberNeedle)
                                        {
                                            matched = true;
                                        }
                                        break;
                                }
                            }
                        }

                        if ((action == 0 && matched) || (action == 1 && !matched))
                        {
                            PruneNode(nodes[i], ref tree, position, leaveParent, keepNodeNames, storeAttributeName, matchLeavesOnly, mode);
                        }
                    }
                }
            }

        }

        private static void PruneNode(TreeNode node, ref TreeNode tree, double position, bool leaveParent, bool keepNodeNames, string storeAttributeName, bool matchLeavesOnly, int mode)
        {
            if (node == tree || (node.Parent == tree && tree.Children.Count < 3 && (from el in tree.Children where el != node select el).First().Children.Count == 0 && position == 0))
            {
                if (matchLeavesOnly || mode == 0)
                {
                    if (node == tree)
                    {
                        throw new Exception("不能剪除根节点！");
                    }
                    else
                    {
                        throw new Exception("不能从树中移除所有节点！");
                    }
                }
                else
                {
                    throw new Exception("不能从树中移除所有节点！\n请注意，属性匹配也会匹配内部节点。如果只想剪除部分叶端，请选择“仅匹配叶端”复选框！");
                }
            }

            string underlyingNodes = "";

            if (keepNodeNames)
            {
                List<TreeNode> descendants = node.GetChildrenRecursive();

                for (int i = descendants.Count - 1; i >= 0; i--)
                {
                    string name = descendants[i].Name;
                    string underlying = null;

                    if (descendants[i].Attributes.TryGetValue(storeAttributeName, out object storedObject) && storedObject != null)
                    {
                        underlying = storedObject as string;
                    }

                    if (!string.IsNullOrEmpty(name))
                    {
                        if (underlyingNodes != "")
                        {
                            underlyingNodes += ",";
                        }

                        underlyingNodes += name;
                    }

                    if (!string.IsNullOrEmpty(underlying) && underlying != name)
                    {
                        if (underlyingNodes != "")
                        {
                            underlyingNodes += ",";
                        }

                        underlyingNodes += underlying;
                    }
                }
            }

            if (position == 0)
            {
                node.Parent.Children.Remove(node);

                if (!leaveParent)
                {
                    if (node.Parent.Children.Count == 1)
                    {
                        TreeNode parent = node.Parent;
                        TreeNode otherChild = node.Parent.Children[0];
                        if (parent.Parent != null)
                        {
                            int index = parent.Parent.Children.IndexOf(parent);

                            if (index >= 0)
                            {
                                parent.Parent.Children[index] = otherChild;
                                otherChild.Length += parent.Length;
                                otherChild.Parent = parent.Parent;

                                if (keepNodeNames)
                                {
                                    if (!string.IsNullOrEmpty(underlyingNodes))
                                    {
                                        if (parent.Parent.Attributes.TryGetValue(storeAttributeName, out object storedNames) && storedNames is string storedString)
                                        {
                                            parent.Parent.Attributes[storeAttributeName] = storedString + "," + underlyingNodes;
                                        }
                                        else
                                        {
                                            parent.Parent.Attributes[storeAttributeName] = underlyingNodes;
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            if (parent.Length > 0)
                            {
                                otherChild.Length += parent.Length;
                            }

                            foreach (KeyValuePair<string, object> kvp in parent.Attributes)
                            {
                                if (Guid.TryParse(kvp.Key, out _) && !otherChild.Attributes.ContainsKey(kvp.Key))
                                {
                                    otherChild.Attributes[kvp.Key] = kvp.Value;
                                }
                            }

                            otherChild.Parent = null;
                            tree = otherChild;
                        }
                    }
                }
                else
                {
                    if (keepNodeNames)
                    {
                        if (!string.IsNullOrEmpty(underlyingNodes))
                        {
                            if (node.Parent.Attributes.TryGetValue(storeAttributeName, out object storedNames) && storedNames is string storedString)
                            {
                                node.Parent.Attributes[storeAttributeName] = storedString + "," + underlyingNodes;
                            }
                            else
                            {
                                node.Parent.Attributes[storeAttributeName] = underlyingNodes;
                            }
                        }
                    }
                }
            }
            else
            {
                if (keepNodeNames)
                {
                    if (!string.IsNullOrEmpty(underlyingNodes))
                    {
                        node.Attributes[storeAttributeName] = underlyingNodes;

                        if (string.IsNullOrEmpty(node.Name))
                        {
                            node.Name = underlyingNodes;
                        }
                    }
                }


                node.Children.Clear();
                node.Length *= position;
            }
        }
    }
}
