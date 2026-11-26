// TreeViewer 2.2.0 Chinese Localization
// SPDX-License-Identifier: AGPL-3.0-only

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Presenters;
using Avalonia.Data;
using Avalonia.VisualTree;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace TreeViewer
{
    public class Zh
    {
        private static readonly Dictionary<string, string> Translations = new Dictionary<string, string>(StringComparer.Ordinal);
        private static readonly Dictionary<string, string> NormalizedTranslations = new Dictionary<string, string>(StringComparer.Ordinal);
        private static readonly List<(Regex Pattern, string Template, int[] PlaceholderIndices)> Templates = new List<(Regex, string, int[])>();
        private static readonly HashSet<(AvaloniaObject, AvaloniaProperty)> Updating = new HashSet<(AvaloniaObject, AvaloniaProperty)>();
        private static readonly Regex PLACEHOLDER = new Regex(@"(?<!\{)\{(\d+)(?:,[^}:]+)?(?::[^}]+)?\}(?!\})", RegexOptions.Compiled);
        private static bool initialized;
        private static bool translationsLoaded;
        private static readonly object TranslationLock = new object();

        public static readonly AttachedProperty<bool> NoTranslateProperty =
            AvaloniaProperty.RegisterAttached<Zh, Control, bool>("NoTranslate", false, true);

        public static readonly AttachedProperty<bool> NoTranslateItemsProperty =
            AvaloniaProperty.RegisterAttached<Zh, ItemsControl, bool>("NoTranslateItems", false, true);

        public static bool GetNoTranslate(Control control) => control.GetValue(NoTranslateProperty);
        public static void SetNoTranslate(Control control, bool value) => control.SetValue(NoTranslateProperty, value);

        public static bool GetNoTranslateItems(ItemsControl control) => control.GetValue(NoTranslateItemsProperty);
        public static void SetNoTranslateItems(ItemsControl control, bool value) => control.SetValue(NoTranslateItemsProperty, value);

        public static void Initialize()
        {
            if (initialized)
            {
                return;
            }

            initialized = true;
            EnsureTranslationsLoaded();

            TextBlock.TextProperty.Changed.AddClassHandler<TextBlock>((sender, e) => Apply(sender, TextBlock.TextProperty, e.NewValue));
            ContentControl.ContentProperty.Changed.AddClassHandler<ContentControl>((sender, e) => Apply(sender, ContentControl.ContentProperty, e.NewValue));
            HeaderedContentControl.HeaderProperty.Changed.AddClassHandler<HeaderedContentControl>((sender, e) => Apply(sender, HeaderedContentControl.HeaderProperty, e.NewValue));
            Window.TitleProperty.Changed.AddClassHandler<Window>((sender, e) => Apply(sender, Window.TitleProperty, e.NewValue));
            NativeMenuItem.HeaderProperty.Changed.AddClassHandler<NativeMenuItem>((sender, e) => Apply(sender, NativeMenuItem.HeaderProperty, e.NewValue));
            TextBox.WatermarkProperty.Changed.AddClassHandler<TextBox>((sender, e) => Apply(sender, TextBox.WatermarkProperty, e.NewValue));
            ToolTip.TipProperty.Changed.AddClassHandler<Control>((sender, e) => Apply(sender, ToolTip.TipProperty, e.NewValue));
            ToggleSwitch.OnContentProperty.Changed.AddClassHandler<ToggleSwitch>((sender, e) => Apply(sender, ToggleSwitch.OnContentProperty, e.NewValue));
            ToggleSwitch.OffContentProperty.Changed.AddClassHandler<ToggleSwitch>((sender, e) => Apply(sender, ToggleSwitch.OffContentProperty, e.NewValue));
            TrimmedTextBox.TextProperty.Changed.AddClassHandler<TrimmedTextBox>((sender, e) => Apply(sender, TrimmedTextBox.TextProperty, e.NewValue));
        }

        /// <summary>
        /// Retained for compatibility. User data must be protected on its display control with
        /// <see cref="SetNoTranslate"/> or <see cref="SetNoTranslateItems"/> instead of a global string exclusion.
        /// </summary>
        [Obsolete]
        public static void AddUserData(IEnumerable<string> values)
        {
        }

        public static string NodeList(IEnumerable<string> names)
        {
            string[] values = names.ToArray();
            return (values.Length > 1 ? T("Last common ancestor of:") : "") + string.Join(", ", values);
        }

        public static void ConfigureMarkdownRenderer(VectSharp.Markdown.MarkdownRenderer renderer)
        {
            renderer.RegularFontFamily = Modules.UIVectSharpFontFamily;
            renderer.ItalicFontFamily = Modules.UIVectSharpFontFamilyItalic;
            renderer.BoldFontFamily = Modules.UIVectSharpFontFamilyBold;
            renderer.BoldItalicFontFamily = Modules.UIVectSharpFontFamilyBoldItalic;
        }

        private static void EnsureTranslationsLoaded()
        {
            if (translationsLoaded)
            {
                return;
            }

            lock (TranslationLock)
            {
                if (!translationsLoaded)
                {
                    LoadTranslations();
                    translationsLoaded = true;
                }
            }
        }

        private static void LoadTranslations()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            string[] resourceNames = assembly.GetManifestResourceNames()
                .Where(name => name.Contains(".Assets.Localization.") && name.EndsWith(".json"))
                .OrderBy(name => name.Contains("ui-csharp.json") ? 3 : name.Contains("ui-xaml.json") ? 2 : 1)
                .ToArray();

            foreach (string resourceName in resourceNames)
            {
                using Stream stream = assembly.GetManifestResourceStream(resourceName);
                using JsonDocument document = JsonDocument.Parse(stream);
                foreach (JsonProperty property in document.RootElement.EnumerateObject())
                {
                    if (property.Value.ValueKind == JsonValueKind.String)
                    {
                        Translations[property.Name] = property.Value.GetString();
                    }
                }
            }

            foreach (KeyValuePair<string, string> translation in Translations)
            {
                string normalized = Normalize(translation.Key);
                if (!NormalizedTranslations.ContainsKey(normalized) || translation.Key == normalized)
                {
                    NormalizedTranslations[normalized] = translation.Value;
                }
            }

            foreach (KeyValuePair<string, string> translation in Translations.Where(pair => PLACEHOLDER.IsMatch(pair.Key)))
            {
                Match[] placeholders = PLACEHOLDER.Matches(translation.Key).Cast<Match>().ToArray();
                int[] placeholderIndices = placeholders.Select(match => int.Parse(match.Groups[1].Value)).ToArray();
                string pattern = Regex.Escape(translation.Key);
                foreach (Match placeholder in placeholders)
                {
                    string escapedPlaceholder = Regex.Escape(placeholder.Value);
                    pattern = pattern.Replace(escapedPlaceholder, "(.*?)");
                }

                Templates.Add((new Regex("^" + pattern + "$", RegexOptions.Singleline, TimeSpan.FromMilliseconds(100)), translation.Value, placeholderIndices));
            }

            Templates.Sort((a, b) =>
            {
                int lengthComparison = b.Pattern.ToString().Length.CompareTo(a.Pattern.ToString().Length);
                return lengthComparison != 0 ? lengthComparison : StringComparer.Ordinal.Compare(a.Template, b.Template);
            });
        }

        private static string Normalize(string text) => Regex.Replace(text.Trim(), @"\s+", " ");

        private static string PreserveOuterWhitespace(string text, string translation)
        {
            int start = text.Length - text.TrimStart().Length;
            int end = text.Length - text.TrimEnd().Length;
            return text.Substring(0, start) + translation + text.Substring(text.Length - end);
        }

        public static string T(string text)
        {
            EnsureTranslationsLoaded();

            if (string.IsNullOrEmpty(text))
            {
                return text;
            }

            if (Translations.TryGetValue(text, out string exact))
            {
                return exact;
            }

            if (NormalizedTranslations.TryGetValue(Normalize(text), out string normalized))
            {
                return PreserveOuterWhitespace(text, normalized);
            }

            foreach ((Regex pattern, string template, int[] placeholderIndices) in Templates)
            {
                Match match;
                try
                {
                    match = pattern.Match(text);
                }
                catch (RegexMatchTimeoutException)
                {
                    return text;
                }

                if (match.Success)
                {
                    object[] arguments = new object[placeholderIndices.Max() + 1];
                    for (int i = 0; i < placeholderIndices.Length; i++)
                    {
                        arguments[placeholderIndices[i]] = match.Groups[i + 1].Value;
                    }

                    try
                    {
                        return string.Format(template, arguments);
                    }
                    catch (FormatException)
                    {
                        return text;
                    }
                }
            }

            if (text.EndsWith(" from repository...", StringComparison.Ordinal))
            {
                string mode = text.Substring(0, text.Length - " from repository...".Length);
                return "从仓库" + T(mode) + "…";
            }

            return text;
        }

        private static void Apply(AvaloniaObject sender, AvaloniaProperty property, object value)
        {
            if (value is not string text || string.IsNullOrEmpty(text))
            {
                return;
            }

            if (sender is Control control && !ShouldTranslate(control))
            {
                return;
            }

            string translated = T(text);
            if (string.Equals(text, translated, StringComparison.Ordinal))
            {
                return;
            }

            lock (Updating)
            {
                if (!Updating.Add((sender, property)))
                {
                    return;
                }
            }

            try
            {
                sender.SetValue(property, translated, BindingPriority.LocalValue);
            }
            finally
            {
                lock (Updating)
                {
                    Updating.Remove((sender, property));
                }
            }
        }

        private static bool ShouldTranslate(Control control)
        {
            if (control.GetType().Name == "SelectableTextBlock" || control is TextBox || GetNoTranslate(control))
            {
                return false;
            }

            if (control is TextBlock && control.DataContext != null)
            {
                return false;
            }

            if (control is ContentPresenter presenter && presenter.TemplatedParent is ComboBox comboBox && GetNoTranslateItems(comboBox))
            {
                return false;
            }

            if (control is ComboBoxItem comboItem)
            {
                if (comboItem.FindAncestorOfType<ComboBox>() is ComboBox combo && GetNoTranslateItems(combo))
                {
                    return false;
                }
            }

            if (control is ListBoxItem listItem)
            {
                if (listItem.FindAncestorOfType<ListBox>() is ListBox list && GetNoTranslateItems(list))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
