using System;
using System.Collections.Generic;
using PhyloTree;
using TreeViewer;
using VectSharp;
using System.Runtime.InteropServices;
using System.Linq;

namespace abab85a0b90e04859b03140891293c7d7
{
    public static class MyModule
    {
        public const string Name = "剪枝并重新嫁接";
        public const string HelpText = "剪除子树，并将其重新嫁接到树上的另一位置。";
        public const string Author = "Giorgio Bianchini";
        public static Version Version = new Version("1.0.0");
        public const ModuleTypes ModuleType = ModuleTypes.FurtherTransformation;

        public const string Id = "bab85a0b-90e0-4859-b031-40891293c7d7";

        public static bool Repeatable { get; } = true;

        private static string Icon16Base64 = "iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAYAAAAf8/9hAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAClSURBVDhPY2TAAYqKiv5DmXgBigHomvr6+nBagBUgG0CsC1igNFYAMgTZFQQNxabAq3ajAxD/B9FQIRQANh1ZI7KNUE37ITwwcNzW7H8AygYDJiiNK8CQNYMAOh8CYC7A5UeQF6BMDAB3AbmABd1WdD5RsYBTAgrweQFvOoABYMjjdwU+F8Bsh9HoauEuwGXIDSgNAoS8ihUQcgG2xIMXoBrAwAAAeehW+Yx1StQAAAAASUVORK5CYII=";
        private static string Icon24Base64 = "iVBORw0KGgoAAAANSUhEUgAAABgAAAAYCAYAAADgdz34AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAD+SURBVEhLtZQxDsIwDEXTio2LcAtgZeEu2RFU7LkLC2vhFlyEGeI0loxlN05U3uImrRx/f6edM+C9v8RwnlZ19DmWaEoOiAq0ikMIJsUUTUFzxRxNwQciVozrFqweDDkCAxycD6f7IiYFlMPptothnFZuf78eH/lZxKogwZIDY95TwR4Xp0ZITlGVoALL1GjJAfXdKsfE3NTECqma9J7uaVR50MLfD/hpEUdqFR/d0iXslQ+KF8hKRw+QLpZElcnWpK00mQyVW6oHZk3m8NbQdWy1+DdYckzFv0GqpDRqyGu9TZEr2LyfEBLcU1Sw2FhyTEYhBQ/ELizpgdAF575beGw3Mj7ksQAAAABJRU5ErkJggg==";
        private static string Icon32Base64 = "iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAE7SURBVFhH7ZY9DsIwDIXbio2LcAtgZeEu3RFU7L0LC2vhFlyEucStE0Vp4sRp+jPwSZVxKTh+eQ7kGZOyLG8iXPtsPAVGDsmKA04FfJ3Wdc1WzwalQNJO2QgFWrgwVbjuxxLjgaRQHui6NPc6ZfdAjAIVRp0KFoqLtb3vhK2AjdPlcRCh6bPs+LyfX/jay2gPGMWBBu8FoboTHVvnnlLAUlwnSAldAdbce4oDQUoMtkAzkw+quCTkmR4wnT5iZu5DdNvChWkwix9E/wVsMDoJ8YFpWo53CsJsrCM1ltwsHjiCA+QEiMOH9fmCMfeTsLgJVedyK1Jvgfhe8r9lMgWgsGP/yd8Y7xj6MDt3KeFSdn0e4PLZ7rtoKrD7viEoQhSY5eBJDnQsuwbMHJSl1F2PB6bC5605FCC8lWU/DtuWwKr9zZ8AAAAASUVORK5CYII=";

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

        public static List<(string, string)> GetGlobalSettings()
        {
            return new List<(string, string)>()
            {

            };
        }

        public static List<(string, string)> GetParameters(TreeNode tree)
        {
            List<string> leafNames = tree.GetLeafNames();

            return new List<(string, string)>()
            {
                /// <param name="Subtree:">
                /// 此参数确定要剪除并重新嫁接的子树。如果只选中一个节点，则剪除该节点；
                /// 如果选中多个节点，则剪除这些节点的最近共同祖先（LCA）。节点根据其 `Name` 选择。
                ///
                ///
                /// </param>
                ("Subtree:", "Node:[\"" + leafNames[0] +"\",\"" + leafNames[^1] + "\"]"),
                
                /// <param name="New sibling:">
                /// 此参数确定[子树](#subtree)重新嫁接到树上的位置。如果只选中一个节点，则使用该节点；
                /// 如果选中多个节点，则使用这些节点的最近共同祖先（LCA）。节点根据其 `Name` 选择。
                ///
                ///
                ///
                /// </param>
                ("New sibling:", "Node:[\"" + leafNames[0] +"\",\"" + leafNames[^1] + "\"]"),
                
                /// <param name="Position:">
                /// 此参数确定[子树](#subtree)在通向[新兄弟节点](#new-sibling)的枝上的相对嫁接位置。
                /// 如果值为 `0`，则会创建多叉；如果值为 `1`，则[子树](#subtree)会作为[新兄弟节点](#new-sibling)的后代嫁接。
                ///
                /// </param>
                ( "Position:", "Slider:0.5[\"0\",\"1\",\"{0:P0}\"]" ),
                
                /// <param name="Apply">
                /// 此按钮将更改应用到其他参数，并触发树图重绘。
                /// </param>
                ( "Apply", "Button:" )
            };
        }

        public static bool OnParameterChange(object tree, Dictionary<string, object> previousParameterValues, Dictionary<string, object> currentParameterValues, out Dictionary<string, ControlStatus> controlStatus, out Dictionary<string, object> parametersToChange)
        {
            controlStatus = new Dictionary<string, ControlStatus>();
            parametersToChange = new Dictionary<string, object>() { { "Apply", false } };

            return (bool)currentParameterValues["Apply"];
        }

        public static void Transform(ref TreeNode tree, Dictionary<string, object> parameterValues, Action<double> progressAction)
        {
            string[] subtreeElements = (string[])parameterValues["Subtree:"];
            string[] newSiblingElements = (string[])parameterValues["New sibling:"];
            double position = (double)parameterValues["Position:"];

            TreeNode subtree = tree.GetLastCommonAncestor(subtreeElements);

            TreeNode newSibling = tree.GetLastCommonAncestor(newSiblingElements);

            if (subtree == null)
            {
                throw new Exception("无法在树上找到指定的子树！");
            }

            if (newSibling == null)
            {
                throw new Exception("无法在树上找到新的嫁接位置！");
            }

            if (subtree != null && newSibling != null)
            {
                if (!subtree.GetChildrenRecursiveLazy().Contains(newSibling) && subtree.Parent != newSibling.Parent)
                {
                    subtree.Parent.Children.Remove(subtree);

                    if (subtree.Parent.Children.Count == 1)
                    {
                        TreeNode parent = subtree.Parent;
                        TreeNode otherChild = subtree.Parent.Children[0];
                        if (parent.Parent != null)
                        {
                            int index = parent.Parent.Children.IndexOf(parent);

                            if (index >= 0)
                            {
                                parent.Parent.Children[index] = otherChild;
                                otherChild.Length += parent.Length;
                                otherChild.Parent = parent.Parent;
                            }
                        }
                        else
                        {
                            if (parent.Length > 0)
                            {
                                otherChild.Length += parent.Length;
                            }

                            foreach (KeyValuePair<string, object> kvp in parent.Attributes)
                            {
                                if (Guid.TryParse(kvp.Key, out _) && !otherChild.Attributes.ContainsKey(kvp.Key))
                                {
                                    otherChild.Attributes[kvp.Key] = kvp.Value;
                                }
                            }

                            otherChild.Parent = null;
                            tree = otherChild;
                        }
                    }

                    if (newSibling.Parent != null)
                    {
                        if (position > 0 && position < 1)
                        {
                            TreeNode newNode = new TreeNode(newSibling.Parent);
                            newNode.Length = newSibling.Length * position;
                            newSibling.Length *= 1 - position;

                            newSibling.Parent.Children.Remove(newSibling);
                            newSibling.Parent = newNode;
                            newNode.Children.Add(newSibling);
                            newNode.Parent.Children.Add(newNode);

                            newNode.Children.Add(subtree);
                            subtree.Parent = newNode;
                        }
                        else if (position == 0)
                        {
                            newSibling.Parent.Children.Add(subtree);
                            subtree.Parent = newSibling.Parent;
                        }
                        else if (position == 1)
                        {
                            newSibling.Children.Add(subtree);
                            subtree.Parent = newSibling;
                        }
                    }
                    else
                    {
                        if (position > 0 && position < 1)
                        {
                            TreeNode newNode = new TreeNode(null);
                            newNode.Length = newSibling.Length * position;
                            newSibling.Length *= 1 - position;

                            newSibling.Parent = newNode;
                            newNode.Children.Add(newSibling);

                            newNode.Children.Add(subtree);
                            subtree.Parent = newNode;

                            tree = newNode;
                        }
                        else if (position == 0)
                        {
                            TreeNode newRoot = new TreeNode(null);
                            newRoot.Children.Add(tree);
                            tree.Parent = newRoot;
                            newRoot.Children.Add(subtree);
                            subtree.Parent = newRoot;
                            tree = newRoot;
                        }
                        else if (position == 1)
                        {
                            newSibling.Children.Add(subtree);
                            subtree.Parent = newSibling;
                        }
                    }
                }
                else
                {
                    throw new Exception("不能将节点重新嫁接到其某个后代上！");
                }
            }
        }
    }
}

