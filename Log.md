# RRFM: Development Log



## 2026-11-01

### File panels (ctrlFilePanel)

* Details view: Name column shows the name without extension, Ext column the extension (without the dot),
  Size column the file size (right-aligned, e.g. "1.5 KB")
  * Names like ".gitignore" stay in the Name column with an empty Ext
  * Other views (List, icons) show the full file name
* `FormatSize()` moved from frmCopyMoveDelete to the `FM_UI` module, shared by both
* Sorting: click a column header to sort by it, click again to reverse (▲ / ▼ in the header)
  * Order is always: "." and "..", then folders, then files
  * Folders are always sorted by name (reversed only when sorting by Name)
  * Size sorts by bytes, not by the "1.5 KB" text; same Ext/Size: sorted by name
  * Natural order like Windows Explorer ("file2" before "file10"), via `StrCmpLogicalW`
  * The sort column/direction is kept when changing folder (not saved in the settings)
  * List rows are now `FileItem` (a `ListViewItem` that knows its kind and size); `Tag` is still the full path
  * `LoadPath` adds all rows at once (`AddRange`), so the list is sorted once per folder

### Copy/Move/Delete dialog (frmCopyMoveDelete)

* New setting **IgnoreAllErrorsCMDForm** (default: off; the first version had `= True` by mistake)
  * Any item that fails (scan, copy, move, delete, folder cleanup) is skipped and the operation goes on
  * No error messages and no "skipped items" summary
  * Not covered: Windows' own Recycle Bin dialogs ("File In Use"), they come from `FileIO.FileSystem`
  * The body of the copy loop moved into a new function `ProcessEntry()` (same logic)
* New setting **AlwaysOverwriteCMDForm** (default: off)
  * Existing destination files are overwritten without the "File already exists" question

### Settings form (frmCfg)

* Copy/Move/Delete tab: new check boxes `chkBoxCMDIgnoreErrors` ("Ignore all errors") and
  `chkBoxCMDAlwaysOverwrite` ("Always overwrite files")



## 2026-10-31

### Settings: AppSettings class

* Replaced `Module SettingsJSON` (with a nested `AppSettings` class) by one class: `Classes/AppSettings.vb`
  * `AppSettings.Load()`: once, at startup (frmFM)
  * `AppSettings.Current`: the shared instance, read/write from any form
  * `AppSettings.Save()`: on exit (frmFM) and when frmCfg closes; shows a warning instead of crashing
  * Missing or corrupt `RRFM.json`: defaults are used
  * Default window position is now centered for the default size (1024x640)
* frmFM: `LoadSettings` / `SaveSettings` use `With AppSettings.Current`
* Settings so far:

  | Setting                  | Default       | Used by            |
  |--------------------------|---------------|--------------------|
  | appLocation, appSize     | centered      | frmFM              |
  | splitter                 | half width    | frmFM              |
  | pathLeft, pathRight      | %USERPROFILE%, %TEMP% | frmFM, frmCfg |
  | AutoStartCMDForm         | True          | frmCopyMoveDelete  |
  | AutoCloseCMDForm         | True          | frmCopyMoveDelete  |
  | IgnoreAllErrorsCMDForm   | False         | frmCopyMoveDelete  |
  | AlwaysOverwriteCMDForm   | False         | frmCopyMoveDelete  |

### Settings form (frmCfg)

* New form `Forms/frmCfg.vb`, opened from the menu **Settings > All** and the toolbar Settings button
* Tabs: Main (empty for now), Panels (left/right path), Copy/Move/Delete (AutoStart, AutoClose)
* Loads the values from `AppSettings.Current` on open, writes them back and saves on close
  (no OK/Cancel yet: closing always saves)

### Copy/Move/Delete dialog (frmCopyMoveDelete)

* Renamed `frmCopyMove` to `frmCopyMoveDelete` (the event handlers are still named `frmCopyMove_*`)
* **AutoStart**: when off, the dialog waits for the Start button (`btnStart`)
  * `_running` is False until the operation really starts (`StartOperation()`), so the dialog can be closed before Start
  * Cancel before Start closes the dialog
* **AutoClose**: when off, the dialog stays open at the end ("Done" / "Failed"), Cancel becomes Close
  * Cancelling (button or window X) always closes the dialog
* **Locked / missing / inaccessible items** no longer stop the whole operation:
  * Recycle Bin: Skip/Cancel in the Windows "File In Use" dialog skipped everything after that file
    (`OperationCanceledException`); now only that item is left (`UICancelOption.DoNothing`)
  * Permanent delete: files in use or without access are skipped (`TryDeleteFile`)
  * Move: if the source can't be deleted after copying, it stays
  * Empty-folder cleanup: folders that can't be removed are skipped
  * Files/folders that disappear while the operation runs (e.g. `MSBuildTemp...` in %TEMP%) are ignored
    when deleting, and skipped when copying/moving
  * Folders without access are skipped during the scan
  * At the end, a warning lists the skipped items (first 10, "... and N more")

### Two panels: ctrlFilePanel UserControl

* New `Classes/ctrlFilePanel.vb`: one panel = drive list (`cbDrives`), path (`lblPath`), file list (`lvFiles`)
  * Handles browsing, drive change, INS marking and the active border inside itself
  * Properties: `CurrentPath`, `MarkedItems`, `IsActive`
  * Methods: `LoadPath()`, `Reload()`, `ClearMarks()`, `FocusList()`, `GetItemsToProcess()`, `ScanDrives()`
  * Events: `PanelActivated`, `MarkedChanged`
* frmFM: `pnlLeft` and `pnlRight` (docked in the SplitContainer) replace the 6 controls
  `lvLeft/lvRight`, `cbDrvLeft/cbDrvRight`, `lblPathLeft/lblPathRight`
  * `ActivePanel` / `OtherPanel` replace all the Left/Right `If`s (source = active, target = other)
  * frmFM.vb went from ~390 to ~200 lines
* FileManager: removed `PanelSide`, `LeftPath/RightPath`, `MarkedItemsLeft/Right`,
  `CurrentPath/SourcePath/TargetPath` (now in the panels); keeps `Mode` and `CreateFolder`
* FM_UI: removed `ScanDrives` (each panel scans its own drives)



## Files

* New: `Classes/AppSettings.vb`, `Classes/ctrlFilePanel.vb` (+ `.Designer.vb`, `.resx`),
  `Forms/frmCfg.vb` (+ `.Designer.vb`, `.resx`), `Forms/frmCopyMoveDelete.vb` (+ `.Designer.vb`, `.resx`)
* Removed: `Modules/SettingsJSON.vb`, `Forms/frmCopyMove.vb` (+ `.Designer.vb`, `.resx`)
* Changed: `Forms/frmFM.vb`, `Forms/frmFM.Designer.vb`, `Classes/FileManager.vb`, `Modules/FM_UI.vb`
* Not committed to git yet



## Open items

* frmCfg: window title is still "frmCfg"; no OK/Cancel (closing always saves)
* Sort column/direction is not saved in the settings
* Read-only destination file: overwrite fails with "access denied" (clear the attribute before copying)
* Marks (INS) stay after changing folder, but are no longer shown in red
* Opening files: `Process.Start(target)` needs `UseShellExecute = True` on .NET 10
* F7: missing `Return True` in `ProcessCmdKey`
* Copy: a locked source file (open without read sharing) still stops the operation
* IgnoreAllErrors: Windows Recycle Bin dialogs still show (would need `SHFileOperation` without error UI)
