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
using System.IO;
using PhyloTree.Formats;
using System.Text;

namespace SetUpAgeDistributions
{
    /// <summary>
    /// 此模块用于设置节点的年龄分布，随后可通过“绘制年龄分布”绘图动作模块（ID `5dbe1f3c-dbea-49b3-8f04-f319aefca534`）绘制。
    /// 
    /// 使用此模块时，应添加一个树文件作为附件，其中可包含定年树后验分布的样本。此模块将使用文件中的所有树计算年龄分布。树文件可采用 NEXUS、Newick、带属性的 Newick、NCBI ASN.1 或 Binary 格式。
    /// </summary>


    public static class MyModule
    {
        public const string Name = "设置年龄分布（附件）";
        public const string HelpText = "根据附件中包含的树计算节点年龄分布。";
        public const string Author = "Giorgio Bianchini";
        public static Version Version = new Version("1.2.0");
        public const string Id = "5d721496-f2fa-48de-ad0d-90ef5d8086aa";
        public const ModuleTypes ModuleType = ModuleTypes.FurtherTransformation;

        public static bool Repeatable { get; } = true;

        private static string Icon16Base64 = "iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAYAAAAf8/9hAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsEAAA7BAbiRa+0AAAC/SURBVDhPnZHBEoIwDESDXwZXL/5L7wx2vPdfvHDFP9NsTJwYaEHfDBMK3aW7dOQ4j/crj+m9ojzfLlg3Oek0TAwmNWwSDSK7JhIhHL3GZqSOxU+9/4ufDPgEX6WDwxEgTinFfVlKRLYtdwXZvXgopWDvgPXeX5DigviBFzajQdYJqmLAz3vM2rEFL+YLAsmPCPwO5eeqQUWM+0U7EFod+GObeEWzRMvsvrjw5XtqG1hRiojZDNE+HOnAWImJiF5HAlwXqgmmugAAAABJRU5ErkJggg==";
        private static string Icon24Base64 = "iVBORw0KGgoAAAANSUhEUgAAABgAAAAYCAYAAADgdz34AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsEAAA7BAbiRa+0AAAElSURBVEhLtZRBEoIwDEVBz+I5hK0b116DvQMd95zDrQvdwrj2Bh4G82vqQGkhYeTNZNK0w0+bhqZJhMP5VpEryczjcsR4EVv2A3riINvtT+n7eW05VrFh7+PEHSUnVTNKMCG0KMmgRF5pQqjLZS9ZIBzjTvaaaoKUxDser0Lskv/G+iVibxEmUv14oz95JklUvCgK/ztT13UVfCoiFy8Rz0m0pTijcUNmYpds2DvE4phjn2M+eALQK5VKvA+td9EEcwjEbZkWJZCKkxl1Al+8FwPbOTSHJrHj77QQiOFjMuwwFI+6T/xUQIxcaOcutkl8NG+RX3Nf3NYcC4sIHR9AHGtkwXqrXlPe6Q+O7c5jF6pJgOM3LolEHKjalMvgWhLMtGKSfAACabeWbAz4GwAAAABJRU5ErkJggg==";
        private static string Icon32Base64 = "iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsEAAA7BAbiRa+0AAAH/SURBVFhHrZc9TgMxEIUTuECuQIFElyzdViQtBdRUhCtsjyCiX45A0tGCBG0imjSIQE1BS8kNwnvOeOVkf/yz/qRhbK/lNx6PHdHtWDi9frqFu4FNXu/O2Y7KnvgmKK68BBOVxgAqBKMHYcuA3r1J1CBqA7CIRAtiX/wWsnjV7k2GhycX3e+3x4X0gygF4CiuaR1EcQ09het4gb37XFcVQCTxLRCE9Y0hXYivpR0NLZ5l2RAuhyXsCytYlue5OjaXh8gHvpZa/AFuzjaYwEbiyRzf1THFPILiqRbxMWyKnV5xTINvPbh7GL+PinNqGYSTuAnmfdAXR8AFJH06Ta54iwvPsKT0DvBO826jyQKyUSuO/iBN0yNYb7lc/nKOCcbpxpVFKIvaMtEkzj6rnUW4kv4uaoO1t0AvXoNNXPeZySn7GB/AK9Cm+BlsZbuGVVlwFVc1oD1g9WsuYXwbssYAKrLgJU5knPzxz868hS0DRGfBFGcKXcX1+GfVvOId8IVBcAeO4rVBBgdA2oqTNhloLU6CAoglTrwDaBBnYfLhcRb3hiKwtSxeQoJQQTbNM/HKgCzYx46ONyNlZI7zzl3eAZMD2NemWcZXnPgG8APrb5rbhIgT3wBmsGT3bEPFSZtbwJ9bHgczwh+WoGoPfQdY7fxFY03wWGYQD/jnpNP5Bww3Xkwlyy0eAAAAAElFTkSuQmCC";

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
                ( "StateData", "InstanceStateData:" ),

                ( "数据源", "Group:5" ),

                /// <param name="附件：">
                /// 此参数指定读取年龄分布所用的附件，其内容可以是树文件或表格。
                /// </param>
                ( "附件：", "Attachment:" ),

                /// <param name="格式：">
                /// 此参数指定附件包含的是用于确定年龄分布的树列表（如后验样本），还是包含各节点年龄估计值的表格（如 MCMCTree 分析的输出文件）。
                /// 
                /// 若文件包含树列表，则应为采用 NEXUS、Newick、带属性的 Newick、NCBI ASN.1 或 Binary 格式的树文件。
                /// 
                /// 若文件包含表格，则应为制表符分隔的表格，第一行为参数名称，随后为数据行。参数名称决定年龄估计值应用到哪些节点。按照 MCMCTree 输出文件的语法，年龄估计值的参数名称应采用 `t_nX` 形式，其中 `X` 是标识每列对应节点的数字。不符合此约定的列标题（如 `Gen`、`lnL` 等）将被忽略。
                /// </param>
                ( "格式：", "ComboBox:0[\"树列表\",\"表格\"]" ),

                /// <param name="节点序号：">
                /// 若附件包含表格，此参数确定如何建立列标题与节点序号的对应关系。
                /// 
                /// 若选择“自动推断”，则根据树拓扑自动确定节点序号。请注意，如果使用其他“进一步变换”模块（如对节点排序或修剪）改变了树拓扑，节点序号也会改变；其他选项对拓扑变化的适应性更强。
                /// 
                /// 若选择“使用属性”，则使用指定属性的值确定节点序号。
                /// 
                /// 若选择“从 MCMCTree 输出文件加载”，则应提供包含 MCMCTree 输出文件（`out.txt`）的附件，模块将使用其中的树确定节点序号。
                /// </param>
                ( "节点序号：", "ComboBox:0[\"自动推断\",\"使用属性\",\"从 MCMCTree 输出文件加载\"]"),

                /// <param name="序号属性：">
                /// 此参数确定用于确定节点序号的属性。
                /// </param>
                ( "序号属性：", "AttributeSelector:Name" ),
                
                /// <param name="MCMCTree 输出文件：">
                /// 此参数指定包含用于确定节点序号的 MCMCTree 输出文件（`out.txt`）的附件。
                /// </param>
                ( "MCMCTree 输出文件：", "Attachment:" ),
                
                /// <param name="年龄类型：">
                /// 若附件包含树列表，此参数确定计算哪种年龄。
                /// 
                /// 若值为“自根节点起”，则每个节点的年龄对应于该节点到树根的距离 $d$（即枝长之和）；此时根节点的年龄为 `0`。
                /// 
                /// 若值为“至树梢止”，则先计算从根节点到最远树梢的树总长度 $l$，然后每个节点的年龄为 $d - l$。此时，若树中所有树梢年代相同，则它们的年龄均为 `0`。
                /// </param>
                ( "年龄类型：", "ComboBox:0[\"至树梢止\", \"自根节点起\"]"),

                ( "汇总统计量", "Group:3" ),
                
                /// <param name="计算均值">
                /// 若选中此复选框，则除年龄分布外，还计算每个节点的平均年龄。
                /// </param>
                ( "计算均值", "CheckBox:true" ),
                
                /// <param name="可信区间：">
                /// 此参数确定计算哪种年龄可信区间。若值为“无”，则不计算可信区间。若值为“最高密度”，则计算包含[阈值](#阈值)所指定比例且概率密度最高的样本区间。若值为“等尾”，则计算围绕平均值对称、包含指定比例样本的区间。
                /// 
                /// 计算可信区间的函数基于 R 包 `bayestestR` 的代码，该包以 GPLv3 许可发布，详见[此处](https://github.com/easystats/bayestestR/blob/e26dc16f3df711afbc2e79851442cfb5ea3b6f26/R/hdi.R)。
                /// </param>
                ( "可信区间：", "ComboBox:1[\"无\",\"最高密度\",\"等尾\"]" ),
                
                /// <param name="阈值：">
                /// 此参数确定可信区间的阈值。
                /// </param>
                ( "阈值：", "Slider:0.89[\"0\",\"1\",\"0.00\"]"),

                ( "缩放", "Group:2" ),

                /// <param name="缩放因子：">
                /// 此参数用于缩放年龄分布（若选中[将缩放应用于变换后的树](#将缩放应用于变换后的树)复选框，则同时缩放树）。
                /// </param>
                ( "缩放因子：", "NumericUpDown:1[\"0\",\"Infinity\",\"1\",\"0.####\"]" ),
                
                /// <param name="将缩放应用于变换后的树">
                /// 若选中此复选框，则[缩放因子](#缩放因子)同时应用于变换后的树和年龄分布。
                /// </param>
                ( "将缩放应用于变换后的树", "CheckBox:true" ),

                /// <param name="名称：">
                /// 此参数指定一个名称，用于在同一棵树计算了多个年龄分布时区分它们。
                /// </param>
                ( "名称：", "TextBox:" ),
                
                /// <param name="应用">
                /// 此按钮将其他参数的更改应用到树，并提示需要重新绘图。
                /// </param>
                ( "应用", "Button:" )
            };
        }

        public static bool OnParameterChange(object tree, Dictionary<string, object> previousParameterValues, Dictionary<string, object> currentParameterValues, out Dictionary<string, ControlStatus> controlStatus, out Dictionary<string, object> parametersToChange)
        {
            controlStatus = new Dictionary<string, ControlStatus>();

            if ((int)currentParameterValues["可信区间："] != 0)
            {
                controlStatus.Add("阈值：", ControlStatus.Enabled);
            }
            else
            {
                controlStatus.Add("阈值：", ControlStatus.Hidden);
            }

            if ((int)currentParameterValues["格式："] == 0)
            {
                controlStatus["节点序号："] = ControlStatus.Hidden;
                controlStatus["序号属性："] = ControlStatus.Hidden;
                controlStatus["MCMCTree 输出文件："] = ControlStatus.Hidden;

                controlStatus["年龄类型："] = ControlStatus.Enabled;
            }
            else if ((int)currentParameterValues["格式："] == 1)
            {
                controlStatus["节点序号："] = ControlStatus.Enabled;

                switch ((int)currentParameterValues["节点序号："])
                {
                    case 0:
                        controlStatus["序号属性："] = ControlStatus.Hidden;
                        controlStatus["MCMCTree 输出文件："] = ControlStatus.Hidden;
                        break;
                    case 1:
                        controlStatus["序号属性："] = ControlStatus.Enabled;
                        controlStatus["MCMCTree 输出文件："] = ControlStatus.Hidden;
                        break;
                    case 2:
                        controlStatus["序号属性："] = ControlStatus.Hidden;
                        controlStatus["MCMCTree 输出文件："] = ControlStatus.Enabled;
                        break;
                }

                controlStatus["年龄类型："] = ControlStatus.Hidden;
            }

            parametersToChange = new Dictionary<string, object>()
            {
                { "应用", false }
            };

            if (string.IsNullOrEmpty((string)currentParameterValues["名称："]) && (Attachment)currentParameterValues["附件："] != (Attachment)previousParameterValues["附件："])
            {
                parametersToChange["名称："] = ((Attachment)currentParameterValues["附件："]).Name;
            }

            return (bool)currentParameterValues["应用"];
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
            bool fromLeft = (int)parameterValues["年龄类型："] == 1;
            double threshold = (double)parameterValues["阈值："];
            int ciType = (int)parameterValues["可信区间："];
            bool computeMean = (bool)parameterValues["计算均值"];
            string name = (string)parameterValues["名称："];

            InstanceStateData stateData = (InstanceStateData)parameterValues["StateData"];

            Attachment attachment = (Attachment)parameterValues["附件："];

            int format = (int)parameterValues["格式："];
            int nodeIndexType = (int)parameterValues["节点序号："];

            if (attachment != null)
            {
                List<TreeNode> nodes = tree.GetChildrenRecursive();

                Dictionary<string, List<double>> ageSamples = new Dictionary<string, List<double>>();
                for (int i = 0; i < nodes.Count; i++)
                {
                    ageSamples.Add(nodes[i].Id, new List<double>());
                }

                attachment.Stream.Seek(attachment.StreamStart, System.IO.SeekOrigin.Begin);

                if (format == 0)
                {
                    foreach (TreeNode sampledTree in ReadTree.Read(attachment.Stream, progressAction))
                    {
                        double treeHeight = -1;

                        if (!fromLeft)
                        {
                            treeHeight = sampledTree.LongestDownstreamLength();
                        }

                        foreach (TreeNode node in sampledTree.GetChildrenRecursiveLazy())
                        {
                            TreeNode LCA = tree.GetLastCommonAncestor(node.GetLeafNames());

                            if (Compare(LCA.GetLeafNames(), node.GetLeafNames()))
                            {
                                double age = node.UpstreamLength();

                                if (!fromLeft)
                                {
                                    age = treeHeight - age;
                                }

                                ageSamples[LCA.Id].Add(age);
                            }
                        }
                    }
                }
                else if (format == 1)
                {
                    Dictionary<int, string> nodeIndices = new Dictionary<int, string>();

                    if (nodeIndexType == 0)
                    {
                        int nodeIndex = tree.GetLeaves().Count + 1;

                        for (int i = 0; i < nodes.Count; i++)
                        {
                            if (nodes[i].Children.Count > 0)
                            {
                                nodeIndices[nodeIndex] = nodes[i].Id;
                                nodeIndex++;
                            }
                        }
                    }
                    else if (nodeIndexType == 1)
                    {
                        string attributeName = (string)parameterValues["序号属性："];

                        foreach (TreeNode node in nodes)
                        {
                            if (node.Attributes.TryGetValue(attributeName, out object indexObject))
                            {
                                if (indexObject is int i)
                                {
                                    nodeIndices[i] = node.Id;
                                }
                                else if (indexObject is double d)
                                {
                                    nodeIndices[(int)d] = node.Id;
                                }
                                else if (indexObject is string sr && int.TryParse(sr, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out int k))
                                {
                                    nodeIndices[k] = node.Id;
                                }
                            }
                        }
                    }
                    else if (nodeIndexType == 2)
                    {
                        Attachment mcmcTreeAttachment = (Attachment)parameterValues["MCMCTree 输出文件："];

                        if (mcmcTreeAttachment != null)
                        {
                            mcmcTreeAttachment.Stream.Seek(mcmcTreeAttachment.StreamStart, SeekOrigin.Begin);

                            using (StreamReader sr = new StreamReader(mcmcTreeAttachment.Stream, leaveOpen: true))
                            {
                                string line = sr.ReadLine();

                                if (line.StartsWith("MCMCTREE"))
                                {
                                    while (line != null && !line.StartsWith("Species tree"))
                                    {
                                        if (mcmcTreeAttachment.Stream.Position - mcmcTreeAttachment.StreamStart < mcmcTreeAttachment.StreamLength)
                                        {
                                            line = sr.ReadLine();
                                        }
                                        else
                                        {
                                            line = null;
                                        }
                                    }

                                    if (line != null && line.StartsWith("Species tree"))
                                    {
                                        line = sr.ReadLine();

                                        TreeNode speciesTree = NWKA.ParseTree(line);

                                        foreach (TreeNode node in speciesTree.GetLeaves())
                                        {
                                            int index = int.Parse(node.Name.Substring(0, node.Name.IndexOf("_")), System.Globalization.CultureInfo.InvariantCulture);
                                            node.Name = node.Name.Substring(node.Name.IndexOf("_") + 1);

                                            string id = tree.GetNodeFromName(node.Name)?.Id;

                                            if (id != null)
                                            {
                                                nodeIndices[index] = id;
                                            }
                                        }

                                        foreach (TreeNode node in speciesTree.GetChildrenRecursiveLazy())
                                        {
                                            if (!double.IsNaN(node.Support))
                                            {
                                                int index = (int)node.Support;

                                                string id = tree.GetLastCommonAncestor(node.GetLeafNames())?.Id;

                                                if (id != null)
                                                {
                                                    nodeIndices[index] = id;
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    throw new ArgumentException("所选附件似乎不是 MCMCTree 输出文件！请确认提供的是 `out.txt` 文件。");
                                }
                            }
                        }
                        else
                        {
                            throw new NullReferenceException("尚未指定 MCMCTree 输出文件！");
                        }
                    }

                    using (StreamReader sr = new StreamReader(attachment.Stream, leaveOpen: true))
                    {
                        string headerLine = sr.ReadLine();
                        string[] headers = (from el in headerLine.Split('\t')
                                            let isNode = el.StartsWith("t_n")
                                            let index = isNode ? int.Parse(el.Replace("t_n", ""), System.Globalization.CultureInfo.InvariantCulture) : -1
                                            let isPresent = isNode && nodeIndices.ContainsKey(index)
                                            select isPresent ? nodeIndices[index] : null).ToArray();

                        string line = sr.ReadLine();

                        while (line != null)
                        {
                            string[] splitLine = line.Split('\t');

                            for (int i = 0; i < headers.Length; i++)
                            {
                                if (!string.IsNullOrEmpty(headers[i]))
                                {
                                    ageSamples[headers[i]].Add(double.Parse(splitLine[i], System.Globalization.CultureInfo.InvariantCulture));
                                }
                            }

                            if (attachment.Stream.Position - attachment.StreamStart <= attachment.StreamLength)
                            {
                                line = sr.ReadLine();
                            }
                            else
                            {
                                line = null;
                            }
                        }
                    }
                }

                double scalingFactor = (double)parameterValues["缩放因子："];
                bool applyScalingToTree = (bool)parameterValues["将缩放应用于变换后的树"];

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
                                nodes[i].Attributes[name + "_" + threshold.ToString("0%") + "_HDI"] = "[ " + hdi[0].ToString() + ", " + hdi[1].ToString() + "]";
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

    internal static class ReadTree
    {
        public static IEnumerable<TreeNode> Read(Stream treeStream, Action<double> progressAction)
        {
            if (IsASNBer(treeStream))
            {
                return NcbiAsnBer.ParseTrees(treeStream, keepOpen: true);
            }
            else if (IsBinary(treeStream))
            {
                return BinaryTree.ParseTrees(treeStream, progressAction: progressAction, keepOpen: true);
            }
            else if (IsASNTxt(treeStream))
            {
                return NcbiAsnText.ParseTrees(treeStream, keepOpen: true);
            }
            else if (IsNEXUS(treeStream))
            {
                return NEXUS.ParseTrees(treeStream, progressAction: progressAction, keepOpen: true);
            }
            else if (IsNewick(treeStream))
            {
                return NWKA.ParseTrees(treeStream, progressAction: progressAction, keepOpen: true);
            }
            else
            {
                return null;
            }
        }

        private static bool IsBinary(Stream fs)
        {
            long pos = fs.Position;
            try
            {
                return BinaryTree.IsValidStream(fs, true);
            }
            finally
            {
                fs.Position = pos;
            }
        }

        private static bool IsASNBer(Stream fs)
        {
            long pos = fs.Position;

            try
            {
                using BinaryReader reader = new BinaryReader(fs, Encoding.Default, true);

                byte[] header = reader.ReadBytes(4);

                if (header[0] == 0x30 && header[1] == 0x80 && header[3] == 0x80)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            finally
            {
                fs.Position = pos;
            }
        }

        private static bool IsASNTxt(Stream fs)
        {
            long pos = fs.Position;

            try
            {
                using (StreamReader sr = new StreamReader(fs, leaveOpen: true))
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

                    return sb.ToString() == "BioTreeContainer";
                }
            }
            finally
            {
                fs.Position = pos;
            }
        }

        public static bool IsNewick(Stream fs)
        {
            long pos = fs.Position;

            try
            {
                using (StreamReader sr = new StreamReader(fs, leaveOpen: true))
                {
                    int c = sr.Read();

                    while (c >= 0 && char.IsWhiteSpace((char)c))
                    {
                        c = sr.Read();
                    }

                    return (char)c == '(';
                }
            }
            finally
            {
                fs.Position = pos;
            }
        }

        public static bool IsNEXUS(Stream fs)
        {
            long pos = fs.Position;

            try
            {
                using (StreamReader sr = new StreamReader(fs, leaveOpen: true))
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

                    return sb.ToString().Equals("#NEXUS", StringComparison.OrdinalIgnoreCase);
                }
            }
            finally
            {
                fs.Position = pos;
            }
        }
    }
}
