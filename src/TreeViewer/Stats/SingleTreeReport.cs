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

using Markdig;
using MathNet.Numerics.Statistics;
using PhyloTree;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using VectSharp;
using VectSharp.SVG;
using static TreeViewer.Stats.TreeReport;

namespace TreeViewer.Stats
{
    internal static class TreeReport
    {
        public delegate Page GetPlot(bool interactive, out Dictionary<string, (Colour, Colour, string)> descriptions, out Dictionary<string, Action<Avalonia.Controls.Window>> clickActions);
        public static string GetSVGBase64(Page pag)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                pag.SaveAsSVG(ms, SVGContextInterpreter.TextOptions.DoNotEmbed);

                ms.Position = 0;

                using (StreamReader sr = new StreamReader(ms))
                {
                    string svg = sr.ReadToEnd();

                    return "data:image/svg+xml;base64," + Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(svg));
                }
            }
        }

        public static string GetPNGBase64(Stream pngStream)
        {
            byte[] data = new byte[pngStream.Length];

            byte[] buffer = new byte[8192];
            int read = 0;

            while (read < pngStream.Length)
            {
                int readNow = pngStream.Read(buffer, read, buffer.Length);

                for (int i = 0; i < readNow; i++)
                {
                    data[read + i] = buffer[i];
                }

                read += readNow;
            }

            return "data:image/png;base64," + Convert.ToBase64String(data);
        }

    }

    internal static class SingleTreeReport
    {

        public static (Markdig.Syntax.MarkdownDocument report, string reportSource) CreateReport(TreeNode tree, bool isFinalTransformed, Action<string, double> progressAction, Dictionary<string, GetPlot> Plots, Dictionary<string, Func<(string header, IEnumerable<double[]>)>> Data)
        {
            List<TreeNode> leaves = tree.GetLeaves();
            List<TreeNode> nodes = tree.GetChildrenRecursive();
            bool rooted = tree.Children.Count <= 2 && nodes.Count > 1;
            bool binary = leaves.Count > 1;

            List<double> branchLengths = new List<double>();

            double averageChildren = 0;
            int averageChildrenCount = 0;

            for (int i = 0; i < nodes.Count; i++)
            {
                if (!double.IsNaN(nodes[i].Length))
                {
                    branchLengths.Add(nodes[i].Length);
                }

                if (nodes[i].Children.Count > 0 && nodes[i].Parent != null)
                {
                    averageChildren += nodes[i].Children.Count;
                    averageChildrenCount++;
                }

                if (nodes[i].Children.Count > 2 && nodes[i].Parent != null)
                {
                    binary = false;
                }
            }

            averageChildren /= averageChildrenCount;

            bool hasLengths = branchLengths.Count >= nodes.Count - 1 && branchLengths.Count > 1;

            double totalLength = hasLengths ? branchLengths.Sum() : double.NaN;
            double minHeight = hasLengths ? tree.ShortestDownstreamLength() : double.NaN;
            double maxHeight = hasLengths ? tree.LongestDownstreamLength() : double.NaN;

            bool isClockLike = hasLengths && Math.Abs(minHeight - maxHeight) / (minHeight + maxHeight) < 0.02;

            double rootAge = (minHeight + maxHeight) * 0.5;
            double minBranchLength = hasLengths ? branchLengths.Min() : double.NaN;
            double maxBranchLength = hasLengths ? branchLengths.Max() : double.NaN;
            double avgBranchLength = hasLengths ? branchLengths.Average() : double.NaN;
            double medianBranchLength = hasLengths ? branchLengths.Median() : double.NaN;
            double[] branchLength89HDI = hasLengths ? BayesStats.HighestDensityInterval(branchLengths, 0.89) : null;
            double[] branchLength95HDI = hasLengths ? BayesStats.HighestDensityInterval(branchLengths, 0.95) : null;

            string branchLengthDistributionPlotGuid = Guid.NewGuid().ToString();
            Page branchLengthDistribution = hasLengths ? Stats.BranchLengthDistribution.GetPlot(branchLengths, branchLengthDistributionPlotGuid) : null;
            (double branchLengthUnderflow, int branchLengthUnderflowCount, double branchLengthOverflow, int branchLengthOverflowCount) = hasLengths ? Stats.Histogram.GetOverUnderflow(branchLengths) : (0, 0, 0, 0);

            Plots.Add(branchLengthDistributionPlotGuid, (bool interactive, out Dictionary<string, (Colour, Colour, string)> descriptions, out Dictionary<string, Action<Avalonia.Controls.Window>> clickActions) =>
            {
                clickActions = null;
                return TreeViewer.Stats.Histogram.GetPlot(branchLengths, "枝长", "枝长分布", null, out descriptions, interactive);
            });

            {
                IEnumerable<double[]> getData()
                {
                    foreach (double d in branchLengths)
                    {
                        yield return new double[] { d };
                    }
                }

                Data.Add(branchLengthDistributionPlotGuid, () => ("枝长", getData()));
            }

            double averageLeafDepth = double.NaN;
            double leafDepthVariance = double.NaN;
            int sackinIndex = 0;
            double sackinYule = double.NaN;
            double sackinPDA = double.NaN;
            double sackinYuleP = double.NaN;
            double sackinPDAP = double.NaN;
            string leafDepthDistributionPlotGuid = null;
            Page leafDepthDistribution = null;
            (double leafDepthUnderflow, int leafDepthUnderflowCount, double leafDepthOverflow, int leafDepthOverflowCount) = (0, 0, 0, 0);

            string sackinDistributionPlotGuid = null;
            Page sackinDistribution = null;

            double averageLeafHeight = double.NaN;
            double leafHeightVariance = double.NaN;
            string leafHeightDistributionPlotGuid = null;
            Page leafHeightDistribution = null;
            (double leafHeightUnderflow, int leafHeightUnderflowCount, double leafHeightOverflow, int leafHeightOverflowCount) = (0, 0, 0, 0);


            int collessIndex = 0;
            double collessYule = double.NaN;
            double collessPDA = double.NaN;
            double collessYuleP = double.NaN;
            double collessPDAP = double.NaN;

            string collessDistributionPlotGuid = null;
            Page collessDistribution = null;

            double[] cherryYuleDistribution = null;
            double[] cherryPdaDistribution = null;


            double[] sackinYuleDistribution = null;
            double[] collessYuleDistribution = null;

            double[] sackinPdaDistribution = null;
            double[] collessPdaDistribution = null;

            if (binary)
            {
                (sackinYuleDistribution, collessYuleDistribution, cherryYuleDistribution) = ShapeIndices.GetDistribution(leaves.Count, TreeNode.NullHypothesis.YHK, rooted, rooted, rooted && binary, progress =>
                {
                    progressAction(null, 0.5 * progress);
                });

                progressAction("正在按 PDA 模型抽样树", 0.5);

                (sackinPdaDistribution, collessPdaDistribution, cherryPdaDistribution) = ShapeIndices.GetDistribution(leaves.Count, TreeNode.NullHypothesis.PDA, rooted, rooted, rooted && binary, progress =>
                {
                    progressAction(null, 0.5 * progress + 0.5);
                });

                progressAction(null, 1);
            }

            if (rooted)
            {
                List<double> leafDepths = new List<double>(leaves.Count);
                List<double> leafHeights = new List<double>(leaves.Count);

                for (int i = 0; i < leaves.Count; i++)
                {
                    leafDepths.Add(leaves[i].GetDepth());

                    if (hasLengths)
                    {
                        leafHeights.Add(leaves[i].UpstreamLength());
                    }
                }

                averageLeafDepth = leafDepths.Average();
                leafDepthVariance = leafDepths.Variance();

                leafDepthDistributionPlotGuid = Guid.NewGuid().ToString();
                leafDepthDistribution = Stats.LeafDepthDistribution.GetPlot(leafDepths, leafDepthDistributionPlotGuid);
                (leafDepthUnderflow, leafDepthUnderflowCount, leafDepthOverflow, leafDepthOverflowCount) = Stats.Histogram.GetOverUnderflow(leafDepths);

                Plots.Add(leafDepthDistributionPlotGuid, (bool interactive, out Dictionary<string, (Colour, Colour, string)> descriptions, out Dictionary<string, Action<Avalonia.Controls.Window>> clickActions) =>
                {
                    clickActions = null;
                    return TreeViewer.Stats.Histogram.GetPlot(leafDepths, "叶深度", "叶深度分布", null, out descriptions, interactive);
                });


                {
                    IEnumerable<double[]> getData()
                    {
                        foreach (double d in leafDepths)
                        {
                            yield return new double[] { d };
                        }
                    }

                    Data.Add(leafDepthDistributionPlotGuid, () => ("叶深度", getData()));
                }

                sackinIndex = (int)leafDepths.Sum();

                if (binary)
                {
                    sackinYule = (sackinIndex - 2 * leaves.Count * (from el in Enumerable.Range(2, leaves.Count - 1) select 1.0 / el).Sum()) / leaves.Count;
                    sackinPDA = sackinIndex / Math.Pow(leaves.Count, 1.5);

                    sackinYuleP = (double)sackinYuleDistribution.Count(x => x >= sackinYule) / sackinYuleDistribution.Length;
                    sackinPDAP = (double)sackinPdaDistribution.Count(x => x >= sackinPDA) / sackinPdaDistribution.Length;

                    sackinDistributionPlotGuid = Guid.NewGuid().ToString();
                    sackinDistribution = Stats.SackinDistribution.GetPlot(sackinYuleDistribution, sackinPdaDistribution, sackinYule, sackinPDA, sackinYuleP, sackinPDAP, sackinDistributionPlotGuid);
                    Plots.Add(sackinDistributionPlotGuid, (bool interactive, out Dictionary<string, (Colour, Colour, string)> descriptions, out Dictionary<string, Action<Avalonia.Controls.Window>> clickActions) =>
                    {
                        clickActions = null;
                        return TreeViewer.Stats.Distribution.GetPlot(sackinYuleDistribution, sackinPdaDistribution, sackinYule, sackinPDA, sackinYuleP, sackinPDAP, "密度（YHK 模型）", "密度（PDA 模型）", "归一化 Sackin 指数", "Sackin 指数分布", "S", null, out descriptions, interactive);
                    });

                    {
                        IEnumerable<double[]> getData()
                        {
                            for (int i = 0; i < sackinYuleDistribution.Length; i++)
                            {
                                if (i == 0)
                                {
                                    yield return new double[] { sackinYuleDistribution[i], sackinPdaDistribution[i], sackinYule, sackinPDA };
                                }
                                else
                                {
                                    yield return new double[] { sackinYuleDistribution[i], sackinPdaDistribution[i] };
                                }
                            }
                        }

                        Data.Add(sackinDistributionPlotGuid, () => ("YHK 模型样本\tPDA 模型样本\t观测值（YHK 模型）\t观测值（PDA 模型）", getData()));
                    }

                    collessIndex = (int)tree.CollessIndex(TreeNode.NullHypothesis.None);
                    collessYule = (collessIndex - TreeNode.GetCollessExpectationYHK(leaves.Count)) / leaves.Count;
                    collessPDA = collessIndex / Math.Pow(leaves.Count, 1.5);

                    collessYuleP = (double)collessYuleDistribution.Count(x => x >= collessYule) / collessYuleDistribution.Length;
                    collessPDAP = (double)collessPdaDistribution.Count(x => x >= collessPDA) / collessPdaDistribution.Length;


                    collessDistributionPlotGuid = Guid.NewGuid().ToString();
                    collessDistribution = Stats.CollessDistribution.GetPlot(collessYuleDistribution, collessPdaDistribution, collessYule, collessPDA, collessYuleP, collessPDAP, collessDistributionPlotGuid);
                    Plots.Add(collessDistributionPlotGuid, (bool interactive, out Dictionary<string, (Colour, Colour, string)> descriptions, out Dictionary<string, Action<Avalonia.Controls.Window>> clickActions) =>
                    {
                        clickActions = null;
                        return TreeViewer.Stats.Distribution.GetPlot(collessYuleDistribution, collessPdaDistribution, collessYule, collessPDA, collessYuleP, collessPDAP, "密度（YHK 模型）", "密度（PDA 模型）", "归一化 Colless 指数", "Colless 指数分布", "C", null, out descriptions, interactive);
                    });

                    {
                        IEnumerable<double[]> getData()
                        {
                            for (int i = 0; i < collessYuleDistribution.Length; i++)
                            {
                                if (i == 0)
                                {
                                    yield return new double[] { collessYuleDistribution[i], collessPdaDistribution[i], collessYule, collessPDA };
                                }
                                else
                                {
                                    yield return new double[] { collessYuleDistribution[i], collessPdaDistribution[i] };
                                }
                            }
                        }

                        Data.Add(collessDistributionPlotGuid, () => ("YHK 模型样本\tPDA 模型样本\t观测值（YHK 模型）\t观测值（PDA 模型）", getData()));
                    }
                }

                if (hasLengths && !isClockLike)
                {
                    averageLeafHeight = leafHeights.Average();
                    leafHeightVariance = leafHeights.Variance();


                    leafHeightDistributionPlotGuid = Guid.NewGuid().ToString();
                    leafHeightDistribution = Stats.LeafHeightDistribution.GetPlot(leafHeights, leafHeightDistributionPlotGuid);
                    (leafHeightUnderflow, leafHeightUnderflowCount, leafHeightOverflow, leafHeightOverflowCount) = Stats.Histogram.GetOverUnderflow(leafHeights);

                    Plots.Add(leafHeightDistributionPlotGuid, (bool interactive, out Dictionary<string, (Colour, Colour, string)> descriptions, out Dictionary<string, Action<Avalonia.Controls.Window>> clickActions) =>
                    {
                        clickActions = null;
                        return TreeViewer.Stats.Histogram.GetPlot(leafHeights, "叶高度", "叶高度分布", null, out descriptions, interactive);
                    });


                    {
                        IEnumerable<double[]> getData()
                        {
                            foreach (double d in leafHeights)
                            {
                                yield return new double[] { d };
                            }
                        }

                        Data.Add(leafHeightDistributionPlotGuid, () => ("叶高度", getData()));
                    }

                }
            }

            int numberOfCherries = (int)tree.NumberOfCherries(TreeNode.NullHypothesis.None);
            double numberOfCherriesYule = (numberOfCherries - leaves.Count / 3.0) / Math.Sqrt(2.0 * leaves.Count / 45.0);

            double numberOfCherriesPDA;

            {
                double mu = (double)leaves.Count * (leaves.Count - 1) / (2.0 * (2 * leaves.Count - 5));
                double sigmaSq = (double)leaves.Count * (leaves.Count - 1) * (leaves.Count - 4) * (leaves.Count - 5) / (2.0 * (2 * leaves.Count - 5) * (2 * leaves.Count - 5) * (2 * leaves.Count - 7));
                numberOfCherriesPDA = (numberOfCherries - mu) / Math.Sqrt(sigmaSq);
            }

            string numberOfCherriesDistributionPlotGuid = null;
            Page numberOfCherriesDistribution = null;

            double numberOfCherriesYuleP = double.NaN;
            double numberOfCherriesPDAP = double.NaN;

            double numberOfCherriesYuleNormalP = 1 - MathNet.Numerics.Distributions.Normal.CDF(0, 1, numberOfCherriesYule);
            double numberOfCherriesPDANormalP = 1 - MathNet.Numerics.Distributions.Normal.CDF(0, 1, numberOfCherriesPDA);

            if (binary && leaves.Count >= 6)
            {
                numberOfCherriesYuleP = (double)cherryYuleDistribution.Count(x => x >= numberOfCherriesYule) / cherryYuleDistribution.Length;
                numberOfCherriesPDAP = (double)cherryPdaDistribution.Count(x => x >= numberOfCherriesPDA) / cherryPdaDistribution.Length;

                numberOfCherriesDistributionPlotGuid = Guid.NewGuid().ToString();
                numberOfCherriesDistribution = Stats.NumberOfCherriesDistribution.GetPlot(cherryYuleDistribution, cherryPdaDistribution, numberOfCherriesYule, numberOfCherriesPDA, numberOfCherriesYuleP, numberOfCherriesPDAP, numberOfCherriesDistributionPlotGuid);
                Plots.Add(numberOfCherriesDistributionPlotGuid, (bool interactive, out Dictionary<string, (Colour, Colour, string)> descriptions, out Dictionary<string, Action<Avalonia.Controls.Window>> clickActions) =>
                {
                    clickActions = null;
                    return TreeViewer.Stats.Distribution.GetPlotWithStandardNormal(cherryYuleDistribution, cherryPdaDistribution, numberOfCherriesYule, numberOfCherriesPDA, numberOfCherriesYuleP, numberOfCherriesPDAP, "密度（YHK 模型）", "密度（PDA 模型）", "密度（极限分布）", "归一化 Cherry（樱桃）数", "Cherry（樱桃）数分布", "K", null, out descriptions, interactive);
                });

                {
                    IEnumerable<double[]> getData()
                    {
                        for (int i = 0; i < cherryYuleDistribution.Length; i++)
                        {
                            if (i == 0)
                            {
                                yield return new double[] { cherryYuleDistribution[i], cherryPdaDistribution[i], numberOfCherriesYule, numberOfCherriesPDA };
                            }
                            else
                            {
                                yield return new double[] { cherryYuleDistribution[i], cherryPdaDistribution[i] };
                            }
                        }
                    }

                    Data.Add(numberOfCherriesDistributionPlotGuid, () => ("YHK 模型样本\tPDA 模型样本\t观测值（YHK 模型）\t观测值（PDA 模型）", getData()));
                }
            }

            int figNum = 1;

            StringBuilder markdownSourceBuilder = new StringBuilder();

            markdownSourceBuilder.AppendLine("# 树统计");
            markdownSourceBuilder.AppendLine();

            markdownSourceBuilder.AppendLine("## 基本信息");
            markdownSourceBuilder.AppendLine();

            if (isFinalTransformed)
            {
                markdownSourceBuilder.Append("最终转换得到的树为**");
            }
            else
            {
                markdownSourceBuilder.Append("该树为**");
            }

            if (rooted)
            {
                markdownSourceBuilder.Append("有根");
            }
            else
            {
                markdownSourceBuilder.Append("无根");
            }

            markdownSourceBuilder.Append("**，共有 **");
            markdownSourceBuilder.Append(leaves.Count.ToString());
            markdownSourceBuilder.Append(" 个末端**，共有 **");
            markdownSourceBuilder.Append(nodes.Count.ToString());
            markdownSourceBuilder.Append(" 个节点**。");
            if (!binary)
            {
                markdownSourceBuilder.Append(" 该树并非完全二叉分歧；每个内部节点平均有 ");
                markdownSourceBuilder.Append(averageChildren.ToString(averageChildren.GetDigits()));
                markdownSourceBuilder.AppendLine(" 个子节点。");
            }
            else
            {
                if (tree.Children.Count == 2)
                {
                    markdownSourceBuilder.AppendLine(" 该树为**完全二叉分歧**。");
                }
                else
                {
                    markdownSourceBuilder.AppendLine(" 该树为**完全二叉分歧**（根节点除外，根节点有 " + tree.Children.Count.ToString() + " 个子节点）。");
                }
            }

            markdownSourceBuilder.AppendLine();

            if (hasLengths)
            {
                markdownSourceBuilder.Append("树的总长度（所有枝长之和）为 **");

                markdownSourceBuilder.Append(totalLength.ToString(totalLength.GetDigits(), true));

                if (isClockLike)
                {
                    markdownSourceBuilder.Append("**；该树为钟形树，根节点的年龄为 **");

                    markdownSourceBuilder.Append(rootAge.ToString(rootAge.GetDigits(), true));

                    markdownSourceBuilder.AppendLine("**.");
                    markdownSourceBuilder.AppendLine();
                }
                else
                {
                    markdownSourceBuilder.Append("**；该树并非钟形树：叶高度的最小值为 **");

                    markdownSourceBuilder.Append(minHeight.ToString(minHeight.GetDigits(), true));

                    markdownSourceBuilder.Append("**，最大值为 **");

                    markdownSourceBuilder.Append(maxHeight.ToString(maxHeight.GetDigits(), true));

                    markdownSourceBuilder.AppendLine("**.");
                    markdownSourceBuilder.AppendLine();
                }

                markdownSourceBuilder.Append("枝长介于 ");
                markdownSourceBuilder.Append(minBranchLength.ToString(minBranchLength.GetDigits(), true));
                markdownSourceBuilder.Append(" 与 ");
                markdownSourceBuilder.Append(maxBranchLength.ToString(maxBranchLength.GetDigits(), true));
                markdownSourceBuilder.Append(" 之间，平均值为 **");
                markdownSourceBuilder.Append(avgBranchLength.ToString(avgBranchLength.GetDigits(), true));
                markdownSourceBuilder.Append("**，中位数为 ");
                markdownSourceBuilder.Append(medianBranchLength.ToString(avgBranchLength.GetDigits(), true));
                markdownSourceBuilder.Append("（89% 最高密度区间（HDI）：**");
                markdownSourceBuilder.Append(branchLength89HDI[0].ToString(branchLength89HDI[0].GetDigits(), true));
                markdownSourceBuilder.Append(" &#8212; ");
                markdownSourceBuilder.Append(branchLength89HDI[1].ToString(branchLength89HDI[1].GetDigits(), true));
                markdownSourceBuilder.Append("**，95% HDI：");
                markdownSourceBuilder.Append(branchLength95HDI[0].ToString(branchLength95HDI[0].GetDigits(), true));
                markdownSourceBuilder.Append(" &#8212; ");
                markdownSourceBuilder.Append(branchLength95HDI[1].ToString(branchLength95HDI[1].GetDigits(), true));
                markdownSourceBuilder.AppendLine("）。");
                markdownSourceBuilder.AppendLine();

                markdownSourceBuilder.AppendLine("[**图 " + figNum.ToString() + "**](#fig" + figNum.ToString() + ") 展示了树中枝长的分布。");
                markdownSourceBuilder.AppendLine();

                markdownSourceBuilder.Append("<p align=\"center\"><a name=\"fig" + figNum.ToString() + "\" ></a><img src=\"");

                markdownSourceBuilder.Append(GetSVGBase64(branchLengthDistribution));

                markdownSourceBuilder.AppendLine("\"></p>");
                markdownSourceBuilder.AppendLine();

                markdownSourceBuilder.Append("**图 " + figNum.ToString() + ". 枝长分布。** 直方图展示了树中枝长的分布。");

                if (branchLengthOverflowCount > 0 && branchLengthUnderflowCount > 0)
                {
                    markdownSourceBuilder.Append(" ");
                    markdownSourceBuilder.Append(branchLengthUnderflowCount.ToString());
                    markdownSourceBuilder.Append(" 个小于 ");
                    markdownSourceBuilder.Append(branchLengthUnderflow.ToString(branchLengthUnderflow.GetDigits()));
                    markdownSourceBuilder.Append(" 的值显示在下溢区间；");
                    markdownSourceBuilder.Append(branchLengthOverflowCount.ToString());
                    markdownSourceBuilder.Append(" 个大于 ");
                    markdownSourceBuilder.Append(branchLengthOverflow.ToString(branchLengthOverflow.GetDigits()));
                    markdownSourceBuilder.Append(" 的值显示在溢出区间。");
                }
                else if (branchLengthOverflowCount > 0)
                {
                    markdownSourceBuilder.Append(" ");
                    markdownSourceBuilder.Append(branchLengthOverflowCount.ToString());
                    markdownSourceBuilder.Append(" 个大于 ");
                    markdownSourceBuilder.Append(branchLengthOverflow.ToString(branchLengthOverflow.GetDigits()));
                    markdownSourceBuilder.Append(" 的值显示在溢出区间。");
                }
                else if (branchLengthUnderflowCount > 0)
                {
                    markdownSourceBuilder.Append(" ");
                    markdownSourceBuilder.Append(branchLengthUnderflowCount.ToString());
                    markdownSourceBuilder.Append(" 个小于 ");
                    markdownSourceBuilder.Append(branchLengthUnderflow.ToString(branchLengthUnderflow.GetDigits()));
                    markdownSourceBuilder.Append(" 的值显示在下溢区间。");
                }

                markdownSourceBuilder.AppendLine(" 上方的箱线图表示枝长的中位数、四分位距和 89% 最高密度区间（HDI）。");

                markdownSourceBuilder.AppendLine();

                figNum++;

            }
            else
            {
                markdownSourceBuilder.AppendLine("该树并非所有节点都具有枝长信息。");
                markdownSourceBuilder.AppendLine();
            }

            markdownSourceBuilder.AppendLine();

            if (rooted || leaves.Count >= 6)
            {
                markdownSourceBuilder.AppendLine("<br type=\"page\"/>");
                markdownSourceBuilder.AppendLine();

                markdownSourceBuilder.AppendLine("## 树形统计");
                markdownSourceBuilder.AppendLine();
            }

            if (rooted)
            {
                markdownSourceBuilder.Append("平均叶深度为 ");
                markdownSourceBuilder.Append(averageLeafDepth.ToString(averageLeafDepth.GetDigits()));
                markdownSourceBuilder.Append("，叶深度方差为 ");
                markdownSourceBuilder.Append(leafDepthVariance.ToString(leafDepthVariance.GetDigits()));
                markdownSourceBuilder.Append("。 ");

                markdownSourceBuilder.AppendLine("[**图 " + figNum.ToString() + "**](#fig" + figNum.ToString() + ") 展示了叶深度的分布。");
                markdownSourceBuilder.AppendLine();

                markdownSourceBuilder.Append("<p align=\"center\"><a name=\"fig" + figNum.ToString() + "\" ></a><img src=\"");

                markdownSourceBuilder.Append(GetSVGBase64(leafDepthDistribution));

                markdownSourceBuilder.AppendLine("\"></p>");
                markdownSourceBuilder.AppendLine();

                markdownSourceBuilder.Append("**图 " + figNum.ToString() + ". 叶深度分布。** 直方图展示了树中叶深度的分布。");

                if (leafDepthOverflowCount > 0 && leafDepthUnderflowCount > 0)
                {
                    markdownSourceBuilder.Append(" ");
                    markdownSourceBuilder.Append(leafDepthUnderflowCount.ToString());
                    markdownSourceBuilder.Append(" 个小于 ");
                    markdownSourceBuilder.Append(leafDepthUnderflow.ToString(leafDepthUnderflow.GetDigits()));
                    markdownSourceBuilder.Append(" 的值显示在下溢区间；");
                    markdownSourceBuilder.Append(leafDepthOverflowCount.ToString());
                    markdownSourceBuilder.Append(" 个大于 ");
                    markdownSourceBuilder.Append(leafDepthOverflow.ToString(leafDepthOverflow.GetDigits()));
                    markdownSourceBuilder.Append(" 的值显示在溢出区间。");
                }
                else if (leafDepthOverflowCount > 0)
                {
                    markdownSourceBuilder.Append(" ");
                    markdownSourceBuilder.Append(leafDepthOverflowCount.ToString());
                    markdownSourceBuilder.Append(" 个大于 ");
                    markdownSourceBuilder.Append(leafDepthOverflow.ToString(leafDepthOverflow.GetDigits()));
                    markdownSourceBuilder.Append(" 的值显示在溢出区间。");
                }
                else if (leafDepthUnderflowCount > 0)
                {
                    markdownSourceBuilder.Append(" ");
                    markdownSourceBuilder.Append(leafDepthUnderflowCount.ToString());
                    markdownSourceBuilder.Append(" 个小于 ");
                    markdownSourceBuilder.Append(leafDepthUnderflow.ToString(leafDepthUnderflow.GetDigits()));
                    markdownSourceBuilder.Append(" 的值显示在下溢区间。");
                }

                markdownSourceBuilder.AppendLine(" 上方的箱线图表示叶深度的中位数、四分位距和 89% 最高密度区间（HDI）。");

                markdownSourceBuilder.AppendLine();

                figNum++;

                if (hasLengths && !isClockLike)
                {
                    markdownSourceBuilder.Append("平均叶高度为 ");
                    markdownSourceBuilder.Append(averageLeafHeight.ToString(averageLeafHeight.GetDigits()));
                    markdownSourceBuilder.Append("，叶高度方差为 ");
                    markdownSourceBuilder.Append(leafHeightVariance.ToString(leafHeightVariance.GetDigits()));
                    markdownSourceBuilder.AppendLine("。[**图 " + figNum.ToString() + "**](#fig" + figNum.ToString() + ") 展示了叶高度的分布。");
                    markdownSourceBuilder.AppendLine();

                    markdownSourceBuilder.Append("<p align=\"center\"><a name=\"fig" + figNum.ToString() + "\" ></a><img src=\"");

                    markdownSourceBuilder.Append(GetSVGBase64(leafHeightDistribution));

                    markdownSourceBuilder.AppendLine("\"></p>");
                    markdownSourceBuilder.AppendLine();

                    markdownSourceBuilder.Append("**图 " + figNum.ToString() + ". 叶高度分布。** 直方图展示了树中叶高度的分布。");

                    if (leafHeightOverflowCount > 0 && leafHeightUnderflowCount > 0)
                    {
                        markdownSourceBuilder.Append(" ");
                        markdownSourceBuilder.Append(leafHeightUnderflowCount.ToString());
                        markdownSourceBuilder.Append(" 个小于 ");
                        markdownSourceBuilder.Append(leafHeightUnderflow.ToString(leafHeightUnderflow.GetDigits()));
                        markdownSourceBuilder.Append(" 的值显示在下溢区间；");
                        markdownSourceBuilder.Append(leafHeightOverflowCount.ToString());
                        markdownSourceBuilder.Append(" 个大于 ");
                        markdownSourceBuilder.Append(leafHeightOverflow.ToString(leafHeightOverflow.GetDigits()));
                        markdownSourceBuilder.Append(" 的值显示在溢出区间。");
                    }
                    else if (leafHeightOverflowCount > 0)
                    {
                        markdownSourceBuilder.Append(" ");
                        markdownSourceBuilder.Append(leafHeightOverflowCount.ToString());
                        markdownSourceBuilder.Append(" 个大于 ");
                        markdownSourceBuilder.Append(leafHeightOverflow.ToString(leafHeightOverflow.GetDigits()));
                        markdownSourceBuilder.Append(" 的值显示在溢出区间。");
                    }
                    else if (leafHeightUnderflowCount > 0)
                    {
                        markdownSourceBuilder.Append(" ");
                        markdownSourceBuilder.Append(leafHeightUnderflowCount.ToString());
                        markdownSourceBuilder.Append(" 个小于 ");
                        markdownSourceBuilder.Append(leafHeightUnderflow.ToString(leafHeightUnderflow.GetDigits()));
                        markdownSourceBuilder.Append(" 的值显示在下溢区间。");
                    }

                    markdownSourceBuilder.AppendLine(" 上方的箱线图表示叶高度的中位数、四分位距和 89% 最高密度区间（HDI）。");

                    markdownSourceBuilder.AppendLine();

                    figNum++;
                }

                markdownSourceBuilder.Append("树的 **Sackin 指数**为 **");
                markdownSourceBuilder.Append(sackinIndex.ToString());

                if (!binary)
                {
                    markdownSourceBuilder.AppendLine("**.");
                    markdownSourceBuilder.AppendLine("");
                }
                else
                {
                    markdownSourceBuilder.Append("**（YHK 模型归一化值：");
                    markdownSourceBuilder.Append(sackinYule.ToString(sackinYule.GetDigits()));
                    markdownSourceBuilder.Append("，PDA 模型归一化值：");
                    markdownSourceBuilder.Append(sackinPDA.ToString(sackinPDA.GetDigits()));
                    markdownSourceBuilder.Append("）。 ");

                    if (sackinYuleP > 0.95)
                    {
                        markdownSourceBuilder.Append("就 Sackin 指数而言，该树的平衡程度显著低于 YHK 模型下的预期（p &asymp; ");
                        markdownSourceBuilder.Append((1 - sackinYuleP).ToString(1, false));
                        markdownSourceBuilder.Append("）。 ");
                    }
                    else if (sackinYuleP < 0.05)
                    {
                        markdownSourceBuilder.Append("就 Sackin 指数而言，该树的平衡程度显著高于 YHK 模型下的预期（p &asymp; ");
                        markdownSourceBuilder.Append(sackinYuleP.ToString(1, false));
                        markdownSourceBuilder.Append("）。 ");
                    }
                    else
                    {
                        markdownSourceBuilder.Append("就 Sackin 指数而言，该树的平衡程度与 YHK 模型下的预期无显著差异。 ");
                    }

                    if (sackinPDAP > 0.95)
                    {
                        markdownSourceBuilder.Append("该树的平衡程度显著低于 PDA 模型下的预期（p &asymp; ");
                        markdownSourceBuilder.Append((1 - sackinPDAP).ToString(1, false));
                        markdownSourceBuilder.Append("）。 ");
                    }
                    else if (sackinPDAP < 0.05)
                    {
                        markdownSourceBuilder.Append("该树的平衡程度显著高于 PDA 模型下的预期（p &asymp; ");
                        markdownSourceBuilder.Append(sackinPDAP.ToString(1, false));
                        markdownSourceBuilder.Append("）。 ");
                    }
                    else
                    {
                        markdownSourceBuilder.Append("该树的平衡程度与 PDA 模型下的预期无显著差异。 ");
                    }

                    markdownSourceBuilder.AppendLine("[**图 " + figNum.ToString() + "**](#fig" + figNum.ToString() + ") 展示了 YHK 和 PDA 模型下 Sackin 指数值的期望分布。");
                    markdownSourceBuilder.AppendLine();

                    markdownSourceBuilder.Append("<p align=\"center\"><a name=\"fig" + figNum.ToString() + "\" ></a><img src=\"");

                    markdownSourceBuilder.Append(GetSVGBase64(sackinDistribution));

                    markdownSourceBuilder.AppendLine("\"></p>");
                    markdownSourceBuilder.AppendLine();

                    markdownSourceBuilder.AppendLine("**图 " + figNum.ToString() + ". Sackin 指数值分布。** 曲线展示了在零假设下、具有 " + leaves.Count.ToString() + " 个末端的树的（归一化）Sackin 指数期望分布，该分布采用蒙特卡洛方法计算（按照 YHK 或 PDA 模型抽取了 2000 棵随机树）。" +
                        " 虚线表示按照 YHK 或 PDA 模型归一化后的 Sackin 指数观测值。蓝色图对应 YHK 模型，橙色图对应 PDA 模型。");

                    markdownSourceBuilder.AppendLine();

                    figNum++;

                    markdownSourceBuilder.Append("树的 **Colless 指数**为 **");
                    markdownSourceBuilder.Append(collessIndex.ToString());
                    markdownSourceBuilder.Append("**（YHK 模型归一化值：");
                    markdownSourceBuilder.Append(collessYule.ToString(collessYule.GetDigits()));
                    markdownSourceBuilder.Append("，PDA 模型归一化值：");
                    markdownSourceBuilder.Append(collessPDA.ToString(collessPDA.GetDigits()));
                    markdownSourceBuilder.Append("）。 ");

                    if (collessYuleP > 0.95)
                    {
                        markdownSourceBuilder.Append("就 Colless 指数而言，该树的平衡程度显著低于 YHK 模型下的预期（p &asymp; ");
                        markdownSourceBuilder.Append((1 - collessYuleP).ToString(1, false));
                        markdownSourceBuilder.Append("）。 ");
                    }
                    else if (collessYuleP < 0.05)
                    {
                        markdownSourceBuilder.Append("就 Colless 指数而言，该树的平衡程度显著高于 YHK 模型下的预期（p &asymp; ");
                        markdownSourceBuilder.Append(collessYuleP.ToString(1, false));
                        markdownSourceBuilder.Append("）。 ");
                    }
                    else
                    {
                        markdownSourceBuilder.Append("就 Colless 指数而言，该树的平衡程度与 YHK 模型下的预期无显著差异。 ");
                    }

                    if (collessPDAP > 0.95)
                    {
                        markdownSourceBuilder.Append("该树的平衡程度显著低于 PDA 模型下的预期（p &asymp; ");
                        markdownSourceBuilder.Append((1 - collessPDAP).ToString(1, false));
                        markdownSourceBuilder.Append("）。 ");
                    }
                    else if (collessPDAP < 0.05)
                    {
                        markdownSourceBuilder.Append("该树的平衡程度显著高于 PDA 模型下的预期（p &asymp; ");
                        markdownSourceBuilder.Append(collessPDAP.ToString(1, false));
                        markdownSourceBuilder.Append("）。 ");
                    }
                    else
                    {
                        markdownSourceBuilder.Append("该树的平衡程度与 PDA 模型下的预期无显著差异。 ");
                    }

                    markdownSourceBuilder.AppendLine("[**图 " + figNum.ToString() + "**](#fig" + figNum.ToString() + ") 展示了 YHK 和 PDA 模型下 Colless 指数值的期望分布。");
                    markdownSourceBuilder.AppendLine();

                    markdownSourceBuilder.Append("<p align=\"center\"><a name=\"fig" + figNum.ToString() + "\" ></a><img src=\"");

                    markdownSourceBuilder.Append(GetSVGBase64(collessDistribution));

                    markdownSourceBuilder.AppendLine("\"></p>");
                    markdownSourceBuilder.AppendLine();

                    markdownSourceBuilder.AppendLine("**图 " + figNum.ToString() + ". Colless 指数值分布。** 曲线展示了在零假设下、具有 " + leaves.Count.ToString() + " 个末端的树的（归一化）Colless 指数期望分布，该分布采用蒙特卡洛方法计算（按照 YHK 或 PDA 模型抽取了 2000 棵随机树）。" +
                        " 虚线表示按照 YHK 或 PDA 模型归一化后的 Colless 指数观测值。蓝色图对应 YHK 模型，橙色图对应 PDA 模型。");

                    markdownSourceBuilder.AppendLine();

                    figNum++;
                }
            }

            if (leaves.Count >= 6)
            {
                markdownSourceBuilder.Append("该树具有 **");
                markdownSourceBuilder.Append(numberOfCherries.ToString());

                if (!binary)
                {
                    markdownSourceBuilder.AppendLine("** 个 Cherry（樱桃）数。");
                    markdownSourceBuilder.AppendLine();
                }
                else
                {
                    markdownSourceBuilder.Append("** 个 Cherry（樱桃）数（YHK 模型归一化值：");
                    markdownSourceBuilder.Append(numberOfCherriesYule.ToString(numberOfCherriesYule.GetDigits()));
                    markdownSourceBuilder.Append("，PDA 模型归一化值：");
                    markdownSourceBuilder.Append(numberOfCherriesPDA.ToString(numberOfCherriesPDA.GetDigits()));
                    markdownSourceBuilder.Append("）。 ");

                    if (numberOfCherriesYuleP > 0.95 || numberOfCherriesYuleNormalP > 0.95)
                    {
                        markdownSourceBuilder.Append("Cherry（樱桃）数显著低于 YHK 模型下的预期（蒙特卡洛（MC）近似：p &asymp; ");
                        markdownSourceBuilder.Append((1 - numberOfCherriesYuleP).ToString(1, false));
                        markdownSourceBuilder.Append("，高斯近似：p &asymp; ");
                        markdownSourceBuilder.Append((1 - numberOfCherriesYuleNormalP).ToString(1, false));
                        markdownSourceBuilder.Append("）。 ");
                    }
                    else if (numberOfCherriesYuleP < 0.05)
                    {
                        markdownSourceBuilder.Append("Cherry（樱桃）数显著高于 YHK 模型下的预期（蒙特卡洛（MC）近似：p &asymp; ");
                        markdownSourceBuilder.Append(numberOfCherriesYuleP.ToString(1, false));
                        markdownSourceBuilder.Append("，高斯近似：p &asymp; ");
                        markdownSourceBuilder.Append(numberOfCherriesYuleNormalP.ToString(1, false));
                        markdownSourceBuilder.Append("）。 ");
                    }
                    else
                    {
                        markdownSourceBuilder.Append("Cherry（樱桃）数与 YHK 模型下的预期数量无显著差异。 ");
                    }

                    if (numberOfCherriesPDAP > 0.95 || numberOfCherriesPDANormalP > 0.95)
                    {
                        markdownSourceBuilder.Append("Cherry（樱桃）数显著低于 PDA 模型下的预期（蒙特卡洛（MC）近似：p &asymp; ");
                        markdownSourceBuilder.Append((1 - numberOfCherriesPDAP).ToString(1, false));
                        markdownSourceBuilder.Append("，高斯近似：p &asymp; ");
                        markdownSourceBuilder.Append((1 - numberOfCherriesPDANormalP).ToString(1, false));
                        markdownSourceBuilder.Append("）。 ");
                    }
                    else if (numberOfCherriesPDAP < 0.05)
                    {
                        markdownSourceBuilder.Append("Cherry（樱桃）数显著高于 PDA 模型下的预期（蒙特卡洛（MC）近似：p &asymp; ");
                        markdownSourceBuilder.Append(numberOfCherriesPDAP.ToString(1, false));
                        markdownSourceBuilder.Append("，高斯近似：p &asymp; ");
                        markdownSourceBuilder.Append(numberOfCherriesPDANormalP.ToString(1, false));
                        markdownSourceBuilder.Append("）。 ");
                    }
                    else
                    {
                        markdownSourceBuilder.Append("Cherry（樱桃）数与 PDA 模型下的预期数量无显著差异。 ");
                    }

                    markdownSourceBuilder.AppendLine("[**图 " + figNum.ToString() + "**](#fig" + figNum.ToString() + ") 展示了 YHK 和 PDA 模型下 Cherry（樱桃）数的期望分布。");
                    markdownSourceBuilder.AppendLine();

                    markdownSourceBuilder.Append("<p align=\"center\"><a name=\"fig" + figNum.ToString() + "\" ></a><img src=\"");

                    markdownSourceBuilder.Append(GetSVGBase64(numberOfCherriesDistribution));

                    markdownSourceBuilder.AppendLine("\"></p>");
                    markdownSourceBuilder.AppendLine();

                    markdownSourceBuilder.AppendLine("**图 " + figNum.ToString() + ". Cherry（樱桃）数分布。** 曲线展示了在零假设下、具有 " + leaves.Count.ToString() + " 个末端的树的（归一化）Cherry 数期望分布，该分布采用蒙特卡洛方法计算（按照 YHK 或 PDA 模型抽取了 2000 棵随机树）。" +
                        " 虚线表示按照 YHK 或 PDA 模型归一化后的 Cherry 数观测值。蓝色图对应 YHK 模型，橙色图对应 PDA 模型。绿色曲线表示随着末端数量趋于无穷时，（归一化）Cherry 数的极限分布。");

                    markdownSourceBuilder.AppendLine();

                    figNum++;
                }
            }

            string markdownSource = markdownSourceBuilder.ToString();

            Markdig.Syntax.MarkdownDocument markdownDocument = Markdig.Markdown.Parse(markdownSource, new Markdig.MarkdownPipelineBuilder().UseGridTables().UsePipeTables().UseEmphasisExtras().UseGenericAttributes().UseAutoIdentifiers().UseAutoLinks().UseTaskLists().UseListExtras().UseCitations().UseMathematics().Build());

            return (markdownDocument, markdownSource);
        }
    }
}
