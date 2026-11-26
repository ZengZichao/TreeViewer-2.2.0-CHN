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

using System.Collections.Generic;
using System.Linq;
using PhyloTree;
using TreeViewer;
using System;
using PhyloTree.Extensions;

namespace Consensus_tree
{
    /// <summary>
    /// 此模块根据所选文件中的所有树计算共识树，也可以仅返回已加载的树中的一棵。
    /// 
    /// 只有当所选树文件包含 $n > 1$ 棵树时，此模块的参数才可用。如果 $n = 1$，则原样返回该树。
    /// </summary>
    /// 
    /// <description>
    /// ## 更多信息
    /// 
    /// 共识树按如下方式计算：
    /// 
    /// 1. 每棵树都被变换为一组分裂。每个分裂对应于树的一条枝，并将枝两侧的分类单元分开。
    /// 如果树不是类时钟树，则每个分裂具有关联的长度（对应于枝长）；如果树是类时钟树，则每个分裂具有关联的年龄（对应于枝末端节点的年龄）。
    /// 
    /// 2. 比较文件中各棵树的分裂，并根据它们出现的树数量排序。出现比例低于[阈值](#阈值)的分裂将被丢弃。
    /// 
    /// 3. 从出现在最多棵树中的分裂开始，逐个测试每个分裂是否与之前的所有分裂“兼容”
    /// （即是否存在能够同时满足所有这些分裂的树拓扑）。如果分裂兼容，则保留；否则丢弃。
    /// 
    /// 4. 根据[枝长](#枝长)参数，使用原始树中相应分裂长度或年龄的均值或中位数，计算每个兼容分裂的长度或年龄。
    /// 
    /// 5. 将这组最终分裂（它们彼此兼容）再变换为一棵树（可能是多叉树），即共识树。
    /// </description>

    public static class MyModule
    {
        public const string Name = "共识树";
        public const string HelpText = "计算多棵树的共识树（或返回其中一棵）。";
        public const string Author = "Giorgio Bianchini";
        public static Version Version = new Version("1.0.1");
        public const string Id = "32914d41-b182-461e-b7c6-5f0263cc1ccd";
        public const ModuleTypes ModuleType = ModuleTypes.Transformer;

        public static List<(string, string)> GetParameters(TreeCollection trees)
        {
            if (trees.Count > 1)
            {
                List<string> leaves0 = trees[0].GetLeafNames();
                List<string> leaves1 = trees[1].GetLeafNames();

                bool clockLike = trees[0].IsClockLike() && trees[1].IsClockLike();

                bool sameLeaves = leaves0.ContainsAll(leaves1) || leaves1.ContainsAll(leaves0);

                int every = System.Math.Max(1, trees.Count / 100);

                return new List<(string, string)>()
                {
                    ( "树总数：" + trees.Count.ToString(), "Label:[\"Left\",\"Italic\",\"#808080\"]"),

                    /// <param name="Consensus tree" default="如果所有树包含相同分类单元则勾选；否则不勾选">
                    /// 如果勾选此复选框，则计算共识树；否则，返回文件中的一棵树。
                    /// </param>
                    ( "Consensus tree", "CheckBox:" + (sameLeaves ? "true" : "false") ),
                    
                    /// <param name="Tree #" value-header="**范围**：[ 1, $n$ ]">
                    /// 如果未勾选[共识树](#共识树)复选框，则显示此控件，用于确定返回文件中的哪一棵树；否则隐藏此控件。
                    /// </param>
                    ( "Tree #", "NumericUpDown:1[\"1\",\"" + trees.Count.ToString() + "\",\"1\",\"0\"]" ),

                    ( "Consensus options", "Group:7" ),
                    
                    /// <param name="Treat trees as clock-like">
                    /// 如果勾选此复选框，则将这些树视为类时钟树，共识树也将是类时钟树（即所有树最右侧的叶节点彼此对齐）。
                    /// 如果未勾选，则将树视为非类时钟树，共识树也将是非类时钟树（即所有树的根节点彼此对齐）。
                    /// </param>
                    ( "Treat trees as clock-like", "CheckBox:" + (clockLike ? "true" : "false") ),
                    
                    /// <param name="Branch lengths:">
                    /// 此参数决定计算共识树枝长所用的算法。如果值为 `Mean`，则共识树中每条枝的长度对应于各棵原树中相应枝长度的均值；
                    /// 如果值为 `Median`，则改用中位数。
                    /// </param>
                    ( "Branch lengths:", "ComboBox:1[\"Mean\",\"Median\"]" ),
                    
                    /// <param name="Threshold:">
                    /// 此参数决定分裂被纳入共识树所需出现在树中的比例阈值。值为 `0.5` 时对应“多数规则”共识树；
                    /// 值为 1 时对应严格共识树（仅包含出现在所有树中的分裂）；值为 0 时保留树中所有兼容分裂。
                    /// </param>
                    ( "Threshold:", "NumericUpDown:0[\"0\",\"1\"]" ),
                    
                    /// <param name="Skip:" value-header="**范围**：[ 0, $n$ ]">
                    /// 此参数决定开始考虑共识树之前要跳过的树数量，例如可用于移除预热期的部分树。
                    /// </param>
                    ( "Skip:", "NumericUpDown:0[\"0\",\"" + trees.Count.ToString() + "\",\"1\",\"0\"]"),
                    
                    /// <param name="Every:" value-header="**范围**：[ 1, $n$ ]">
                    /// 此参数决定相邻两个样本之间要跳过的树数量。值为 `1` 时考虑所有树；值为 `2` 时每两棵树使用一棵，依此类推。
                    /// </param>
                    ( "Every:", "NumericUpDown:" + every.ToString() + "[\"1\",\"" + trees.Count.ToString() + "\",\"1\",\"0\"]"),
                    
                    /// <param name="Until:" value-header="**范围**：[ 1, $n$ ]" default="$n$">
                    /// 此参数决定要考虑的最后一棵树。
                    /// </param>
                    ( "Until:", "NumericUpDown:" + trees.Count.ToString() + "[\"1\",\"" + trees.Count.ToString() + "\",\"1\",\"0\"]"),
                    
                    /// <param name="Recompute consensus">
                    /// 此按钮应用对其他参数的更改，并通知下游模块树已更改，需要重新计算所有内容。
                    /// </param>
                    ( "Recompute consensus", "Button:" )
                };
            }
            else
            {
                return new List<(string, string)>();
            }
        }

        public static bool OnParameterChange(object trees, Dictionary<string, object> previousParameterValues, Dictionary<string, object> currentParameterValues, out Dictionary<string, ControlStatus> controlStatus, out Dictionary<string, object> parametersToChange)
        {
            if (((TreeCollection)trees).Count > 1)
            {
                controlStatus = new Dictionary<string, ControlStatus>()
                {
                    { "树总数：" + ((TreeCollection)trees).Count.ToString(), ControlStatus.Enabled },
                    { "Consensus tree", ControlStatus.Enabled },
                    { "Tree #", ControlStatus.Enabled },
                    { "Consensus options", ControlStatus.Enabled },
                    { "Branch lengths:", ControlStatus.Enabled },
                    { "Threshold:", ControlStatus.Enabled },
                    { "Skip:", ControlStatus.Enabled },
                    { "Every:", ControlStatus.Enabled },
                    { "Until:", ControlStatus.Enabled },
                    { "Recompute consensus", ControlStatus.Enabled }
                };

                if ((bool)currentParameterValues["Consensus tree"])
                {
                    controlStatus["Tree #"] = ControlStatus.Hidden;
                }
                else
                {
                    controlStatus["Consensus options"] = ControlStatus.Hidden;
                }

                parametersToChange = new Dictionary<string, object>() { { "Recompute consensus", false } };

                return (bool)currentParameterValues["Consensus tree"] != (bool)previousParameterValues["Consensus tree"] || (bool)currentParameterValues["Recompute consensus"] || (double)currentParameterValues["Tree #"] != (double)previousParameterValues["Tree #"];
            }
            else
            {
                controlStatus = new Dictionary<string, ControlStatus>();
                parametersToChange = new Dictionary<string, object>();
                return false;
            }
        }

        public static TreeNode Transform(TreeCollection trees, Dictionary<string, object> parameterValues, Action<double> progressAction)
        {
            if (trees.Count == 1)
            {
                return trees[0];
            }
            else
            {
                if ((bool)parameterValues["Consensus tree"])
                {
                    int skip = (int)(double)parameterValues["Skip:"];
                    int every = (int)(double)parameterValues["Every:"];
                    int until = (int)(double)parameterValues["Until:"];

                    bool clocklike = (bool)parameterValues["Treat trees as clock-like"];

                    if (skip == 0 && every == 1 && until == trees.Count)
                    {
                        TreeNode consensus = ((IReadOnlyList<TreeNode>)trees).GetConsensus(trees[0].Children.Count < 3 && trees[1].Children.Count < 3, clocklike, (double)parameterValues["Threshold:"], (int)parameterValues["Branch lengths:"] == 1, progressAction, true);

                        if (consensus != null)
                        {
                            return consensus;
                        }
                        else
                        {
                            throw new Exception("计算共识树时发生错误！如果各棵树之间差异很大，则阈值可能过高。");
                        }
                    }
                    else
                    {
                        int totalTrees = (until - skip) / every;

                        return trees.Take(until).Skip(skip).Where((item, index) => index % every == 0).GetConsensus(trees[0].Children.Count < 3 && trees[1].Children.Count < 3, clocklike, (double)parameterValues["Threshold:"], (int)parameterValues["Branch lengths:"] == 1, x => progressAction(x / totalTrees));
                    }
                }
                else
                {
                    return trees[(int)(double)parameterValues["Tree #"] - 1];
                }
            }
        }
    }
}
