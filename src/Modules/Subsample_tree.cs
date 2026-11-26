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

namespace a2b9a55634acf49df9cbc46623975081e
{
    public static class MyModule
    {
        public const string Name = "树抽样";
        public const string HelpText = "从树中移除分类单元，直到保留指定数量的分类单元。";
        public const string Author = "Giorgio Bianchini";
        public static Version Version = new Version("1.0.0");
        public const ModuleTypes ModuleType = ModuleTypes.FurtherTransformation;

        public const string Id = "2b9a5563-4acf-49df-9cbc-46623975081e";

        public static bool Repeatable { get; } = true;

        private static string Icon16Base64 = "iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAYAAAAf8/9hAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAACASURBVDhPY2TAA4qKiv5DmQx9fX1Y1cIFkRUjA1waYQDFAHTF6IZiM4yRGGfiA3hdgA6weRPFACgTL0C3hCQnU+pd6gGv2o1wlzBBabIBSf5AthkGSIqFG9z2jkBqP4QHBiA+BBAbjUBXOIBcAqJBfIpTIhwQ6wJ0QFIYYAIGBgAFaDzvLFasFgAAAABJRU5ErkJggg==";
        private static string Icon24Base64 = "iVBORw0KGgoAAAANSUhEUgAAABgAAAAYCAYAAADgdz34AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAADjSURBVEhLY2QgAIqKihqAVD2Ehwr6+voI6meC0vgAVsOJBSguoNS12AC6DyhyLTaA7oP/IBrZtTAxfACf74iJg0YoTRZgxOZCcsMbGyDGBxQBgnFACOBLeSBADR/gTXlYfYAM0H2DK1Xh8jW6D7CmGK/ajf9BGMolCRAV1jDDtzX7Y6gn5GtqxAFF+QQMaBJEQAMdgNR+CA8DOAKD6wCUjRfgjQMclhBtOAgQjGQ0S0gyHARQLMCRKxtvcNuDDdX4ehBkGUbGwpfz0S0gKyLxWkBM7qUEDExpSk1AVFlEPmBgAAAEiFoomgXcawAAAABJRU5ErkJggg==";
        private static string Icon32Base64 = "iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAADrSURBVFhH7ZcxDsIwDEVTTlZWFu6SvQLEnruwsMLNIFYDQqpxvo3TMvQtblSptn+/07QLCmKMxxwO44onpaR65qZEFDG5hUm1LbqU4BRw71KCU+BBkevydQ8FUUrrgVOJbnTfuvJ8zxJaBdxReUADMk1ESwWgafrZ6TVqSnIKuDtdopnT0elq6QFISbMCu+Hy7vB63pufs/g+sBaweAGwebLp+hxu40pkm015L9dVVO4FilAlJ9TjIxShTk6Y5pcpwpScMG8gH0WYk68Qk1eAnmQQrKfief8L0O92K/5vK/Y+E9bgFJjxTBjCE/R4TddyWnv1AAAAAElFTkSuQmCC";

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
                ("目标分类单元", "Group:3"),
                
                /// <param name="类型：">
                /// 此参数决定树中保留的分类单元数量是以相对值指定（例如分类单元总数的 50%），还是以绝对值指定（例如 100 个分类单元）。
                /// </param>
                ("类型：", "ComboBox:0[\"相对值\",\"绝对值\"]"),
                
                /// <param name="阈值：">
                /// 当“类型”组合框设为“相对值”时，使用此滑块指定树中保留的分类单元数量。树中始终至少保留三个分类单元。
                /// </param>
                ("阈值：","Slider:0.5[\"0\",\"1\",\"{0:P1}\"]"),
                
                /// <param name="阈值： ">
                /// 当“类型”组合框设为“绝对值”时，使用此数字框指定树中保留的分类单元数量。树中始终至少保留三个分类单元。
                /// </param>
                ("阈值： ","NumericUpDown:" + (tree.GetLeaves().Count / 2).ToString() + "[\"3\",\"Infinity\"]"),

                /// <param name="判定标准：">
                /// 对于树中必须移除其一的每一对叶端，此参数决定移除分支较短者还是分支较长者。
                /// </param>
                ("判定标准：", "ComboBox:0[\"最短的枝\",\"最长的枝\"]"),
                
                /// <param name="平均枝长">
                /// 若未选中此复选框，则不改动分支长度。否则，对于树中必须移除其一的每一对叶端，保留叶端的分支长度将设为两者分支长度的平均值。
                /// </param>
                ("平均枝长", "CheckBox:true"),

                /// <param name="应用">
                /// 此按钮将其他参数的更改应用到树，并触发重新绘图。
                /// </param>
                ("应用", "Button:")
            };
        }

        public static bool OnParameterChange(object tree, Dictionary<string, object> previousParameterValues, Dictionary<string, object> currentParameterValues, out Dictionary<string, ControlStatus> controlStatus, out Dictionary<string, object> parametersToChange)
        {
            controlStatus = new Dictionary<string, ControlStatus>();
            parametersToChange = new Dictionary<string, object>() { { "应用", false } };

            if ((int)currentParameterValues["类型："] == 0)
            {
                controlStatus["阈值："] = ControlStatus.Enabled;
                controlStatus["阈值： "] = ControlStatus.Hidden;
            }
            else
            {
                controlStatus["阈值："] = ControlStatus.Hidden;
                controlStatus["阈值： "] = ControlStatus.Enabled;
            }



            return (bool)currentParameterValues["应用"] || ((bool)currentParameterValues["平均枝长"] != (bool)previousParameterValues["平均枝长"]) || ((int)currentParameterValues["类型："] != (int)previousParameterValues["类型："]) || ((int)currentParameterValues["判定标准："] != (int)previousParameterValues["判定标准："]);
        }

        public static void Transform(ref TreeNode tree, Dictionary<string, object> parameterValues, Action<double> progressAction)
        {
            int criterionType = (int)parameterValues["类型："];
            int targetTaxa = (int)Math.Round((double)parameterValues["阈值： "]);

            List<TreeNode> leaves = tree.GetLeaves();

            if (criterionType == 0)
            {
                targetTaxa = (int)Math.Round((double)parameterValues["阈值："] * leaves.Count);
            }

            targetTaxa = Math.Max(targetTaxa, 3);

            int criterion = (int)parameterValues["判定标准："];
            bool averageLength = (bool)parameterValues["平均枝长"];

            HashSet<int> removedIndices = new HashSet<int>(leaves.Count - targetTaxa);

            double[][] distanceMatrix = tree.CreateDistanceMatrixDouble(progressCallback: x => progressAction(0.5 * x));


            while (leaves.Count - removedIndices.Count > targetTaxa)
            {
                double minDist = double.MaxValue;
                int minI = -1;
                int minJ = -1;

                for (int i = 0; i < leaves.Count; i++)
                {
                    if (!removedIndices.Contains(i))
                    {
                        for (int j = 0; j < i; j++)
                        {
                            if (!removedIndices.Contains(j))
                            {
                                if (distanceMatrix[i][j] < minDist)
                                {
                                    minDist = distanceMatrix[i][j];
                                    minI = i;
                                    minJ = j;
                                }
                            }
                        }
                    }
                }

                int indexToRemove = -1;
                int otherIndex = -1;

                if (criterion == 0)
                {
                    if (leaves[minI].Length < leaves[minJ].Length)
                    {
                        indexToRemove = minI;
                        otherIndex = minJ;
                    }
                    else
                    {
                        indexToRemove = minJ;
                        otherIndex = minI;
                    }
                }
                else
                {
                    if (leaves[minI].Length >= leaves[minJ].Length)
                    {
                        indexToRemove = minI;
                        otherIndex = minJ;
                    }
                    else
                    {
                        indexToRemove = minJ;
                        otherIndex = minI;
                    }
                }

                removedIndices.Add(indexToRemove);

                if (averageLength)
                {
                    double delta = (leaves[indexToRemove].Length - leaves[otherIndex].Length) * 0.5;
                    leaves[otherIndex].Length += delta;

                    for (int j = 0; j < leaves.Count; j++)
                    {
                        if (j != otherIndex)
                        {
                            distanceMatrix[Math.Max(otherIndex, j)][Math.Min(otherIndex, j)] += delta;
                        }
                    }
                }

                progressAction(0.5 + 0.5 * removedIndices.Count / (leaves.Count - targetTaxa));
            }

            foreach (int index in removedIndices)
            {
                tree = tree.Prune(leaves[index], false);
            }

        }
    }
}
