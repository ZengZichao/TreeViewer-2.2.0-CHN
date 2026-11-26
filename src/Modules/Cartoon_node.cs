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
using VectSharp;
using System.Runtime.InteropServices;

namespace CartoonNode
{
    /// <summary>
    /// 此模块可将节点“卡通化”：隐藏所选节点下方的拓扑结构，并将该节点及其后代显示为三角形。
    ///
    /// 既可手动启用此模块，也可使用“所选节点卡通化”选择动作模块。
    /// </summary>
    ///
    /// <description>
    /// ## 更多信息
    ///
    /// 此模块与“折叠节点”模块的区别在于：使用此模块时，三角形的大小与卡通化节点下方的叶端数量成正比；
    /// 而使用“折叠节点”模块时，三角形的大小始终相同（对应于使用此模块时该节点仅有两个后代的情形）。
    ///
    /// 此模块通过向所选节点（及其后代）添加一个属性来工作，该属性的名称与此模块的 Id 一致
    /// （即 `0c3400fd-8872-4395-83bc-a5dc5f4967fe`），其值表示[填充颜色](#fill-colour)。这向兼容的坐标模块和
    /// 绘图操作模块表明该节点及其后代已“卡通化”，应按相应方式绘制。
    ///
    /// 使用其他模块（如“添加属性”或“自定义脚本”）应用相同属性，也可以获得相同结果。
    /// </description>

    public static class MyModule
    {
        public const string Name = "卡通化节点";
        public const string HelpText = "标记节点，使其显示为“卡通”形状。";
        public const string Author = "Giorgio Bianchini";
        public static Version Version = new Version("1.0.0");
        public const string Id = "0c3400fd-8872-4395-83bc-a5dc5f4967fe";
        public const ModuleTypes ModuleType = ModuleTypes.FurtherTransformation;

        public static bool Repeatable { get; } = true;
		private static string Icon16Base64 = "iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAYAAAAf8/9hAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAACDSURBVDhPY2SAgqKiov9QJnmAXAOYoDTZgGIDWKA00cCrdmMDkKqH8BgaWYj1O5rGg1C6HiUW+vr64HwYwKLxAIQJBvU4vUBAIxxgGECsRhjASEg3uO1BFEGNUIAIAxgg0QWYBsAAkQbhNgAGCMUCQQNgAM2gRihNvAEwgMMgcgEDAwAFHzd9VMnTCAAAAABJRU5ErkJggg==";
        private static string Icon24Base64 = "iVBORw0KGgoAAAANSUhEUgAAABgAAAAYCAYAAADgdz34AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAADISURBVEhL7ZTBDcIwDEVTJFgDNuHOOLmj0AWySzeg81TMUOw0LlbVKInd3HhSZOfyn6y47UzEWvuC4pZbA0Awx/ZQTrE24y/Iwrdo9t6vdymP58C3se/49mgEm+Ax1rt6gp3g99IGnPgNMBgOTo/hGNzD4eGBakFpMFEsqA0msgJpMJEUaIMJvkXrNkznq/lcbthicHUowyXXEieAEoSAVJQWEEpRXkAIReUColJULyAKRXIBkRHpBcSOCPn9TY9iI8KPsyXGfAEQemYQ4Nk4pQAAAABJRU5ErkJggg==";
        private static string Icon32Base64 = "iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsIAAA7CARUoSoAAAAFVSURBVFhHvZTNccMgEEZFrikqPsdFuAfp7B8VoCJcglNNjulE2Q/p86wYg5BZ9GZ2AFv2vl1ArlG0bXuT4Tqt9uFjHsmuyUHYgRHjMAyLz2viOzCOo48cnHOm4QW4eIV+OPbMVlgwIjwDVXnV6dUzYFk1OF5+9E3rq3aAFSOQWAIW+qZdqwgwKYgkvs9j49h2TckW6MQyhO8VJP6bptN3Jh1gxYhExb0Ekz9xNAZd1/lFbgf0bzMqDpk6wPtd0uotFYcktyAlVZqYJAV0iwHW3+fHTaI4MVk9hEjKxBYVh6wKWLU6xlMgbLckPSC5TKskJotTpl9Kv59f88yDxGZJZ3xh4Ragul2J3jM5dAcZEOEWWHXC/+/q2wenXwYtASxE8gRIBZFtAsRQ5D0BYiBSJkAKRGwEyBsitgJkg0gdAZIhUleAJEROmFQXIBGR/QTIUqTp/wGoudwIQ454rgAAAABJRU5ErkJggg==";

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
                /// 此全局设置确定启用此模块时使用的默认颜色。可从“编辑”>“首选项...”打开的全局设置窗口中更改
                /// （更改不会影响已经添加到树图中的此模块实例，仅影响新实例）。此设置同时影响“卡通化节点”和
                /// “折叠节点”模块。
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
                /// 此参数选择要卡通化的节点。如果只选中一个节点，则卡通化该节点。
                /// 如果选中了多个节点，则卡通化这些节点的最近共同祖先（LCA）。节点根据其 `Name` 选择。
                /// 如果所选节点是叶端（叶端），则此模块不会产生任何效果。
                /// </param>
                ( "Node:", "Node:[\"" + leafNames[0] +"\",\"" + leafNames[^1] + "\"]" ),
                
                /// <param name="Equalise lengths">
                /// 如果勾选此复选框，将调整所选节点后代的分支长度，使卡通化后的节点呈三角形。否则，卡通化图形会呈现“尖刺状”，
                /// 因为图形的远边会经过对应于该所选节点下方每个叶端在树中位置的坐标点。
                /// </param>
                ( "Equalise lengths", "CheckBox:true" ),
                
                /// <param name="Fill colour:" default="参见[默认卡通化颜色](#default-cartoon-colour)">
                /// 绘制树时用于填充三角形的颜色。默认值由[默认卡通化颜色](#default-cartoon-colour)全局设置确定。
                /// 如果安装了“颜色选择器”菜单动作模块，可按 `CTRL+SHIFT+C`（macOS 上为 `CMD+SHIFT+C`）打开颜色选择对话框来选择此颜色。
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

            List<TreeNode> nodes = node.GetChildrenRecursive();

            bool equaliseLengths = (bool)parameterValues["Equalise lengths"];

            List<TreeNode> leaves = node.GetLeaves();

            if (leaves.Count > 1)
            {
                if (equaliseLengths)
                {
                    double[] leafLengths = new double[leaves.Count];
                    for (int i = 0; i < leaves.Count; i++)
                    {
                        leafLengths[i] = node.PathLengthTo(leaves[i], TreeNode.NodeRelationship.Ancestor);
                    }
                    double meanLength = leafLengths.Average();

                    for (int i = 1; i < nodes.Count; i++)
                    {
                        double upstreamLength = node.PathLengthTo(nodes[i], TreeNode.NodeRelationship.Ancestor);
                        double downstreamLength = nodes[i].LongestDownstreamLength();

                        if (Math.Abs((upstreamLength + downstreamLength - meanLength) / meanLength) > 0.001)
                        {
                            double factor = (meanLength - upstreamLength + nodes[i].Length) / (downstreamLength + nodes[i].Length);
                            foreach (TreeNode nd in nodes[i].GetChildrenRecursiveLazy())
                            {
                                nd.Length *= factor;
                            }
                        }
                    }
                }

                string fillColourString = ((VectSharp.Colour)parameterValues["Fill colour:"]).ToHexString();

                for (int i = 0; i < nodes.Count; i++)
                {
                    nodes[i].Attributes[Id] = fillColourString;
                }
            }
        }
    }
}