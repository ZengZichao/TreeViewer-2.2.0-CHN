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
using MathNet.Numerics.LinearAlgebra;
using MathNet.Numerics.LinearAlgebra.Factorization;
using PhyloTree;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using VectSharp;
using static TreeViewer.Stats.TreeReport;

namespace TreeViewer.Stats
{
    internal static class MultipleTreesReport
    {
        private static bool PairWise => GlobalSettings.Settings.PairwiseTreeComparisons;

        private static double Max(this double[,] array)
        {
            double maxVal = double.MinValue;

            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    maxVal = Math.Max(maxVal, array[i, j]);
                }
            }

            return maxVal;
        }

        private static bool Any(this double[,] array, Func<double, bool> func)
        {
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    if (func(array[i, j]))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static (double[,], double[,], double[,]) GetRobinsonFouldsDistancesGlobal(IReadOnlyList<TreeNode> trees, Action<string, double> progressAction)
        {
            progressAction("正在计算 Robinson-Foulds（RF）距离", 0);

            double lastProgress = 0;

            TreeNode.TreeDistances(trees, out double[,] rfDistances, out double[,] wRFDistances, out double[,] ELDistances, TreeNode.TreeComparisonPruningMode.Global, maxThreadCount: Environment.ProcessorCount - 1, progress: new Progress<double>(x => { if (x - lastProgress >= 0.01) { lastProgress = x; progressAction(null, x); } }));
            progressAction(null, 1);

            return (rfDistances, wRFDistances, ELDistances);
        }

        private static (double[,], double[,], double[,]) GetRobinsonFouldsDistancesPairwise(IReadOnlyList<TreeNode> trees, Action<string, double> progressAction)
        {
            progressAction("正在计算 Robinson-Foulds（RF）距离", 0);

            double lastProgress = 0;

            TreeNode.TreeDistances(trees, out double[,] rfDistances, out double[,] wRFDistances, out double[,] ELDistances, TreeNode.TreeComparisonPruningMode.Pairwise, maxThreadCount: Environment.ProcessorCount - 1, progress: new Progress<double>(x => { if (x - lastProgress >= 0.01) { lastProgress = x; progressAction(null, x); } }));
            progressAction(null, 1);

            return (rfDistances, wRFDistances, ELDistances);
        }

        private static (double[,] distMat, double[,] points) PerformMDS(int treeCount, double[,] distances)
        {
            Matrix<double> dSq = Matrix<double>.Build.Dense(treeCount, treeCount);
            double[,] distMat = new double[treeCount, treeCount];

            Matrix<double> centeringMatrix = Matrix<double>.Build.Dense(treeCount, treeCount, -1.0 / treeCount);

            for (int j = 0; j < treeCount; j++)
            {
                for (int i = 0; i < j; i++)
                {
                    double val = distances[j, i];

                    dSq[i, j] = val * val;
                    dSq[j, i] = val * val;
                    distMat[i, j] = val;
                    distMat[j, i] = val;
                }

                centeringMatrix[j, j] = 1 - 1.0 / treeCount;
            }

            Matrix<double> b = -0.5 * centeringMatrix * dSq * centeringMatrix;

            Evd<double> eigen = b.Evd();

            int[] sortedEigen = (from el in Enumerable.Range(0, treeCount) orderby eigen.EigenValues[el].Real descending select el).Take(2).ToArray();

            Matrix<double> eM = Matrix<double>.Build.DenseOfColumnVectors(eigen.EigenVectors.Column(sortedEigen[0]), eigen.EigenVectors.Column(sortedEigen[1]));

            Matrix<double> lamdbaMSqrt = Matrix<double>.Build.DiagonalOfDiagonalArray(new double[] { Math.Sqrt(eigen.EigenValues[sortedEigen[0]].Real), Math.Sqrt(eigen.EigenValues[sortedEigen[1]].Real) });

            Matrix<double> X = eM * lamdbaMSqrt;

            double[,] points = X.ToArray();

            return (distMat, points);
        }

        public static (Markdig.Syntax.MarkdownDocument report, string reportSource) CreateReport(IList<TreeNode> trees, Action<string, double> progressAction, Dictionary<string, GetPlot> Plots, Dictionary<string, Func<(string header, IEnumerable<double[]>)>> Data, Avalonia.Controls.Window window)
        {
            HashSet<string> union = null;
            List<string> intersection = null;

            for (int i = 0; i < trees.Count; i++)
            {
                if (i == 0)
                {
                    intersection = trees[i].GetLeafNames();
                    union = new HashSet<string>(intersection);
                }
                else
                {
                    List<string> leafNames = trees[i].GetLeafNames();

                    foreach (string leafName in leafNames)
                    {
                        union.Add(leafName);
                    }

                    List<int> toBeRemoved = new List<int>();

                    for (int j = 0; j < intersection.Count; j++)
                    {
                        if (!leafNames.Contains(intersection[j]))
                        {
                            toBeRemoved.Add(j);
                        }
                    }

                    for (int j = toBeRemoved.Count - 1; j >= 0; j--)
                    {
                        intersection.RemoveAt(toBeRemoved[j]);
                    }
                }
            }

            bool sameLeaves = union.Count == intersection.Count;
            bool sameTopology = false;
            double maxDistance = -1;
            string treeSpacePlotGuid = null;
            Page treeSpacePlot = null;
            PointClustering unweightedRFClustering = null;

            bool haveLengths = false;
            double maxWeightedDistance = -1;
            string weightedTreeSpacePlotGuid = null;
            Page weightedTreeSpacePlot = null;
            PointClustering weightedRFClustering = null;
            bool areBinary = true;
            bool areRooted = true;

            double averageSackinIndex = double.NaN;
            double[] sackinIndexHDI = null;

            string sackinIndexDistributionPlotGuid = null;
            Page sackinIndexDistribution = null;
            (double sackinIndexUnderflow, int sackinIndexUnderflowCount, double sackinIndexOverflow, int sackinIndexOverflowCount) = (0, 0, 0, 0);

            double averageCollessIndex = double.NaN;
            double[] collessIndexHDI = null;

            string collessIndexDistributionPlotGuid = null;
            Page collessIndexDistribution = null;
            (double collessIndexUnderflow, int collessIndexUnderflowCount, double collessIndexOverflow, int collessIndexOverflowCount) = (0, 0, 0, 0);

            double averageNumberOfCherries = double.NaN;
            double[] numberOfCherriesHDI = null;

            string numberOfCherriesDistributionPlotGuid = null;
            Page numberOfCherriesDistribution = null;
            (double numberOfCherriesUnderflow, int numberOfCherriesUnderflowCount, double numberOfCherriesOverflow, int numberOfCherriesOverflowCount) = (0, 0, 0, 0);

            double maxEdgeLengthDistance = double.NaN;
            string edgeLengthTreeSpacePlotGuid = null;
            Page edgeLengthTreeSpacePlot = null;
            PointClustering edgeLengthClustering = null;

            if (sameLeaves || intersection.Count > 3 || PairWise)
            {
                IList<TreeNode> currentTrees;

                if (!sameLeaves && !PairWise)
                {
                    currentTrees = new List<TreeNode>(trees.Count);

                    for (int i = 0; i < trees.Count; i++)
                    {
                        TreeNode currTree = trees[i].Clone();

                        List<TreeNode> leaves = currTree.GetLeaves();

                        for (int j = 0; j < leaves.Count; j++)
                        {
                            if (!intersection.Contains(leaves[j].Name))
                            {
                                currTree = currTree.Prune(leaves[j], false);
                            }
                        }

                        currentTrees.Add(currTree);
                    }
                }
                else
                {
                    currentTrees = trees;
                }

                for (int i = 0; i < currentTrees.Count; i++)
                {
                    if (currentTrees[i].Children.Count > 2)
                    {
                        areRooted = false;
                    }

                    foreach (TreeNode node in currentTrees[i].GetChildrenRecursiveLazy())
                    {
                        if (node.Parent != null && node.Children.Count > 2)
                        {
                            areBinary = false;
                            break;
                        }
                    }

                    if (!areBinary && !areRooted)
                    {
                        break;
                    }
                }

                (double[,] robinsonFouldsDistances, double[,] weightedRobinsonFouldsDistances, double[,] edgeLengthDistances) = (null, null, null);

                if (!PairWise)
                {
                    (robinsonFouldsDistances, weightedRobinsonFouldsDistances, edgeLengthDistances) = GetRobinsonFouldsDistancesGlobal((IReadOnlyList<TreeNode>)currentTrees, (p, x) => progressAction(p, x / 3));
                }
                else
                {
                    (robinsonFouldsDistances, weightedRobinsonFouldsDistances, edgeLengthDistances) = GetRobinsonFouldsDistancesPairwise((IReadOnlyList<TreeNode>)trees, (p, x) => progressAction(p, x / 3));
                }

                maxDistance = robinsonFouldsDistances.Max();
                maxWeightedDistance = weightedRobinsonFouldsDistances.Max();

                sameTopology = maxDistance == 0;
                haveLengths = !weightedRobinsonFouldsDistances.Any(double.IsNaN);

                if (!sameTopology)
                {
                    {
                        progressAction("正在进行多维标度（MDS）分析", 1.0 / 3);
                        (double[,] distMat, double[,] points) = PerformMDS(currentTrees.Count, robinsonFouldsDistances);

                        if (GlobalSettings.Settings.ClusterAccordingToRawDistances)
                        {
                            unweightedRFClustering = PointClustering.GetClustering(distMat, points, x => progressAction("正在计算 K-medoids 聚类（未加权）", x / 3 + 1.0 / 3));
                        }
                        else
                        {
                            unweightedRFClustering = PointClustering.GetClustering(points, x => progressAction("正在计算 K-medoids 聚类（未加权）", x / 3 + 1.0 / 3));
                        }

                        treeSpacePlotGuid = Guid.NewGuid().ToString();
                        treeSpacePlot = Stats.RobinsonFouldsDistancePoints.GetPlot(distMat, points, false, treeSpacePlotGuid);
                        Plots.Add(treeSpacePlotGuid, (bool interactive, out Dictionary<string, (Colour, Colour, string)> descriptions, out Dictionary<string, Action<Avalonia.Controls.Window>> clickActions) =>
                        {
                            Page pag = Points.GetPlot(distMat, points, "RF 距离分量 1", "RF 距离分量 2", "树空间", null, out descriptions, out Dictionary<string, Action<Avalonia.Controls.Window, IList<TreeNode>>> clickActions2, interactive);

                            clickActions = new Dictionary<string, Action<Avalonia.Controls.Window>>();

                            if (clickActions2 != null)
                            {
                                foreach (KeyValuePair<string, Action<Avalonia.Controls.Window, IList<TreeNode>>> kvp in clickActions2)
                                {
                                    clickActions.Add(kvp.Key, win => kvp.Value(win, currentTrees));
                                }
                            }

                            return pag;
                        });

                        {
                            IEnumerable<double[]> getData()
                            {
                                for (int j = 0; j < currentTrees.Count; j++)
                                {
                                    double[] row = new double[j + 1];

                                    for (int i = 0; i < j; i++)
                                    {
                                        double val = robinsonFouldsDistances[j, i];

                                        row[i] = val;
                                    }

                                    row[j] = 0;

                                    yield return row;
                                }
                            }

                            Data.Add(treeSpacePlotGuid, () => ("Robinson-Foulds（RF）距离（下三角矩阵）", getData()));
                        }
                    }

                    if (haveLengths)
                    {
                        progressAction("正在进行多维标度（MDS）分析", 2.0 / 3);

                        (double[,] distMat, double[,] points) = PerformMDS(currentTrees.Count, weightedRobinsonFouldsDistances);

                        if (GlobalSettings.Settings.ClusterAccordingToRawDistances)
                        {
                            weightedRFClustering = PointClustering.GetClustering(distMat, points, x => progressAction("正在计算 K-medoids 聚类（加权）", x / 3 + 2.0 / 3));
                        }
                        else
                        {
                            weightedRFClustering = PointClustering.GetClustering(points, x => progressAction("正在计算 K-medoids 聚类（加权）", x / 3 + 2.0 / 3));
                        }

                        weightedTreeSpacePlotGuid = Guid.NewGuid().ToString();
                        weightedTreeSpacePlot = Stats.RobinsonFouldsDistancePoints.GetPlot(distMat, points, true, weightedTreeSpacePlotGuid);
                        Plots.Add(weightedTreeSpacePlotGuid, (bool interactive, out Dictionary<string, (Colour, Colour, string)> descriptions, out Dictionary<string, Action<Avalonia.Controls.Window>> clickActions) =>
                        {
                            Page pag = Points.GetPlot(distMat, points, "加权 Robinson-Foulds（wRF）距离分量 1", "加权 Robinson-Foulds（wRF）距离分量 2", "树空间", null, out descriptions, out Dictionary<string, Action<Avalonia.Controls.Window, IList<TreeNode>>> clickActions2, interactive);

                            clickActions = new Dictionary<string, Action<Avalonia.Controls.Window>>();

                            if (clickActions2 != null)
                            {
                                foreach (KeyValuePair<string, Action<Avalonia.Controls.Window, IList<TreeNode>>> kvp in clickActions2)
                                {
                                    clickActions.Add(kvp.Key, win => kvp.Value(win, currentTrees));
                                }
                            }

                            return pag;
                        });

                        {
                            IEnumerable<double[]> getData()
                            {
                                for (int j = 0; j < currentTrees.Count; j++)
                                {
                                    double[] row = new double[j + 1];

                                    for (int i = 0; i < j; i++)
                                    {
                                        double val = weightedRobinsonFouldsDistances[j, i];

                                        row[i] = val;
                                    }

                                    row[j] = 0;

                                    yield return row;
                                }
                            }

                            Data.Add(weightedTreeSpacePlotGuid, () => ("加权 Robinson-Foulds（wRF）距离（下三角矩阵）", getData()));
                        }
                    }

                    List<double> sackinIndices = new List<double>(currentTrees.Count);
                    List<double> collessIndices = new List<double>(currentTrees.Count);
                    List<double> numbersOfCherries = new List<double>(currentTrees.Count);

                    for (int i = 0; i < currentTrees.Count; i++)
                    {
                        if (areRooted)
                        {
                            sackinIndices.Add(currentTrees[i].SackinIndex());

                            if (areBinary)
                            {
                                collessIndices.Add(currentTrees[i].CollessIndex());
                            }
                        }

                        numbersOfCherries.Add(currentTrees[i].NumberOfCherries());
                    }

                    if (areRooted)
                    {
                        sackinIndexDistributionPlotGuid = Guid.NewGuid().ToString();
                        sackinIndexDistribution = Stats.SackinDistribution.GetPlot(sackinIndices, sackinIndexDistributionPlotGuid);
                        (sackinIndexUnderflow, sackinIndexUnderflowCount, sackinIndexOverflow, sackinIndexOverflowCount) = Stats.Histogram.GetOverUnderflow(sackinIndices);

                        Plots.Add(sackinIndexDistributionPlotGuid, (bool interactive, out Dictionary<string, (Colour, Colour, string)> descriptions, out Dictionary<string, Action<Avalonia.Controls.Window>> clickActions) =>
                        {
                            clickActions = null;
                            return TreeViewer.Stats.Histogram.GetPlot(sackinIndices, "Sackin 指数", "Sackin 指数分布", null, out descriptions, interactive);
                        });

                        {
                            IEnumerable<double[]> getData()
                            {
                                foreach (double d in sackinIndices)
                                {
                                    yield return new double[] { d };
                                }
                            }

                            Data.Add(sackinIndexDistributionPlotGuid, () => ("Sackin 指数", getData()));
                        }

                        averageSackinIndex = sackinIndices.Average();
                        sackinIndexHDI = BayesStats.HighestDensityInterval(sackinIndices, 0.89);

                        if (areBinary)
                        {
                            collessIndexDistributionPlotGuid = Guid.NewGuid().ToString();
                            collessIndexDistribution = Stats.CollessDistribution.GetPlot(collessIndices, collessIndexDistributionPlotGuid);
                            (collessIndexUnderflow, collessIndexUnderflowCount, collessIndexOverflow, collessIndexOverflowCount) = Stats.Histogram.GetOverUnderflow(collessIndices);

                            Plots.Add(collessIndexDistributionPlotGuid, (bool interactive, out Dictionary<string, (Colour, Colour, string)> descriptions, out Dictionary<string, Action<Avalonia.Controls.Window>> clickActions) =>
                            {
                                clickActions = null;
                                return TreeViewer.Stats.Histogram.GetPlot(collessIndices, "Colless 指数", "Colless 指数分布", null, out descriptions, interactive);
                            });

                            {
                                IEnumerable<double[]> getData()
                                {
                                    foreach (double d in collessIndices)
                                    {
                                        yield return new double[] { d };
                                    }
                                }

                                Data.Add(collessIndexDistributionPlotGuid, () => ("Colless 指数", getData()));
                            }

                            averageCollessIndex = collessIndices.Average();
                            collessIndexHDI = BayesStats.HighestDensityInterval(collessIndices, 0.89);
                        }
                    }

                    numberOfCherriesDistributionPlotGuid = Guid.NewGuid().ToString();
                    numberOfCherriesDistribution = Stats.NumberOfCherriesDistribution.GetPlot(numbersOfCherries, numberOfCherriesDistributionPlotGuid);
                    (numberOfCherriesUnderflow, numberOfCherriesUnderflowCount, numberOfCherriesOverflow, numberOfCherriesOverflowCount) = Stats.Histogram.GetOverUnderflow(numbersOfCherries);

                    Plots.Add(numberOfCherriesDistributionPlotGuid, (bool interactive, out Dictionary<string, (Colour, Colour, string)> descriptions, out Dictionary<string, Action<Avalonia.Controls.Window>> clickActions) =>
                    {
                        clickActions = null;
                        return TreeViewer.Stats.Histogram.GetPlot(numbersOfCherries, "Cherry（樱桃）数", "Cherry（樱桃）数分布", null, out descriptions, interactive);
                    });

                    {
                        IEnumerable<double[]> getData()
                        {
                            foreach (double d in numbersOfCherries)
                            {
                                yield return new double[] { d };
                            }
                        }

                        Data.Add(numberOfCherriesDistributionPlotGuid, () => ("Cherry（樱桃）数", getData()));
                    }

                    averageNumberOfCherries = numbersOfCherries.Average();
                    numberOfCherriesHDI = BayesStats.HighestDensityInterval(numbersOfCherries, 0.89);

                }
                else if (haveLengths)
                {
                    maxEdgeLengthDistance = edgeLengthDistances.Max();

                    progressAction("正在进行多维标度（MDS）分析", 1.0 / 3);

                    (double[,] distMat, double[,] points) = PerformMDS(currentTrees.Count, edgeLengthDistances);

                    if (GlobalSettings.Settings.ClusterAccordingToRawDistances)
                    {
                        edgeLengthClustering = PointClustering.GetClustering(distMat, points, x => progressAction("正在计算 K-medoids 聚类（枝长距离）", x / 3 * 2 + 1.0 / 3));
                    }
                    else
                    {
                        edgeLengthClustering = PointClustering.GetClustering(points, x => progressAction("正在计算 K-medoids 聚类（枝长距离）", x / 3 * 2 + 1.0 / 3));
                    }

                    edgeLengthTreeSpacePlotGuid = Guid.NewGuid().ToString();
                    edgeLengthTreeSpacePlot = Stats.RobinsonFouldsDistancePoints.GetPlot(distMat, points, false, edgeLengthTreeSpacePlotGuid);
                    Plots.Add(edgeLengthTreeSpacePlotGuid, (bool interactive, out Dictionary<string, (Colour, Colour, string)> descriptions, out Dictionary<string, Action<Avalonia.Controls.Window>> clickActions) =>
                    {
                        Page pag = Points.GetPlot(distMat, points, "枝长距离分量 1", "枝长距离分量 2", "树空间", null, out descriptions, out Dictionary<string, Action<Avalonia.Controls.Window, IList<TreeNode>>> clickActions2, interactive);

                        clickActions = new Dictionary<string, Action<Avalonia.Controls.Window>>();

                        if (clickActions2 != null)
                        {
                            foreach (KeyValuePair<string, Action<Avalonia.Controls.Window, IList<TreeNode>>> kvp in clickActions2)
                            {
                                clickActions.Add(kvp.Key, win => kvp.Value(win, currentTrees));
                            }
                        }

                        return pag;
                    });

                    {
                        IEnumerable<double[]> getData()
                        {
                            for (int j = 0; j < currentTrees.Count; j++)
                            {
                                double[] row = new double[j + 1];

                                for (int i = 0; i < j; i++)
                                {
                                    double val = edgeLengthDistances[j, i];

                                    row[i] = val;
                                }

                                row[j] = 0;

                                yield return row;
                            }
                        }

                        Data.Add(edgeLengthTreeSpacePlotGuid, () => ("枝长距离（下三角矩阵）", getData()));
                    }
                }
            }

            int figNum = 1;

            StringBuilder markdownSourceBuilder = new StringBuilder();

            markdownSourceBuilder.AppendLine("# 多棵树的分析");
            markdownSourceBuilder.AppendLine();

            markdownSourceBuilder.AppendLine("## 一般信息");
            markdownSourceBuilder.AppendLine();

            if (sameLeaves)
            {
                markdownSourceBuilder.Append("已加载的 ");
                markdownSourceBuilder.Append(trees.Count.ToString());
                markdownSourceBuilder.AppendLine(" 棵树均具有相同的叶尖标签。");
                markdownSourceBuilder.AppendLine();
            }
            else
            {
                markdownSourceBuilder.Append("已加载的 ");
                markdownSourceBuilder.Append(trees.Count.ToString());
                markdownSourceBuilder.Append(" 棵树的标签并不完全相同。所有树共有 **");
                markdownSourceBuilder.Append(intersection.Count.ToString());
                markdownSourceBuilder.Append("** 个叶尖标签，总共有 **");
                markdownSourceBuilder.Append(union.Count.ToString());
                markdownSourceBuilder.Append("** 个不同的叶尖标签。");

                if (intersection.Count > 3 && !PairWise)
                {
                    markdownSourceBuilder.AppendLine(" 以下分析针对所有树共有的叶尖子集进行。");
                }
                else if (PairWise)
                {
                    markdownSourceBuilder.AppendLine(" 以下分析通过树与树之间的两两比较进行。");
                }
                else
                {
                    markdownSourceBuilder.AppendLine();
                }

                markdownSourceBuilder.AppendLine();
            }


            if (sameLeaves || intersection.Count > 3 || PairWise)
            {
                if (sameTopology)
                {
                    markdownSourceBuilder.Append("所有树均具有相同的拓扑。两棵树之间的最大枝长距离为 **");
                    markdownSourceBuilder.Append(maxEdgeLengthDistance.ToString());
                    markdownSourceBuilder.Append("**。 ");
                    markdownSourceBuilder.Append("[**图 " + figNum.ToString() + "**](#fig" + figNum.ToString() + ") 使用枝长度量在2 维空间中表示这些树。");

                    markdownSourceBuilder.AppendLine();
                    markdownSourceBuilder.AppendLine();


                    markdownSourceBuilder.Append("<p align=\"center\"><a name=\"fig" + figNum.ToString() + "\" ></a><img src=\"");

                    markdownSourceBuilder.Append(GetSVGBase64(edgeLengthTreeSpacePlot));

                    markdownSourceBuilder.AppendLine("\"></p>");
                    markdownSourceBuilder.AppendLine();

                    if (edgeLengthClustering.ClusterCount > 1)
                    {
                        markdownSourceBuilder.Append("**图 " + figNum.ToString() + ". 树的2 维表示。** _左图_：每棵树用一个点表示，其位置通过多维标度（MDS）确定；两点之间的距离与对应树之间的枝长距离近似成比例。 ");

                        if (GlobalSettings.Settings.ClusterAccordingToRawDistances)
                        {
                            markdownSourceBuilder.Append("聚类基于枝长距离进行。 ");
                        }
                        else
                        {
                            markdownSourceBuilder.Append("聚类基于 MDS 分析后得到的2 维度量进行。使用 Duda-Hart 检验确定是否存在多个簇（p &asymp; ");
                            markdownSourceBuilder.Append(edgeLengthClustering.MultipleClustersPValue.ToString(edgeLengthClustering.MultipleClustersPValue.GetDigits()));
                            markdownSourceBuilder.Append("，α = 0.001）。 ");
                        }

                        markdownSourceBuilder.Append(edgeLengthClustering.ClusterCount);
                        markdownSourceBuilder.Append(" 个树簇是使用 K-medoids（PAM）方法识别的；每个簇的中心点显示为星形。_右图_：使用所有点的平均轮廓系数确定 K-medoids 聚类的最佳簇数，该系数针对");
                        markdownSourceBuilder.Append("所采用的簇数计算。每个点的大小与采用相应簇数时簇大小的方差成比例。尝试进行最多 ");
                        markdownSourceBuilder.Append(edgeLengthClustering.ClusterNumberScores.Length);
                        markdownSourceBuilder.Append(" 个簇的聚类，并为每个簇数计算平均轮廓系数和簇大小的方差；在轮廓系数");
                        markdownSourceBuilder.Append("大于或等于最高观测轮廓系数 95% 的结果中，选择簇大小方差最小的簇数作为最佳簇数。该阈值由竖直虚线标出。图中实际使用的簇数由箭头突出显示。");
                    }
                    else
                    {
                        markdownSourceBuilder.Append("**图 " + figNum.ToString() + ". 树的2 维表示。** 每棵树用一个点表示，其位置通过多维标度（MDS）确定；两点之间的距离与对应树之间的枝长距离近似成比例。 ");

                        if (!GlobalSettings.Settings.ClusterAccordingToRawDistances)
                        {
                            if (edgeLengthClustering.MultipleClustersPValue > 0.001)
                            {
                                markdownSourceBuilder.Append("使用 Duda-Hart 检验确定这些树没有显示聚类的显著证据（p &asymp; ");
                                markdownSourceBuilder.Append(edgeLengthClustering.MultipleClustersPValue.ToString(edgeLengthClustering.MultipleClustersPValue.GetDigits()));
                                markdownSourceBuilder.Append("，α = 0.001），依据是 MDS 分析后得到的2 维度量。");
                            }
                            else
                            {
                                markdownSourceBuilder.Append("尝试基于 MDS 分析后得到的2 维度量进行聚类。使用 Duda-Hart 检验确定是否存在多个簇（p &asymp; ");
                                markdownSourceBuilder.Append(edgeLengthClustering.MultipleClustersPValue.ToString(edgeLengthClustering.MultipleClustersPValue.GetDigits()));
                                markdownSourceBuilder.Append("，α = 0.001）；但是，所有最多包含 12 个簇的聚类结果的平均轮廓系数均 &leq; 0.5，因此被舍弃。");
                            }
                        }
                        else
                        {
                            markdownSourceBuilder.Append("尝试基于枝长距离进行最多 12 个簇的聚类。但是，由于这些聚类结果中没有一个的平均轮廓系数 &gt; 0.5，因此舍弃了所有簇。 ");
                        }
                    }

                    markdownSourceBuilder.AppendLine();
                    markdownSourceBuilder.AppendLine();

                    figNum++;
                }
                else
                {
                    markdownSourceBuilder.Append("这些树具有不同的拓扑。两棵树之间的最大未加权 Robinson-Foulds 距离为 **");
                    markdownSourceBuilder.Append(maxDistance.ToString(maxDistance.GetDigits()));
                    markdownSourceBuilder.Append("**。 ");

                    if (haveLengths)
                    {
                        markdownSourceBuilder.Append("两棵树之间的最大加权 Robinson-Foulds 距离为 **");
                        markdownSourceBuilder.Append(maxWeightedDistance.ToString(maxWeightedDistance.GetDigits()));
                        markdownSourceBuilder.Append("**。 ");
                    }

                    markdownSourceBuilder.Append("[**图 " + figNum.ToString() + "**](#fig" + figNum.ToString() + ") 使用 Robinson-Foulds 度量在2 维空间中表示这些树。");

                    if (haveLengths)
                    {
                        markdownSourceBuilder.Append(" [**图 " + (figNum + 1).ToString() + "**](#fig" + (figNum + 1).ToString() + ") 也使用加权 Robinson-Foulds 度量在2 维空间中表示这些树。");
                    }

                    markdownSourceBuilder.AppendLine();
                    markdownSourceBuilder.AppendLine();


                    markdownSourceBuilder.Append("<p align=\"center\"><a name=\"fig" + figNum.ToString() + "\" ></a><img src=\"");

                    markdownSourceBuilder.Append(GetSVGBase64(treeSpacePlot));

                    markdownSourceBuilder.AppendLine("\"></p>");
                    markdownSourceBuilder.AppendLine();

                    if (unweightedRFClustering.ClusterCount > 1)
                    {
                        markdownSourceBuilder.Append("**图 " + figNum.ToString() + ". 树的2 维表示。** _左图_：每棵树用一个点表示，其位置通过多维标度（MDS）确定；两点之间的距离与对应树之间的未加权 Robinson-Foulds 距离近似成比例。 ");

                        if (GlobalSettings.Settings.ClusterAccordingToRawDistances)
                        {
                            markdownSourceBuilder.Append("聚类基于 Robinson-Foulds 距离进行。 ");
                        }
                        else
                        {
                            markdownSourceBuilder.Append("聚类基于 MDS 分析后得到的2 维度量进行。使用 Duda-Hart 检验确定是否存在多个簇（p &asymp; ");
                            markdownSourceBuilder.Append(unweightedRFClustering.MultipleClustersPValue.ToString(unweightedRFClustering.MultipleClustersPValue.GetDigits()));
                            markdownSourceBuilder.Append("，α = 0.001）。 ");
                        }

                        markdownSourceBuilder.Append(unweightedRFClustering.ClusterCount);
                        markdownSourceBuilder.Append(" 个树簇是使用 K-medoids（PAM）方法识别的；每个簇的中心点显示为星形。_右图_：使用所有点的平均轮廓系数确定 K-medoids 聚类的最佳簇数，该系数针对");
                        markdownSourceBuilder.Append("所采用的簇数计算。每个点的大小与采用相应簇数时簇大小的方差成比例。尝试进行最多 ");
                        markdownSourceBuilder.Append(unweightedRFClustering.ClusterNumberScores.Length);
                        markdownSourceBuilder.Append(" 个簇的聚类，并为每个簇数计算平均轮廓系数和簇大小的方差；在轮廓系数");
                        markdownSourceBuilder.Append("大于或等于最高观测轮廓系数 95% 的结果中，选择簇大小方差最小的簇数作为最佳簇数。该阈值由竖直虚线标出。图中实际使用的簇数由箭头突出显示。");
                    }
                    else
                    {
                        markdownSourceBuilder.Append("**图 " + figNum.ToString() + ". 树的2 维表示。** 每棵树用一个点表示，其位置通过多维标度（MDS）确定；两点之间的距离与对应树之间的未加权 Robinson-Foulds 距离近似成比例。 ");

                        if (!GlobalSettings.Settings.ClusterAccordingToRawDistances)
                        {
                            if (unweightedRFClustering.MultipleClustersPValue > 0.001)
                            {
                                markdownSourceBuilder.Append("使用 Duda-Hart 检验确定这些树没有显示聚类的显著证据（p &asymp; ");
                                markdownSourceBuilder.Append(unweightedRFClustering.MultipleClustersPValue.ToString(unweightedRFClustering.MultipleClustersPValue.GetDigits()));
                                markdownSourceBuilder.Append("，α = 0.001），依据是 MDS 分析后得到的2 维度量。");
                            }
                            else
                            {
                                markdownSourceBuilder.Append("尝试基于 MDS 分析后得到的2 维度量进行聚类。使用 Duda-Hart 检验确定是否存在多个簇（p &asymp; ");
                                markdownSourceBuilder.Append(unweightedRFClustering.MultipleClustersPValue.ToString(unweightedRFClustering.MultipleClustersPValue.GetDigits()));
                                markdownSourceBuilder.Append("，α = 0.001）；但是，所有最多包含 12 个簇的聚类结果的平均轮廓系数均 &leq; 0.5，因此被舍弃。");
                            }
                        }
                        else
                        {
                            markdownSourceBuilder.Append("尝试基于 Robinson-Foulds 距离进行最多 12 个簇的聚类。但是，由于这些聚类结果中没有一个的平均轮廓系数 &gt; 0.5，因此舍弃了所有簇。 ");
                        }
                    }

                    markdownSourceBuilder.AppendLine();
                    markdownSourceBuilder.AppendLine();

                    figNum++;



                    markdownSourceBuilder.Append("<p align=\"center\"><a name=\"fig" + figNum.ToString() + "\" ></a><img src=\"");

                    markdownSourceBuilder.Append(GetSVGBase64(weightedTreeSpacePlot));

                    markdownSourceBuilder.AppendLine("\"></p>");
                    markdownSourceBuilder.AppendLine();

                    if (weightedRFClustering.ClusterCount > 1)
                    {
                        markdownSourceBuilder.Append("**图 " + figNum.ToString() + ". 树的2 维表示。** _左图_：每棵树用一个点表示，其位置通过多维标度（MDS）确定；两点之间的距离与对应树之间的加权 Robinson-Foulds 距离近似成比例。 ");

                        if (GlobalSettings.Settings.ClusterAccordingToRawDistances)
                        {
                            markdownSourceBuilder.Append("聚类基于 Robinson-Foulds 距离进行。 ");
                        }
                        else
                        {
                            markdownSourceBuilder.Append("聚类基于 MDS 分析后得到的2 维度量进行。使用 Duda-Hart 检验确定是否存在多个簇（p &asymp; ");
                            markdownSourceBuilder.Append(weightedRFClustering.MultipleClustersPValue.ToString(weightedRFClustering.MultipleClustersPValue.GetDigits()));
                            markdownSourceBuilder.Append("，α = 0.001）。 ");
                        }

                        markdownSourceBuilder.Append(weightedRFClustering.ClusterCount);
                        markdownSourceBuilder.Append(" 个树簇是使用 K-medoids（PAM）方法识别的；每个簇的中心点显示为星形。_右图_：使用所有点的平均轮廓系数确定 K-medoids 聚类的最佳簇数，该系数针对");
                        markdownSourceBuilder.Append("所采用的簇数计算。每个点的大小与采用相应簇数时簇大小的方差成比例。尝试进行最多 ");
                        markdownSourceBuilder.Append(weightedRFClustering.ClusterNumberScores.Length);
                        markdownSourceBuilder.Append(" 个簇的聚类，并为每个簇数计算平均轮廓系数和簇大小的方差；在轮廓系数");
                        markdownSourceBuilder.Append("大于或等于最高观测轮廓系数 95% 的结果中，选择簇大小方差最小的簇数作为最佳簇数。该阈值由竖直虚线标出。图中实际使用的簇数由箭头突出显示。");
                    }
                    else
                    {
                        markdownSourceBuilder.Append("**图 " + figNum.ToString() + ". 树的2 维表示。** 每棵树用一个点表示，其位置通过多维标度（MDS）确定；两点之间的距离与对应树之间的加权 Robinson-Foulds 距离近似成比例。 ");

                        if (!GlobalSettings.Settings.ClusterAccordingToRawDistances)
                        {
                            if (weightedRFClustering.MultipleClustersPValue > 0.001)
                            {
                                markdownSourceBuilder.Append("使用 Duda-Hart 检验确定这些树没有显示聚类的显著证据（p &asymp; ");
                                markdownSourceBuilder.Append(weightedRFClustering.MultipleClustersPValue.ToString(weightedRFClustering.MultipleClustersPValue.GetDigits()));
                                markdownSourceBuilder.Append("，α = 0.001），依据是 MDS 分析后得到的2 维度量。");
                            }
                            else
                            {
                                markdownSourceBuilder.Append("尝试基于 MDS 分析后得到的2 维度量进行聚类。使用 Duda-Hart 检验确定是否存在多个簇（p &asymp; ");
                                markdownSourceBuilder.Append(weightedRFClustering.MultipleClustersPValue.ToString(weightedRFClustering.MultipleClustersPValue.GetDigits()));
                                markdownSourceBuilder.Append("，α = 0.001）；但是，所有最多包含 12 个簇的聚类结果的平均轮廓系数均 &leq; 0.5，因此被舍弃。");
                            }
                        }
                        else
                        {
                            markdownSourceBuilder.Append("尝试基于 Robinson-Foulds 距离进行最多 12 个簇的聚类。但是，由于这些聚类结果中没有一个的平均轮廓系数 &gt; 0.5，因此舍弃了所有簇。 ");
                        }
                    }

                    markdownSourceBuilder.AppendLine();
                    markdownSourceBuilder.AppendLine();

                    figNum++;


                    markdownSourceBuilder.AppendLine("<br type=\"page\"/>");
                    markdownSourceBuilder.AppendLine();

                    markdownSourceBuilder.AppendLine("## 树形统计");
                    markdownSourceBuilder.AppendLine();

                    if (areRooted)
                    {
                        markdownSourceBuilder.Append("所有树均为有根树。这些树的 **Sackin 指数**平均值为 **");
                        markdownSourceBuilder.Append(averageSackinIndex.ToString(averageSackinIndex.GetDigits()));
                        markdownSourceBuilder.Append("**（89% 最高密度区间：");
                        markdownSourceBuilder.Append(sackinIndexHDI[0].ToString(sackinIndexHDI[0].GetDigits()));
                        markdownSourceBuilder.Append(" &#8212; ");
                        markdownSourceBuilder.Append(sackinIndexHDI[1].ToString(sackinIndexHDI[1].GetDigits()));
                        markdownSourceBuilder.AppendLine("）。[**图 " + figNum.ToString() + "**](#fig" + figNum.ToString() + ") 展示了这些树中 Sackin 指数值的分布。");
                        markdownSourceBuilder.AppendLine();

                        markdownSourceBuilder.Append("<p align=\"center\"><a name=\"fig" + figNum.ToString() + "\" ></a><img src=\"");

                        markdownSourceBuilder.Append(GetSVGBase64(sackinIndexDistribution));

                        markdownSourceBuilder.AppendLine("\"></p>");
                        markdownSourceBuilder.AppendLine();

                        markdownSourceBuilder.Append("**图 " + figNum.ToString() + ". Sackin 指数值分布。** 直方图展示了这些树中 Sackin 指数值的分布。");

                        if (sackinIndexOverflowCount > 0 && sackinIndexUnderflowCount > 0)
                        {
                            markdownSourceBuilder.Append(" ");
                            markdownSourceBuilder.Append(sackinIndexUnderflowCount.ToString());
                            markdownSourceBuilder.Append(" 个小于 ");
                            markdownSourceBuilder.Append(sackinIndexUnderflow.ToString(sackinIndexUnderflow.GetDigits()));
                            markdownSourceBuilder.Append(" 的值显示在下溢区间；");
                            markdownSourceBuilder.Append(sackinIndexOverflowCount.ToString());
                            markdownSourceBuilder.Append(" 个大于 ");
                            markdownSourceBuilder.Append(sackinIndexOverflow.ToString(sackinIndexOverflow.GetDigits()));
                            markdownSourceBuilder.Append(" 的值显示在溢出区间。");
                        }
                        else if (sackinIndexOverflowCount > 0)
                        {
                            markdownSourceBuilder.Append(" ");
                            markdownSourceBuilder.Append(sackinIndexOverflowCount.ToString());
                            markdownSourceBuilder.Append(" 个大于 ");
                            markdownSourceBuilder.Append(sackinIndexOverflow.ToString(sackinIndexOverflow.GetDigits()));
                            markdownSourceBuilder.Append(" 的值显示在溢出区间。");
                        }
                        else if (sackinIndexUnderflowCount > 0)
                        {
                            markdownSourceBuilder.Append(" ");
                            markdownSourceBuilder.Append(sackinIndexUnderflowCount.ToString());
                            markdownSourceBuilder.Append(" 个小于 ");
                            markdownSourceBuilder.Append(sackinIndexUnderflow.ToString(sackinIndexUnderflow.GetDigits()));
                            markdownSourceBuilder.Append(" 的值显示在下溢区间。");
                        }

                        markdownSourceBuilder.AppendLine(" 上方的箱线图表示枝长的中位数、四分位距和 89% 最高密度区间（HDI）。");

                        markdownSourceBuilder.AppendLine();

                        figNum++;


                        if (areBinary)
                        {
                            markdownSourceBuilder.Append("所有树均为完全二叉分歧树。这些树的 **Colless 指数**平均值为 **");
                            markdownSourceBuilder.Append(averageCollessIndex.ToString(averageCollessIndex.GetDigits()));
                            markdownSourceBuilder.Append("**（89% 最高密度区间：");
                            markdownSourceBuilder.Append(collessIndexHDI[0].ToString(collessIndexHDI[0].GetDigits()));
                            markdownSourceBuilder.Append(" &#8212; ");
                            markdownSourceBuilder.Append(collessIndexHDI[1].ToString(collessIndexHDI[1].GetDigits()));
                            markdownSourceBuilder.AppendLine("）。[**图 " + figNum.ToString() + "**](#fig" + figNum.ToString() + ") 展示了这些树中 Colless 指数值的分布。");
                            markdownSourceBuilder.AppendLine();

                            markdownSourceBuilder.Append("<p align=\"center\"><a name=\"fig" + figNum.ToString() + "\" ></a><img src=\"");

                            markdownSourceBuilder.Append(GetSVGBase64(collessIndexDistribution));

                            markdownSourceBuilder.AppendLine("\"></p>");
                            markdownSourceBuilder.AppendLine();

                            markdownSourceBuilder.Append("**图 " + figNum.ToString() + ". Colless 指数值分布。** 直方图展示了这些树中 Colless 指数值的分布。");

                            if (collessIndexOverflowCount > 0 && collessIndexUnderflowCount > 0)
                            {
                                markdownSourceBuilder.Append(" ");
                                markdownSourceBuilder.Append(collessIndexUnderflowCount.ToString());
                                markdownSourceBuilder.Append(" 个小于 ");
                                markdownSourceBuilder.Append(collessIndexUnderflow.ToString(collessIndexUnderflow.GetDigits()));
                                markdownSourceBuilder.Append(" 的值显示在下溢区间；");
                                markdownSourceBuilder.Append(collessIndexOverflowCount.ToString());
                                markdownSourceBuilder.Append(" 个大于 ");
                                markdownSourceBuilder.Append(collessIndexOverflow.ToString(collessIndexOverflow.GetDigits()));
                                markdownSourceBuilder.Append(" 的值显示在溢出区间。");
                            }
                            else if (collessIndexOverflowCount > 0)
                            {
                                markdownSourceBuilder.Append(" ");
                                markdownSourceBuilder.Append(collessIndexOverflowCount.ToString());
                                markdownSourceBuilder.Append(" 个大于 ");
                                markdownSourceBuilder.Append(collessIndexOverflow.ToString(collessIndexOverflow.GetDigits()));
                                markdownSourceBuilder.Append(" 的值显示在溢出区间。");
                            }
                            else if (collessIndexUnderflowCount > 0)
                            {
                                markdownSourceBuilder.Append(" ");
                                markdownSourceBuilder.Append(collessIndexUnderflowCount.ToString());
                                markdownSourceBuilder.Append(" 个小于 ");
                                markdownSourceBuilder.Append(collessIndexUnderflow.ToString(collessIndexUnderflow.GetDigits()));
                                markdownSourceBuilder.Append(" 的值显示在下溢区间。");
                            }

                            markdownSourceBuilder.AppendLine(" 上方的箱线图表示枝长的中位数、四分位距和 89% 最高密度区间（HDI）。");

                            markdownSourceBuilder.AppendLine();

                            figNum++;
                        }
                        else
                        {
                            markdownSourceBuilder.AppendLine("并非所有树均为完全二叉分歧树。");
                            markdownSourceBuilder.AppendLine();
                        }

                    }
                    else
                    {
                        markdownSourceBuilder.AppendLine("并非所有树均为有根树。");
                        markdownSourceBuilder.AppendLine();
                    }


                    markdownSourceBuilder.Append("这些树的 **Cherry（樱桃）数**平均值为 **");
                    markdownSourceBuilder.Append(averageNumberOfCherries.ToString(averageNumberOfCherries.GetDigits()));
                    markdownSourceBuilder.Append("**（89% 最高密度区间：");
                    markdownSourceBuilder.Append(numberOfCherriesHDI[0].ToString(numberOfCherriesHDI[0].GetDigits()));
                    markdownSourceBuilder.Append(" &#8212; ");
                    markdownSourceBuilder.Append(numberOfCherriesHDI[1].ToString(numberOfCherriesHDI[1].GetDigits()));
                    markdownSourceBuilder.AppendLine("）。[**图 " + figNum.ToString() + "**](#fig" + figNum.ToString() + ") 展示了这些树中 Cherry（樱桃）数的分布。");
                    markdownSourceBuilder.AppendLine();

                    markdownSourceBuilder.Append("<p align=\"center\"><a name=\"fig" + figNum.ToString() + "\" ></a><img src=\"");

                    markdownSourceBuilder.Append(GetSVGBase64(numberOfCherriesDistribution));

                    markdownSourceBuilder.AppendLine("\"></p>");
                    markdownSourceBuilder.AppendLine();

                    markdownSourceBuilder.Append("**图 " + figNum.ToString() + ". Cherry（樱桃）数分布。** 直方图展示了这些树中 Cherry（樱桃）数的分布。");

                    if (numberOfCherriesOverflowCount > 0 && numberOfCherriesUnderflowCount > 0)
                    {
                        markdownSourceBuilder.Append(" ");
                        markdownSourceBuilder.Append(numberOfCherriesUnderflowCount.ToString());
                        markdownSourceBuilder.Append(" 个小于 ");
                        markdownSourceBuilder.Append(numberOfCherriesUnderflow.ToString(numberOfCherriesUnderflow.GetDigits()));
                        markdownSourceBuilder.Append(" 的值显示在下溢区间；");
                        markdownSourceBuilder.Append(numberOfCherriesOverflowCount.ToString());
                        markdownSourceBuilder.Append(" 个大于 ");
                        markdownSourceBuilder.Append(numberOfCherriesOverflow.ToString(numberOfCherriesOverflow.GetDigits()));
                        markdownSourceBuilder.Append(" 的值显示在溢出区间。");
                    }
                    else if (numberOfCherriesOverflowCount > 0)
                    {
                        markdownSourceBuilder.Append(" ");
                        markdownSourceBuilder.Append(numberOfCherriesOverflowCount.ToString());
                        markdownSourceBuilder.Append(" 个大于 ");
                        markdownSourceBuilder.Append(numberOfCherriesOverflow.ToString(numberOfCherriesOverflow.GetDigits()));
                        markdownSourceBuilder.Append(" 的值显示在溢出区间。");
                    }
                    else if (numberOfCherriesUnderflowCount > 0)
                    {
                        markdownSourceBuilder.Append(" ");
                        markdownSourceBuilder.Append(numberOfCherriesUnderflowCount.ToString());
                        markdownSourceBuilder.Append(" 个小于 ");
                        markdownSourceBuilder.Append(numberOfCherriesUnderflow.ToString(numberOfCherriesUnderflow.GetDigits()));
                        markdownSourceBuilder.Append(" 的值显示在下溢区间。");
                    }

                    markdownSourceBuilder.AppendLine(" 上方的箱线图表示枝长的中位数、四分位距和 89% 最高密度区间（HDI）。");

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
