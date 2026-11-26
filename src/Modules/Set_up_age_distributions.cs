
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
using System.Text.RegularExpressions;
using PhyloTree;
using TreeViewer;
using VectSharp;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Threading;


namespace SetUpAgeDistributions
{
    /// <summary>
    /// 此模块用于设置节点的年龄分布，随后可使用“绘制年龄分布”绘图动作模块
    /// （ID `5dbe1f3c-dbea-49b3-8f04-f319aefca534`）绘制这些分布。
    /// 
    /// 要使用此模块，应打开一个树文件，其中包含例如定年树后验分布的抽样。此模块将使用
    /// 文件中的所有树来计算年龄分布。
    /// </summary>


    public static class MyModule
    {
        public const string Name = "设置年龄分布";
        public const string HelpText = "计算节点年龄分布。";
        public const string Author = "Giorgio Bianchini";
        public static Version Version = new Version("1.0.2");
        public const string Id = "a1ccf05a-cf3c-4ca4-83be-af56f501c2a6";
        public const ModuleTypes ModuleType = ModuleTypes.FurtherTransformation;

        public static bool Repeatable { get; } = false;

        private static string Icon16Base64 = "iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAYAAAAf8/9hAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAADDSURBVDhPnZFhDsIgDIXB400T78L/ZS7+5y4mm9fTvkLNW7PB4pcMCl3b1xIDMYyvh2xTOYX5/bzj3ORSd8OCwVQTNvEJPN0k2oKTfsRuS1GCP9X+i1MJpLIf9i+m1cJGckoJQWvO+VZuCjpE/Oir4E6C8LHCKxbcwQe7+wpYOAnZ6vMJZiymRuSaKkiP9bziwnwb2YxUWmRTyZRIYUWtFjS4g6ppgmpVjQKbFRy2APjHPdBa7xV0qDwDstV3Gi+9EMIXKnxdPWrCJUAAAAAASUVORK5CYII=";
        private static string Icon24Base64 = "iVBORw0KGgoAAAANSUhEUgAAABgAAAAYCAYAAADgdz34AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAE8SURBVEhLzZQxrsIwDIZTOAuH6ERnQGLmGt1Rid7ec7AiASuIpQs34DA823WqNE5DE1GJT0qdOPR3YptmaoDV/nQAU8HQ178tzpOYs+1hiSPFYrnLXo/jnddRzNi6GHFDxUGjEQECQklBeilyUuMjOl1U5BHCQ1xgPENNkIH4m+eTMFTkrzF5gOlrwJYYGSjqn91rU2w/bEOYFq1HIMTLsjzkeX6DkTVNI9pX1CBwOhJHQRhvtOw3Nybr7nu/RZ5bdCfH05IH9vHUaNsl7eHaBCzgRtrbRSym25VIi/Ejbr3sNf2uV+Sx8PVR7FLX9YacAPjPYNYwNPjpUFEBLGECRMT7mH+eIv4UBXBT8okqNoCd/zHo36oB4tYhAAVJ+djZ4m7KRAunBDAiXRoMvO728ZFUAxsrZSKgUkr9AzIljLd4qVvLAAAAAElFTkSuQmCC";
        private static string Icon32Base64 = "iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAHSSURBVFhHxZZNTsMwEIUTOAs3YNEd7ZYiseYa2SOI2OccbJEo21asuugNOAy858xETjKO8+PSTxo5cRLP83g8Tp5FuH/+eEXzAiu/3h55nZQraYegc9eKmKQMCjAcJhcRi4DO3iepiKCAiJNkIq6lbSGDW7P3Wd/cPeU/3+8HuZ9FT8BI58piEc02nOg4xA52mrJdnYBEzocICsvh/FeuL8KYQnRWki8Bwtwq7xLh8BJIm0SEOi+K4si2qqoV2yFaaslYId2ZKnD+iWZb32U7iHiQaxNzkJgIb6Ya0gMcuVqAvlZSo1/fXaOhsa9ZCjMJZa3K+s5GnFMkbS8zN5Fne5h7X751BHeBlTARthi4t6WlT5ekR2wbWlHQviVnQPOtmQM+so2U1l+RhLY7O7fl6svsFtZ77ifmGAG61uYvWSfspZ9gRNa7SWhNSiUqwCI0c39mPkPvTy7FGIxFxkoqDbuF9YxJe7z4WTBZAMLG8spE68KEC2E94xKsZuWAD8L4/0mohJILlm4bhoBz1nWW1zlsIMIVoyVJ6A6WmTTfptwFDG0votJnJa1jtgAMzOTiuUBjSIPnvjzbwNz78q1jURJadBIzWB3PCkQcaXI7QJb9AbxO0TY21g8YAAAAAElFTkSuQmCC";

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
                ( "Trees", "TreeCollection:" ),
                ( "StateData", "InstanceStateData:" ),
                
                /// <param name="Age type:" display="年龄类型：">
                /// 此参数确定要计算的年龄类型。
                /// 
                /// 如果值为 `自根起`，则每个节点的年龄等于该节点到树根节点的距离 $d$（即枝长之和）；
                /// 在这种情况下，根节点的年龄为 `0`。
                /// 
                /// 如果值为 `直至叶节点`，则先计算树从根节点到最远叶节点的总长度 $l$，
                /// 然后每个节点的年龄为 $d - l$。在这种情况下，如果树中所有叶节点年代相同，则其年龄为 `0`。
                /// </param>
                ( "Age type:", "ComboBox:0[\"直至叶节点\", \"自根起\"]"),
                
                /// <param name="Compute mean" display="计算平均值">
                /// 如果选中此复选框，则除年龄分布外，还计算每个节点的平均年龄。
                /// </param>
                ( "Compute mean", "CheckBox:true" ),
                
                /// <param name="Credible interval:" display="可信区间：">
                /// 此参数确定要计算的年龄可信区间类型。如果值为 `无`，则不计算可信区间。
                /// 如果值为 `最高密度`，则计算包含“阈值”所指定比例的样本且概率密度最高的区间。
                /// 如果值为 `等尾`，则计算围绕平均值对称且包含所指定比例样本的区间。
                /// 
                /// 计算可信区间的函数基于 R 包 `bayestestR` 中的代码，该包以 GPLv3 许可发布，
                /// 详见[此处](https://github.com/easystats/bayestestR/blob/e26dc16f3df711afbc2e79851442cfb5ea3b6f26/R/hdi.R)。
                /// </param>
                ( "Credible interval:", "ComboBox:1[\"无\",\"最高密度\",\"等尾\"]" ),
                
                /// <param name="Threshold:" display="阈值：">
                /// 此参数确定可信区间的阈值。
                /// </param>
                ( "Threshold:", "Slider:0.89[\"0\",\"1\",\"0.00\"]"),

                /// <param name="Scaling" display="缩放" />
                ( "Scaling", "Group:2" ),

                /// <param name="Scaling factor:" display="缩放因子：">
                /// 此参数用于缩放年龄分布（如果选中“将缩放应用于变换后的树”复选框，则同时缩放树）。
                /// </param>
                ( "Scaling factor:", "NumericUpDown:1[\"0\",\"Infinity\",\"1\",\"0.####\"]" ),
                
                /// <param name="Apply scaling to transformed tree" display="将缩放应用于变换后的树">
                /// 如果选中此复选框，则“缩放因子”同时应用于变换后的树和年龄分布。
                /// </param>
                ( "Apply scaling to transformed tree", "CheckBox:true" ),
                
                /// <param name="Name:" display="名称：">
                /// 此参数指定一个名称，用于在同一棵树计算了多个年龄分布时标识这些年龄分布。
                /// </param>
                ( "Name:", "TextBox:AgeDistributions" ),
                
                /// <param name="Apply" display="应用">
                /// 此按钮应用对其他参数值的更改，并指示需要重新绘制树。
                /// </param>
                ( "Apply", "Button:" )
            };
        }

        public static bool OnParameterChange(object tree, Dictionary<string, object> previousParameterValues, Dictionary<string, object> currentParameterValues, out Dictionary<string, ControlStatus> controlStatus, out Dictionary<string, object> parametersToChange)
        {
            controlStatus = new Dictionary<string, ControlStatus>();

            if ((int)currentParameterValues["Credible interval:"] != 0)
            {
                controlStatus.Add("Threshold:", ControlStatus.Enabled);
            }
            else
            {
                controlStatus.Add("Threshold:", ControlStatus.Hidden);
            }

            parametersToChange = new Dictionary<string, object>()
            {
                { "Apply", false }
            };

            return (bool)currentParameterValues["Apply"];
        }

        private static bool Compare(List<string> list1, List<string> list2)
        {
            if (list1.Count != list2.Count)
            {
                return false;
            }

            return !list1.Except(list2).Any();
        }

        public static void Transform(ref TreeNode tree, Dictionary<string, object> parameterValues, Action<double> progressAction)
        {
            bool fromLeft = (int)parameterValues["Age type:"] == 1;
            double threshold = (double)parameterValues["Threshold:"];
            int ciType = (int)parameterValues["Credible interval:"];
            bool computeMean = (bool)parameterValues["Compute mean"];
            string name = (string)parameterValues["Name:"];

            TreeCollection treeCollection = (TreeCollection)parameterValues["Trees"];
            InstanceStateData stateData = (InstanceStateData)parameterValues["StateData"];

            List<TreeNode> nodes = tree.GetChildrenRecursive();

            Dictionary<string, List<double>> ageSamples = new Dictionary<string, List<double>>();
            for (int i = 0; i < nodes.Count; i++)
            {
                ageSamples.Add(nodes[i].Id, new List<double>());
            }

            int sampleIndex = 0;

            TreeNode treeClone = tree;

            object progressLock = new object();
            object addLock = new object();

            System.Threading.Tasks.Parallel.ForEach(treeCollection, new ParallelOptions() { MaxDegreeOfParallelism = 6 }, sampledTree =>
              {
                  double treeHeight = -1;

                  if (!fromLeft)
                  {
                      treeHeight = sampledTree.LongestDownstreamLength();
                  }

                  foreach (TreeNode node in sampledTree.GetChildrenRecursiveLazy())
                  {
                      TreeNode LCA = treeClone.GetLastCommonAncestor(node.GetLeafNames());

                      if (Compare(LCA.GetLeafNames(), node.GetLeafNames()))
                      {
                          double age = node.UpstreamLength();

                          if (!fromLeft)
                          {
                              age = treeHeight - age;
                          }

                          lock (addLock)
                          {
                              ageSamples[LCA.Id].Add(age);
                          }
                      }
                  }

                  lock (progressLock)
                  {
                      sampleIndex++;
                      progressAction((double)sampleIndex / treeCollection.Count);
                  }
              });

            double scalingFactor = (double)parameterValues["Scaling factor:"];
            bool applyScalingToTree = (bool)parameterValues["Apply scaling to transformed tree"];

            if (scalingFactor != 1)
            {
                foreach (KeyValuePair<string, List<double>> kvp in ageSamples)
                {
                    for (int i = 0; i < kvp.Value.Count; i++)
                    {
                        kvp.Value[i] *= scalingFactor;
                    }
                }

                if (applyScalingToTree)
                {
                    foreach (TreeNode node in tree.GetChildrenRecursiveLazy())
                    {
                        node.Length *= scalingFactor;
                    }
                }
            }

            if (ciType > 0 || computeMean)
            {
                for (int i = 0; i < nodes.Count; i++)
                {
                    if (ageSamples[nodes[i].Id].Count > 0)
                    {
                        if (computeMean)
                        {
                            nodes[i].Attributes["Mean age"] = ageSamples[nodes[i].Id].Average();
                            nodes[i].Attributes[name + " mean age"] = ageSamples[nodes[i].Id].Average();
                        }

                        if (ciType == 1)
                        {
                            double[] hdi = BayesStats.HighestDensityInterval(ageSamples[nodes[i].Id], threshold);
                            nodes[i].Attributes[threshold.ToString("0%") + "_HDI"] = "[ " + hdi[0].ToString() + ", " + hdi[1].ToString() + "]";
                            nodes[i].Attributes[name + "_" + threshold.ToString("0%") + "_HDI"] = "[" + hdi[0].ToString() + ", " + hdi[1].ToString() + "]";
                        }
                        else if (ciType == 2)
                        {
                            double[] eti = BayesStats.EqualTailedInterval(ageSamples[nodes[i].Id], threshold);
                            nodes[i].Attributes[threshold.ToString("0%") + "_ETI"] = "[ " + eti[0].ToString() + ", " + eti[1].ToString() + "]";
                            nodes[i].Attributes[name + "_" + threshold.ToString("0%") + "_ETI"] = "[ " + eti[0].ToString() + ", " + eti[1].ToString() + "]";
                        }
                    }
                }
            }

            stateData.Tags["a1ccf05a-cf3c-4ca4-83be-af56f501c2a6"] = ageSamples;
            tree.Attributes["a1ccf05a-cf3c-4ca4-83be-af56f501c2a6"] = "年龄分布";

            Dictionary<string, (string, object)> distributionCollection;

            if (stateData.Tags.TryGetValue("4e5d3934-44e6-4fe3-b11c-bd78e5b577d0", out object distribCollect))
            {
                distributionCollection = distribCollect as Dictionary<string, (string, object)>;
            }
            else
            {
                distributionCollection = new Dictionary<string, (string, object)>();
                stateData.Tags["4e5d3934-44e6-4fe3-b11c-bd78e5b577d0"] = distributionCollection;
            }

            distributionCollection[(string)parameterValues[Modules.ModuleIDKey]] = (name, ageSamples);
        }
    }
}


