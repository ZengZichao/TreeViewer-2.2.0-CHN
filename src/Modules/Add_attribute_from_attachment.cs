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

﻿using System;
using System.Collections.Generic;
using System.Linq;
using PhyloTree;
using TreeViewer;
using PhyloTree.Extensions;
using VectSharp;
using System.Runtime.InteropServices;

namespace AddAttributeFromAttachment
{
    /// <summary>
    /// 此模块用于根据作为附件加载的分类单元列表为节点添加属性，最适合“有无”类型的属性
    /// （例如，将每行包含一个分类单元名称、表示具有某种特征的文本文件转换为树上的属性）。
    /// 对于更复杂的属性，请使用“解析节点状态”模块。
    /// </summary>
    /// 
    /// <description>
    /// ## 更多信息
    /// 
    /// 使用此模块前，首先需要将每行一个分类单元名称的文本文件作为附件加载。
    /// 
    /// 此模块会解析所选附件并逐行读取。对于树中[匹配属性](#match-attribute)与文件中某一行相对应的所有节点
    /// （以及根据[应用到](#apply-to)参数确定是否包括其祖先），此模块都会添加指定属性。
    /// </description>

    public static class MyModule
    {
        public const string Name = "添加属性";
        public const string HelpText = "根据附件添加属性。";
        public const string Author = "Giorgio Bianchini";
        public static Version Version = new Version("1.1.2");
        public const string Id = "f71a5e60-5e40-4a5e-9795-e5259fb283ab";
        public const ModuleTypes ModuleType = ModuleTypes.FurtherTransformation;

        public static bool Repeatable { get; } = true;
        
        private static string Icon16Base64 = "iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAYAAAAf8/9hAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAFUSURBVDhPY2QgAIqKihqAVD2ERyIAaQbi/7dv3/6PDYDkmKBqMQDM5szMTAYVFRWw2M6dOxmKi4vBNAxgNQCbZhDYtWsXQ19fHyOIhgEWKA0HuDSDgJubG4j6D6XBACUQ0TVfuv+GoXL+MbCcppwQQ0+KDZgNAyDvwL2AS3N7ohXD1iY/huuP3kEUQsGdO3egLCAAaQZieGhfvPf6v1ftRjANA1ClcABSD7YUl+Yle6+DaRAGAbCuecX/wRhiAMjFYC+gBBjM2csO3GKIclADi2EDwNiAG9A4ffp0FD/pKYqA/R3jrMm4rdmfEQSgUhgALAF1DtglJx/9AdsOAiDNMCfjAnCTkQ2BeQdsMwEDUAB6gEKFEQApEGGAGUqDwfHjxw9YWloynjlzxkFZWZmBlZW1AcQHiYMV+FuBA45h4/FGMA0EGHkBGrrggAXRsNDGDhgYAGUu5l8fk85mAAAAAElFTkSuQmCC";
        private static string Icon24Base64 = "iVBORw0KGgoAAAANSUhEUgAAABgAAAAYCAYAAADgdz34AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAGjSURBVEhLrZU9TgMxEIUnwBG4AFKEoOEAVAikLUDiAEADXdpsRcFPaKhIux00QA8SRSKBqOiBAkQiOADcYfGbjC2v1971Svmk1Xhs5439bCstaki32z1V4WSSTRmIqy8fjUZ5DJg7I7+tRa+80+lQu92edEYwK7GSOvHBYEBZltFwOORcz9F5JTG2YFymY770RlgEcRUa22IzJ7FEE/EkSRB4F9I2eK9pSPzm6ZNun78kI9pZW6Td9SXJyqRpKi0LiMM71/Prx4988+guf/3+5RwReRXQKZxB3crP91dpZWGe+3SswxRoIg7efv6k5Wc8HnPkAjHi70pw6/ieP3B49cJn0HLAGMTxLhS9KM/ttus7VOgyzflTQAd6smjegfcq2rbodgx65f1+3xTooVN7ZqM9fzjb5qhtCaE2hFUYcYPPJvtKAuSwyoUFLItczEMTz4xdvke1t7Hs///Q4gcXpfFCh1vEhW9JYKUhCg9NvAueydTwnQmQ4TIVZ1DYgSa0ExRx73kd3gLAV8R+oaWrGCBYALhFmoqDygLALoLYRJyI6B8D/fVadcmsawAAAABJRU5ErkJggg==";
        private static string Icon32Base64 = "iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAIfSURBVFhHrZe9TgJBFIUHfAVfwIQQbawshIpohAIjsVUbfQSobBS0sJJH0EqsNcEAhVJJY2WlJsQXsLVe54xzN7vD7s7d2f2SYX4Ycs7cuXOjBZED7Xa7K7vz/1k6MhvIIg4yGQiK1+t10Wg0MGTR6XRUX1SfDmQRD+IUAY74eDwWk8lEzxb3UQSW1GcKUooPZbuX7Xc+n5exUCqV0PnmUl0BN+wk3u/3d2Xrosc8GBGCbcDhzt90T5hzBcuAY8Jt6J4w5wprErqIGzmAk0O8Gfw9Kwk54nfPH+L09lUMXj5VE54n9nc21Xc68Wqylc3fUz7ERoArPph+iavjqlhfWRbv3z/KzEGtLA63VvWuaBILkYs4QI851rksGHAVJ8x5FMgRImQgqzjANSRhVMienwN5iSMHni5bkbk1Go28oDiKlNroIk5zQEnXPHtU46PttYK46XjqS+LkuiB1aE2JY1DMIo758GLPN4KxLfslvjhADjiLY267c4OQOLCWYojhZHTnpji9ew6mOICBHgZIjuDziIPMpCk6SRS1q0QTZpiD2Y6EM9HbWFifoXnnIDHbUxJyazNBUNjVafM0ADjPksjDwMIr4OREnsQmDCcSKgJxRFRCPQoRWwc4kUBtl0apYX9qEgtRkgmMsaZZqHBcrP8XzGazaaVSQfhq8k8stYbeKt6qhtceZuogJtZSDMxI5HFygmUABE1oMosLIcQf2rCdbdxgd4YAAAAASUVORK5CYII=";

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
                ( "Taxa", "Group:2" ),
                
                /// <param name="Taxon list:">
                /// 此参数用于选择作为附件加载的分类单元列表文本文件，文件每行包含一个分类单元名称。
                /// </param>
                ( "Taxon list:", "Attachment:" ),
                ( "分类单元列表应为附件，且每行包含一个分类单元", "Label:[\"Left\",\"Italic\",\"#808080\"]" ),

                /// <param name="Match attribute:">
                /// 此参数用于选择与附件中分类单元列表进行匹配的属性。
                /// </param>
                ( "Match attribute:", "AttributeSelector:Name" ),
                
                /// <param name="Match attribute type:">
                /// 此参数用于选择[匹配属性](#match-attribute)的类型。
                /// </param>
                ( "Match attribute type:", "AttributeType:String" ),
                
                /// <param name="Apply to:">
                /// 此参数决定将属性应用到哪些分类单元。
                /// 
                /// - `Specified taxa`：仅应用到名称出现在分类单元列表中的分类单元。
                /// - `Specified taxa and all ancestors`：应用到列表中指定的分类单元及其所有祖先，直到树的根节点。
                /// - `Specified taxa and ancestors up to LCA`：应用到列表中指定的分类单元及其祖先，直到这些分类单元的最近共同祖先。
                /// - `LCA`：应用到名称出现在列表中的分类单元的最近共同祖先。
                /// - `LCA and all children`：列表中分类单元的最近共同祖先及其所有后代（包括未出现在列表中的分类单元）。
                /// </param>
                ( "Apply to:", "ComboBox:0[\"指定分类单元\",\"指定分类单元及所有祖先\",\"指定分类单元及直到最近共同祖先的祖先\",\"最近共同祖先\",\"最近共同祖先及所有后代\"]" ),

                ( "Attribute", "Group:3" ),
                
                /// <param name="Attribute:">
                /// 要添加到指定分类单元的新属性名称。
                /// </param>
                ( "Attribute:", "TextBox:" ),
                
                /// <param name="Attribute type:">
                /// 新属性的类型。
                /// </param>
                ( "Attribute type:", "AttributeType:String"),
                
                /// <param name="New value:">
                /// 要添加的属性值。所有获得该属性的节点都使用同一个值。其类型应与[属性类型](#attribute-type)一致，
                /// 即属性类型为 `String` 时输入文本字符串，属性类型为 `Number` 时输入（十进制）数值。
                /// </param>
                ( "New value:", "TextBox:"),

                /// <param name="Apply">
                /// 此按钮将更改应用到其他参数，并触发树图重绘。
                /// </param>
                ( "Apply", "Button:" )
            };
        }

        public static bool OnParameterChange(object tree, Dictionary<string, object> previousParameterValues, Dictionary<string, object> currentParameterValues, out Dictionary<string, ControlStatus> controlStatus, out Dictionary<string, object> parametersToChange)
        {
            controlStatus = new Dictionary<string, ControlStatus>();
            parametersToChange = new Dictionary<string, object>() { { "Apply", false } };

            if ((string)previousParameterValues["Attribute:"] != (string)currentParameterValues["Attribute:"])
            {
                string attributeName = (string)currentParameterValues["Attribute:"];

                string attrType = ((TreeNode)tree).GetAttributeType(attributeName);

                if (!string.IsNullOrEmpty(attrType) && previousParameterValues["Attribute type:"] == currentParameterValues["Attribute type:"])
                {
                    parametersToChange.Add("Attribute type:", attrType);
                }
            }

            if ((string)previousParameterValues["Match attribute:"] != (string)currentParameterValues["Match attribute:"])
            {
                string attributeName = (string)currentParameterValues["Match attribute:"];

                string attrType = ((TreeNode)tree).GetAttributeType(attributeName);

                if (!string.IsNullOrEmpty(attrType) && (string)previousParameterValues["Match attribute type:"] == (string)currentParameterValues["Match attribute type:"])
                {
                    parametersToChange.Add("Match attribute type:", attrType);
                }
            }

            Attachment previousAttachment = (Attachment)previousParameterValues["Taxon list:"];
            Attachment newAttachment = (Attachment)currentParameterValues["Taxon list:"];

            return (bool)currentParameterValues["Apply"] || (previousAttachment != newAttachment);
        }

        public static void Transform(ref TreeNode tree, Dictionary<string, object> parameterValues, Action<double> progressAction)
        {
            Attachment attachment = (Attachment)parameterValues["Taxon list:"];

            if (attachment != null)
            {
                string[] taxonListString = attachment.GetLines();

                string attributeName = (string)parameterValues["Attribute:"];

                string attrType = (string)parameterValues["Attribute type:"];

                string attrValue = (string)parameterValues["New value:"];

                int applyTo = (int)parameterValues["Apply to:"];

                string matchAttribute = (string)parameterValues["Match attribute:"];
                string matchAttributeType = (string)parameterValues["Match attribute type:"];

                double[] taxonListDouble = null;

                if (matchAttributeType == "Number")
                {
                    double elDouble = double.NaN;
                    taxonListDouble = (from el in taxonListString where double.TryParse(el, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out elDouble) && !double.IsNaN(elDouble) select elDouble).ToArray();
                }

                if (applyTo == 0 || applyTo == 1 || applyTo == 2)
                {
                    TreeNode lca = null;

                    if (applyTo == 2)
                    {
                        if (matchAttributeType == "String")
                        {
                            lca = GetLCA(tree, taxonListString, matchAttribute);
                        }
                        else if (matchAttributeType == "Number")
                        {
                            lca = GetLCA(tree, taxonListDouble, matchAttribute);
                        }
                    }

                    foreach (TreeNode leaf in tree.GetLeaves())
                    {
                        TreeNode node = leaf;

                        bool matches = false;

                        if (matchAttributeType == "String")
                        {
                            if (node.Attributes.TryGetValue(matchAttribute, out object attrObject) && attrObject is string matchAttrValue && !string.IsNullOrEmpty(matchAttrValue))
                            {
                                matches = taxonListString.Contains(matchAttrValue);
                            }
                        }
                        else if (matchAttributeType == "Number")
                        {
                            if (node.Attributes.TryGetValue(matchAttribute, out object attrObject) && attrObject is double matchAttrValue && !double.IsNaN(matchAttrValue))
                            {
                                matches = taxonListDouble.Contains(matchAttrValue);
                            }
                        }

                        if (matches)
                        {
                            TreeNode targetNode = applyTo == 0 ? node.Parent : applyTo == 1 ? null : lca?.Parent;

                            while (node != targetNode)
                            {
                                if (attributeName == "Name" && attrType == "String")
                                {
                                    node.Name = attrValue;
                                }
                                else if (attributeName == "Support" && attrType == "Number")
                                {
                                    node.Support = double.Parse(attrValue);
                                }
                                else if (attributeName == "Length" && attrType == "Number")
                                {
                                    node.Length = double.Parse(attrValue);
                                }
                                else if (!string.IsNullOrEmpty(attrType))
                                {
                                    if (attrType == "String")
                                    {
                                        node.Attributes[attributeName] = attrValue;
                                    }
                                    else if (attrType == "Number")
                                    {
                                        node.Attributes[attributeName] = double.Parse(attrValue);
                                    }
                                }
                                node = node.Parent;
                            }
                        }
                    }
                }
                else if (applyTo == 3 || applyTo == 4)
                {
                    TreeNode node = null;

                    if (matchAttributeType == "String")
                    {
                        node = GetLCA(tree, taxonListString, matchAttribute);
                    }
                    else if (matchAttributeType == "Number")
                    {
                        node = GetLCA(tree, taxonListDouble, matchAttribute);
                    }

                    if (node == null)
                    {
                        throw new Exception("找不到指定的祖先！");
                    }

                    if (applyTo == 3)
                    {
                        if (attributeName == "Name" && attrType == "String")
                        {
                            node.Name = attrValue;
                        }
                        else if (attributeName == "Support" && attrType == "Number")
                        {
                            node.Support = double.Parse(attrValue);
                        }
                        else if (attributeName == "Length" && attrType == "Number")
                        {
                            node.Length = double.Parse(attrValue);
                        }
                        else if (!string.IsNullOrEmpty(attrType))
                        {
                            if (attrType == "String")
                            {
                                node.Attributes[attributeName] = attrValue;
                            }
                            else if (attrType == "Number")
                            {
                                node.Attributes[attributeName] = double.Parse(attrValue);
                            }
                        }
                    }
                    else
                    {
                        foreach (TreeNode child in node.GetChildrenRecursiveLazy())
                        {
                            if (attributeName == "Name" && attrType == "String")
                            {
                                child.Name = attrValue;
                            }
                            else if (attributeName == "Support" && attrType == "Number")
                            {
                                child.Support = double.Parse(attrValue);
                            }
                            else if (attributeName == "Length" && attrType == "Number")
                            {
                                child.Length = double.Parse(attrValue);
                            }
                            else if (!string.IsNullOrEmpty(attrType))
                            {
                                if (attrType == "String")
                                {
                                    child.Attributes[attributeName] = attrValue;
                                }
                                else if (attrType == "Number")
                                {
                                    child.Attributes[attributeName] = double.Parse(attrValue);
                                }
                            }
                        }
                    }
                }
            }
        }

        public static TreeNode GetLCA(TreeNode tree, string[] taxonList, string attributeName)
        {
            List<TreeNode> nodes = tree.GetChildrenRecursive();

            if (taxonList.Length > 0)
            {
                TreeNode seed = null;

                foreach (TreeNode node in nodes)
                {
                    if (node.Attributes.TryGetValue(attributeName, out object attrValue) && attrValue is string attrString && !string.IsNullOrEmpty(attrString) && taxonList.Contains(attrString))
                    {
                        seed = node;
                        break;
                    }
                }

                while (seed != null && !GetAllAttributesString(seed, attributeName).ContainsAll(taxonList))
                {
                    seed = seed.Parent;
                }

                return seed;
            }
            else
            {
                return null;
            }
        }

        public static TreeNode GetLCA(TreeNode tree, double[] taxonList, string attributeName)
        {
            List<TreeNode> nodes = tree.GetChildrenRecursive();

            if (taxonList.Length > 0)
            {
                TreeNode seed = null;

                foreach (TreeNode node in nodes)
                {
                    if (node.Attributes.TryGetValue(attributeName, out object attrValue) && attrValue is double attrDouble && !double.IsNaN(attrDouble) && taxonList.Contains(attrDouble))
                    {
                        seed = node;
                        break;
                    }
                }

                while (seed != null && !GetAllAttributesDouble(seed, attributeName).ContainsAll(taxonList))
                {
                    seed = seed.Parent;
                }

                return seed;
            }
            else
            {
                return null;
            }
        }

        public static IEnumerable<string> GetAllAttributesString(TreeNode node, string attributeName)
        {
            foreach (TreeNode child in node.GetChildrenRecursiveLazy())
            {
                if (child.Attributes.TryGetValue(attributeName, out object attrValue) && attrValue is string attrString && !string.IsNullOrEmpty(attrString))
                {
                    yield return attrString;
                }
            }
        }

        public static IEnumerable<double> GetAllAttributesDouble(TreeNode node, string attributeName)
        {
            foreach (TreeNode child in node.GetChildrenRecursiveLazy())
            {
                if (child.Attributes.TryGetValue(attributeName, out object attrValue) && attrValue is double attrDouble && !double.IsNaN(attrDouble))
                {
                    yield return attrDouble;
                }
            }
        }
    }
}