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
    /// 此模块添加对 NCBI ASN.1 格式的支持（此格式中树对象的形式定义见[此链接](https://www.ncbi.nlm.nih.gov/IEB/ToolBox/CPP_DOC/asn_spec/biotree.asn.html)，
    /// 有关此格式及具有特殊含义的特征名称的更多信息见[此链接](https://www.ncbi.nlm.nih.gov/tools/treeviewer/biotreecontainer/)，
    /// 有关 NCBI 中 ASN.1 标准的更多信息见[此链接](https://www.ncbi.nlm.nih.gov/IEB/ToolBox/SDKDOCS/ASNLIB.HTML)）。
    /// 
    /// 此格式的树可从 BLAST 搜索结果等输出中下载，与下载 Newick 格式的树相比，
    /// 其中还包含序列名称之外的有关序列的更多信息。
    /// </summary>
    public static class MyModule
    {
        public const string Name = "NCBI ASN.1";
        public const string HelpText = "打开包含 NCBI ASN.1 文本或二进制格式树的文件。";
        public const string Author = "Giorgio Bianchini";
        public static Version Version = new Version("1.0.0");
        public const string Id = "27d3b548-0bfe-4c8d-99f6-e8111a20f019";
        public const ModuleTypes ModuleType = ModuleTypes.FileType;

        public static string[] Extensions { get; } = { "NCBI ASN.1 文件", "asn", "asnb" };
        public static double IsSupported(string fileName)
        {
            using FileStream fileStream = File.OpenRead(fileName);

            using BinaryReader reader = new BinaryReader(fileStream);

            byte[] header = reader.ReadBytes(4);

            if (header[0] == 0x30 && header[1] == 0x80 && header[3] == 0x80)
            {
                return 0.8;
            }

            fileStream.Seek(0, SeekOrigin.Begin);

            using (StreamReader sr = new StreamReader(fileStream))
            {
                StringBuilder sb = new StringBuilder();

                int c = sr.Read();

                while (c >= 0 && char.IsWhiteSpace((char)c))
                {
                    c = sr.Read();
                }

                for (int i = 0; i < 16; i++)
                {
                    sb.Append((char)c);
                    c = sr.Read();
                }

                if (sb.ToString() == "BioTreeContainer")
                {
                    return 0.8;
                }
            }

            return 0;
        }

        public static IEnumerable<TreeNode> OpenFile(string fileName, List<(string, Dictionary<string, object>)> moduleSuggestions, Action<double> progressAction, Func<RSAParameters?, bool> askForCodePermission)
        {
            byte[] header;

            using (FileStream fileStream = File.OpenRead(fileName))
            {
                using (BinaryReader reader = new BinaryReader(fileStream))
                {
                    header = reader.ReadBytes(4);
                }
            }

            if (header[0] == 0x30 && header[1] == 0x80 && header[3] == 0x80)
            {
                yield return NcbiAsnBer.ParseAllTrees(fileName)[0];
            }
            else
            {
                yield return NcbiAsnText.ParseAllTrees(fileName)[0];
            }
        }
    }
}