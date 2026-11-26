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
using VectSharp;
using System.Text.Json;
using System.Runtime.InteropServices;

namespace CollapseNode
{
    /// <summary>
    /// 此模块可用于“折叠”节点，即隐藏所选节点下方的拓扑结构，并将该节点及其后代显示为一个三角形。
    /// 
    /// 既可手动启用此模块，也可使用“折叠选择”选择操作模块。
    /// </summary>
    /// 
    /// <description>
    /// ## 更多信息
    /// 
    /// 此模块与“卡通化节点”模块的区别在于：使用“卡通化节点”模块时，三角形的大小与卡通化节点下方的叶节点数量成正比；
    /// 而使用此模块时，三角形的大小始终相同（对应于使用“卡通化节点”模块时该节点仅有两个后代的情形）。
    /// 
    /// 此模块首先移除所选节点的所有子节点，仅保留两个；然后调整这两个剩余子节点的枝长，使其分别对应于所选节点下方距离最近和最远的叶节点。
    /// 
    /// 随后，此模块向所选节点（以及两个子节点）添加一个属性，其名称对应于“卡通化节点”模块的 Id（即 `0c3400fd-8872-4395-83bc-a5dc5f4967fe`），
    /// 其值为[填充颜色](#填充颜色)的表示形式；同时添加另一个属性，其名称对应于此模块的 Id（即 `3812314b-e821-4399-abfd-2a929a7a7d80`），
    /// 其值仅为 `Collapsed`。这会向兼容的坐标模块和绘图动作模块发出信号，表明该节点及其后代已“折叠”，应按相应方式绘制。
    /// 
    /// 使用其他模块（如“添加属性”或“自定义脚本”）应用相同属性，也可以获得相同结果。
    /// </description>

    public static class MyModule
    {
        public const string Name = "折叠节点";
        public const string HelpText = "折叠一个节点。";
        public const string Author = "Giorgio Bianchini";
        public static Version Version = new Version("1.0.0");
        public const string Id = "3812314b-e821-4399-abfd-2a929a7a7d80";
        public const ModuleTypes ModuleType = ModuleTypes.FurtherTransformation;

        public static bool Repeatable { get; } = true;
		
		private static string Icon16Base64 = "iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAYAAAAf8/9hAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAACQSURBVDhPYxhwwAilCQKv2o0OQAqE68ECENCI1wAcmg4C8QMgVgBiewwDCGgCYWRQDzegqKjo/2tWeYa3bCCDwQCXJmRQzwRlgMHiznyQgY5A3AjE9kAcD8Qgl4BcBDcZGaC4oK+vD8VLJIUBNgOQAc5YAGmEchjwGUAQIBtECkAJRHLAwBuAEgtQJj0BAwMA/AEwYiIJ9gMAAAAASUVORK5CYII=";
        private static string Icon24Base64 = "iVBORw0KGgoAAAANSUhEUgAAABgAAAAYCAYAAADgdz34AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAADKSURBVEhLYxgFhAAjlCYbuNdu0mZm+C8KZDoAcT1YEAEaSbaAgIEHgfgBhMmgAMT2BC0gxsD/DAxfgQa9hgihgHqsFnjVbgQZRo6B6ADVgqKioobXrPL1b9lAvgMDUg1EB/VMUAYM1C/uzAdZ6gjEjUBsD8TxQIEskBwQg3ylALQQFGREAXQf/O/r60MRo2ocYLMAHVCUioixAB0QygdQGgJAFkCZVAOM6IaS6gOSAC18gJ5MqQ5GLSAIhr4F6Dm5AUih58YRDRgYAEtqUavuODR2AAAAAElFTkSuQmCC";
        private static string Icon32Base64 = "iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsEAAA7BAbiRa+0AAAGQSURBVFhH7ZQ9SwNBEIZn9q4QLKws/ChEu1T2UTwhKCqkFKzsLYOlYmws8wP8DYKI/pwQzoAgWAiiYJMd390787G54s7cJYX3wLK3M3uZd9/ZC5XMGo7nKSC8f/lY8UQHzBwI0Y6QtAsUMF4QwcUoNyBHAWkK8oeIhIopRL5uIzb+R46aT+vU0zURvUXMuwitRpkIWPyJqcvCHWLpkshblAGsruxkFymZqKBLGgG5FnRJEtBoNJqYbCKc26Rvb8E8DjHUQy0hir7HiezEApRdDLBBg8L5xhGPmXwt4mODP/56dhJ/odVq8d3NKfseraDgMaTcIhxizGNUcMsPcYQz+HeO1pwwqSr2LTF6Yd7PgtsCe2wjwAYc6s2H5Z6mqhaqYcMeQmtRps8XXHqBji6x7uD5VYSTrOy3IJMAl4kE5SHA5eDifkMpL8BFDbA0Y+SrARBEz+YiR23MWYBLCoeKFeAy6pBso0ibf4sOU5SAJCb/kPPEuJHkSJHM3IFSQCmgFJD4VzxNXAeu47nkv0D0A4bH0ZO2zTH8AAAAAElFTkSuQmCC";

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

        public static List<(string, string)> GetGlobalSettings()
        {
            return new List<(string, string)>()
            {
                /// <param name="Default cartoon colour:">
                /// 此全局设置决定启用此模块时使用的默认颜色。可通过 Edit > Preferences... 打开全局设置窗口进行更改
                /// （更改不会影响已添加到绘图中的此模块实例，仅影响新实例）。请注意，此设置同时影响“卡通化节点”和“折叠节点”模块。
                /// </param>
                ("Default cartoon colour:", "Colour:[240,240,240,255]")
            };
        }

        public static List<(string, string)> GetParameters(TreeNode tree)
        {
            Colour defaultColour = Colour.FromRgb(240, 240, 240);

            if (TreeViewer.GlobalSettings.Settings.AdditionalSettings.TryGetValue("Default cartoon colour:", out object defaultColourObject))
            {
				if (defaultColourObject is Colour col)
				{
					defaultColour = col;
				}
				else if (defaultColourObject is JsonElement element)
				{
					defaultColour = JsonSerializer.Deserialize<Colour>(element.GetRawText(), GlobalSettings.SerializationOptions);
				}
            }

            List<string> leafNames = tree.GetLeafNames();

            return new List<(string, string)>()
            {
                /// <param name="Node:">
                /// 此参数选择要“折叠”的节点。如果只选中一个节点，则折叠该节点；如果选中多个节点，则折叠它们的所有最近共同祖先（LCA）。
                /// 节点根据其 `Name` 选择。请注意，如果所选节点是树的叶节点，则此模块不会产生效果。
                /// </param>
                ( "Node:", "Node:[\"" + leafNames[0] +"\",\"" + leafNames[^1] + "\"]" ),
                
                /// <param name="Equalise lengths">
                /// 如果勾选此复选框，则调整所选节点后代的枝长，使折叠后的节点呈现为等腰三角形。
                /// 否则，三角形较短的一边对应距离所选节点最近的后代位置，较长的一边对应距离所选节点最远的后代节点位置。
                /// </param>
                ( "Equalise lengths", "CheckBox:true" ),
                
                /// <param name="Fill colour:" default="参见[默认卡通化颜色](#默认卡通化颜色)">
                /// 绘制树时用于填充三角形的颜色。默认值由[默认卡通化颜色](#默认卡通化颜色)全局设置决定。
                /// 如果安装了“颜色选择器”菜单操作模块，可按 `CTRL+SHIFT+C`（macOS 上为 `CMD+SHIFT+C`）打开颜色选择对话框来选择此颜色。
                /// </param>
                ( "Fill colour:", "Colour:[" + (defaultColour.R * 255).ToString("0") + "," + (defaultColour.G * 255).ToString("0") + "," + (defaultColour.B * 255).ToString("0") + "," + (defaultColour.A * 255).ToString("0") + "]" )
            };
        }

        public static bool OnParameterChange(object tree, Dictionary<string, object> previousParameterValues, Dictionary<string, object> currentParameterValues, out Dictionary<string, ControlStatus> controlStatus, out Dictionary<string, object> parametersToChange)
        {
            controlStatus = new Dictionary<string, ControlStatus>();
            parametersToChange = new Dictionary<string, object>() { };

            return !((string[])previousParameterValues["Node:"]).SequenceEqual((string[])currentParameterValues["Node:"]) || !((VectSharp.Colour)currentParameterValues["Fill colour:"]).Equals(((VectSharp.Colour)previousParameterValues["Fill colour:"])) || ((bool)currentParameterValues["Equalise lengths"] != (bool)previousParameterValues["Equalise lengths"]);
        }

        public static void Transform(ref TreeNode tree, Dictionary<string, object> parameterValues, Action<double> progressAction)
        {
            string[] nodeElements = (string[])parameterValues["Node:"];

            TreeNode node = tree.GetLastCommonAncestor(nodeElements);

            bool equaliseLengths = (bool)parameterValues["Equalise lengths"];

            string fillColourString = ((VectSharp.Colour)parameterValues["Fill colour:"]).ToHexString();

            List<TreeNode> leaves = node.GetLeaves();

            if (leaves.Count > 1)
            {
                if (equaliseLengths)
                {
                    double meanLength = 0;
                    for (int i = 0; i < leaves.Count; i++)
                    {
                        meanLength += node.PathLengthTo(leaves[i], TreeNode.NodeRelationship.Ancestor);
                    }
                    meanLength /= leaves.Count;

                    node.Children.Clear();
                    node.Attributes["0c3400fd-8872-4395-83bc-a5dc5f4967fe"] = fillColourString;
                    node.Attributes["3812314b-e821-4399-abfd-2a929a7a7d80"] = "Collapsed";

                    TreeNode child1 = new TreeNode(node) { Length = meanLength, Name = leaves[0].Name };
                    child1.Attributes["0c3400fd-8872-4395-83bc-a5dc5f4967fe"] = fillColourString;
                    child1.Attributes["3812314b-e821-4399-abfd-2a929a7a7d80"] = "Collapsed";

                    TreeNode child2 = new TreeNode(node) { Length = meanLength, Name = leaves[^1].Name };
                    child2.Attributes["0c3400fd-8872-4395-83bc-a5dc5f4967fe"] = fillColourString;
                    child1.Attributes["3812314b-e821-4399-abfd-2a929a7a7d80"] = "Collapsed";

                    node.Children.Add(child1);
                    node.Children.Add(child2);
                }
                else
                {
                    double minLength = double.MaxValue;
                    double maxLength = double.MinValue;

                    string minName = null;
                    string maxName = null;

                    for (int i = 0; i < leaves.Count; i++)
                    {
                        double leafLength = node.PathLengthTo(leaves[i], TreeNode.NodeRelationship.Ancestor);
                        if (leafLength > maxLength)
                        {
                            maxLength = leafLength;
                            maxName = leaves[i].Name;
                        }

                        if (leafLength < minLength)
                        {
                            minLength = leafLength;
                            minName = leaves[i].Name;
                        }
                    }

                    node.Children.Clear();
                    node.Attributes["0c3400fd-8872-4395-83bc-a5dc5f4967fe"] = fillColourString;
                    node.Attributes["3812314b-e821-4399-abfd-2a929a7a7d80"] = "Collapsed";

                    TreeNode child1 = new TreeNode(node) { Length = minLength, Name = minName };
                    child1.Attributes["0c3400fd-8872-4395-83bc-a5dc5f4967fe"] = fillColourString;
                    child1.Attributes["3812314b-e821-4399-abfd-2a929a7a7d80"] = "Collapsed";

                    TreeNode child2 = new TreeNode(node) { Length = maxLength, Name = maxName };
                    child2.Attributes["0c3400fd-8872-4395-83bc-a5dc5f4967fe"] = fillColourString;
                    child2.Attributes["3812314b-e821-4399-abfd-2a929a7a7d80"] = "Collapsed";

                    node.Children.Add(child1);
                    node.Children.Add(child2);
                }
            }
        }
    }
}