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

using Avalonia.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using PhyloTree;
using TreeViewer;
using VectSharp;
using VectSharp.Canvas;
using System.Runtime.InteropServices;

namespace CustomScript
{
    /// <summary>
    /// 此模块允许执行自定义 C# 代码来变换树。这既可用于一次性完成复杂的树修改，
    /// 也可作为为 TreeViewer 开发新模块的第一步。
    /// </summary>
    /// 
    /// <description>
    /// ## 更多信息
    /// 
    /// 此模块与另一个同名模块的区别在于：此模块属于进一步变换模块，
    /// 而另一个“自定义脚本”模块（ID `cdb74bfb-8a90-48b3-815a-8f908d2a1ff5`）属于绘图动作模块。
    /// 
    /// 模块中的代码可以执行任何操作，包括从磁盘文件加载其他数据。但不建议这样做，
    /// 因为这样会使树文件依赖于创建它的计算机。更好的方法是将数据文件作为附件导入，
    /// 再从附件中读取数据。可通过作为方法参数传递的 `stateData` 对象的 `Attachments` 属性访问附件。
    /// 
    /// 此外，由于模块中的代码可以执行任何操作，打开来源不明的文件也可能带来安全风险。
    /// 因此，您应确保打开的任何文件均来自可信来源，或避免从树文件加载源代码。
    ///
    ///
    /// </description>

    public static class MyModule
    {
        public const string Name = "自定义脚本";
        public const string HelpText = "执行自定义代码。";
        public const string Author = "Giorgio Bianchini";
        public static Version Version = new Version("1.1.0");
        public const string Id = "a76d00d2-95e0-4274-a77d-1439a013e3d9";
        public const ModuleTypes ModuleType = ModuleTypes.FurtherTransformation;

        public static bool Repeatable { get; } = true;

        private static string Icon16Base64 = "iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAYAAAAf8/9hAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAACWSURBVDhP1ZJRDkAwDIaHU+0KjrNnCS6wsziCtx2L/tUmRcyCF1/StJO/Xf04JYQwUCxyvAQaaOXoasmgpxi3Mgs00O4puV2xWrvBI74ZYE0pRXsaKdjAlNKMh3d47ytKPTI24OYYI09su2lB5GrR8td47UFlX0G3uMP21HYdilLOF9LUP/9IipiT5aixA0qNZAO30rkVjzJIG2cH0LQAAAAASUVORK5CYII=";
        private static string Icon24Base64 = "iVBORw0KGgoAAAANSUhEUgAAABgAAAAYCAYAAADgdz34AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAD7SURBVEhL7ZPBDcIwDEVbmIUhcuLOBqyRO0q7QOfgygRUXDoEw4C/5VaJSaqkQCUknhQ1cR3/OHaqP8VYaxsaD1lmAX/sk2XARr6MODkaLRvygb+LiQQCBAfvui56mhTizyJsSFF6NZrYfp3Bx1lPINUFpeg4LCDGJd2jeemmrR987J7D6dLs9scrjfp+O/e5tmEYemNMTb8cvlgjA0eBa9WaY7v5bZdlQxzEoynbINBSFvoljlflX1mWDXEQj6Zsg1JQA5VJEbE4XGRZQHFKdSHzh5TUFhPbP72Db7G+gBSqmNQ+LcCFLhURfy4wGzwCgTe6ab57fpiqegJBnIHJmwfa/AAAAABJRU5ErkJggg==";
        private static string Icon32Base64 = "iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsIAAA7CARUoSoAAAAOZSURBVFhH7ZdbSBRhFMe/mVmQVNouUpSmEfrWBSqh20sRCoVlyeJbCJUPG7nqGj10YUF9qV1v0dKFinozpRISISsIEh8SpJAIeqk2XwzDjQradWf6n5mz084sPuzORj34g89zzjfznXPmmzNnP8Ui/xqJZRpNTU0VLpdrayQSGRwYGEjwdEZ4PB6lpKSkLpFITPb19b3naQtpCXi93sK8vLzbUD1kq6q6pbe39w3pmeLz+TbLsvwaqgbux2KxE+Fw+Ltx1UBmaYLgdyH04GASY4mhZgWtJR8SqIfvO/psCpYdaG5u3o0bX7I54Xa7dwYCgXm2swLrXdFodBzqdrKxE3t6enrGSCcsO4Dgh1klfdhpcIJ8wNcIm+S3jlUdewIVrFKmEVZzQaovMwZhSQBBS1mlZOKs5oJfLIm1LHXsRehi+TexxLAnoLCk3XD8/pPYfJkxCHsC61jS9/+ZVccggY+sEqtZ6pgJtLS01EAsNSzxBQ3kFeuOQQOiZjRrWKIIDaqadSG1trbWIcNK6KcwCjE0FGBDV1fXPbqBOHBuuEzI8RBud2tC6hhpP/SiOjBUriREELcvkYUSeNxeM37w4tBeTRPnsWR2XtX8TzprzerHA3ohrhqWmEOMK4g7JePPICbOYlDwT7hQnxpcR57vQHD6fvdLQtOvyQlxCQJ9Q6pShXaL5hCcru3D8LhkCWv+0N3dHYZvSmIOYxniXoDst9eAytKKZimcpJ4yp6XNSdY1Oqgr+h2IGZYBJVCPcRnjJ8Z6ZNaP19IA3URyKbStD/D0zzRNOqbPKYkzEEMYo6oqH9fnNI2uPUd/H0y4VFpjAp8nsQO0Q6swoojTCVlr/hbgHVEbfmRY4quiKKXBYPAH245obGzMLygooK9qOdko8KpQKDSq6/SHwDuip/lmWGJFPB7fxrpj8vPzd0DowcEMgj9lPa0PmFWL7TJ7Qg5Yw5J6wgwJw0pPwDz5YJvSiihbUn3hwSyFbk/AbJnIdMHjWhakxrG0+AVfARJIdkXHwJebVeIDSx17Au9Y0lZtZDUXbGJJvGWpY0kAQfshkgVytK2tjb5ZR+CYRwVYa1hCxQmZYphYEkALpgPkTcMSRbh5DA1kF9sZQ2vxUHTGXGnMiBs4nk+xrmN/BQIH0dMQ1zCoWsuRhOUYnQm8dgOGijq4Dt8+/UIKC1a63+8vg4PK6enph07+MSkuLj4CdQInYUvxLfKfIMRvVZY2LKUZwFcAAAAASUVORK5CYII=";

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
            StringBuilder defaultSourceCode = new StringBuilder();

            defaultSourceCode.AppendLine("using PhyloTree;");
            defaultSourceCode.AppendLine("using System.Collections.Generic;");
            defaultSourceCode.AppendLine("using TreeViewer;");
            defaultSourceCode.AppendLine("using System;");
            defaultSourceCode.AppendLine();
            defaultSourceCode.AppendLine("namespace a" + Guid.NewGuid().ToString("N"));
            defaultSourceCode.AppendLine("{");
            defaultSourceCode.AppendLine("\t//Do not change class name");
            defaultSourceCode.AppendLine("\tpublic static class CustomCode");
            defaultSourceCode.AppendLine("\t{");
            defaultSourceCode.AppendLine("\t\t//Do not change method signature");
            defaultSourceCode.AppendLine("\t\tpublic static void PerformAction(ref TreeNode tree, TreeCollection trees, InstanceStateData stateData, Action<double> progressAction)");
            defaultSourceCode.AppendLine("\t\t{");
            defaultSourceCode.AppendLine("\t\t\t//TODO: do something with the tree");
            defaultSourceCode.AppendLine("\t\t}");
            defaultSourceCode.AppendLine("\t}");
            defaultSourceCode.AppendLine("}");

            return new List<(string, string)>()
            {
                /// <param name="Description:">
                /// 此参数可用于提供简短描述，以便在不查看源代码的情况下快速了解模块的功能。模块会忽略此参数。
                ///
                /// </param>
                ( "Description:", "TextBox:描述脚本" ),
                
                /// <param name="Source code:">
                /// 此参数包含脚本的源代码。`PerformAction` 方法的参数如下：
                /// 
                /// * `tree`：经过变换器模块及之前所有进一步变换模块计算后得到的已变换树。
                /// 
                /// * `trees`：最初从文件中读取的树集合。
                /// 
                /// * `stateData`：一个 `InstanceStateData` 对象，可用于以不依赖于程序运行在命令行模式还是图形界面模式下的方式访问各项功能。
                /// 
                /// * `progressAction`：脚本执行过程中，应使用 0 到 1 之间的值调用此 `Action`，以向用户反馈进度。
                ///
                ///
                ///
                /// </param>
                ( "Source code:", "SourceCode:" + defaultSourceCode.ToString() ),

                ( "Trees", "TreeCollection:" ),
                ( "StateData", "InstanceStateData:" ),
            };
        }

        public static bool OnParameterChange(object tree, Dictionary<string, object> previousParameterValues, Dictionary<string, object> currentParameterValues, out Dictionary<string, ControlStatus> controlStatus, out Dictionary<string, object> parametersToChange)
        {
            controlStatus = new Dictionary<string, ControlStatus>();
            parametersToChange = new Dictionary<string, object>();
            return previousParameterValues["Source code:"] != currentParameterValues["Source code:"];
        }

        public static void Transform(ref TreeNode tree, Dictionary<string, object> parameterValues, Action<double> progressAction)
        {
            TreeCollection treeCollection = (TreeCollection)parameterValues["Trees"];
            InstanceStateData stateData = (InstanceStateData)parameterValues["StateData"];

            Assembly assembly = ((CompiledCode)parameterValues["Source code:"]).CompiledAssembly;

            object[] args = new object[] { tree, treeCollection, stateData, progressAction };

            try
            {
                ModuleMetadata.GetTypeFromAssembly(assembly, "CustomCode").InvokeMember("PerformAction", BindingFlags.Default | BindingFlags.InvokeMethod, null, null, args);
            }
            catch (MissingMethodException ex)
            {
                if (ex.Message.Contains("CustomCode") && ex.Message.Contains("PerformAction"))
                {
                    args = new object[] { tree, treeCollection, stateData };
                    ModuleMetadata.GetTypeFromAssembly(assembly, "CustomCode").InvokeMember("PerformAction", BindingFlags.Default | BindingFlags.InvokeMethod, null, null, args);
                }
            }

            tree = (TreeNode)args[0];
        }

    }
}

