/*
    TreeViewer - Cross-platform software to draw phylogenetic trees
    Copyright (C) 2021  Giorgio Bianchini
 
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
using System.Linq;
using System.Reflection;
using TreeViewer;
using Markdig;
using System.IO.Compression;
using Mono.Options;

namespace BuildRepositoryModuleDatabase
{
    class Program
    {
        static int Main(string[] args)
        {
            bool showHelp = false;
            bool showUsage = false;
            bool installModules = true;
            bool verifyOnly = false;
            bool manualsOnly = false;

            string rootPath = null;
            string privateKeyFile = null;

            OptionSet argParser = new OptionSet()
            {
                { "h|help", "显示此帮助信息并退出。", v => { showHelp = v != null; } },
                { "r|root=", "仓库根目录的路径。必填。", v => { rootPath = v; } },
                { "k|key=", "用于对模块签名的私钥文件路径。签名构建时必填。", v => { privateKeyFile = v; } },
                { "no-install", "仅构建仓库，不修改当前用户的模块列表和缓存。", v => { installModules = v == null; } },
                { "manuals-only", "仅从当前源码渲染中文 PDF 手册，不签名、不导出模块包、不修改索引或用户模块。", v => { manualsOnly = v != null; } },
                { "verify", "验证仓库中的模块签名、中文元数据和 PDF 手册，不修改任何文件。", v => { verifyOnly = v != null; } },
            };

            List<string> unrecognised = argParser.Parse(args);

            if (unrecognised.Count > 0)
            {
                Console.WriteLine();
                Console.WriteLine("未知参数：" + unrecognised.Aggregate((a, b) => a + " " + b));
                showUsage = true;
            }

            if (manualsOnly && verifyOnly)
            {
                Console.WriteLine();
                Console.WriteLine("--manuals-only 与 --verify 不能同时使用！");
                showUsage = true;
            }

            if (manualsOnly)
            {
                installModules = false;
            }

            if (string.IsNullOrEmpty(rootPath) && !showHelp)
            {
                Console.WriteLine();
                Console.WriteLine("必须指定根目录路径！");
                showUsage = true;
            }

            if (string.IsNullOrEmpty(privateKeyFile) && !showHelp && !verifyOnly && !manualsOnly)
            {
                Console.WriteLine();
                Console.WriteLine("必须指定私钥文件！");
                showUsage = true;
            }

            if (showUsage || showHelp)
            {
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine("BuildRepositoryModuleDatabase");
                Console.WriteLine();
                Console.WriteLine("用法：");
                Console.WriteLine();
                Console.WriteLine("  BuildRepositoryModuleDatabase {-h|--help}");
                Console.WriteLine("  BuildRepositoryModuleDatabase --root <root_path> --key <key_file> [--no-install]");
                Console.WriteLine("  BuildRepositoryModuleDatabase --root <root_path> --manuals-only");
                Console.WriteLine("  BuildRepositoryModuleDatabase --root <root_path> --verify");
            }

            if (showHelp)
            {
                Console.WriteLine();
                Console.WriteLine("选项：");
                Console.WriteLine();
                argParser.WriteOptionDescriptions(Console.Out);
                return 0;
            }

            if (showUsage)
            {
                return 64;
            }

            System.Threading.Thread.CurrentThread.CurrentUICulture = System.Globalization.CultureInfo.InvariantCulture;
            System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

            if (verifyOnly)
            {
                return VerifyRepository(rootPath);
            }

            Directory.SetCurrentDirectory(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location));

            string[] files = Directory.GetFiles(Path.Combine(rootPath, "src", "Modules"), "*.cs");

            VectSharp.SVG.Parser.ParseImageURI = VectSharp.MuPDFUtils.ImageURIParser.Parser(VectSharp.SVG.Parser.ParseSVGURI);

            if (installModules)
            {
                File.Delete(Modules.ModuleListPath);
            }

            TreeViewer.ModuleMetadata[] modules = new TreeViewer.ModuleMetadata[files.Length];

            if (!Directory.Exists("references"))
            {
                Directory.CreateDirectory("references");
            }

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine();
            Console.WriteLine("正在编译模块...");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Gray;

            for (int i = 0; i < files.Length; i++)
            {
                Console.WriteLine(Path.GetFileName(files[i]));
                if (!File.Exists(Path.Combine(rootPath, "src", "Modules", "references", Path.GetFileName(files[i]) + ".references")))
                {
                    References[Path.GetFileName(files[i])] = new List<string>(baseReferences);
                }
                else
                {
                    References[Path.GetFileName(files[i])] = new List<string>(File.ReadAllLines(Path.Combine(rootPath, "src", "Modules", "references", Path.GetFileName(files[i]) + ".references")));
                }

                bool compiledWithoutErrors = false;

                while (!compiledWithoutErrors)
                {
                    try
                    {
                        modules[i] = TreeViewer.ModuleMetadata.CreateFromSource(File.ReadAllText(files[i]), References[Path.GetFileName(files[i])].ToArray());
                        compiledWithoutErrors = true;
                    }
                    catch (Exception e)
                    {
                        HashSet<string> newReferences = new HashSet<string>();

                        string msg = e.Message;

                        while (msg.Contains("You must add a reference to assembly '"))
                        {
                            msg = msg.Substring(msg.IndexOf("You must add a reference to assembly '") + "You must add a reference to assembly '".Length);
                            newReferences.Add(msg.Substring(0, msg.IndexOf(",")));
                        }

                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine();
                        Console.WriteLine(e.Message.Replace("You must add a reference to assembly '", "必须添加对程序集的引用：'"));
                        Console.WriteLine();
                        Console.ForegroundColor = ConsoleColor.Gray;

                        if (newReferences.Count == 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.Write("需要添加哪些引用？ ");
                            Console.ForegroundColor = ConsoleColor.Gray;
                            string[] newRefs = Console.ReadLine().Split(',');

                            foreach (string sr in newRefs)
                            {
                                string refName = sr.Trim();
                                if (refName.EndsWith(".dll"))
                                {
                                    refName = refName.Substring(0, refName.Length - 4);
                                }

                                newReferences.Add(refName);
                            }
                            Console.WriteLine();
                        }

                        Console.WriteLine("正在添加引用：");

                        foreach (string sr in newReferences)
                        {
                            References[Path.GetFileName(files[i])].Add(sr + ".dll");
                            Console.WriteLine("\t" + sr + ".dll");
                        }

                    }
                }
                File.WriteAllLines(Path.Combine(rootPath, "src", "Modules", "references", Path.GetFileName(files[i]) + ".references"), References[Path.GetFileName(files[i])]);
            }

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine();
            Console.WriteLine("正在检查不必要的引用...");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Gray;

            for (int i = 0; i < files.Length; i++)
            {
                Console.WriteLine(Path.GetFileName(files[i]));

                List<string> toBeRemoved = new List<string>();
                List<string> originalReferences = References[Path.GetFileName(files[i])];

                for (int j = 0; j < originalReferences.Count; j++)
                {
                    List<string> currentReferences = new List<string>(originalReferences);
                    currentReferences.Remove(originalReferences[j]);

                    try
                    {
                        TreeViewer.ModuleMetadata.CreateFromSource(File.ReadAllText(files[i]), currentReferences.ToArray());
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("\t正在移除 " + originalReferences[j]);
                        Console.ForegroundColor = ConsoleColor.Gray;
                        toBeRemoved.Add(originalReferences[j]);
                    }
                    catch
                    {

                    }
                }

                for (int j = 0; j < toBeRemoved.Count; j++)
                {
                    References[Path.GetFileName(files[i])].Remove(toBeRemoved[j]);
                }

                File.WriteAllLines(Path.Combine(rootPath, "src", "Modules", "references", Path.GetFileName(files[i]) + ".references"), References[Path.GetFileName(files[i])]);
            }

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine();
            Console.WriteLine("正在导出模块并渲染手册...");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Gray;


            Directory.CreateDirectory(Path.Combine(rootPath, "Modules"));

            VectSharp.Markdown.MarkdownRenderer renderer = new VectSharp.Markdown.MarkdownRenderer() { BaseFontSize = 12 };

            string windowsFonts = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Fonts");
            string[] chineseFonts = new[]
            {
                Path.Combine(windowsFonts, "msyh.ttc"),
                Path.Combine(windowsFonts, "msyhbd.ttc"),
                Path.Combine(windowsFonts, "simhei.ttf"),
                Path.Combine(windowsFonts, "simsun.ttc"),
                "/System/Library/Fonts/PingFang.ttc",
                "/usr/share/fonts/opentype/noto/NotoSansCJK-Regular.ttc",
                "/usr/share/fonts/truetype/wqy/wqy-microhei.ttc",
                "Microsoft YaHei",
                "PingFang SC",
                "Noto Sans CJK SC",
                "WenQuanYi Micro Hei"
            };
            VectSharp.FontFamily chineseFont = VectSharp.FontFamily.ResolveFontFamily(chineseFonts[0], VectSharp.FontFamily.StandardFontFamilies.Helvetica, chineseFonts.Skip(1).ToArray());
            renderer.RegularFontFamily = chineseFont;
            renderer.BoldFontFamily = chineseFont;
            renderer.ItalicFontFamily = chineseFont;
            renderer.BoldItalicFontFamily = chineseFont;
            renderer.CodeFont = chineseFont;

            Func<string, string, (string, bool)> imageUriResolver = renderer.ImageUriResolver;

            List<string> imagesToDelete = new List<string>();

            Dictionary<string, string> imageCache = new Dictionary<string, string>();

            renderer.ImageUriResolver = (imageUri, baseUri) =>
            {
                if (!imageCache.TryGetValue(baseUri + "|||" + imageUri, out string cachedImage))
                {
                    if (!imageUri.StartsWith("data:"))
                    {
                        bool wasDownloaded;

                        (cachedImage, wasDownloaded) = imageUriResolver(imageUri, baseUri);

                        if (wasDownloaded)
                        {
                            imagesToDelete.Add(cachedImage);
                        }

                        imageCache.Add(baseUri + "|||" + imageUri, cachedImage);
                    }
                    else
                    {
                        string tempFile = Path.GetTempFileName();
                        if (File.Exists(tempFile))
                        {
                            File.Delete(tempFile);
                        }

                        Directory.CreateDirectory(tempFile);

                        string uri = imageUri;

                        string mimeType = uri.Substring(uri.IndexOf(":") + 1, uri.IndexOf(";") - uri.IndexOf(":") - 1);

                        string type = uri.Substring(uri.IndexOf(";") + 1, uri.IndexOf(",") - uri.IndexOf(";") - 1);

                        if (mimeType == "image/svg+xml")
                        {
                            int offset = uri.IndexOf(",") + 1;

                            string data;

                            switch (type)
                            {
                                case "base64":
                                    data = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(uri.Substring(offset)));
                                    break;
                            }
                        }

                        VectSharp.Page pag = VectSharp.SVG.Parser.ParseImageURI(imageUri, true);
                        VectSharp.SVG.SVGContextInterpreter.SaveAsSVG(pag, Path.Combine(tempFile, "temp.svg"));

                        imagesToDelete.Add(Path.Combine(tempFile, "temp.svg"));

                        cachedImage = Path.Combine(tempFile, "temp.svg");

                        imageCache.Add(baseUri + "|||" + imageUri, cachedImage);
                    }
                }
                else
                {
                    Console.WriteLine("正在从缓存中获取 {0}。", imageUri);
                }

                return (cachedImage, false);
            };


            List<ModuleHeader> moduleHeaders = new List<ModuleHeader>();

            foreach (TreeViewer.ModuleMetadata module in modules)
            {
                Directory.CreateDirectory(Path.Combine(rootPath, "Modules", module.Id));
                string modulePath = Path.Combine(rootPath, "Modules", module.Id, module.Id + ".v" + module.Version.ToString() + ".json.zip");
                if (!manualsOnly)
                {
                    module.Sign(privateKeyFile);
                    module.Export(modulePath, true, true, true);
                }

                string markdownSource = module.BuildReadmeMarkdown();

                Console.WriteLine("正在渲染 {0} - {1}", module.Name, module.Id);

                Markdig.Syntax.MarkdownDocument markdownDocument = Markdig.Markdown.Parse(markdownSource, new Markdig.MarkdownPipelineBuilder().UseGridTables().UsePipeTables().UseEmphasisExtras().UseGenericAttributes().UseAutoIdentifiers().UseAutoLinks().UseTaskLists().UseListExtras().UseCitations().UseMathematics().Build());

                VectSharp.Document doc = renderer.Render(markdownDocument, out Dictionary<string, string> linkDestinations);
                VectSharp.PDF.PDFContextInterpreter.SaveAsPDF(doc, Path.Combine(rootPath, "Modules", module.Id, "Readme.pdf"), linkDestinations: linkDestinations);

                if (installModules)
                {
                    TreeViewer.ModuleMetadata.Install(modulePath, true, false);
                }

                ModuleHeader header = new ModuleHeader(module);
                moduleHeaders.Add(header);
            }

            foreach (string imageFile in imagesToDelete)
            {
                System.IO.File.Delete(imageFile);
                System.IO.Directory.Delete(System.IO.Path.GetDirectoryName(imageFile));
            }

            if (manualsOnly)
            {
                Console.WriteLine("已渲染 {0} 份中文模块手册；未修改模块包、签名、索引或用户模块。", modules.Length);
                return 0;
            }

            string serializedModuleHeaders = System.Text.Json.JsonSerializer.Serialize(moduleHeaders, Modules.DefaultSerializationOptions);
            using (FileStream fs = new FileStream(Path.Combine(rootPath, "Modules", "modules.json.gz"), FileMode.Create))
            {
                using (GZipStream compressionStream = new GZipStream(fs, CompressionLevel.Optimal))
                {
                    using (StreamWriter sw = new StreamWriter(compressionStream))
                    {
                        sw.Write(serializedModuleHeaders);
                    }
                }
            }

            using (StreamWriter sw = new StreamWriter(Path.Combine(rootPath, "Modules", "Readme.md")))
            {
                sw.WriteLine("# 模块仓库");
                sw.WriteLine();
                sw.WriteLine("此文件夹包含由 TreeViewer 开发者维护的模块集合。所有模块在加入此仓库前均经过签名和测试。");
                sw.WriteLine();
                sw.WriteLine("可在模块管理器窗口中使用 `从仓库加载...` 或 `从仓库安装...` 选项加载或安装模块。");
                sw.WriteLine("也可以下载模块的 `json.zip` 文件，然后使用 `加载...` 或 `安装...` 选项手动加载或安装。");
                sw.WriteLine();
                sw.WriteLine("单击任何模块的名称，即可打开包含该模块手册和 `json.zip` 文件的文件夹。");
                sw.WriteLine();
                sw.WriteLine("## 当前可用模块列表");
                sw.WriteLine();

                foreach (ModuleHeader header in moduleHeaders)
                {
                    sw.WriteLine("<br />");
                    sw.WriteLine();
                    sw.WriteLine("### [" + header.Name + "](" + header.Id + ")");
                    sw.WriteLine();
                    sw.WriteLine("_版本 " + header.Version.ToString() + "，作者 " + header.Author + "_");
                    sw.WriteLine();
                    sw.WriteLine("**说明**：" + header.HelpText);
                    sw.WriteLine();
                    sw.WriteLine("**模块类型**：" + header.ModuleType.ToString());
                    sw.WriteLine();
                    sw.WriteLine("**模块 ID**：`" + header.Id + "`");
                    sw.WriteLine();
                }
            }

            return 0;
        }

        private static int VerifyRepository(string rootPath)
        {
            string[] packages = Directory.GetFiles(Path.Combine(rootPath, "Modules"), "*.json.zip", SearchOption.AllDirectories);
            int sourceCount = Directory.GetFiles(Path.Combine(rootPath, "src", "Modules"), "*.cs").Length;
            int failures = 0;
            int invalidPackages = 0;

            foreach (string package in packages)
            {
                try
                {
                    using ZipArchive archive = ZipFile.OpenRead(package);
                    ZipArchiveEntry entry = archive.GetEntry("Module.json");
                    if (entry == null)
                    {
                        throw new Exception("缺少 Module.json");
                    }
                    using StreamReader reader = new StreamReader(entry.Open());
                    ModuleMetadata module = System.Text.Json.JsonSerializer.Deserialize<ModuleMetadata>(reader.ReadToEnd(), Modules.DefaultSerializationOptions);
                    string pdfPath = Path.Combine(Path.GetDirectoryName(package), "Readme.pdf");
                    bool hasPdf = File.Exists(pdfPath);
                    if (hasPdf)
                    {
                        using FileStream pdf = File.OpenRead(pdfPath);
                        hasPdf = pdf.Length >= 5 && pdf.ReadByte() == '%' && pdf.ReadByte() == 'P' && pdf.ReadByte() == 'D' && pdf.ReadByte() == 'F' && pdf.ReadByte() == '-';
                    }
                    bool hasChinese = module.HelpText != null && module.HelpText.Any(c => c >= '\u4e00' && c <= '\u9fff');
                    bool signatureVerified = module.VerifySignature();
                    if (!signatureVerified || !hasPdf || !hasChinese)
                    {
                        failures++;
                        invalidPackages++;
                        Console.WriteLine("验证失败：{0}（签名：{1}，PDF：{2}，中文：{3}）", module.Id, signatureVerified, hasPdf, hasChinese);
                    }
                }
                catch (Exception error)
                {
                    failures++;
                    invalidPackages++;
                    Console.WriteLine("验证失败：{0}：{1}", package, error.Message);
                }
            }

            if (packages.Length != sourceCount)
            {
                failures++;
                Console.WriteLine("模块数量不一致：源码 {0}，模块包 {1}", sourceCount, packages.Length);
            }

            Console.WriteLine("已验证 {0}/{1} 个模块包", packages.Length - invalidPackages, packages.Length);
            return failures == 0 ? 0 : 1;
        }

        private static void CopyDirectory(string sourceDirectory, string targetDirectoryParent)
        {
            Directory.CreateDirectory(Path.Combine(targetDirectoryParent, Path.GetFileName(sourceDirectory)));

            foreach (string file in Directory.GetFiles(sourceDirectory, "*"))
            {
                File.Copy(file, Path.Combine(targetDirectoryParent, Path.GetFileName(sourceDirectory), Path.GetFileName(file)), true);
            }

            foreach (string directory in Directory.GetDirectories(sourceDirectory, "*"))
            {
                CopyDirectory(directory, Path.Combine(targetDirectoryParent, Path.GetFileName(sourceDirectory)));
            }
        }

        static List<string> baseReferences = new List<string>() { "System.Runtime.dll", "System.Private.CoreLib.dll", "netstandard.dll", "System.Collections.dll", "TreeViewer.dll" };

        static Dictionary<string, List<string>> References = new Dictionary<string, List<string>>()
        {

        };
    }
}
