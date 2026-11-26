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
using PhyloTree.Formats;
using TreeViewer;

namespace OpenNexus
{
    /// <summary>
    /// 此模块为 NEXUS 树文件格式提供支持。它会打开 NEXUS 格式的文件，读取 `Trees` 块中的树和 `TreeViewer` 块中的模块信息；即使打开超大文件也很安全。
    /// 
    /// 为避免内存溢出，此模块不会一次将文件中的所有树读入内存，而是按所选加载文件模块的请求逐棵读取。
    /// 
    /// NEXUS 文件中 `Trees` 块内的树将按 NWKA 树解析（有关此格式的更多信息，请参阅[此链接](https://github.com/arklumpus/TreeNode/blob/master/NWKA.md)）。
    /// 
    /// 此模块能够读取 NEXUS 文件中与树一同保存在 `TreeViewer` 块内的 TreeViewer 模块信息，从而重现保存时的树图。
    /// </summary>

    public static class MyModule
    {
        public const string Name = "NEXUS";
        public const string HelpText = "打开 NEXUS 格式文件，读取“Trees”块中的树和“TreeViewer”块中的模块信息。\n即使打开超大文件也很安全。";
        public const string Author = "Giorgio Bianchini";
        public static Version Version = new Version("1.0.0");
        public const string Id = "31fdfc2f-1921-432e-bb47-51362dd4fabb";
        public const ModuleTypes ModuleType = ModuleTypes.FileType;

        public static string[] Extensions { get; } = { "NEXUS 文件", "nex" };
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

                sb.Append((char)c);
                for (int i = 0; i < 5; i++)
                {
                    c = sr.Read();
                    if (c >= 0)
                    {
                        sb.Append((char)c);
                    }
                }

                return sb.ToString().Equals("#NEXUS", StringComparison.OrdinalIgnoreCase) ? 0.5 : 0;
            }
        }

        public static IEnumerable<TreeNode> OpenFile(string fileName, List<(string, Dictionary<string, object>)> moduleSuggestions, Action<double> progressAction, Func<RSAParameters?, bool> askForCodePermission)
        {
            using (StreamReader sr = new StreamReader(fileName))
            {
                string line = sr.ReadLine();

                List<Attachment> attachments = new List<Attachment>();
                string serializedModules = null;

                while (!sr.EndOfStream)
                {
                    while (!sr.EndOfStream && !line.Trim().Equals("begin treeviewer;", StringComparison.OrdinalIgnoreCase) && !line.Trim().Equals("begin attachment;", StringComparison.OrdinalIgnoreCase))
                    {
                        line = sr.ReadLine();
                    }

                    if (!sr.EndOfStream && line.Trim().Equals("begin treeviewer;", StringComparison.OrdinalIgnoreCase))
                    {
                        line = "";
                        string lengthLine = sr.ReadLine();
                        lengthLine = lengthLine.Replace("Length:", "", StringComparison.OrdinalIgnoreCase).Replace(";", "").Trim();
                        int length = int.Parse(lengthLine);
                        StringBuilder sb = new StringBuilder(length);

                        int read = 0;
                        char[] buffer = new char[1024];

                        while (read < length)
                        {
                            int currRead = sr.Read(buffer, 0, Math.Min(buffer.Length, length - read));
                            read += currRead;
                            sb.Append(buffer, 0, currRead);
                        }

                        serializedModules = sb.ToString();
                    }
                    else if (!sr.EndOfStream && line.Trim().Equals("begin attachment;", StringComparison.OrdinalIgnoreCase))
                    {
                        line = "";
                        string nameLine = sr.ReadLine();
                        nameLine = nameLine.Replace("Name:", "", StringComparison.OrdinalIgnoreCase).Replace(";", "").Trim();

                        string flagLine = sr.ReadLine();
                        flagLine = flagLine.Replace("Flags:", "", StringComparison.OrdinalIgnoreCase).Replace(";", "").Trim().Replace(" ", "");

                        bool storeInMemory = flagLine[0] == '1';
                        bool cacheResults = flagLine[1] == '1';

                        string lengthLine = sr.ReadLine();
                        lengthLine = lengthLine.Replace("Length:", "", StringComparison.OrdinalIgnoreCase).Replace(";", "").Trim();
                        int length = int.Parse(lengthLine);

                        int characterLength = 4 * ((length + 3 - 1) / 3);

                        if (storeInMemory)
                        {
                            int readChars = 0;
                            char[] buffer = new char[characterLength];

                            while (readChars < characterLength)
                            {
                                readChars += sr.ReadBlock(buffer, readChars, characterLength - readChars);
                            }

                            byte[] bytes = Convert.FromBase64CharArray(buffer, 0, characterLength);

                            Stream ms = new MemoryStream(bytes);

                            Attachment att = new Attachment(nameLine, cacheResults, storeInMemory, ref ms);

                            attachments.Add(att);
                        }
                        else
                        {
                            string tempFileName = Path.GetTempFileName();

                            using (FileStream fs = new FileStream(tempFileName, FileMode.Create))
                            {
                                int readChars = 0;
                                char[] buffer = new char[8193];
                                int bufferShift = 0;

                                while (readChars < characterLength)
                                {
                                    int read = sr.ReadBlock(buffer, readChars + bufferShift, Math.Min(8193 - bufferShift, characterLength - readChars)) + bufferShift;

                                    if (read == 8193)
                                    {
                                        byte[] bufferBytes = Convert.FromBase64CharArray(buffer, 0, 8193);
                                        fs.Write(bufferBytes, 0, bufferBytes.Length);
                                        readChars += read;
                                        bufferShift = 0;
                                    }
                                    else
                                    {
                                        if (read % 3 == 0)
                                        {
                                            byte[] bufferBytes = Convert.FromBase64CharArray(buffer, 0, read);
                                            fs.Write(bufferBytes, 0, bufferBytes.Length);
                                            readChars += read;
                                            bufferShift = 0;
                                        }
                                        else
                                        {
                                            byte[] bufferBytes = Convert.FromBase64CharArray(buffer, 0, (read / 3) * 3);
                                            fs.Write(bufferBytes, 0, bufferBytes.Length);

                                            char[] tempBuffer = new char[read - (read / 3) * 3];

                                            for (int i = 0; i < tempBuffer.Length; i++)
                                            {
                                                tempBuffer[i] = buffer[(read / 3) * 3 + i];
                                            }

                                            for (int i = 0; i < tempBuffer.Length; i++)
                                            {
                                                buffer[i] = tempBuffer[i];
                                            }

                                            bufferShift += tempBuffer.Length;
                                            readChars += (read / 3) * 3;
                                        }
                                    }
                                }
                            }

                            Attachment att = new Attachment(nameLine, cacheResults, storeInMemory, tempFileName, true);
                            attachments.Add(att);
                        }
                    }
                }
                
                if (serializedModules != null)
                {
                    List<List<(string, Dictionary<string, object>)>> modules = ModuleUtils.DeserializeModules(serializedModules, attachments, askForCodePermission);
                    if (modules[0].Count > 0)
                    {
                        moduleSuggestions[0] = modules[0][0];
                    }

                    if (modules[2].Count > 0)
                    {
                        moduleSuggestions[1] = modules[2][0];
                    }

                    for (int i = 0; i < modules[1].Count; i++)
                    {
                        moduleSuggestions.Add(modules[1][i]);
                    }

                    for (int i = 0; i < modules[3].Count; i++)
                    {
                        moduleSuggestions.Add(modules[3][i]);
                    }
                }

                if (attachments.Count > 0)
                {
                    foreach (Attachment att in attachments)
                    {
                        moduleSuggestions.Add(("@Attachment", new Dictionary<string, object>() { { "Attachment", att } }));
                    }
                }
            }

            return NEXUS.ParseTrees(fileName, progressAction);
        }
    }
}
