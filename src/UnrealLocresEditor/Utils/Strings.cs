using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using UnrealLocresEditor.Utils;

namespace UnrealLocresEditor.Utils
{
    /// <summary>
    /// 界面语言资源。
    ///
    /// 项目原本全部界面文案都是硬编码英文，这里集中成「键 → 文案」表，运行时按
    /// <see cref="Language"/> 选择中文或英文：
    ///   - Language="en" 时行为与上游原版完全一致
    ///   - Language="zh" 时使用中文界面
    ///
    /// XAML 通过 <c>{x:Static utils:Strings.MenuFile}</c> 这类静态属性取文案；
    /// 代码里统一用 <see cref="Get"/> / <see cref="Format"/>。
    /// </summary>
    public static partial class Strings
    {
        static string _language = "zh";

        /// <summary>当前界面语言："zh" 或 "en"。</summary>
        public static string Language
        {
            get => _language;
            set
            {
                var v = NormalizeLanguage(value);
                if (_language != v) _language = v;
            }
        }

        /// <summary>是否使用中文界面。</summary>
        public static bool IsChinese => _language == "zh";

        public static string NormalizeLanguage(string? code)
        {
            if (string.IsNullOrWhiteSpace(code)) return "zh";
            return code.Trim().ToLowerInvariant().StartsWith("zh") ? "zh" : "en";
        }

        /// <summary>取当前语言的文案；键不存在时返回键名，便于定位漏配。</summary>
        public static string Get(string key)
        {
            var dict = IsChinese ? Zh : En;
            if (dict.TryGetValue(key, out var v)) return v;
            // 英文表缺失时回退中文表，避免界面出现裸键
            return Zh.TryGetValue(key, out var z) ? z : key;
        }

        /// <summary>带参数取文案，{0} {1} … 依次填入 args。</summary>
        public static string Format(string key, params object?[] args)
        {
            string template = Get(key);
            if (args == null || args.Length == 0) return template;
            return Placeholder.Replace(template, m =>
            {
                int idx = int.Parse(m.Value.Substring(1, m.Value.Length - 2), CultureInfo.InvariantCulture);
                return (idx >= 0 && idx < args.Length && args[idx] != null) ? args[idx]!.ToString()! : m.Value;
            });
        }


        // ---- XAML 用的静态属性：{x:Static utils:Strings.Xxx} ----
        public static string AboutAppName => Get("AboutAppName");
        public static string AboutGithub => Get("AboutGithub");
        public static string AboutLicenses => Get("AboutLicenses");
        public static string AboutUpdateCheck => Get("AboutUpdateCheck");
        public static string AboutUpToDate => Get("AboutUpToDate");
        public static string AboutVersion => Get("AboutVersion");
        public static string AboutVersionError => Get("AboutVersionError");
        public static string AboutVersionUnknown => Get("AboutVersionUnknown");
        public static string ButtonAdd => Get("ButtonAdd");
        public static string ButtonCancel => Get("ButtonCancel");
        public static string ButtonClose => Get("ButtonClose");
        public static string ButtonDontSave => Get("ButtonDontSave");
        public static string ButtonSave => Get("ButtonSave");
        public static string DialogAbout => Get("DialogAbout");
        public static string DialogAddEntry => Get("DialogAddEntry");
        public static string DialogExportTxt => Get("DialogExportTxt");
        public static string DialogFind => Get("DialogFind");
        public static string DialogFindReplace => Get("DialogFindReplace");
        public static string DialogImportTxt => Get("DialogImportTxt");
        public static string DialogPreferences => Get("DialogPreferences");
        public static string DialogShutdown => Get("DialogShutdown");
        public static string DialogUnsaved => Get("DialogUnsaved");
        public static string EntryHint => Get("EntryHint");
        public static string EntryKey => Get("EntryKey");
        public static string EntrySource => Get("EntrySource");
        public static string EntryTarget => Get("EntryTarget");
        public static string EntryTargetWatermark => Get("EntryTargetWatermark");
        public static string FileFilterCsv => Get("FileFilterCsv");
        public static string FileFilterLocalization => Get("FileFilterLocalization");
        public static string FileFilterSpreadsheet => Get("FileFilterSpreadsheet");
        public static string FileFilterText => Get("FileFilterText");
        public static string FileFilterTextFiles => Get("FileFilterTextFiles");
        public static string FindEnterTerm => Get("FindEnterTerm");
        public static string FindLocresMode => Get("FindLocresMode");
        public static string FindLocresModeTip => Get("FindLocresModeTip");
        public static string FindMatchCase => Get("FindMatchCase");
        public static string FindMatchCell => Get("FindMatchCell");
        public static string FindMatchCellShort => Get("FindMatchCellShort");
        public static string FindMatchesFound => Get("FindMatchesFound");
        public static string FindMatchWholeWord => Get("FindMatchWholeWord");
        public static string FindNewKeysOnly => Get("FindNewKeysOnly");
        public static string FindNewKeysOnlyTip => Get("FindNewKeysOnlyTip");
        public static string FindNext => Get("FindNext");
        public static string FindNoMatches => Get("FindNoMatches");
        public static string FindNoNewKeys => Get("FindNoNewKeys");
        public static string FindPrevious => Get("FindPrevious");
        public static string FindReplace => Get("FindReplace");
        public static string FindReplaceAll => Get("FindReplaceAll");
        public static string LanguageEn => Get("LanguageEn");
        public static string LanguageZh => Get("LanguageZh");
        public static string MenuAbout => Get("MenuAbout");
        public static string MenuAddEntry => Get("MenuAddEntry");
        public static string MenuClearRecent => Get("MenuClearRecent");
        public static string MenuCloseTab => Get("MenuCloseTab");
        public static string MenuCopyMultiple => Get("MenuCopyMultiple");
        public static string MenuCopySelected => Get("MenuCopySelected");
        public static string MenuCopySource => Get("MenuCopySource");
        public static string MenuDeleteSelected => Get("MenuDeleteSelected");
        public static string MenuEdit => Get("MenuEdit");
        public static string MenuEmpty => Get("MenuEmpty");
        public static string MenuExit => Get("MenuExit");
        public static string MenuExportCsv => Get("MenuExportCsv");
        public static string MenuExportTxt => Get("MenuExportTxt");
        public static string MenuFile => Get("MenuFile");
        public static string MenuFind => Get("MenuFind");
        public static string MenuFindDots => Get("MenuFindDots");
        public static string MenuFindReplace => Get("MenuFindReplace");
        public static string MenuFindReplaceDots => Get("MenuFindReplaceDots");
        public static string MenuGoogleTranslate => Get("MenuGoogleTranslate");
        public static string MenuHelp => Get("MenuHelp");
        public static string MenuImportCsv => Get("MenuImportCsv");
        public static string MenuImportExport => Get("MenuImportExport");
        public static string MenuImportTxt => Get("MenuImportTxt");
        public static string MenuLinux => Get("MenuLinux");
        public static string MenuMergeLocres => Get("MenuMergeLocres");
        public static string MenuOpenLocres => Get("MenuOpenLocres");
        public static string MenuPreferences => Get("MenuPreferences");
        public static string MenuRecentFiles => Get("MenuRecentFiles");
        public static string MenuRemoveRecent => Get("MenuRemoveRecent");
        public static string MenuReportIssue => Get("MenuReportIssue");
        public static string MenuSaveExport => Get("MenuSaveExport");
        public static string MenuWinePrefix => Get("MenuWinePrefix");
        public static string MsgAutoSaved => Get("MsgAutoSaved");
        public static string MsgAutoSaveFailed => Get("MsgAutoSaveFailed");
        public static string MsgCopiedMany => Get("MsgCopiedMany");
        public static string MsgCopiedOne => Get("MsgCopiedOne");
        public static string MsgDeletedRows => Get("MsgDeletedRows");
        public static string MsgExportedTo => Get("MsgExportedTo");
        public static string MsgFileMissing => Get("MsgFileMissing");
        public static string MsgFileSavedAs => Get("MsgFileSavedAs");
        public static string MsgHighlightError => Get("MsgHighlightError");
        public static string MsgKeyRequired => Get("MsgKeyRequired");
        public static string MsgMergeDisabled => Get("MsgMergeDisabled");
        public static string MsgNewKeysFound => Get("MsgNewKeysFound");
        public static string MsgNoCsvCreatedMerged => Get("MsgNoCsvCreatedMerged");
        public static string MsgNoCsvCreatedTarget => Get("MsgNoCsvCreatedTarget");
        public static string MsgNoDataToExport => Get("MsgNoDataToExport");
        public static string MsgNoFileToSave => Get("MsgNoFileToSave");
        public static string MsgNoMatchingKeys => Get("MsgNoMatchingKeys");
        public static string MsgNoNewKeysInMerge => Get("MsgNoNewKeysInMerge");
        public static string MsgNotLocresDoc => Get("MsgNotLocresDoc");
        public static string MsgOpenDirFailed => Get("MsgOpenDirFailed");
        public static string MsgOpenLocresBeforeImport => Get("MsgOpenLocresBeforeImport");
        public static string MsgOpenLocresFileFirst => Get("MsgOpenLocresFileFirst");
        public static string MsgOpenLocresFirst => Get("MsgOpenLocresFirst");
        public static string MsgParseMergedCsvFailed => Get("MsgParseMergedCsvFailed");
        public static string MsgParseTargetCsvFailed => Get("MsgParseTargetCsvFailed");
        public static string MsgSaveChangesFailed => Get("MsgSaveChangesFailed");
        public static string MsgSavedAs => Get("MsgSavedAs");
        public static string MsgSaveFailed => Get("MsgSaveFailed");
        public static string MsgSelectRowsToCopy => Get("MsgSelectRowsToCopy");
        public static string MsgSelectRowToCopy => Get("MsgSelectRowToCopy");
        public static string MsgSourceColumnNotFound => Get("MsgSourceColumnNotFound");
        public static string MsgSourceOrTargetNotFound => Get("MsgSourceOrTargetNotFound");
        public static string MsgSourceRequired => Get("MsgSourceRequired");
        public static string MsgTargetColumnNotFound => Get("MsgTargetColumnNotFound");
        public static string MsgUpdateCheckFailed => Get("MsgUpdateCheckFailed");
        public static string MsgUpdatedAddedRemoved => Get("MsgUpdatedAddedRemoved");
        public static string MsgUpdatedRows => Get("MsgUpdatedRows");
        public static string MsgWinePrefixFailed => Get("MsgWinePrefixFailed");
        public static string MsgWineSuccess => Get("MsgWineSuccess");
        public static string NotifyAutoSave => Get("NotifyAutoSave");
        public static string NotifyAutoSaveError => Get("NotifyAutoSaveError");
        public static string NotifyColumnNotFound => Get("NotifyColumnNotFound");
        public static string NotifyColumnsNotFound => Get("NotifyColumnsNotFound");
        public static string NotifyCsvImported => Get("NotifyCsvImported");
        public static string NotifyCsvParseError => Get("NotifyCsvParseError");
        public static string NotifyError => Get("NotifyError");
        public static string NotifyErrorLoadingCsv => Get("NotifyErrorLoadingCsv");
        public static string NotifyErrorOpenFile => Get("NotifyErrorOpenFile");
        public static string NotifyErrorSaving => Get("NotifyErrorSaving");
        public static string NotifyExportError => Get("NotifyExportError");
        public static string NotifyHighlightError => Get("NotifyHighlightError");
        public static string NotifyImportError => Get("NotifyImportError");
        public static string NotifyImportResult => Get("NotifyImportResult");
        public static string NotifyImportSuccess => Get("NotifyImportSuccess");
        public static string NotifyMergeUnavailable => Get("NotifyMergeUnavailable");
        public static string NotifyMissingFile => Get("NotifyMissingFile");
        public static string NotifyMissingKey => Get("NotifyMissingKey");
        public static string NotifyMissingSource => Get("NotifyMissingSource");
        public static string NotifyNewKeysFound => Get("NotifyNewKeysFound");
        public static string NotifyNoData => Get("NotifyNoData");
        public static string NotifyNoFileOpen => Get("NotifyNoFileOpen");
        public static string NotifyNoNewKeys => Get("NotifyNoNewKeys");
        public static string NotifyNoSelection => Get("NotifyNoSelection");
        public static string NotifyRowsDeleted => Get("NotifyRowsDeleted");
        public static string NotifySaveError => Get("NotifySaveError");
        public static string NotifySuccess => Get("NotifySuccess");
        public static string NotifySuccessExcl => Get("NotifySuccessExcl");
        public static string NotifyTextCopied => Get("NotifyTextCopied");
        public static string NotifyUpdateCheckFailed => Get("NotifyUpdateCheckFailed");
        public static string PrefsAccentColor => Get("PrefsAccentColor");
        public static string PrefsAppearance => Get("PrefsAppearance");
        public static string PrefsAutoSave => Get("PrefsAutoSave");
        public static string PrefsAutoSaveInterval => Get("PrefsAutoSaveInterval");
        public static string PrefsAutoUpdate => Get("PrefsAutoUpdate");
        public static string PrefsDefaultColumnWidth => Get("PrefsDefaultColumnWidth");
        public static string PrefsDiscord => Get("PrefsDiscord");
        public static string PrefsDiscordRpc => Get("PrefsDiscordRpc");
        public static string PrefsEditor => Get("PrefsEditor");
        public static string PrefsEditorFonts => Get("PrefsEditorFonts");
        public static string PrefsFontFamily => Get("PrefsFontFamily");
        public static string PrefsFontSize => Get("PrefsFontSize");
        public static string PrefsLanguage => Get("PrefsLanguage");
        public static string PrefsLanguageTip => Get("PrefsLanguageTip");
        public static string PrefsMinutes => Get("PrefsMinutes");
        public static string PrefsOpenSaveFolder => Get("PrefsOpenSaveFolder");
        public static string PrefsPrivacyMessage => Get("PrefsPrivacyMessage");
        public static string PrefsPrivacyMode => Get("PrefsPrivacyMode");
        public static string PrefsPx => Get("PrefsPx");
        public static string PrefsRtl => Get("PrefsRtl");
        public static string PrefsTheme => Get("PrefsTheme");
        public static string PrefsUseWine => Get("PrefsUseWine");
        public static string PromptSaveAllBeforeClose => Get("PromptSaveAllBeforeClose");
        public static string PromptSaveAllBeforeExit => Get("PromptSaveAllBeforeExit");
        public static string PromptSaveBeforeClose => Get("PromptSaveBeforeClose");
        public static string PromptSaveBeforeCloseTab => Get("PromptSaveBeforeCloseTab");
        public static string PromptSaveBeforeExit => Get("PromptSaveBeforeExit");
        public static string PromptSaveBeforeMerge => Get("PromptSaveBeforeMerge");
        public static string StatusEditing => Get("StatusEditing");
        public static string StatusReady => Get("StatusReady");
        public static string StatusRow => Get("StatusRow");
        public static string StatusUnsaved => Get("StatusUnsaved");
        public static string ThemeClassicDark => Get("ThemeClassicDark");
        public static string ThemeCoolGray => Get("ThemeCoolGray");
        public static string ThemePurpleDark => Get("ThemePurpleDark");
        public static string ThemeSoftLight => Get("ThemeSoftLight");
        public static string Title => Get("Title");

        static readonly Regex Placeholder = new(@"\{\d+\}", RegexOptions.Compiled);
    }
}
