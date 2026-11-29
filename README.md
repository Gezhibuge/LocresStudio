# LocresStudio

![LocresStudio logo](wiki/assets/img/LocresStudio.png)

Tabbed desktop editor for Unreal Engine `.locres` files. **English and Simplified Chinese UI, switchable at runtime.**

This is the Chinese-enhanced edition of LocresStudio, based on [AcTePuKc/LocresStudio](https://github.com/AcTePuKc/LocresStudio), which in turn is a GUI fork of [UnrealLocresEditor](https://github.com/snoozeds/UnrealLocresEditor). It focuses on practical translation workflows: open native `.locres` files directly, work in multiple tabs, import/export spreadsheet-friendly formats, and save back to `.locres` without depending on an external converter executable.

On top of upstream this edition adds a proper localization layer, a runtime language switch, and fixes a crash-prone exit path (see [Differences from upstream](#differences-from-upstream)).

[中文说明](#中文说明) · [Features](#features) · [Installation](#installation) · [Differences from upstream](#differences-from-upstream) · [Contributing](#contributing)

## Features

- Native `.locres` open and save inside the app.
- Multi-tab editing with unsaved change tracking.
- `Recent Files` and restore-last-session support.
- CSV import as a full document replacement workflow.
- CSV and TXT/TSV export.
- Add new entries from the UI.
- Remove selected rows with `Ctrl+Delete` or `Edit -> Remove Selected Row(s)`.
- Save prompts when closing a tab or exiting with unsaved changes.
- Configurable theme, font, font size, RTL layout, auto-save, and update behavior.
- Optional Discord Rich Presence.
- Optional debug logging when troubleshooting.
- **Localized UI**: English and Simplified Chinese, switchable at runtime from Preferences.

## Language support

LocresStudio ships with two UI languages:

| Language | Locale | Default when |
| --- | --- | --- |
| English | `en` | UI culture is not Chinese |
| Simplified Chinese | `zh` | UI culture is `zh-*` |

- The starting language follows the system UI culture. Override it anytime in `Edit -> Preferences -> Appearance -> Language`.
- The setting is stored as `Language` in `config.json` and takes effect after restarting the app.
- Everything user-facing is localized: menus, context menus, dialogs, notifications, status bar, preferences, About window, file-picker filters, and theme names.
- Data column headers (`key` / `source` / `target`) stay in English on purpose — they map to the CSV round-trip format, so translating them would break spreadsheet import/export.

Adding a new language is a single-file change: copy `src/UnrealLocresEditor/Utils/StringsZh.cs`, translate the values, and register the locale code in `AppConfig.Language`.

## Platforms

Release builds are produced for:

- Windows x64
- Windows x86
- Linux x64

## Installation

1. Open the repository [Releases](../../releases).
2. Download the archive for your platform.
3. Extract it anywhere.
4. Run `LocresStudio`.

Notes:

- Windows releases are self-contained.
- Linux releases are also published from CI. No separate `UnrealLocres.exe` setup is required for normal open/save usage.

## Workflow Notes

### Recent Files

Opened `.locres` files are stored in the app config and shown in the `File` menu.

### Saving

- `Ctrl+S` saves the current `.locres`.
- `File -> Save / Export locres` does the same from the menu.
- CSV export is separate and does not replace native `.locres` saving.

### CSV Import

CSV import is treated as a replacement snapshot for the current document:

- rows present in the CSV are kept or updated
- new rows are added
- rows missing from the CSV are removed from the current document

This makes it practical to round-trip through spreadsheets and save back to a smaller `.locres` when needed.

### Row Editing

- Add entries with the add-entry action from the grid context menu.
- Delete rows with `Ctrl+Delete` or `Edit -> Remove Selected Row(s)`.

## Debug Logging

Debug logging is opt-in. Normal launches do not create `app.log`.

Enable it with any of these:

- launch arg: `LocresStudio.exe --debug-log`
- launch arg: `LocresStudio.exe -debug-log`
- env var: `LOCRESSTUDIO_DEBUG_LOG=1`
- env var: `LOCRESSTUDIO_DEBUG_LOG=true`
- config field: `"EnableDebugLogging": true`

Log file locations:

- Windows: `%APPDATA%\UnrealLocresEditor\app.log`
- Linux: `~/.config/UnrealLocresEditor/app.log`

Crash logging remains separate from normal debug logging.

## Configuration

The config file is stored here:

- Windows: `%APPDATA%\UnrealLocresEditor\config.json`
- Linux: `~/.config/UnrealLocresEditor/config.json`

Useful fields include:

- `Language` — UI language: `"zh"` or `"en"`
- `RecentFiles`
- `LastSessionFiles`
- `RestoreLastSession`
- `OpenSaveFolderAfterSaving`
- `EnableDebugLogging`
- `EditorFontFamily`
- `EditorFontSize`
- `EnableRTL`

## Known Issues

- The Avalonia `DataGrid` can still behave oddly at the very bottom of very large files on Windows with DPI scaling. Keyboard navigation is more reliable than mouse-wheel scrolling in that edge case.
- `Merge locres` is currently disabled while the old external-tool path is being retired.

## Differences from upstream

| | Upstream (`AcTePuKc/LocresStudio`) | This edition |
| --- | --- | --- |
| Interface language | English only, hard-coded | English + Simplified Chinese, switchable |
| Adding a language | rewrite every view | copy one table file |
| Exit with unsaved changes | possible crash if the prompt throws | guarded, window stays open |

All upstream features, file formats, config layout and command-line options are unchanged. The `config.json` gains one optional field (`Language`); existing configs keep working as-is.

## Building from source

Requires the .NET 8 SDK.

```bash
dotnet build src/UnrealLocresEditor.Desktop/UnrealLocresEditor.Desktop.csproj -c Release -r win-x64
```

## Contributing

Issues and pull requests are welcome. If you add or change user-facing text, please put it through the `Strings` table (`src/UnrealLocresEditor/Utils/`) instead of hard-coding the string, and update both `StringsEn` and `StringsZh` so the two languages stay in sync.

Translation contributions for other languages are especially appreciated.

## Credits

- Original project: [snoozeds/UnrealLocresEditor](https://github.com/snoozeds/UnrealLocresEditor) — MIT
- Upstream fork this edition is based on: [AcTePuKc/LocresStudio](https://github.com/AcTePuKc/LocresStudio) — MIT
- UI framework: [AvaloniaUI](https://avaloniaui.net/)
- Simplified Chinese edition maintained by: [Gezhibuge](https://github.com/Gezhibuge)

## License

MIT, same as upstream. The original copyright notice and license text in [`LICENSE`](LICENSE) are kept intact; this edition's changes are covered by the same MIT terms.

## 中文说明

LocresStudio 是面向 Unreal Engine `.locres` 文件的标签页式可视化编辑器，支持同时打开多个文件、在表格里直接编辑译文，并可通过 CSV / TXT 与表格软件互通。

本仓库是 LocresStudio 的**中文增强版**，基于 [AcTePuKc/LocresStudio](https://github.com/AcTePuKc/LocresStudio) 二次开发，保留其 MIT 协议与原作者版权声明。原版功能、文件格式、配置文件结构和命令行参数全部保持不变，另外增加了界面本地化层、运行中切换语言，并修复了一处退出时的崩溃隐患。

**中文界面开箱即用**：中文系统的用户首次启动即为中文界面；其他系统的用户可在「编辑 → 首选项 → 外观 → 界面语言」中切换到「简体中文」，重启后完全生效。

![中文界面](wiki/assets/img/preview6-zh.png)

主要功能：

- 直接打开、保存原生 `.locres` 文件，无需额外的转换程序。
- 多标签页编辑，自动跟踪未保存的修改。
- 最近文件列表与会话恢复。
- CSV 导入（以 CSV 内容整体替换当前文档）、CSV 与 TXT/TSV 导出。
- 在界面中新增条目，`Ctrl+Delete` 删除选中行。
- 关闭标签页或退出时提示保存。
- 可配置主题、字体、字号、RTL 布局、自动保存、自动更新。
- 可选 Discord 活动状态。
- 可选调试日志。

有几处是刻意保持英文的：

- **表格列头 `key` / `source` / `target`**：这些是数据列名，与 CSV 导入导出的格式一一对应，翻译后会导致「导入 CSV 时列对不上」。
- **`.locres` 文件内容**：只翻译界面，绝不改动你正在编辑的翻译数据。

想换成自己的措辞，只需编辑 `src/UnrealLocresEditor/Utils/StringsZh.cs` 后重新构建；想加入新的语言，复制该文件改写后，在 `AppConfig.Language` 里登记语言代码即可。


