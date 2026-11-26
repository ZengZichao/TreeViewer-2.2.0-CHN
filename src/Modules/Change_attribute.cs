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
using PhyloTree;
using TreeViewer;
using VectSharp;
using System.Runtime.InteropServices;

namespace ChangeAttribute
{
    /// <summary>
    /// 此模块可用于更改树中某个节点的属性值。
    ///
    /// 既可手动添加此模块，也可在树图中选择节点后使用“铅笔”按钮更改属性值。
    /// </summary>
    /// 
    /// <description>
    /// ## 更多信息
    /// 
    /// 此模块与“添加属性”模块的区别在于：此模块只允许选择树中已经存在的属性（因此只能更改现有属性的值）；而“添加属性”模块允许为新属性任意命名（因此可以创建新属性）。
    /// </description>

    public static class MyModule
    {
        public const string Name = "更改属性";
        public const string HelpText = "更改已有属性的值。";
        public const string Author = "Giorgio Bianchini";
        public static Version Version = new Version("1.0.1");
        public const string Id = "8de06406-68e4-4bd8-97eb-2185a0dd1127";
        public const ModuleTypes ModuleType = ModuleTypes.FurtherTransformation;

        public static bool Repeatable { get; } = true;
        
        private static string Icon16Base64 = "iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAYAAAAf8/9hAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAFPSURBVDhPhZKxToRAEIZ3z9KOV4DCV8DGu4ZCC5/BkhYqCyPEwo6W0mew0ASaOxtpaLQygegDaGuN8w87mz3g4pdwMzs7/7+zcFoR5zeP2fPdZYZ8SpIkqN+OqzkaYorcQCZsKIg4jmMVBMFYdEjTVK3k5JPflycSDPSseXdkT1xVFYsQhRV+zMkXyImtmBRFod2T67rmGqLABoaNicCaaIIrRBRFuNaAKEzvDNF2XDEbOnGHZCC44sDvwOSMaV6c5P3rhwtC3/cc2YCaMoyGfGrycXzGBtcPr7wGEJdliTS34q7rMKUdEyfjE9PDNd4k0Id+6KTRioEIpmBvJiZwhRzjyJ3ur07xzxzePr/ZUHDHpmtaAwaO7iQQw0RYOnnG1ET4T3xkomqaZheGoW7bdu37vvI8b+9tz8Y+hDsJoikfxE4guJPQMsd63FlCqT9+QxHv4IDv1AAAAABJRU5ErkJggg==";
        private static string Icon24Base64 = "iVBORw0KGgoAAAANSUhEUgAAABgAAAAYCAYAAADgdz34AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsIAAA7CARUoSoAAAAJOSURBVEhLlZa/a1NRFMfPq4voolHRUZugLtU5Lg0dEtJCOzi1Ti6WUKdk6KRGHASH4CJBZ7Ud2w6FhLaWDmbJoDhYTXAW/AsE9fn9nndvuHl9P/I+cHvP/fG+33vOvZB684+2PRGZRavuPltaR59IvV5vonsSjNKhQQn9h2AoD2HyysQnsOK1Wk0KhUIwmUCj0ZAp9NVgKC+u/P72BSJrZjxGVnELyyPIYo3i5/78fIDhXbSjVqtV4RpJE+90OtLtdjUul8tSqQSf2gyEZYH4DEKKn0YrQ3Sfa4bEk1McB/LYrJFFDQgWWfujYKTMwWSXAT/MUhaXkQExZTkIRkoVJhsMPKAzEbAs2OezMXaJ/Mic3F4+2YD5CgPcl79Sui735m7qQhKjOwgDsXl0m8FIWYbpNgPcl/f+8Lu8OzjWhTTGDCDSZJqMYbKMTstjWMTaHoPn9+/IpCYjA4qj09fiA86ZsuwwNnSxb+r29CUvLZPhcKi9Grji9rU4Jkvo+GTXj8/OfkT7i3u4wTWbSRiKt9tthk+9KHEX+3p4corrpMgqMnhjD+HiiuNwTWYQKb7weEfTpwjB5n+Y5tNZRXvNPWHC4jrJDND8wWBgpAI+//jl80m+3f+qY90cQhcM/J46piLjTGoSR5L4Kf7p9XqHxWLR6/f7pXw+L7lcThcvnz8jM1cvyMutTzyu3Lp2UeddIssSR1omYRLLEkecSZhJxbVELnHlcslSlhMGJMkkU81BpAGJMskqTmINSNgkqziJ/RFxMRfJf1UyiYuI/Acrj/J+e4Qz+AAAAABJRU5ErkJggg==";
        private static string Icon32Base64 = "iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsIAAA7CARUoSoAAAAJrSURBVFhHrZaxbhoxGMd94RX6AhEo6pSpCxtkANRUyt4ueQboWhWUNeIp2qRrpbYCpDYkC0v3Vq2Q+hKdyfcz9skY4/Pl7ieZz/7udP//ffbZZMrw8t3nLxKuv11dLLeZdIbD4VjC++2oHNqAET+nL3TLmKgiDpknPhFxHpiEK97r9VS/36ebxGg00vFI2rXuGXEeKm0jrWPyQaqIu9gp6FB296GG7nQ63ZuOFPH5fK4Wi4UZ7d9nK9Dg5+/Dp3/Edrt9R3S4lNz9arXS16Gk+Fdpt9L+r9frExKtVouQm2MKXLomutx501FYdisu1XslbUxk7FbEsmPAlDtqQu7JEuf8p4kWf6zxK5BkYjAY5PtHhBcmWvyx5uCDjJi/JiBfmBtBZzy8NcCbI37uVs79DIOkVCITPv74rZMuiCAmsL+wZnbEXQpLWVQJ+YQ3rzsn6s3Zc5NOI1oBEdWbEf0DlZjYaZD9I7tZ/lGhSqSwZwBxCfpTm81mIROIj3lzNjASVKCMCdaIZceAK27nzC40a8KKkxPe8kP5U014O+QkNxASt3gmgGqwwu0hlmTCF+dl9CKMifuw8k03xxoExDHhL8yQOJ2jmHjoTRD78P0X86+jKw62Eini0LAHUEicNxFFdXr8zGS36LHko9cNMXHAgE40m838pIIkkch1KBIHDDCnHTkudaIuEyni0JCzflmHidQ599F/SGoxYSgjDtoAVDUBZcUhNwBVTDxFHHYMQKqJp865z54BSDJhqCIOQQNQZAKqisNBAxAzUYc4RA1AyASxDnHgwUm4h5ZDJXEorIDFrcQ2U11cKaUeAUPOIVFB/1rUAAAAAElFTkSuQmCC";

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
            List<string> leafNames = tree.GetLeafNames();

            return new List<(string, string)>()
            {
                /// <param name="节点：">
                /// 此参数用于选择要更改属性的节点。若只选择一个节点，则更改该节点的属性；若选择多个节点，则将属性更改应用到它们最近的共同祖先（LCA）。
                /// 节点根据其 `Name` 进行选择。
                /// </param>
                ( "节点：", "Node:[\"" + leafNames[0] +"\",\"" + leafNames[^1] + "\"]" ),

                ( "属性", "Group:3" ),
                
                /// <param name="属性：">
                /// 要更改的属性。若所选节点没有所选属性（该属性必须存在于树的其他位置），则将该属性添加到所选节点。
                /// </param>
                ( "属性：", "AttributeSelector:Name" ),
                
                /// <param name="属性类型：">
                /// 属性的类型（可以与属性当前的类型不同）。
                /// </param>
                ( "属性类型：", "AttributeType:String"),
                
                /// <param name="新值：">
                /// 属性的新值。此值应与[属性类型](#属性类型)一致，即属性类型为 `String` 时输入文本字符串，为 `Number` 时输入（十进制）数字。
                /// </param>
                ( "新值：", "TextBox:"),
                
                /// <param name="应用">
                /// 此按钮将其他参数的更改应用到树，并触发重新绘图。
                /// </param>
                ( "应用", "Button:" ),
            };
        }

        public static bool OnParameterChange(object tree, Dictionary<string, object> previousParameterValues, Dictionary<string, object> currentParameterValues, out Dictionary<string, ControlStatus> controlStatus, out Dictionary<string, object> parametersToChange)
        {
            controlStatus = new Dictionary<string, ControlStatus>();
            parametersToChange = new Dictionary<string, object>() { { "应用", false } };

            if ((string)previousParameterValues["属性："] != (string)currentParameterValues["属性："])
            {
                string attributeName = (string)currentParameterValues["属性："];

                string attrType = ((TreeNode)tree).GetAttributeType(attributeName);

                if (!string.IsNullOrEmpty(attrType) && previousParameterValues["属性类型："] == currentParameterValues["属性类型："])
                {
                    parametersToChange.Add("属性类型：", attrType);
                }
            }

            return (bool)currentParameterValues["应用"];
        }

        public static void Transform(ref TreeNode tree, Dictionary<string, object> parameterValues, Action<double> progressAction)
        {
            string[] nodeElements = (string[])parameterValues["节点："];

            TreeNode node = tree.GetLastCommonAncestor(nodeElements);

            if (node == null)
            {
                throw new Exception("找不到指定的节点！如果您更改了某些节点的 Name，请重新选择节点！");
            }

            string attributeName = (string)parameterValues["属性："];

            string attrType = (string)parameterValues["属性类型："];

            string attrValue = (string)parameterValues["新值："];

            if (attributeName == "Name" && attrType == "String")
            {
                node.Name = attrValue;
            }
            else if (attributeName == "Support" && attrType == "Number")
            {
                node.Support = double.Parse(attrValue);
            }
            else if (attributeName == "Length" && attrType == "Number")
            {
                node.Length = double.Parse(attrValue);
            }
            else if (!string.IsNullOrEmpty(attrType))
            {
                if (attrType == "String")
                {
                    node.Attributes[attributeName] = attrValue;
                }
                else if (attrType == "Number")
                {
                    node.Attributes[attributeName] = double.Parse(attrValue);
                }
            }
        }
    }
}
