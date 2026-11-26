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
using System.Text.RegularExpressions;
using PhyloTree;
using TreeViewer;
using VectSharp;
using System.Runtime.InteropServices;

namespace ReplaceAttribute
{
    /// <summary>
    /// 此模块根据另一个属性的值，在树上添加或更改属性。
    /// </summary>
    /// 
    /// <description>
    /// ## 更多信息
    /// 
    /// 这两个属性可以相同，此时会直接就地更改该属性的值（例如将所有分类单元名称转换为小写）；如果两个属性不同，则可以根据现有属性的值添加一个新属性（例如，为支持度低于某个阈值的所有节点添加属性）。
    /// 
    /// _搜索_模块的“替换”功能也会使用此模块。
    /// </description>

    public static class MyModule
    {
        public const string Name = "替换属性";
        public const string HelpText = "更改符合指定条件的节点属性值。";
        public const string Author = "Giorgio Bianchini";
        public static Version Version = new Version("1.0.4");
        public const string Id = "f17160ad-0462-449a-8a57-e1af775c92ba";
        public const ModuleTypes ModuleType = ModuleTypes.FurtherTransformation;

        public static bool Repeatable { get; } = true;

        private static string Icon16Base64 = "iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAYAAAAf8/9hAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsIAAA7CARUoSoAAAAEaSURBVDhPlZMxboNAEEVn4xwhOUAiaOOaVE5DERc+Q0paqO0kSuGOlnPYhSWo3NHQOC0oPoBzB7x/PBCzgHGehP7s7vyZ2ZVQNIDv+x9a3k+rfwKz/so8z8sucHYjuS2qzp7nkWVZvBfHMQVBwFrRWaDLDJIkoTAMFbTiVrSmzwxc14WUom1gxr3O7/w6X5W7n4OsmiBXrP0PBrOkMLLNecjnN4BZS2Ps6WJN3/tfGj/eKz3FBJPwgaYoCoqiCOHnYGfTbKJgNjsv357p6eGOlOaSmTEnQGeYrp2A6Ssix60iiLGHuP4XUERL4yFxBQ46kIIvjQSzyDVv0OpwXsS27cEJRqflH2mabh3HUVmWTaBYy1FNZd58zbZHAukZHM9PcIAAAAAASUVORK5CYII=";
        private static string Icon24Base64 = "iVBORw0KGgoAAAANSUhEUgAAABgAAAAYCAYAAADgdz34AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsIAAA7CARUoSoAAAAG4SURBVEhLrVW9TsMwEL4CXdgQSKygVogF9m4pQweQYIcn6NqNAWhgj9gysvAAgARSIyE60aUDsDC0Kg8A7xDuc88oaRzHqfgkyz77/N1vnAqVRKfT6fJ0MZX+GSDnEY9Go9gF0F2Qu4XQnrfbbarX69NNByzKbEURea/XozAMKYoiJWsdLVvhkhacizr0ZdchRSDnqXRakliSOYMy5K1WC5OKQtZ2gBzhmdKyf3Yf3z5/imQHODJFLvJ8Z2OVru/e2N+YdjfXZNcMFDllwCUt6yvLzkZSBmzkB+cPKTIXI+PxmIbDIamnosjzj68fOr15pWNvi072tqnCkCMF5FuWCiDHd8HwrQVN4n3yrQqsGBi89rQsKgrgAZ84rbx37hZ1gaHJeSgSOc6SAxBMRrTHSSPQnyUvgrUGptyDXI7LwSUS6JWNIIUiI6JmNSL7noiUeuyCIMAFHy2GVtNAnz9eHv6149PVUZ+nJg/Tn83n8aKNGH+ZeTWZ7f88SGQw3sy9YDIyT5GtHs0amScC6y9zMBj0G41Ghd8Ur1arUbVa7ULGvqhkkCRHrZw80pHw8KURciEpVORERL+kIjdJ1wNIzgAAAABJRU5ErkJggg==";
        private static string Icon32Base64 = "iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsIAAA7CARUoSoAAAAI9SURBVFhHrZY9TgMxEIUd4AhcACmKoKGCIl0AKYkAiR44RUKLshF9bgHUFCAlBUmXhgMgpByDOswzMyvHa6+93nyS47X3572dGTvbUFtgMBhk1I3+R9WobaCOOKhlwBTvdruq1+vhMIrhcKj7Hf2bQB1xk6QIxIhPp1M1m814VLxOIrCrfytQUfyd2iu139Vq1cJEs9lEl5urlILYsIv4ZDK5ppahx9iMiBBtICHnX9wL9lgTZSCx4E64F+yxJlgDZeLPn9/q+GCfR5sg5+12+5Qa+geausL9dg2UGgiJvyx+lFqvCyZEhAuvQ61l3y8GvMswJuxi4rbTUnfnhzwbR+kyjM25fnOKgC8SZXiXYSjsNnhzROD+4qhhw5cUwD4hbFwUk3NXuEXs8vEN+Z5TG3883WRrAvMm1g45ziMQCru8KUyYkXCIA/0cG1scm5Q2EJtz24RHHJxxn+MSx0EjFHZXdUs6KMwNlzjNL/g4CAzoPFXJOcB5FB4ZKOS5Ct6t2JdzwWUqhT1qY2ojyY8ZBRGBCeARRb6TU7DDxQATukjMNQpCkWAxs+jmXBdR6BSkmpB17jLBfQ6ZylAvtrm8BrZsQj/HQvaGjQgVtsvQngBxmLBXh+wJPli0UCvOm2JMQDwkauMy4X1AzO4IA8grD5Pw7gOhmtgWwRD6IgFD/X6/dgqC34TL5XJB33QQ6tAnlp5Dj6jQfIZzuEafKKFSEbowI2GQ/6uFsGol3y29NWBj1gQTLc7IvcZWrdQfJPCW533IDj0AAAAASUVORK5CYII=";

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
            return new List<(string, string)>()
            {
                ( "Search attribute", "Group:6" ),
                
                /// <param name="Attribute:" display="属性（搜索属性）">
                /// 此参数决定需要符合搜索条件的属性。如果此处输入的属性名称在树中不存在，则模块不执行任何操作。
                /// </param>
                ( "Attribute:", "TextBox:" ),
                
                /// <param name="Attribute type:" display="属性类型（搜索属性）">
                /// 此参数应与需要符合搜索条件的属性的正确类型一致。如果属性类型不正确，则模块不执行任何操作。
                /// </param>
                ( "Attribute type:", "AttributeType:String"),
                
                /// <param name="Value:" display="值（搜索属性）">
                /// 此文本框用于输入需要匹配的值。
                /// </param>
                ( "Value:", "TextBox:"),
                
                /// <param name="Comparison type: " display="比较类型（`Number`）">
                /// 如果正在匹配的[属性类型](#attribute-type-search-attribute)为 `Number`（数字），则模块可以匹配等于、小于或大于指定[值](#value)的属性。
                /// </param>
                ( "Comparison type: ", "ComboBox:0[\"Equal\", \"Smaller than\", \"Greater than\"]"),
                
                /// <param name="Comparison type:" display="比较类型（`String`）">
                /// 如果正在匹配的[属性类型](#attribute-type-search-attribute)为 `String`（字符串），则此参数决定字符串的比较方式。若选择“正常” (`Normal`)，则字符串必须完全匹配。若选择“不区分大小写” (`Case insensitive`)，则字符串的大小写不影响匹配（例如 `AaBbCc` 同时匹配 `aabbcc` 和 `AABBCC`）。若选择“遵循区域设置” (`Culture-aware`)，则比较会考虑操作系统当前显示语言的区域设置规则（例如，在匈牙利语中 `ddzs` 会匹配 `dzsdzs`）。
                /// </param>
                ( "Comparison type:", "ComboBox:0[\"Normal\", \"Case-insensitive\", \"Culture-aware\", \"Culture-aware, case-insensitive\"]"),
                
                /// <param name="Regex">
                /// 如果勾选此复选框，则使用正则表达式执行字符串匹配，从而可以搜索复杂的字符串。
                /// </param>
                ( "Regex", "CheckBox:false"),
                
                /// <param name="Apply recursively to all children">
                /// 如果勾选此复选框，则会将替换属性应用到匹配节点的所有后代节点，而不论后代节点本身是否符合搜索条件。
                /// </param>
                ( "Apply recursively to all children", "CheckBox:false"),

                ( "Replace attribute", "Group:3" ),
                
                /// <param name="Attribute: " display="属性（替换属性）">
                /// 此参数决定要由本模块更改其值的属性名称。如果该属性已经存在，则替换其值；如果该属性当前不存在，则将其添加到匹配的节点上。此属性可以与正在匹配的[属性](#attribute-search-attribute)相同。
                /// </param>
                ( "Attribute: ", "TextBox:" ),
                
                /// <param name="Attribute type: " display="属性类型（替换属性）">
                /// 此参数决定新属性的类型。
                /// </param>
                ( "Attribute type: ", "AttributeType:String"),
                
                /// <param name="Value: " display="值（替换属性）">
                /// 此文本框决定新属性的值。该值应与[属性类型](#attribute-type-replace-attribute)一致，即属性类型为 `Number` 时输入（十进制）数值，属性类型为 `String` 时输入文本字符串。
                /// 
                /// 如果勾选[正则表达式](#regex)复选框，则可以在此处引用捕获组的值。捕获组通过在组序号前添加 `$` 符号指定（例如 `$2` 表示正则表达式中的第二个捕获组）。
                /// </param>
                ( "Value: ", "TextBox:"),
                
                /// <param name="Apply">
                /// 将更改应用到其他参数的值，并触发树的更新。
                /// </param>
                ( "Apply", "Button:" )
            };
        }

        public static bool OnParameterChange(object tree, Dictionary<string, object> previousParameterValues, Dictionary<string, object> currentParameterValues, out Dictionary<string, ControlStatus> controlStatus, out Dictionary<string, object> parametersToChange)
        {
            controlStatus = new Dictionary<string, ControlStatus>();
            parametersToChange = new Dictionary<string, object>() { { "Apply", false } };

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

            if ((string)previousParameterValues["Attribute: "] != (string)currentParameterValues["Attribute: "])
            {
                string attributeName = (string)currentParameterValues["Attribute: "];

                string attrType = ((TreeNode)tree).GetAttributeType(attributeName);

                if ((string)previousParameterValues["Attribute type:"] == (string)currentParameterValues["Attribute type:"])
                {
                    if (!string.IsNullOrEmpty(attrType))
                    {
                        parametersToChange.Add("Attribute type: ", attrType);
                    }
                }
            }

            return (bool)currentParameterValues["Apply"];
        }

        public static void Transform(ref TreeNode tree, Dictionary<string, object> parameterValues, Action<double> progressAction)
        {
            List<TreeNode> nodes = tree.GetChildrenRecursive();
            bool applyToChildren = (bool)parameterValues["Apply recursively to all children"];

            string attributeName = (string)parameterValues["Attribute:"];

            string attrType = (string)parameterValues["Attribute type:"];

            string attrValue = (string)parameterValues["Value:"];

            double numberNeedle = attrType == "Number" ? double.Parse(attrValue) : -1;

            string replacementName = (string)parameterValues["Attribute: "];

            string replacementType = (string)parameterValues["Attribute type: "];

            string replacementValue = (string)parameterValues["Value: "] ?? "";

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

            foreach (TreeNode node in nodes)
            {
                bool matched = false;

                if (node.Attributes.TryGetValue(attributeName, out object attributeValue))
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

                if (matched)
                {
                    string currentReplacementValue = replacementValue;

                    if (attrType == "String" && replacementType == "String" && (attributeName.Equals(replacementName, StringComparison.OrdinalIgnoreCase) || regex))
                    {
                        if (!regex)
                        {
                            currentReplacementValue = ((string)attributeValue).Replace(attrValue, replacementValue, comparison);
                        }
                        else
                        {
                            currentReplacementValue = reg.Replace(((string)attributeValue), replacementValue);
                        }
                    }
                    else if (attrType == "String" && replacementType == "Number" && regex)
                    {
                        string testValue = reg.Replace(((string)attributeValue), replacementValue);
                        if (double.TryParse(testValue, System.Globalization.CultureInfo.InvariantCulture, out _))
                        {
                            currentReplacementValue = testValue;
                        }
                    }


                    if (!applyToChildren)
                    {
                        if (replacementName == "Name" && replacementType == "String")
                        {
                            node.Name = currentReplacementValue;
                        }
                        else if (replacementName == "Support" && replacementType == "Number")
                        {
                            node.Support = double.Parse(currentReplacementValue);
                        }
                        else if (replacementName == "Length" && replacementType == "Number")
                        {
                            node.Length = double.Parse(currentReplacementValue);
                        }
                        else if (!string.IsNullOrEmpty(replacementType))
                        {
                            if (replacementType == "String")
                            {
                                node.Attributes[replacementName] = currentReplacementValue;
                            }
                            else if (replacementType == "Number")
                            {
                                node.Attributes[replacementName] = double.Parse(currentReplacementValue);
                            }
                        }
                    }
                    else
                    {
                        foreach (TreeNode child in node.GetChildrenRecursiveLazy())
                        {
                            if (replacementName == "Name" && replacementType == "String")
                            {
                                child.Name = currentReplacementValue;
                            }
                            else if (replacementName == "Support" && replacementType == "Number")
                            {
                                child.Support = double.Parse(currentReplacementValue);
                            }
                            else if (replacementName == "Length" && replacementType == "Number")
                            {
                                child.Length = double.Parse(currentReplacementValue);
                            }
                            else if (!string.IsNullOrEmpty(replacementType))
                            {
                                if (replacementType == "String")
                                {
                                    child.Attributes[replacementName] = currentReplacementValue;
                                }
                                else if (replacementType == "Number")
                                {
                                    child.Attributes[replacementName] = double.Parse(currentReplacementValue);
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}
