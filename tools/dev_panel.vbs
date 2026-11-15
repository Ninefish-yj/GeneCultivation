' dev_panel.vbs - 启动开发者面板（相对路径 + python 探测 + 失败可见）
Option Explicit
Dim fso, shell, here, scriptPath, logFile, py, cmd, logText, i
Set fso = CreateObject("Scripting.FileSystemObject")
Set shell = CreateObject("WScript.Shell")

here = fso.GetParentFolderName(WScript.ScriptFullName)
scriptPath = fso.BuildPath(here, "dev_panel.py")
logFile = fso.BuildPath(here, "dev_panel.log")

If Not fso.FileExists(scriptPath) Then
    MsgBox "dev_panel.py 不存在：" & vbCrLf & scriptPath, 16, "基因修炼开发者面板"
    WScript.Quit 1
End If

py = ""
If FindExe("py.exe") Then
    py = "py -3"
ElseIf FindExe("python.exe") Then
    py = "python"
ElseIf FindExe("python3.exe") Then
    py = "python3"
End If

If py = "" Then
    MsgBox "未找到 Python（py/python/python3）。请安装 Python 3 并加入 PATH。", 16, "基因修炼开发者面板"
    WScript.Quit 1
End If

shell.CurrentDirectory = here
cmd = "cmd /c " & py & " """ & scriptPath & """ >> """ & logFile & """ 2>&1"
shell.Run cmd, 0, False
WScript.Sleep 2500

' 失败检测：日志里出现 Traceback / OSError / 端口占用 → 弹出可见窗口
logText = ""
If fso.FileExists(logFile) Then
    Dim ts
    Set ts = fso.OpenTextFile(logFile, 1, False)
    If Not ts.AtEndOfStream Then logText = ts.ReadAll()
    ts.Close
End If

If InStr(logText, "Traceback") > 0 Or InStr(logText, "OSError") > 0 Or InStr(logText, "端口 8765-8774") > 0 Then
    MsgBox "开发者面板启动失败，详情见日志：" & vbCrLf & logFile, 16, "基因修炼开发者面板"
    shell.Run "notepad.exe """ & logFile & """", 1, False
End If

Function FindExe(name)
    Dim p, dirs, d
    FindExe = False
    On Error Resume Next
    p = shell.ExpandEnvironmentStrings("%PATH%")
    dirs = Split(p, ";")
    For Each d In dirs
        If Len(d) > 0 Then
            If fso.FileExists(fso.BuildPath(d, name)) Then
                FindExe = True
                Exit Function
            End If
        End If
    Next
    On Error GoTo 0
End Function
