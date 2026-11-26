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
using PhyloTree;
using TreeViewer;
using VectSharp;
using System.Runtime.InteropServices;
using System.Linq;
using PhyloTree.Extensions;
using System.Threading.Tasks;

namespace a36ca9f8c25b24b2baa16308227788e5d
{
    /// <summary>
    /// 此模块将当前树与另一棵树或另一组树进行比较。用于比较的树既可指定为包含一棵或多棵树的附件，也可指定为已加载的树之一。
    /// 
    /// 对于当前树中的每条分支，模块将判断该分支产生的分裂是否存在于其他树中或与其相容。比较结果（“是”或“否”）存储在每个节点的 `prefix_Present` 和
    /// `prefix_Compatible` 属性中（其中 `prefix_` 是[前缀](#前缀)属性的值）。若选择了多棵树，这些属性的值将是 0 到 1 之间的数字，表示该分裂存在或相容的树所占比例。
    /// 
    /// 若选中[在等效分裂上存储属性](#在等效分裂上存储属性)复选框（且只选择一棵树进行比较），对于两棵树共有的每个分裂，另一棵树的所有属性也会复制到当前树，并加上指定的[前缀](#前缀)。
    /// </summary>
    public static class MyModule
    {
        public const string Name = "比较树";
        public const string HelpText = "将一棵树与作为附件加载的另一棵树或已加载的树进行比较。";
        public const string Author = "Giorgio Bianchini";
        public static Version Version = new Version("1.0.0");
        public const ModuleTypes ModuleType = ModuleTypes.FurtherTransformation;

        public const string Id = "36ca9f8c-25b2-4b2b-aa16-308227788e5d";

        public static bool Repeatable { get; } = true;

        private static string Icon16Base64 = "iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAYAAAAf8/9hAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsEAAA7BAbiRa+0AAADhSURBVDhPxZIxEoIwEEUDrQdwPI1k7LTwCnoFGisre64AnbWNnaPHsLRzOAX+n9mFAEGw8s1ksmzy/oSA+TuRzD+TpukOUx7LQyWNQbAuVSNjWBfAAiP3Qyj4kuLLWZY96lfAQoLpjrHHQhGSQUtmo3UHfghGwd78vdKeLRc3SonKpHeJXkjkyYo9nDe1TAZPAPkldZdWyOAduCbgXSCsghSxVrDHzfoZgzLRjYT1c7asWItj4m/yCO71eIJRmceXsgb7Xa+3EGJ9vOgpu9hJASQQYq+nbfMnTsELcbIxxnwAm1Nqoy5dhSYAAAAASUVORK5CYII=";
        private static string Icon24Base64 = "iVBORw0KGgoAAAANSUhEUgAAABgAAAAYCAYAAADgdz34AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsEAAA7BAbiRa+0AAAEmSURBVEhL7ZQxDsIwDEXTrhwAcRoascHAzDW6MDExsfQazAywofYY3ABxiuJvmShJkwBtJRaeVNkQ879jV6g/PyeTOCplWRYUauSjG9jiwBjQQSuprqqqkfwrfHFC55LY1FL4FSFxNGobaImgY0KfOR4254KeVh6uiYkjcXaQKoTB9L7wz4F+zK6oCY7YGZEc+DfhJCIOajlDs539Bd8i7yZZQtxGb48rRxx8ZCDRQIY8DhpN8PeAbsKxU5DawwssGFEMkDs6L3Hg7OAT8QC8s9tk3uLhbyyMQR9xdBqqES2GDXp2nsJo5WOI4yYxMjKw59a78+XuxDqX/dpZuPNXMXAsQaLv8TuoY3+0IXRvA/DGRNO4mkEGIGLC4kgGGwDPxIgrpdQTK6SZXYm0+0UAAAAASUVORK5CYII=";
        private static string Icon32Base64 = "iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsEAAA7BAbiRa+0AAAFsSURBVFhH7ZY9TsMwGIYd1h4AcQNu0VpsMDBzjSydOjF1yTWYGWBDKbfgBogDMLd+zfeZ2PFfhG2WPlJlR7L9Pv7stBVnzvw3HbVN6ft+o5oR/eYC03DQVMANV0hLQA04UlcOw3CgfhF84ci4oAeXkSYUIRSOjisgqQVFJGLhYHYHUhN87B9eeI7cPt2ZsTlreS/hEolJOKMlctcIvgU5C3jCGfl19YaxyUsdfQ1jEpFwhiU2oXAQFQCOhB5/+XmTCmesO+Ej9BoGWRAORqqURm2Ger8sPQI9XpVUPzAqhM9aqLJH13TnBisQOP/ZAgEw10jF8ArELl8ONFZ/qX2s1kf+4NllJlAgnNusOZbAX8NzoAyDEagRztVwmGb8CLTYeYiudvjt7tlcvuvv986tCirQbOe+I0EFkj8YuajdutVMYf8lK8ECCfn6eH8oLgAyJHQ4OlUEQETChINqAsAjYYWDqgJgIjELF0KIE2UF0pMbjH32AAAAAElFTkSuQmCC";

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
                ( "树集合", "TreeCollection:" ),
                ( "树", "Group:3" ),
                /// <param name="树来源：">
                /// 此参数确定用于比较的树。若为“已加载的树”，则使用某棵已加载的树；若为“附件”，则使用作为附件加载的树。
                /// </param>
                ( "树来源：", "ComboBox:1[\"已加载的树\",\"附件\"]" ),
                
                /// <param name="树：">
                /// 当[树来源](#树来源)为“附件”时，此参数确定从哪个附件加载树。加载时使用兼容性最高的“文件类型”模块。
                /// 若附件包含多棵树，则只使用第一棵树。
                /// </param>
                ( "树：", "Attachment:" ),
                
                /// <param name="树序号：">
                /// 当[树来源](#树来源)为“已加载的树”时，此参数确定使用哪一棵已加载的树进行比较。
                /// </param>
                ( "树序号：", "NumericUpDown:1[\"1\",\"Infinity\",\"1\",\"0\"]" ),

                ( "属性", "Group:3" ),
                
                /// <param name="使用树名称作为前缀">
                /// 若选中此复选框，则根据附件名称或已加载树的序号自动确定属性名称的前缀；否则可手动指定。
                /// </param>
                ( "使用树名称作为前缀", "CheckBox:true" ),
                
                /// <param name="前缀：">
                /// 若未选中[使用树名称作为前缀](#使用树名称作为前缀)复选框，则可用此文本框指定属性名称的前缀。
                /// </param>
                ( "前缀：", "TextBox:其他_" ),
                
                /// <param name="在等效分裂上存储属性">
                /// 若选中此复选框，对于两棵树共有的分裂，将把另一棵树的属性复制到当前树。每个属性都会加上[前缀](#前缀)。
                /// </param>
                ( "在等效分裂上存储属性", "CheckBox: true" ),

                /// <param name="应用">
                /// 此按钮将其他参数的更改应用到树，并提示需要重新绘图。
                /// </param>
                ("应用", "Button:")
            };
        }

        public static bool OnParameterChange(object tree, Dictionary<string, object> previousParameterValues, Dictionary<string, object> currentParameterValues, out Dictionary<string, ControlStatus> controlStatus, out Dictionary<string, object> parametersToChange)
        {
            controlStatus = new Dictionary<string, ControlStatus>();
            parametersToChange = new Dictionary<string, object>();

            int treeSource = (int)currentParameterValues["树来源："];

            if (treeSource == 0)
            {
                controlStatus["树："] = ControlStatus.Hidden;
                controlStatus["树序号："] = ControlStatus.Enabled;
            }
            else if (treeSource == 1)
            {
                controlStatus["树："] = ControlStatus.Enabled;
                controlStatus["树序号："] = ControlStatus.Hidden;
            }

            bool usePrefixFromTreeName = (bool)currentParameterValues["使用树名称作为前缀"];

            if (usePrefixFromTreeName)
            {
                controlStatus["前缀："] = ControlStatus.Hidden;
            }
            else
            {
                controlStatus["前缀："] = ControlStatus.Enabled;
            }

            parametersToChange["应用"] = false;

            return (bool)currentParameterValues["应用"] || (treeSource == 1 && currentParameterValues["树："] != previousParameterValues["树："]);
        }

        public static void Transform(ref TreeNode tree, Dictionary<string, object> parameterValues, Action<double> progressAction)
        {
            string message = "";
            string messageId = Id;

            int treeSource = (int)parameterValues["树来源："];
            bool usePrefixFromTreeName = (bool)parameterValues["使用树名称作为前缀"];
            string prefix = (string)parameterValues["前缀："];
            bool storeAttributes = (bool)parameterValues["在等效分裂上存储属性"];

            List<string> leavesInTree = tree.GetLeafNames();

            if (tree.IsRooted())
            {
                leavesInTree.Add("@Root");
            }

            IReadOnlyList<TreeNode> otherTrees = null;

            if (treeSource == 1)
            {
                Attachment otherTreeAtt = (Attachment)parameterValues["树："];

                if (otherTreeAtt != null)
                {
                    otherTrees = otherTreeAtt.GetTrees();

                    if (usePrefixFromTreeName)
                    {
                        prefix = otherTreeAtt.Name + "_";
                    }
                }
                else
                {
                    message = "尚未选择附件！";
                }
            }
            else if (treeSource == 0)
            {
                TreeCollection trees = (TreeCollection)parameterValues["Trees"];
                int treeIndex = (int)(Math.Round((double)parameterValues["树序号："]));
                otherTrees = new List<TreeNode>() { trees[treeIndex - 1] };

                if (usePrefixFromTreeName)
                {
                    prefix = "Tree" + treeIndex.ToString() + "_";
                }
            }

            if (otherTrees != null)
            {
                if (otherTrees.Count == 1)
                {
                    TreeNode otherTree = otherTrees[0];
                    List<(string[], string[], TreeNode)> otherSplits = (from el in otherTree.GetChildrenRecursiveLazy()
                                                                        let split = el.GetSplit()
                                                                        select (
                                                                        (from el1 in split.side1 where el1 == null || !string.IsNullOrEmpty(el1.Name) select el1 == null ? "@Root" : el1.Name).ToArray(),
                                                                        (from el2 in split.side2 where el2 == null || !string.IsNullOrEmpty(el2.Name) select el2 == null ? "@Root" : el2.Name).ToArray(),
                                                                        el
                                                                        )).ToList();

                    List<string> leavesInOtherTree = otherTree.GetLeafNames();

                    List<(string[], string[], TreeNode)> otherSplitsPruned = (from el in otherSplits select (el.Item1.Intersect(leavesInTree).ToArray(), el.Item2.Intersect(leavesInTree).ToArray(), el.Item3)).ToList();

                    foreach (TreeNode node in tree.GetChildrenRecursiveLazy())
                    {
                        (List<TreeNode> side1, List<TreeNode> side2) currSplit = node.GetSplit();

                        (string[], string[], double) split = ((from el1 in currSplit.side1 where el1 == null || !string.IsNullOrEmpty(el1.Name) select el1 == null ? "@Root" : el1.Name).ToArray(), (from el2 in currSplit.side2 where el2 == null || !string.IsNullOrEmpty(el2.Name) select el2 == null ? "@Root" : el2.Name).ToArray(), node.Length);
                        (string[], string[], double) splitPruned = (split.Item1.Intersect(leavesInOtherTree).ToArray(), split.Item2.Intersect(leavesInOtherTree).ToArray(), split.Item3);

                        bool isCompatible = true;
                        bool isPresent = false;
                        TreeNode correspondence = null;

                        for (int i = 0; i < otherSplits.Count; i++)
                        {
                            if (AreSameSplit(split, otherSplits[i]))
                            {
                                isPresent = true;
                                correspondence = otherSplits[i].Item3;
                            }

                            if (!AreCompatible(splitPruned, otherSplitsPruned[i]))
                            {
                                isCompatible = false;
                            }
                        }

                        node.Attributes[prefix + "Present"] = isPresent ? "是" : "否";
                        node.Attributes[prefix + "Compatible"] = isCompatible ? "是" : "否";

                        if (storeAttributes && isPresent && correspondence != null)
                        {
                            foreach (KeyValuePair<string, object> attribute in correspondence.Attributes)
                            {
                                if (attribute.Value != null)
                                {
                                    if (attribute.Value is string sr && !string.IsNullOrEmpty(sr))
                                    {
                                        node.Attributes[prefix + attribute.Key] = attribute.Value;
                                    }
                                    else if (attribute.Value is double d && !double.IsNaN(d))
                                    {
                                        node.Attributes[prefix + attribute.Key] = attribute.Value;
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    if (storeAttributes)
                    {
                        message = "所选附件包含多棵树，因此不会存储它们的属性。";
                    }

                    List<TreeNode> nodes = tree.GetChildrenRecursive();

                    int[] compatibles = new int[nodes.Count];
                    int[] presents = new int[nodes.Count];
                    object[] locks = new object[nodes.Count];

                    for (int i = 0; i < locks.Length; i++)
                    {
                        locks[i] = new object();
                    }

                    object progressLock = new object();
                    int progress = 0;
                    int lastProgress = 0;

                    progressAction(0);


                    Parallel.ForEach(otherTrees, otherTree =>
                    {
                        List<(string[], string[], TreeNode)> otherSplits = (from el in otherTree.GetChildrenRecursiveLazy()
                                                                            let split = el.GetSplit()
                                                                            select (
                                                                            (from el1 in split.side1 where el1 == null || !string.IsNullOrEmpty(el1.Name) select el1 == null ? "@Root" : el1.Name).ToArray(),
                                                                            (from el2 in split.side2 where el2 == null || !string.IsNullOrEmpty(el2.Name) select el2 == null ? "@Root" : el2.Name).ToArray(),
                                                                            el
                                                                            )).ToList();

                        List<string> leavesInOtherTree = otherTree.GetLeafNames();

                        List<(string[], string[], TreeNode)> otherSplitsPruned = (from el in otherSplits select (el.Item1.Intersect(leavesInTree).ToArray(), el.Item2.Intersect(leavesInTree).ToArray(), el.Item3)).ToList();


                        for (int i = 0; i < nodes.Count; i++)
                        {
                            (List<TreeNode> side1, List<TreeNode> side2) currSplit = nodes[i].GetSplit();

                            (string[], string[], double) split = ((from el1 in currSplit.side1 where el1 == null || !string.IsNullOrEmpty(el1.Name) select el1 == null ? "@Root" : el1.Name).ToArray(), (from el2 in currSplit.side2 where el2 == null || !string.IsNullOrEmpty(el2.Name) select el2 == null ? "@Root" : el2.Name).ToArray(), nodes[i].Length);
                            (string[], string[], double) splitPruned = (split.Item1.Intersect(leavesInOtherTree).ToArray(), split.Item2.Intersect(leavesInOtherTree).ToArray(), split.Item3);

                            bool isCompatible = true;
                            bool isPresent = false;

                            for (int j = 0; j < otherSplits.Count; j++)
                            {
                                if (AreSameSplit(split, otherSplits[j]))
                                {
                                    isPresent = true;
                                }

                                if (!AreCompatible(splitPruned, otherSplitsPruned[j]))
                                {
                                    isCompatible = false;
                                }
                            }

                            if (isPresent || isCompatible)
                            {
                                lock (locks[i])
                                {
                                    presents[i] += (isPresent ? 1 : 0);
                                    compatibles[i] += (isCompatible ? 1 : 0);
                                }
                            }
                        }

                        lock (progressLock)
                        {
                            lock (progressLock)
                            {
                                progress++;
                                double currProgress = (double)progress / otherTrees.Count;

                                if ((int)Math.Round(currProgress * 100) > lastProgress)
                                {
                                    lastProgress = (int)Math.Round(currProgress * 100);
                                    progressAction(currProgress);
                                }
                            }
                        }
                    });

                    for (int i = 0; i < nodes.Count; i++)
                    {
                        nodes[i].Attributes[prefix + "Present"] = (double)presents[i] / otherTrees.Count;
                        nodes[i].Attributes[prefix + "Compatible"] = (double)compatibles[i] / otherTrees.Count;
                    }

                    progressAction(1);
                }
            }

            if (parameterValues.TryGetValue(Modules.WarningMessageControlID, out object action) && action is Action<string, string> setWarning)
            {
                setWarning(message, messageId);
            }
        }

        static bool AreSameSplit((string[], string[], double) split1, (string[], string[], TreeNode) split2)
        {
            if (split1.Item1.Length == split1.Item2.Length || split2.Item1.Length == split2.Item2.Length)
            {
                if (split1.Item1.Length == split1.Item2.Length && split2.Item1.Length == split2.Item2.Length)
                {
                    return AreSameSplit2(split1.Item1, split1.Item2, split2.Item1, split2.Item2) || AreSameSplit2(split1.Item1, split1.Item2, split2.Item2, split2.Item1);
                }
                else
                {
                    return false;
                }
            }

            string[] split11, split12;

            if (split1.Item1.Length > split1.Item2.Length)
            {
                split11 = split1.Item1;
                split12 = split1.Item2;
            }
            else
            {
                split11 = split1.Item2;
                split12 = split1.Item1;
            }

            string[] split21, split22;

            if (split2.Item1.Length > split2.Item2.Length)
            {
                split21 = split2.Item1;
                split22 = split2.Item2;
            }
            else
            {
                split21 = split2.Item2;
                split22 = split2.Item1;
            }

            return AreSameSplit2(split11, split12, split21, split22);
        }


        static bool AreSameSplit2(string[] split11, string[] split12, string[] split21, string[] split22)
        {
            if (split11.Length != split21.Length || split12.Length != split22.Length)
            {
                return false;
            }

            HashSet<string> union2 = new HashSet<string>(split12.Length);

            for (int i = 0; i < split12.Length; i++)
            {
                union2.Add(split12[i]);
                union2.Add(split22[i]);
            }

            if (union2.Count != split12.Length)
            {
                return false;
            }

            HashSet<string> union1 = new HashSet<string>();

            for (int i = 0; i < split11.Length; i++)
            {
                union1.Add(split11[i]);
                union1.Add(split21[i]);
            }

            return union1.Count == split11.Length;
        }

        static bool AreCompatible((string[], string[], double) s1, (string[], string[], TreeNode) s2)
        {
            bool leaves1Two = s1.Item1.Length > 0 && s1.Item2.Length > 0;
            bool leaves2Two = s2.Item1.Length > 0 && s2.Item2.Length > 0;

            if (!leaves1Two && !leaves2Two)
            {
                string[] leaves1 = s1.Item1.Length > 0 ? s1.Item1 : s1.Item2;
                string[] leaves2 = s2.Item1.Length > 0 ? s2.Item1 : s2.Item2;

                return !leaves1.ContainsAny(leaves2) || leaves1.ContainsAll(leaves2) || leaves2.ContainsAll(leaves1);
            }
            else
            {
                string[][] leaves1;

                if (leaves1Two)
                {
                    leaves1 = new string[][] { s1.Item1, s1.Item2 };
                }
                else
                {
                    leaves1 = new string[][] { s1.Item1.Length > 0 ? s1.Item1 : s1.Item2 };
                }

                string[][] leaves2;

                if (leaves2Two)
                {
                    leaves2 = new string[][] { s2.Item1, s2.Item2 };
                }
                else
                {
                    leaves2 = new string[][] { s2.Item1.Length > 0 ? s2.Item1 : s2.Item2 };
                }

                if (leaves1Two && leaves2Two)
                {
                    return !leaves1[0].Intersect(leaves2[0]).Any() || !leaves1[0].Intersect(leaves2[1]).Any() || !leaves1[1].Intersect(leaves2[0]).Any() || !leaves1[1].Intersect(leaves2[1]).Any();
                }
                else if (!leaves1Two && leaves2Two)
                {
                    return (!leaves1[0].ContainsAny(leaves2[0]) || leaves1[0].ContainsAll(leaves2[0]) || leaves2[0].ContainsAll(leaves1[0])) && (!leaves1[0].ContainsAny(leaves2[1]) || leaves1[0].ContainsAll(leaves2[1]) || leaves2[1].ContainsAll(leaves1[0]));
                }
                else if (leaves1Two && !leaves2Two)
                {
                    return (!leaves2[0].ContainsAny(leaves1[0]) || leaves2[0].ContainsAll(leaves1[0]) || leaves1[0].ContainsAll(leaves2[0])) && (!leaves2[0].ContainsAny(leaves1[1]) || leaves2[0].ContainsAll(leaves1[1]) || leaves1[1].ContainsAll(leaves2[0]));
                }
                else
                {
                    throw new NotImplementedException();
                }
            }
        }
    }
}

