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
using System.Security.Cryptography;
using PhyloTree;
using PhyloTree.Formats;
using TreeViewer;
using System.IO;
using System.Text;

namespace a89f05f57dc574cc4bace84e52c201769
{
    /// <summary>
    /// 此模块用于读取 [RevBayes](https://revbayes.github.io/) 生成的树追踪文件。这些文件由一行表头和后续多行数据组成：
    /// 表头包含以制表符分隔的列标题，后续每行包含一棵树（位于最后一列）及有关该树的信息
    /// （例如迭代次数、似然、先验和后验）。解析每棵树时，这些信息会作为属性保留在根节点上。
    /// 
    /// 为避免内存溢出，此模块不会一次将文件中的所有树读入内存，而是根据所选加载文件模块的请求，
    /// 每次只读取一棵树。
    /// </summary>

    public static class MyModule
    {
        public const string Name = "RevBayes 追踪文件";
        public const string HelpText = "打开由 RevBayes 生成的树追踪文件。\n即使打开超大文件也很安全。";
        public const string Author = "Giorgio Bianchini";
        public static Version Version = new Version("1.0.0");
        public const ModuleTypes ModuleType = ModuleTypes.FileType;

        public const string Id = "89f05f57-dc57-4cc4-bace-84e52c201769";

        public static string[] Extensions { get; } = { "RevBayes 树追踪文件", "trees" };

        public static double IsSupported(string fileName)
        {
            using (StreamReader sr = new StreamReader(fileName))
            {
                StringBuilder sb = new StringBuilder();

                int c = sr.Read();

                while (c >= 0 && char.IsWhiteSpace((char)c))
                {
                    c = sr.Read();
                }

                while (c >= 0 && !char.IsWhiteSpace((char)c))
                {
                    sb.Append((char)c);
                    c = sr.Read();
                }

                if (sb.ToString() == "Iteration")
                {
                    sr.ReadLine();

                    string secondLine = sr.ReadLine();
                    string[] splitLine = secondLine.Split('\t');

                    if (splitLine[splitLine.Length - 1].StartsWith("(") && splitLine[splitLine.Length - 1].EndsWith(";"))
                    {
                        return 0.5;
                    }
                    else
                    {
                        return 0;
                    }
                }
                else
                {
                    return 0;
                }
            }
        }

        public static IEnumerable<TreeNode> OpenFile(string fileName, List<(string, Dictionary<string, object>)> moduleSuggestions, Action<double> progressAction, Func<RSAParameters?, bool> askForCodePermission)
        {
            using (StreamReader sr = new StreamReader(fileName))
            {
                double length = sr.BaseStream.Length;

                string headerLine = sr.ReadLine();

                string[] headers = headerLine.Split('\t');

                string line = sr.ReadLine();

                while (!string.IsNullOrEmpty(line))
                {
                    string[] splitLine = line.Split('\t');

                    TreeNode tree = NWKA.ParseTree(splitLine[splitLine.Length - 1]);

                    for (int i = 0; i < headers.Length - 1; i++)
                    {
                        if (double.TryParse(splitLine[i], System.Globalization.CultureInfo.InvariantCulture, out double doubleValue))
                        {
                            tree.Attributes[headers[i]] = doubleValue;
                        }
                        else
                        {
                            tree.Attributes[headers[i]] = splitLine[i];
                        }
                    }

                    yield return tree;

                    double progress = Math.Max(0, Math.Min(1, sr.BaseStream.Position / length));
                    progressAction?.Invoke(progress);
                    line = sr.ReadLine();
                }
            }
        }
    }
}
