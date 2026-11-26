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
using VectSharp;
using System.Runtime.InteropServices;

namespace Add_attribute
{
    /// <summary>
    /// 此模块用于为树中的节点添加新属性。如果该属性已经存在，则此模块会更改其值。
    ///
    /// 既可手动添加此模块，也可在树图中选中节点后点击 `+` 按钮来添加新属性。
    /// </summary>
    /// 
    /// <description>
    /// ## 更多信息
    /// 
    /// 此模块与“更改属性”模块的区别在于：此模块允许为新属性指定任意名称，因此可以创建新属性；
    /// 而“更改属性”模块只允许选择树中已经存在的属性，因此只能更改现有属性的值。
    /// </description>

    public static class MyModule
    {
        public const string Name = "添加属性";
        public const string HelpText = "添加或更改节点属性的值。";
        public const string Author = "Giorgio Bianchini";
        public static Version Version = new Version("1.0.1");
        public const string Id = "afb64d72-971d-4780-8dbb-a7d9248da30b";
        public const ModuleTypes ModuleType = ModuleTypes.FurtherTransformation;

        public static bool Repeatable { get; } = true;
        
        private static string Icon16Base64 = "iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAYAAAAf8/9hAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAEpSURBVDhPlZOxUoNAEIbvVB7BFxB6a1JZUdjkGVLSQmXhmIyFHS2deYY0zkCVShoabWH0AfQdzvv3lvMCh4zfDPNn73b/ZXeCFAtkWbbV8mCif4Ji/aiu65QP3J1x7oShc5qmIooiOquqSuR5TjrgNfAVg7quRVEUEjpwwWqZKwZJkkAU6xQUYy535tv7g3r7+OLoFOTaEeY6P21W4m7/Kt4/v/nE0Pc9/9IsdYZyqgX51NRXDFDkmlDVc67oMQZ4Y+P0V2fEgJIdgwHsYFeWpZ3Jnfn66lK+PK4loEsPdMGvYxeIYpigeNxxjHUemwDqvGBwAkzcnfDxL54dnLMSTdMc4ziWbdvehGEogiDYIsY5JaxXZvOHZkeqmXwL+r+OJFoslOMZhPgBVrklcs7G+GIAAAAASUVORK5CYII=";
        private static string Icon24Base64 = "iVBORw0KGgoAAAANSUhEUgAAABgAAAAYCAYAAADgdz34AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAGkSURBVEhLrZUtT8RAEIangMIRIFggDcEA/hRBVIDAg0LWFoXg44LANbg6MIAGBEmbQFCoCsAcoQ38APgPZWc7bbbdj24TnqSZ27m9952daXsO9CQIghMWjsvVP4Pi7CqyLCtswL1j9NtOqsp93wfXdcukBeMUjXSJx3EMURRBkiR8Xe2p1kZs2oLf03bcT1mLFqE4C73bIjJBUaKPuOd5GPgp6LMZFMfjqdqyeXhXXD2OaGUGNaQhd1W+Mj8N57evrN4CVhdmKKsGh9wwsGnL3NSktUnDwCS+dXTfELMxyfMc0jQF/qroqvz9+xcOLl9gZ30JdjeWKVvm1xZnG68b7D2K43PBGBoHKvL29aMcMFe92C/4xUAd1KOiAZ8DbVuunz5oBbwNZ3sDuHn+bOTbVJWHYVgbDDGJxxJRiYkmKtiBBizU4jW6NunaIsIFhBa14a8KcpRO0m6Lo4C2amlsoMFIM6nuoofTbUdXqQ6pAp0JwivuaaBENxP6WqZrBm10M0GT9n3ehfb/QGUiPqHSrahBa4C0TfqKI0YDRDTB2EccAOAP+5oIPGiJgooAAAAASUVORK5CYII=";
        private static string Icon32Base64 = "iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAIOSURBVFhHtZa/TgJBEMb38BV8ARNCtLHSAiuiCRSa2KuVj8DZCw8Ana2FidqZWJgAhaG7xgcwJjyG9bnfsnu5m2N3Z/fwlyz754Dvu5m5gURsgeFwOJLT/XoXRmMDTcRBIwNl8X6/LwaDAZYs0jRVc0u9RtBEvExUBDji8/lcLBYLvau/z0RgR70GECj+IcerHL+r1aqDg3a7jakwF5QCbtiN+HQ6vZBjhBn7ckQMbAMROf/Ss4HuFSwDkQV3pGcD3Su8NeASf/78Fod7u3pXBTnvdrvHcmC+k0fn+DytAacBn/jL8keIPK+ZMCK68HpydOjnjQHrY8gJuzFx1euI69N9fcrD+Rhyc67uXEbAFgkX1hSE5jzGBPqETI9aVwzE5jzEBOmQ4+Ix9IUdOUauIQIzlPL1xAIVR5NSRcjNOfAVHq7fnB0k4jHN9dGa20kidcyZEsei5Qs7hRMJD4U4QAqcOY8x4aAiDqytmHOnoSaoOICBMRYoDhRJmf8wQWEVIb4cIhCDqAGVrZd1NhShXlUoDmNMKANUKJCiBnR+otMRS6UTZlm2lD+diErPtErzywZox3t7ehiLy5NaYYVQewq4kSjXQhOsRcTpjtsoQmsf8EUCzGazHO1Vj6hUWA0AlwmscaapdTguzr9kYFNhYvaK0+J8z9SNUJwRMNBIbOPODSwDoGxC01hcCCH+ADILl2HQ8UejAAAAAElFTkSuQmCC";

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
                /// <param name="Node:">
                /// 此参数用于选择要添加或更改属性的节点。如果只选中一个节点，属性就会添加到该节点。
                /// 如果选中了多个节点，则属性会应用到这些节点的最近共同祖先（LCA）。节点根据其 `Name` 选择。
                /// </param>
                ( "Node:", "Node:[\"" + leafNames[0] +"\",\"" + leafNames[^1] + "\"]" ),
                
                /// <param name="Apply recursively to all children">
                /// 如果勾选此复选框，属性会添加到所选节点的所有后代。否则，属性只应用到该节点本身。
                /// </param>
                ( "Apply recursively to all children", "CheckBox:false"),

                ( "Attribute", "Group:3" ),
                
                /// <param name="Attribute:">
                /// 新属性的名称。如果所选节点中已经存在同名属性，此模块会更改该属性的值。
                /// </param>
                ( "Attribute:", "TextBox:" ),
                
                /// <param name="Attribute type:">
                /// 新属性的类型。
                /// </param>
                ( "Attribute type:", "AttributeType:String"),
                
                /// <param name="New value:">
                /// 新属性的值。其类型应与[属性类型](#attribute-type)一致，即属性类型为 `String` 时输入文本字符串，
                /// 属性类型为 `Number` 时输入（十进制）数值。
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

            return (bool)currentParameterValues["Apply"];
        }

        public static void Transform(ref TreeNode tree, Dictionary<string, object> parameterValues, Action<double> progressAction)
        {
            string[] nodeElements = (string[])parameterValues["Node:"];

            TreeNode node = tree.GetLastCommonAncestor(nodeElements);

            if (node == null)
            {
                throw new Exception("找不到指定的节点！如果更改了某些节点的 Name，请重新选择该节点！");
            }

            string attributeName = (string)parameterValues["Attribute:"];

            string attrType = (string)parameterValues["Attribute type:"];

            string attrValue = (string)parameterValues["New value:"];

            bool applyToChildren = (bool)parameterValues["Apply recursively to all children"];

            if (!applyToChildren)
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
