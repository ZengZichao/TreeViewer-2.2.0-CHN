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
using VectSharp;

namespace TreeViewer.Stats
{
    internal class BranchLengthDistribution
    {
        public static Page GetPlot(List<double> branchLengths, string tag)
        {
            return Histogram.GetPlot(branchLengths, "枝长", "枝长分布", tag);
        }
    }

    internal class LeafDepthDistribution
    {
        public static Page GetPlot(List<double> leafDepths, string tag)
        {
            return Histogram.GetPlot(leafDepths, "叶深度", "叶深度分布", tag);
        }
    }

    internal class LeafHeightDistribution
    {
        public static Page GetPlot(List<double> leafHeights, string tag)
        {
            return Histogram.GetPlot(leafHeights, "叶高度", "叶高度分布", tag);
        }
    }

    internal static class SackinDistribution
    {
        public static Page GetPlot(double[] yuleSamples, double[] pdaSamples, double sackinYule, double sackinPDA, double sackinYuleP, double sackinPDAP, string tag)
        {
            return Distribution.GetPlot(yuleSamples, pdaSamples, sackinYule, sackinPDA, sackinYuleP, sackinPDAP, "密度（YHK 模型）", "密度（PDA 模型）", "归一化 Sackin 指数", "Sackin 指数分布", "S", tag, out _);
        }

        public static Page GetPlot(List<double> sackinIndices, string tag)
        {
            return Histogram.GetPlot(sackinIndices, "Sackin 指数", "Sackin 指数分布", tag);
        }

        public static Page GetPlotTwoTailed(double[] yuleSamples, double[] pdaSamples, double minValue, double maxValue, double sackinYule, double sackinPDA, double sackinYuleP, double sackinPDAP, string tag)
        {
            return Distribution.GetPlotTwoTailed(yuleSamples, pdaSamples, minValue, maxValue, sackinYule, sackinPDA, sackinYuleP, sackinPDAP, "密度（YHK 模型）", "密度（PDA 模型）", "归一化 Sackin 指数差值", "Sackin 指数差值分布", "ΔS", tag, out _);
        }
    }

    internal static class CollessDistribution
    {
        public static Page GetPlot(double[] yuleSamples, double[] pdaSamples, double collessYule, double collessPDA, double collessYuleP, double collessPDAP, string tag)
        {
            return Distribution.GetPlot(yuleSamples, pdaSamples, collessYule, collessPDA, collessYuleP, collessPDAP, "密度（YHK 模型）", "密度（PDA 模型）", "归一化 Colless 指数", "Colless 指数分布", "C", tag, out _);
        }

        public static Page GetPlot(List<double> collessIndices, string tag)
        {
            return Histogram.GetPlot(collessIndices, "Colless 指数", "Colless 指数分布", tag);
        }

        public static Page GetPlotTwoTailed(double[] yuleSamples, double[] pdaSamples, double minValue, double maxValue, double collessYule, double collessPDA, double collessYuleP, double collessPDAP, string tag)
        {
            return Distribution.GetPlotTwoTailed(yuleSamples, pdaSamples, minValue, maxValue, collessYule, collessPDA, collessYuleP, collessPDAP, "密度（YHK 模型）", "密度（PDA 模型）", "归一化 Colless 指数差值", "Colless 指数差值分布", "ΔC", tag, out _);
        }
    }

    internal static class NumberOfCherriesDistribution
    {
        public static Page GetPlot(double[] yuleSamples, double[] pdaSamples, double cherryYule, double cherryPDA, double cherryYuleP, double cherryPDAP, string tag)
        {
            return Distribution.GetPlotWithStandardNormal(yuleSamples, pdaSamples, cherryYule, cherryPDA, cherryYuleP, cherryPDAP, "密度（YHK 模型）", "密度（PDA 模型）", "密度（极限分布）", "归一化 Cherry（樱桃）数", "Cherry（樱桃）数分布", "K", tag, out _);
        }

        public static Page GetPlot(List<double> numberOfCherries, string tag)
        {
            return Histogram.GetPlot(numberOfCherries, "Cherry（樱桃）数", "Cherry（樱桃）数分布", tag);
        }

        public static Page GetPlotTwoTailed(double[] yuleSamples, double[] pdaSamples, double minValue, double maxValue, double cherryYule, double cherryPDA, double cherryYuleP, double cherryPDAP, string tag)
        {
            return Distribution.GetPlotWithStandardNormalTwoTailed(yuleSamples, pdaSamples, minValue, maxValue, cherryYule, cherryPDA, cherryYuleP, cherryPDAP, "密度（YHK 模型）", "密度（PDA 模型）", "密度（极限分布）", "归一化 Cherry 指数差值", "Cherry 指数差值分布", "ΔK", tag, out _);
        }
    }

    internal static class RobinsonFouldsDistancePoints
    {
        public static Page GetPlot(double[,] distMat, double[,] points, bool weighted, string tag)
        {
            if (weighted)
            {
                return Points.GetPlot(distMat, points, "加权 RF（wRF）距离分量 1", "加权 RF（wRF）距离分量 2", "树空间", tag, out _, out _);
            }
            else
            {
                return Points.GetPlot(distMat, points, "RF 距离分量 1", "RF 距离分量 2", "树空间", tag, out _, out _);
            }
        }
    }

    internal static class SplitLengthDifferences
    {
        public static Page GetPlot(List<double> splitLengthDiffs, string tag)
        {
            return Histogram.GetPlot(splitLengthDiffs, "分裂长度差值", "分裂长度差值分布", tag);
        }
    }
}
