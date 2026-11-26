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
using System.IO;
using System.Security.Cryptography;
using System.Text;
using PhyloTree;
using PhyloTree.Extensions;
using PhyloTree.Formats;
using TreeViewer;

namespace OpenNewick
{
    /// <summary>
    /// 此模块用于读取 Newick（带属性）格式的文件（有关此格式的更多信息，请参阅[此链接](https://github.com/arklumpus/TreeNode/blob/master/NWKA.md)）。
    /// 
    /// 为避免内存溢出，此模块不会一次性将文件中的所有树读入内存，而是在所选的“加载文件”模块请求时逐棵读取。
    /// </summary>

    public static class MyModule
    {
        public const string Name = "Newick";
        public const string HelpText = "打开包含一棵或多棵树的 Newick（含属性）格式文件。\n即使打开超大文件也很安全。";
        public const string Author = "Giorgio Bianchini";
        public static Version Version = new Version("1.0.1");
        public const string Id = "79dfb9b2-ff10-4ed9-aa74-f7b3ae93c3d2";
        public const ModuleTypes ModuleType = ModuleTypes.FileType;

        public static string[] Extensions { get; } = { "Newick 文件", "tree", "tre", "nwk", "nwka", "treefile" };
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

                return ((char)c == '(') ? 0.01 : 0;
            }
        }

        public static IEnumerable<TreeNode> OpenFile(string fileName, List<(string, Dictionary<string, object>)> moduleSuggestions, Action<double> progressAction, Func<RSAParameters?, bool> askForCodePermission)
        {
            bool escaping = false;
            bool escaped;
            bool openQuotes = false;
            bool openApostrophe = false;
            bool eof = false;

            using (StreamReader sr = new StreamReader(fileName))
            {
                double length = sr.BaseStream.Length;

                while (!eof)
                {
                    StringBuilder sb = new StringBuilder();

                    char c = sr.NextToken(ref escaping, out escaped, ref openQuotes, ref openApostrophe, out eof);

                    while (!eof && !(c == ';' && !escaped && !openQuotes && !openApostrophe))
                    {
                        sb.Append((char)c);
                        c = sr.NextToken(ref escaping, out escaping, ref openQuotes, ref openApostrophe, out eof);
                    }

                    if (sb.Length > 0)
                    {
                        string treeText = sb.ToString();
                        if (!string.IsNullOrWhiteSpace(treeText))
                        {
                            yield return NWKA.ParseTree(treeText);
                            double progress = Math.Max(0, Math.Min(1, sr.BaseStream.Position / length));
                            progressAction?.Invoke(progress);
                        }
                    }
                }
            }
        }
    }
}
