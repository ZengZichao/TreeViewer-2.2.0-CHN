using System;
using System.Collections.Generic;
using PhyloTree;
using TreeViewer;
using VectSharp;
using System.Runtime.InteropServices;

namespace a50a98b436e924499a81e4f9609b47e7b
{
    /// <summary>
    /// 此模块对树上的属性值应用线性变换 $f(x) = ax + b$。
    /// $x$ 是[属性](#attribute)的值，$a$ 是[缩放因子](#scaling-factor)，$b$ 是[平移因子](#translation-factor)。
    /// 变换结果可用于替换当前属性值，也可保存到新属性中。
    ///
    /// 显然，此模块只能应用于数值型属性。
    /// </summary>
    public static class MyModule
    {
        public const string Name = "线性变换";
        public const string HelpText = "对数值属性应用线性变换。";
        public const string Author = "Giorgio Bianchini";
        public static Version Version = new Version("1.0.0");
        public const ModuleTypes ModuleType = ModuleTypes.FurtherTransformation;

        public const string Id = "50a98b43-6e92-4499-a81e-4f9609b47e7b";

        public static bool Repeatable { get; } = true;

        private static string Icon16Base64 = "iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAYAAAAf8/9hAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAC5SURBVDhPpZNBEsIgDEWhJ5OtG6+gV2DflXuuoFdw47berM2PJIMtDWV8M2kK0/8DoXhnEGM8UZooQkrpw5PEeXxdKT3e94sfvlNbCjGQrGKKG8ZVg5UYBDxKMVV/Yq4Jmc3IEFPM2UQxeyBYlZsGrWWbBi0x2D0FS5ybzFQNDlSexGRjsBbLKVRgEy8f0J/mO8SKNnFv2TCBeR4yhXHgLRzYcw2+H8M/YrxgBb1i9EtvJgy6xL84twCdXnQImp7gkgAAAABJRU5ErkJggg==";
        private static string Icon24Base64 = "iVBORw0KGgoAAAANSUhEUgAAABgAAAAYCAYAAADgdz34AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAADzSURBVEhLtZYxGoIwDEYDJ5PVxSvoFbo7uXMFvQKLK95M88eWr/QrkED7Bls7vL9Ji9iQAefciYfx/426vu8/fi6c78OVhyfm78dF3C0+NCRyMPo1IZYzNz/qAjLygKylct79y89ps0UrcuIWNWtyYDoDwIFfjBo5UJ9BjFYOzBUArRyYAyxyYAqwyoE6YI8cqAL2ysHmLcrJw1XNET/dYDXAKvfMfkIWA460hZlCsgEH5QEJaeKSl55QRVsWmSqoIQfTNdW2JQRiQ7KQkGyokwoK9TxF3nhtTTkmqKCaHIRDLiXH2cz+CCCgmDxHW1NORPQD7V2qX06izIAAAAAASUVORK5CYII=";
        private static string Icon32Base64 = "iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAEgSURBVFhHxZYxFsIgEAWJJzOtjVfQK6S3ss8V9Ao2tvFmyifAEwLJwhKYhqRxJhvkpRMMhmE4ymWa70Q/juNHXwc53V4XuTzmO8U1O8CTG6IRIfn7fn5mBUTkhkVETI6L5IANucFGrMnBQa8kiHLLlhywNiGQUV+s8omd36LIQdIEqFDloHhAihwUDUiVgyIBeP85csDehCBXDtgBHDlgBXDlIDughBxkBZSSg+R/AUeuj3KHpICY3BzHBCY/ghxQQG5wIkgBJd+5xkZsBuwgN6iILjbCteM1Y+xRghOoJQfBcyBl7CbI/yAJEYjvFxPY8Z37qO9GJ6C2HBc2oIUcqIBWcnCoKMdGdeQAE6gij/G/CavLgQloIgcIaCYXQogfFPHeZZQaC5oAAAAASUVORK5CYII=";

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
            string attributeName = null;

            foreach (TreeNode node in tree.GetChildrenRecursiveLazy())
            {
                if (node.Parent != null)
                {
                    foreach (KeyValuePair<string, object> kvp in node.Attributes)
                    {
                        if (!kvp.Key.Equals("Length", StringComparison.OrdinalIgnoreCase) && !kvp.Key.Equals("Support", StringComparison.OrdinalIgnoreCase) && kvp.Value is double d && !double.IsNaN(d))
                        {
                            attributeName = kvp.Key;
                            break;
                        }
                    }
                }

                if (!string.IsNullOrEmpty(attributeName))
                {
                    break;
                }
            }

            if (string.IsNullOrEmpty(attributeName))
            {
                attributeName = "Length";
            }

            return new List<(string, string)>()
            {
                /// <param name="Attribute:">
                /// 此参数确定其值将被此模块修改的属性。该属性必须是数值属性。
                /// </param>
                ( "Attribute:", "AttributeSelector:" + attributeName ),

                ( "Linear transformation", "Group:2"),

                /// <param name="Scaling factor:">
                /// 此参数控制属性的缩放，即方程 $f(x) = a x + b$ 中的 $a$ 值。
                /// </param>
                ( "Scaling factor:", "NumericUpDown:1[\"-Infinity\",\"Infinity\",\"1\",\"0.####\"]"),

                /// <param name="Translation factor:">
                /// 此参数控制属性的平移，即方程 $f(x) = a x + b$ 中的 $b$ 值。
                /// </param>
                ( "Translation factor:", "NumericUpDown:0[\"-Infinity\",\"Infinity\",\"1\",\"0.####\"]"),

                /// <param name="Replacement attribute:">
                /// 此参数确定将修改后的值赋给哪个属性。如果它与原[属性](#attribute)相同，则替换该属性的值；
                /// 否则，创建一个新属性。
                /// </param>
                ( "Replacement attribute:", "TextBox:" + attributeName ),

                /// <param name="Apply">
                /// 此按钮将更改应用到其他参数值，并提示需要重绘树图。
                /// </param>
                ("Apply", "Button:")
             };
        }

        public static bool OnParameterChange(object tree, Dictionary<string, object> previousParameterValues, Dictionary<string, object> currentParameterValues, out Dictionary<string, ControlStatus> controlStatus, out Dictionary<string, object> parametersToChange)
        {
            controlStatus = new Dictionary<string, ControlStatus>();
            parametersToChange = new Dictionary<string, object>() { { "Apply", false } };

            if ((string)currentParameterValues["Attribute:"] != (string)previousParameterValues["Attribute:"] && (string.IsNullOrEmpty((string)currentParameterValues["Replacement attribute:"]) || ((string)currentParameterValues["Replacement attribute:"]).Equals((string)previousParameterValues["Attribute:"], StringComparison.OrdinalIgnoreCase)))
            {
                parametersToChange["Replacement attribute:"] = (string)currentParameterValues["Attribute:"];
            }

            return (bool)currentParameterValues["Apply"];
        }

        const string AllWrongType = "5cb75b86-104a-4092-a4e7-e5572a2faecf";
        const string SomeWrongType = "18d514cf-2b95-408f-9893-86976a40f46e";

        public static void Transform(ref TreeNode tree, Dictionary<string, object> parameterValues, Action<double> progressAction)
        {
            string message = "";
            string messageId = Id;

            string attributeName = (string)parameterValues["Attribute:"];

            string replacementAttribute = (string)parameterValues["Replacement attribute:"];

            if (string.IsNullOrEmpty(replacementAttribute))
            {
                throw new Exception("替换属性名称不能为空！");
            }

            double scalingFactor = (double)parameterValues["Scaling factor:"];
            double translationFactor = (double)parameterValues["Translation factor:"];

            bool anyString = false;
            bool anyNumber = false;

            foreach (TreeNode node in tree.GetChildrenRecursiveLazy())
            {
                if (node.Attributes.TryGetValue(attributeName, out object attrValue))
                {
                    if (attrValue is string)
                    {
                        anyString = true;
                    }
                    else if (attrValue is double x)
                    {
                        anyNumber = true;

                        node.Attributes[replacementAttribute] = translationFactor + scalingFactor * x;
                    }
                }
            }

            if (anyString && !anyNumber)
            {
                message = "所选属性的类型似乎不正确（应为 Number，但实际为 String）！";
                messageId = AllWrongType;
            }
            else if (anyString && anyNumber)
            {
                message = "树中部分节点的该属性值为 String，而不是 Number！";
                messageId = SomeWrongType;
            }

            if (parameterValues.TryGetValue(Modules.WarningMessageControlID, out object action) && action is Action<string, string> setWarning)
            {
                setWarning(message, messageId);
            }
        }
    }
}
