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
using System.Runtime.InteropServices;

namespace SwitchChildren
{
    /// <summary>
    /// 此模块切换一个节点的子节点顺序，并可选择同时切换所有后代的子节点顺序。
    /// </summary>

    public static class MyModule
    {
        public const string Name = "切换子节点顺序";
        public const string HelpText = "切换节点的子节点顺序。";
        public const string Author = "Giorgio Bianchini";
        public static Version Version = new Version("1.0.0");
        public const string Id = "c4c71099-c7dc-44b3-93be-25a79afb1102";
        public const ModuleTypes ModuleType = ModuleTypes.FurtherTransformation;
        public static bool Repeatable { get; } = true;
		
		private static string Icon16Base64 = "iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAYAAAAf8/9hAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAACKSURBVDhPY2TAAoqKiv5DmeQBUgxggtJkA6IN8Krd+B+EgYABhGGAKANAGqFMBu+6TSjeI2gAsmYYQDcEA2ALRGQvIAMWYkIcpAloK5jNyIg15lEBPhdAuXDAAqVxAnRNMP62Zn+wUwgGIkwhMkAWIyoakTVgMxAD0DUpY3UOKS7AagB6YsENGBgAnVxGI+3nlw0AAAAASUVORK5CYII=";
        private static string Icon24Base64 = "iVBORw0KGgoAAAANSUhEUgAAABgAAAAYCAYAAADgdz34AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAC6SURBVEhLzZUxDsIwDEXjHq8Ld0lmVBB77sLC9VI+OFKJHLeyieBJlhsP/9exq1IpJfRIKV2eaXmfbExEFKRgXOIq6CzGWBBcMjFxHsbvDDZzUJnPd/UKXR1Ucc3EbNCK9kxMBj0xqW4yeNxOhODjC6kGXDM4Ah35kHLO4kptr0R6ezC+A84itbu/7sC8pu1KSjVgXlN+/OCra9qKDZlBFe2JA/eQNXHgNthjuIHanvd/DPY6uHI2EsIKyvRMkS58JvYAAAAASUVORK5CYII=";
        private static string Icon32Base64 = "iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAEaSURBVFhH7ZbPDoMgDMbBJ5vX7bB30fP+ZWd9l+2wq3szRrEsxlFokxoTs19CGgTtx5cCWuec4dC27dWHy9jTo7LWGk7zqCcHwpc5NE0TrOq6jv0Ohwojm5Q7qcadKxagzSIC9qfH7nB+Ooj4iERdACYdxp4ZSiJUBcySR7IiWAI4ZwWRPEKK0HSASh5JjrP2NDjgT8JgQ9/3xXf8ar+Wve7H7PxFdoGE7QmYFyz0c0WsKiCXiBqz8ZLhsrkiDD8kcCuViE6pO8BJviT/c2D9IsRYpFSE08KjSBWkpgM1RorkuJoAv7q3D5SIGsd/UK0BQgSZHFAvwpmIbHIRUISSeyN3MU1ZfRuKBcDKOI07V3wOaCNx4IZREWM+C0+rf7XsM3gAAAAASUVORK5CYII=";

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
                /// <param name="节点:">
                /// 此参数用于确定要切换子节点顺序的节点。如果只选中一个节点，则切换该节点的子节点顺序；如果选中多个节点，则切换这些节点的最近共同祖先（LCA）的子节点顺序。节点根据其 `Name` 选择。
                /// </param>
                ( "Node:", "Node:[\"" + leafNames[0] +"\",\"" + leafNames[^1] + "\"]" ),
                
                /// <param name="递归">
                /// 如果勾选此复选框，则此操作还会递归应用于所选节点的所有后代。否则，只切换所选节点的直接子节点的顺序。
                /// </param>
                ( "Recursive", "CheckBox:false" )
            };
        }

        public static bool OnParameterChange(object tree, Dictionary<string, object> previousParameterValues, Dictionary<string, object> currentParameterValues, out Dictionary<string, ControlStatus> controlStatus, out Dictionary<string, object> parametersToChange)
        {
            controlStatus = new Dictionary<string, ControlStatus>();
            parametersToChange = new Dictionary<string, object>();

            return (bool)currentParameterValues["Recursive"] != (bool)previousParameterValues["Recursive"] || !((string[])currentParameterValues["Node:"]).SequenceEqual((string[])previousParameterValues["Node:"]);
        }

        public static void Transform(ref TreeNode tree, Dictionary<string, object> parameterValues, Action<double> progressAction)
        {
            string[] nodeElements = (string[])parameterValues["Node:"];

            TreeNode node = tree.GetLastCommonAncestor(nodeElements);

            bool recursive = (bool)parameterValues["Recursive"];

            if (!recursive)
            {
                List<TreeNode> newChildren = new List<TreeNode>(node.Children.Count);
                for (int i = node.Children.Count - 1; i >= 0; i--)
                {
                    newChildren.Add(node.Children[i]);
                }
                node.Children.Clear();
                node.Children.AddRange(newChildren);
            }
            else
            {
                List<TreeNode> nodes = node.GetChildrenRecursive();
                for (int j = 0; j < nodes.Count; j++)
                {
                    List<TreeNode> newChildren = new List<TreeNode>(nodes[j].Children.Count);
                    for (int i = nodes[j].Children.Count - 1; i >= 0; i--)
                    {
                        newChildren.Add(nodes[j].Children[i]);
                    }
                    nodes[j].Children.Clear();
                    nodes[j].Children.AddRange(newChildren);
                }
            }
        }

    }
}
