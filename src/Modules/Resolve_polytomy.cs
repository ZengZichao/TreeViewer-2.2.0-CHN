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

namespace a45e08b7008524141ac678c8cd574926d
{
    /// <summary>
    /// 此模块用于消解树中的多叉。消解时需指定两个节点，将它们连接起来。如果这两个节点不是兄弟节点，
    /// 或不属于同一多叉，则不执行任何操作。
    /// </summary>
    public static class MyModule
    {
        public const string Name = "消解多叉";
        public const string HelpText = "消解树中的多叉。";
        public const string Author = "Giorgio Bianchini";
        public static Version Version = new Version("1.0.0");
        public const ModuleTypes ModuleType = ModuleTypes.FurtherTransformation;

        public const string Id = "45e08b70-0852-4141-ac67-8c8cd574926d";

        public static bool Repeatable { get; } = true;
		
		private static string Icon16Base64 = "iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAYAAAAf8/9hAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAABhSURBVDhPY6AUMEJpOCgqKvoPZZIHSDWACUoPHMAIA6/ajf+3NfujiMPEiPIeSDGUCQfYxGAAbGpfXx8jPkUggO4qggDZQHyGs0BpogDFaYQkQKxtFCcknCFLX/+SDxgYAJ5gJ+cAGuNtAAAAAElFTkSuQmCC";
        private static string Icon24Base64 = "iVBORw0KGgoAAAANSUhEUgAAABgAAAAYCAYAAADgdz34AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAACaSURBVEhLYxjygBFKY4CioqIGIFUP4ZEPmKA0NkCx4XgB0Af/QRjKJRvg8wFVAM0toDnAmYq8ajeCw39bsz9WNUB5cCoDyeOLK0qCiLJUBvIBzBfYACF5GIB7r6+vj5EYDegAVxDCwOBIRdiCg+gggtJ4Acwg5OBAFqNVKmqE0kMAUFLwDf3CjqhURG7wgACxPhhCKYa6gIEBAPQUQHgCpn8dAAAAAElFTkSuQmCC";
        private static string Icon32Base64 = "iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsIAAA7CARUoSoAAAAEgSURBVFhH7ZVNDoMgEIXR43XR3sV907+13qWL9nrWR51kJMo8KsQu/BKiwASeb2Cs3Ax9349v5ZkVoCktxhTQNM11eFy+vfzU4zNGsc0B44DPQdu21YAfY2HSxziwCoiOtaICsIFFcQcsdgFJx7pEUTIFHM5Pv+v7cWJifdFCrFxfi9wpyF+04IC4YMHGIpWSzlo6YbOw4sO5sA/wPslV13UV+7UxcAb0RjH+7xqK8qUyKg697sdJAOJlbpUD8pOwYOMsklfQX+kHFHpuqzpwG580tAPh2VjKsTUfkiQAi4u1uLIyrmEFCqtTgAV1E8JxaSGb14FdAC1gLn8Ahy3WLOZXjcAWGJZfUpBcbGLQDsBOpIGxNQXTAb1h7s2dc+4DOsTBOz+rFWoAAAAASUVORK5CYII=";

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
                /// <param name="Node 1:">
                /// 此参数确定要连接的第一个节点。这两个节点必须是兄弟节点，且属于同一多叉。
                /// </param>
                ("Node 1:", "Node:[" + System.Text.Json.JsonSerializer.Serialize(leafNames[0]) +"," + System.Text.Json.JsonSerializer.Serialize(leafNames[^1]) + "]"),
                
                /// <param name="Node 2:">
                /// 此参数确定要连接的第二个节点。这两个节点必须是兄弟节点，且属于同一多叉。
                /// </param>
                ("Node 2:", "Node:[" + System.Text.Json.JsonSerializer.Serialize(leafNames[0]) +"," + System.Text.Json.JsonSerializer.Serialize(leafNames[^1]) + "]"),

                /// <param name="Position:">
                /// 此参数确定用于消解多叉的枝长。
                /// </param>
                ("Position:", "Slider:0.5[\"0\",\"1\",\"{0:P0}\"]"),
                
                /// <param name="Apply">
                /// 将更改应用到其他参数值，并触发树更新。
                /// </param>
                ("Apply", "Button:")
            };
        }

        public static bool OnParameterChange(object tree, Dictionary<string, object> previousParameterValues, Dictionary<string, object> currentParameterValues, out Dictionary<string, ControlStatus> controlStatus, out Dictionary<string, object> parametersToChange)
        {
            controlStatus = new Dictionary<string, ControlStatus>();
            parametersToChange = new Dictionary<string, object>() { { "Apply", false } };

            return previousParameterValues["Node 1:"] != currentParameterValues["Node 1:"] || previousParameterValues["Node 2:"] != currentParameterValues["Node 2:"] || (bool)currentParameterValues["Apply"];
        }

        public static void Transform(ref TreeNode tree, Dictionary<string, object> parameterValues, Action<double> progressAction)
        {
            string[] node1Elements = (string[])parameterValues["Node 1:"];
            TreeNode node1 = tree.GetLastCommonAncestor(node1Elements);

            string[] node2Elements = (string[])parameterValues["Node 2:"];
            TreeNode node2 = tree.GetLastCommonAncestor(node2Elements);

            if (node1 == null || node2 == null)
            {
                throw new Exception("找不到指定的节点！如果更改了某些节点的 Name，请重新选择该节点！");
            }

            if (node1.Parent != node2.Parent)
            {
                throw new Exception("所选两个节点不是兄弟节点！");
            }

            if (node1 == node2)
            {
                throw new Exception("这两个节点相同！");
            }

            if (node1.Parent.Children.Count <= 2)
            {
                throw new Exception("所选两个节点不属于同一多叉！");
            }

            double position = (double)parameterValues["Position:"];

            double branchLength = Math.Min(node1.Length, node2.Length) * position;

            TreeNode newParent = new TreeNode(node1.Parent);
            newParent.Length = branchLength;

            node1.Parent.Children.Remove(node1);
            node1.Parent.Children.Remove(node2);

            newParent.Children.Add(node1);
            newParent.Children.Add(node2);

            TreeNode oldParent = node1.Parent;

            node1.Parent = newParent;
            node2.Parent = newParent;

            node1.Length -= branchLength;
            node2.Length -= branchLength;

            oldParent.Children.Add(newParent);
        }
    }
}
